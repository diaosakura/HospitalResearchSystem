using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace HospitalResearchSystem
{
    public partial class MedicalRecordUpload : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 检查登录和角色权限（医生、护士、管理员可以上传）

            // 1. 检查登录
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            // 2. 检查角色
            string role = Session["Role"]?.ToString() ?? "";
            if (role != "Doctor" && role != "Admin" && role != "Nurse")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadPatients();
            }
        }

        private void LoadPatients()
        {
            ddlPatient.Items.Clear();
            ddlPatient.Items.Add(new System.Web.UI.WebControls.ListItem("--请选择患者--", "0"));

            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT PatientID, Name FROM Patient ORDER BY Name";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader["PatientID"].ToString();
                    string name = reader["Name"].ToString();
                    ddlPatient.Items.Add(new System.Web.UI.WebControls.ListItem(name, id));
                }
                reader.Close();
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. 基本验证
                if (ddlPatient.SelectedValue == "0")
                {
                    ShowMessage("❌ 请选择患者", false);
                    return;
                }

                if (string.IsNullOrEmpty(txtDiagnosis.Text.Trim()))
                {
                    ShowMessage("❌ 请输入诊断", false);
                    return;
                }

                // 2. 获取患者信息 - 只查询确实存在的列
                int patientId = Convert.ToInt32(ddlPatient.SelectedValue);
                var patientInfo = GetPatientInfo(patientId);

                if (patientInfo == null)
                {
                    ShowMessage("❌ 患者信息获取失败", false);
                    return;
                }

                // 3. 获取当前用户信息（作为医生签名）
                string doctorName = Session["Username"]?.ToString() ?? "医生";

                // 4. 生成PDF文件
                string fileName = GeneratePDF(patientInfo, doctorName);
                string filePath = "~/Uploads/MedicalRecords/" + fileName;
                string physicalPath = Server.MapPath(filePath);

                // 5. 获取文件信息
                FileInfo fileInfo = new FileInfo(physicalPath);
                long fileSize = fileInfo.Length;

                // 6. 保存到数据库
                SaveToDatabase(patientId, fileName, filePath, fileSize, txtDiagnosis.Text.Trim());

                // 7. 显示成功信息
                ShowMessage($"✅ PDF病历生成成功！<br/>" +
                           $"文件名：{fileName}<br/>" +
                           $"大小：{(fileSize / 1024)} KB<br/>" +
                           $"<a href='MedicalRecordList.aspx'>查看病历列表</a>", true);

                // 8. 提供下载链接
                ShowMessage($"<br/><a href='{filePath}' target='_blank' class='btn btn-success'>下载PDF病历</a>", true);

                // 9. 清空表单（可选）
                txtDiagnosis.Text = "";
                txtDescription.Text = "";

            }
            catch (Exception ex)
            {
                ShowMessage("❌ 生成PDF失败：" + ex.Message, false);
            }
        }

        private object GetPatientInfo(int patientId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // 只查询确实存在的列
                string sql = "SELECT Name, DOB, PhoneNumber, Address FROM Patient WHERE PatientID = @PatientID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PatientID", patientId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // 确保从数据库中正确读取所有字段
                    string name = reader["Name"] != DBNull.Value ? reader["Name"].ToString() : "未记录";
                    object dobObj = reader["DOB"];
                    string dob = "未记录";

                    if (dobObj != DBNull.Value)
                    {
                        if (dobObj is DateTime dateTime)
                        {
                            dob = dateTime.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            dob = dobObj.ToString();
                        }
                    }

                    string phone = reader["PhoneNumber"] != DBNull.Value ? reader["PhoneNumber"].ToString() : "未记录";
                    string address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : "未记录";

                    return new
                    {
                        PatientID = patientId,
                        Name = name,
                        DOB = dob,
                        PhoneNumber = phone,
                        Address = address
                    };
                }
                return null;
            }
        }

        private string GeneratePDF(dynamic patientInfo, string doctorName)
        {
            // 创建PDF文档
            Document document = new Document(PageSize.A4, 50, 50, 50, 50);

            // 生成唯一文件名
            string fileName = $"MR_{patientInfo.PatientID}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            string folderPath = Server.MapPath("~/Uploads/MedicalRecords/");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, fileName);

            // 创建PDF写入器
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            document.Open();

            try
            {
                // 使用中文字体 - 尝试多种字体路径
                BaseFont baseFont = null;
                string[] fontPaths = new string[]
                {
            @"C:\Windows\Fonts\simsun.ttc,1",    // 宋体
            @"C:\Windows\Fonts\simhei.ttf",      // 黑体
            @"C:\Windows\Fonts\msyh.ttc",        // 微软雅黑
            @"C:\Windows\Fonts\msyh.ttf"
                };

                foreach (string fontPath in fontPaths)
                {
                    try
                    {
                        baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
                        break;
                    }
                    catch
                    {
                        continue;
                    }
                }

                // 如果都没找到，使用默认字体
                if (baseFont == null)
                {
                    baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED);
                }

                Font titleFont = new Font(baseFont, 18, Font.BOLD);
                Font headerFont = new Font(baseFont, 12, Font.BOLD);
                Font normalFont = new Font(baseFont, 10);
                Font smallFont = new Font(baseFont, 8);

                // 添加标题 - 使用中英文混合
                Paragraph title = new Paragraph("医院病历记录 / Hospital Medical Record", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20;
                document.Add(title);

                // 添加分隔线
                document.Add(new Paragraph("=".PadRight(80, '='), normalFont));
                document.Add(new Paragraph("\n"));

                // 添加患者基本信息表格 - 修复表格结构
                PdfPTable patientTable = new PdfPTable(2);
                patientTable.WidthPercentage = 100;
                patientTable.SpacingBefore = 10;
                patientTable.SpacingAfter = 10;

                // 格式化日期
                string formattedDOB = "未记录";
                if (!string.IsNullOrEmpty(patientInfo.DOB) && patientInfo.DOB != "未记录")
                {
                    try
                    {
                        // 尝试解析不同格式的日期
                        if (DateTime.TryParse(patientInfo.DOB, out DateTime dob))
                        {
                            formattedDOB = dob.ToString("yyyy年MM月dd日");
                        }
                        else if (patientInfo.DOB.Length == 8 && int.TryParse(patientInfo.DOB, out int dateNum))
                        {
                            // 处理19751130这种格式
                            string year = patientInfo.DOB.Substring(0, 4);
                            string month = patientInfo.DOB.Substring(4, 2);
                            string day = patientInfo.DOB.Substring(6, 2);
                            formattedDOB = $"{year}年{month}月{day}日";
                        }
                        else
                        {
                            formattedDOB = patientInfo.DOB;
                        }
                    }
                    catch
                    {
                        formattedDOB = patientInfo.DOB;
                    }
                }

                // 添加患者信息
                AddCell(patientTable, "患者姓名 / Patient Name:", headerFont);
                AddCell(patientTable, patientInfo.Name ?? "未记录", normalFont);

                AddCell(patientTable, "患者ID / Patient ID:", headerFont);
                AddCell(patientTable, patientInfo.PatientID.ToString(), normalFont);

                AddCell(patientTable, "出生日期 / Date of Birth:", headerFont);
                AddCell(patientTable, formattedDOB, normalFont);

                AddCell(patientTable, "联系电话 / Phone:", headerFont);
                AddCell(patientTable, patientInfo.PhoneNumber ?? "未记录", normalFont);

                AddCell(patientTable, "联系地址 / Address:", headerFont);
                AddCell(patientTable, patientInfo.Address ?? "未记录", normalFont);

                document.Add(patientTable);

                // 添加就诊信息
                document.Add(new Paragraph("\n就诊信息 / Visit Information", headerFont));
                document.Add(new Paragraph("\n"));

                // 就诊信息表格
                PdfPTable visitTable = new PdfPTable(2);
                visitTable.WidthPercentage = 100;

                AddCell(visitTable, "就诊时间 / Visit Date:", headerFont);
                AddCell(visitTable, DateTime.Now.ToString("yyyy年MM月dd日 HH:mm"), normalFont);

                string diagnosis = txtDiagnosis.Text.Trim();
                AddCell(visitTable, "主要诊断 / Diagnosis:", headerFont);
                AddCell(visitTable, string.IsNullOrEmpty(diagnosis) ? "未填写" : diagnosis, normalFont);

                document.Add(visitTable);

                // 添加病历详情
                string description = txtDescription.Text.Trim();
                if (!string.IsNullOrEmpty(description))
                {
                    document.Add(new Paragraph("\n病历详情 / Medical Details", headerFont));
                    document.Add(new Paragraph("\n"));
                    document.Add(new Paragraph(description, normalFont));
                    document.Add(new Paragraph("\n"));
                }

                // 添加医生签名
                document.Add(new Paragraph("\n\n"));
                PdfPTable signatureTable = new PdfPTable(2);
                signatureTable.WidthPercentage = 100;

                AddCell(signatureTable, "医生签名 / Doctor:", headerFont);
                AddCell(signatureTable, string.IsNullOrEmpty(doctorName) ? "未记录" : doctorName, normalFont);

                AddCell(signatureTable, "记录时间 / Recorded:", headerFont);
                AddCell(signatureTable, DateTime.Now.ToString("yyyy年MM月dd日"), normalFont);

                document.Add(signatureTable);

                // 添加页脚
                document.Add(new Paragraph("\n\n"));
                Paragraph footer = new Paragraph("医院病历管理系统 / Hospital Medical Record System - 电子病历 / Electronic Document", smallFont);
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);
            }
            catch (Exception ex)
            {
                // 如果PDF生成失败，记录错误并创建简单的文本文件
                System.Diagnostics.Debug.WriteLine("PDF生成错误: " + ex.Message);

                // 关闭当前文档
                document.Close();
                writer.Close();

            
               
            }
            finally
            {
                if (document.IsOpen())
                {
                    document.Close();
                }
                if (writer != null && !writer.CloseStream)
                {
                    writer.Close();
                }
            }

            return fileName;
        }

        private void AddCell(PdfPTable table, string text, Font font, int colspan = 1)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text ?? "", font));
            cell.Colspan = colspan;
            cell.Padding = 5;
            cell.Border = PdfPCell.BOTTOM_BORDER | PdfPCell.TOP_BORDER | PdfPCell.LEFT_BORDER | PdfPCell.RIGHT_BORDER;
            table.AddCell(cell);
        }


 

        private void SaveToDatabase(int patientId, string fileName, string filePath,
            long fileSize, string diagnosis)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"INSERT INTO MedicalRecord 
                        (PatientID, UploadedBy, FileName, FilePath, FileSize, 
                         Diagnosis, UploadTime, IsDeidentified)
                        VALUES 
                        (@PatientID, @UploadedBy, @FileName, @FilePath, @FileSize, 
                         @Diagnosis, GETDATE(), 0)";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PatientID", patientId);
                cmd.Parameters.AddWithValue("@UploadedBy", Session["UserID"] ?? 2);
                cmd.Parameters.AddWithValue("@FileName", fileName);
                cmd.Parameters.AddWithValue("@FilePath", filePath);
                cmd.Parameters.AddWithValue("@FileSize", fileSize);
                cmd.Parameters.AddWithValue("@Diagnosis", string.IsNullOrEmpty(diagnosis) ? "未填写" : diagnosis);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("MedicalRecordList.aspx");
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
        }
    }
}