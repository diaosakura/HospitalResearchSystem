using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web.UI;
using HospitalResearchSystem;

namespace HospitalResearchSystem
{
    public partial class DeidentifyRecord : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 检查登录和角色权限（研究员、管理员可以脱敏）
            // 1. 检查登录
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            // 2. 检查角色
            string role = Session["Role"]?.ToString() ?? "";
            if (role != "Researcher" && role != "Admin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }


            if (!IsPostBack)
            {
                string recordId = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(recordId))
                {
                    hfRecordID.Value = recordId;
                    LoadRecordDetails(Convert.ToInt32(recordId));

                    // 如果已有脱敏记录，加载脱敏内容预览
                    LoadExistingDeidentifiedContent(Convert.ToInt32(recordId));
                }
                else
                {
                    ShowMessage("无效的病历ID", false);
                }
            }
        }

        private void LoadExistingDeidentifiedContent(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT DeidentifiedFilePath FROM DeidentifiedRecord WHERE RecordID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", recordId);

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string filePath = Server.MapPath(result.ToString());
                    if (File.Exists(filePath) && Path.GetExtension(filePath).ToLower() == ".txt")
                    {
                        string content = File.ReadAllText(filePath, Encoding.UTF8);
                        txtDeidentifiedPreview.Text = content;
                        btnDownload.Visible = true;
                    }
                }
            }
        }


        // 根据文件扩展名获取Content-Type
        private string GetContentType(string fileExtension)
        {
            switch (fileExtension.ToLower())
            {
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                case ".txt": return "text/plain";
                case ".csv": return "text/csv";
                default: return "application/octet-stream";
            }
        }

        // 加载病历信息
        // 加载病历信息
        private void LoadRecordDetails(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"SELECT 
                mr.RecordID,
                mr.FileName,
                mr.FilePath,
                mr.Diagnosis,
                p.Name AS PatientName,
                p.Address,
                p.PhoneNumber,
                p.PatientID,
                p.DOB
            FROM MedicalRecord mr
            INNER JOIN Patient p ON mr.PatientID = p.PatientID
            WHERE mr.RecordID = @RecordID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@RecordID", recordId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblRecordID.Text = reader["RecordID"].ToString();
                    lblPatientName.Text = reader["PatientName"].ToString();
                    lblDiagnosis.Text = reader["Diagnosis"].ToString();
                    lblFileName.Text = reader["FileName"].ToString();

                    // 创建原始患者信息文本
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("=== 病历信息 ===");
                    sb.AppendLine("病历ID：" + reader["RecordID"].ToString());
                    sb.AppendLine("诊断结果：" + reader["Diagnosis"].ToString());
                    sb.AppendLine();
                    sb.AppendLine("=== 患者信息 ===");
                    sb.AppendLine("患者ID：" + reader["PatientID"].ToString());
                    sb.AppendLine("姓名：" + reader["PatientName"].ToString());
                    sb.AppendLine("出生日期：" + Convert.ToDateTime(reader["DOB"]).ToString("yyyy-MM-dd"));
                    sb.AppendLine("地址：" + reader["Address"].ToString());
                    sb.AppendLine("电话：" + reader["PhoneNumber"].ToString());

                    txtOriginalContent.Text = sb.ToString();
                }
                reader.Close();
            }
        }

        // 读取文件内容（简化版，只处理文本文件）
        private string ReadFileContent(string filePath)
        {
            try
            {
                string extension = Path.GetExtension(filePath).ToLower();

                if (extension == ".txt" || extension == ".csv")
                {
                    return File.ReadAllText(filePath, Encoding.UTF8);
                }
                else if (extension == ".pdf" || extension == ".doc" || extension == ".docx")
                {
                    return "[二进制文件，无法直接显示内容]\n文件类型：" + extension.ToUpper();
                }
                else
                {
                    return "[文件内容预览不可用]\n文件类型：" + extension.ToUpper();
                }
            }
            catch
            {
                return "[无法读取文件内容]";
            }
        }

        // 预览脱敏效果
        protected void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                string originalText = txtOriginalContent.Text;
                string deidentifiedText = PerformDeidentification(originalText);
                txtDeidentifiedPreview.Text = deidentifiedText;

                ShowMessage("脱敏预览已生成", true);
            }
            catch (Exception ex)
            {
                ShowMessage("预览失败：" + ex.Message, false);
            }
        }

        // 执行脱敏处理
        // 执行脱敏处理
        private string PerformDeidentification(string originalText)
        {
            // 获取患者信息
            string patientName = lblPatientName.Text;
            string patientAddress = "";
            string patientPhone = "";
            string replacement = txtReplacement.Text;

            // 从数据库获取完整信息
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"SELECT Address, PhoneNumber FROM Patient p
                  INNER JOIN MedicalRecord mr ON p.PatientID = mr.PatientID
                  WHERE mr.RecordID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(hfRecordID.Value));

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    patientAddress = reader["Address"].ToString();
                    patientPhone = reader["PhoneNumber"].ToString();
                }
                reader.Close();
            }

            // 执行实际脱敏替换
            string result = originalText;

            if (cbRemoveName.Checked && !string.IsNullOrEmpty(patientName))
            {
                result = result.Replace(patientName, replacement);
            }

            if (cbRemoveAddress.Checked && !string.IsNullOrEmpty(patientAddress))
            {
                result = result.Replace(patientAddress, replacement);
            }

            if (cbRemovePhone.Checked && !string.IsNullOrEmpty(patientPhone))
            {
                result = result.Replace(patientPhone, replacement);
            }

            // 添加脱敏标记
            result += "\n\n=== 脱敏标记 ===\n";
            result += "处理时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n";
            result += "脱敏规则：";
            if (cbRemoveName.Checked) result += "姓名 ";
            if (cbRemoveAddress.Checked) result += "地址 ";
            if (cbRemovePhone.Checked) result += "电话 ";
            result += "\n替换文本：" + replacement;

            return result;
        }

        // 执行脱敏
        protected void btnDeidentify_Click(object sender, EventArgs e)
        {
            try
            {
                int recordId = Convert.ToInt32(hfRecordID.Value);

                // 1. 获取患者信息
                string patientName = lblPatientName.Text;
                string patientAddress = "";
                string patientPhone = "";

                // 从数据库获取完整信息
                string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
                string sql = @"SELECT Address, PhoneNumber FROM Patient p
                      INNER JOIN MedicalRecord mr ON p.PatientID = mr.PatientID
                      WHERE mr.RecordID = @ID";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", recordId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        patientAddress = reader["Address"].ToString();
                        patientPhone = reader["PhoneNumber"].ToString();
                    }
                    reader.Close();
                }

                // 2. 执行脱敏处理（生成说明文本）
                string deidentifiedContent = PerformDeidentification(txtOriginalContent.Text);

                // 3. 保存脱敏文件（直接复制原文件）
                string originalFilePath = GetOriginalFilePath(recordId);
                string deidentifiedFilePath = SaveDeidentifiedFile(originalFilePath, deidentifiedContent);

                // 4. 保存到数据库（使用你的表结构）
                SaveDeidentifiedRecord(recordId, deidentifiedFilePath,
                    patientName, patientAddress, patientPhone);

                // 5. 显示成功消息
                ShowMessage("✅ 脱敏处理成功完成！<br/>" +
                           "患者信息已记录，可下载脱敏版本文件。", true);
                btnDownload.Visible = true;

                // 6. 更新预览
                txtDeidentifiedPreview.Text = deidentifiedContent;
            }
            catch (Exception ex)
            {
                ShowMessage("❌ 脱敏失败：" + ex.Message, false);
            }
        }

        // 获取原始文件路径
        private string GetOriginalFilePath(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT FilePath FROM MedicalRecord WHERE RecordID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", recordId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "";
            }
        }

        // 保存脱敏文件
        // 保存脱敏文件（覆盖原脱敏文件）
        // 修改 SaveDeidentifiedFile 方法
        private string SaveDeidentifiedFile(string originalFilePath, string deidentifiedContent)
        {
            string originalPath = Server.MapPath(originalFilePath);
            string originalDir = Path.GetDirectoryName(originalPath);
            string originalFileName = Path.GetFileNameWithoutExtension(originalPath);
            string extension = Path.GetExtension(originalPath).ToLower();

            // 创建脱敏文件目录
            string deidentifiedDir = Path.Combine(originalDir, "Deidentified");
            if (!Directory.Exists(deidentifiedDir))
                Directory.CreateDirectory(deidentifiedDir);

            // 生成脱敏文件名
            string deidentifiedFileName = originalFileName + "_deidentified" + extension;
            string deidentifiedPath = Path.Combine(deidentifiedDir, deidentifiedFileName);

            // 根据文件类型处理
            if (extension == ".txt" || extension == ".csv")
            {
                // 文本文件：保存脱敏文本
                File.WriteAllText(deidentifiedPath, deidentifiedContent, Encoding.UTF8);
            }
            else
            {
                // 对于PDF等二进制文件，创建脱敏说明文件
                string infoFileName = originalFileName + "_deidentified_INFO.txt";
                string infoFilePath = Path.Combine(deidentifiedDir, infoFileName);

                // 保存脱敏说明
                File.WriteAllText(infoFilePath, deidentifiedContent, Encoding.UTF8);

                // PDF文件本身也复制一份（但内容未脱敏）
                File.Copy(originalPath, deidentifiedPath, true);

                // 更新文件名，让用户下载说明文件
                deidentifiedFileName = infoFileName;
                deidentifiedPath = infoFilePath;
            }

            return originalFilePath.Replace(Path.GetFileName(originalFilePath),
                "Deidentified/" + deidentifiedFileName);
        }

        // 保存脱敏记录到数据库
        // 保存或更新脱敏记录到数据库

        private void SaveDeidentifiedRecord(int recordId, string filePath,
            string originalName, string originalAddress, string originalPhone)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 先检查是否已有脱敏记录
                string checkSql = "SELECT COUNT(*) FROM DeidentifiedRecord WHERE RecordID = @RecordID";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@RecordID", recordId);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    // 更新现有记录
                    string updateSql = @"UPDATE DeidentifiedRecord 
                               SET DeidentifiedBy = @UserID, 
                                   DeidentificationTime = GETDATE(),
                                   DeidentifiedFilePath = @FilePath,
                                   DeidentifiedFileName = @FileName,
                                   OriginalName = @OriginalName,
                                   OriginalAddress = @OriginalAddress,
                                   OriginalPhone = @OriginalPhone
                               WHERE RecordID = @RecordID";

                    SqlCommand cmd = new SqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@RecordID", recordId);
                    cmd.Parameters.AddWithValue("@UserID", 2); // 当前用户ID
                    cmd.Parameters.AddWithValue("@FilePath", filePath);
                    cmd.Parameters.AddWithValue("@FileName", Path.GetFileName(filePath));
                    cmd.Parameters.AddWithValue("@OriginalName", originalName);
                    cmd.Parameters.AddWithValue("@OriginalAddress", originalAddress);
                    cmd.Parameters.AddWithValue("@OriginalPhone", originalPhone);

                    cmd.ExecuteNonQuery();
                    ShowMessage("✅ 脱敏记录已更新", true);
                }
                else
                {
                    // 插入新记录
                    string insertSql = @"INSERT INTO DeidentifiedRecord 
                                (RecordID, DeidentifiedBy, DeidentificationTime, 
                                 DeidentifiedFilePath, DeidentifiedFileName,
                                 OriginalName, OriginalAddress, OriginalPhone)
                                VALUES 
                                (@RecordID, @UserID, GETDATE(), @FilePath, @FileName,
                                 @OriginalName, @OriginalAddress, @OriginalPhone)";

                    SqlCommand cmd = new SqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@RecordID", recordId);
                    cmd.Parameters.AddWithValue("@UserID", 2);
                    cmd.Parameters.AddWithValue("@FilePath", filePath);
                    cmd.Parameters.AddWithValue("@FileName", Path.GetFileName(filePath));
                    cmd.Parameters.AddWithValue("@OriginalName", originalName);
                    cmd.Parameters.AddWithValue("@OriginalAddress", originalAddress);
                    cmd.Parameters.AddWithValue("@OriginalPhone", originalPhone);

                    cmd.ExecuteNonQuery();
                    ShowMessage("✅ 脱敏记录已创建", true);
                }
            }
        }

        // 标记病历为已脱敏
        private void MarkRecordAsDeidentified(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "UPDATE MedicalRecord SET IsDeidentified = 1 WHERE RecordID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", recordId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 下载脱敏文件
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            int recordId = Convert.ToInt32(hfRecordID.Value);
            DownloadDeidentifiedFile(recordId);
        }

        private void DownloadDeidentifiedFile(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT DeidentifiedFilePath, DeidentifiedFileName FROM DeidentifiedRecord WHERE RecordID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", recordId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string filePath = Server.MapPath(reader["DeidentifiedFilePath"].ToString());
                    string fileName = reader["DeidentifiedFileName"].ToString();

                    if (File.Exists(filePath))
                    {
                        Response.Clear();
                        Response.ContentType = GetContentType(Path.GetExtension(fileName));
                        Response.AppendHeader("Content-Disposition",
                            "attachment; filename=\"" + fileName + "\"");
                        Response.TransmitFile(filePath);
                        Response.End();
                    }
                    else
                    {
                        ShowMessage("脱敏文件不存在：" + filePath, false);
                    }
                }
                else
                {
                    ShowMessage("找不到脱敏记录", false);
                }
                reader.Close();
            }
        }

        // 返回列表
        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MedicalRecordList.aspx");
        }

        // 显示消息
        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "message success" : "message error";
        }
    }
}