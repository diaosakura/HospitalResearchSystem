using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI;

namespace HospitalResearchSystem
{
    public partial class MedicalRecordView : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string recordId = Request.QueryString["id"];
                if (!string.IsNullOrEmpty(recordId))
                {
                    LoadRecordDetails(Convert.ToInt32(recordId));
                }
                else
                {
                    lblRecordID.Text = "无效的病历ID";
                }
            }
        }

        private void LoadRecordDetails(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"SELECT 
                        mr.RecordID,
                        p.Name AS PatientName,
                        mr.Diagnosis,
                        mr.FileName,
                        mr.FilePath,
                        mr.FileSize / 1024 AS FileSizeKB,
                        mr.UploadTime,
                        mr.IsDeidentified,
                        u.Username AS UploadedByName
                    FROM MedicalRecord mr
                    INNER JOIN Patient p ON mr.PatientID = p.PatientID
                    INNER JOIN [User] u ON mr.UploadedBy = u.UserID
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
                    lblFileSize.Text = reader["FileSizeKB"].ToString();
                    lblUploadTime.Text = Convert.ToDateTime(reader["UploadTime"]).ToString("yyyy-MM-dd HH:mm:ss");
                    lblUploadedBy.Text = reader["UploadedByName"].ToString();
                    lblIsDeidentified.Text = Convert.ToBoolean(reader["IsDeidentified"]) ? "是" : "否";

                    // 文件预览
                    string filePath = reader["FilePath"].ToString();
                    string fileName = reader["FileName"].ToString();
                    string fileExtension = Path.GetExtension(fileName).ToLower();

                    litFilePreview.Text = GetFilePreview(fileExtension, filePath, fileName);
                }
                reader.Close();
            }
        }

        private string GetFilePreview(string fileExtension, string filePath, string fileName)
        {
            // 获取虚拟路径对应的URL
            string fileUrl = ResolveUrl(filePath); // 将~转换为相对路径

            string previewHtml = "<div style='border:1px solid #ccc; padding:10px;'>";
            previewHtml += "<strong>文件信息：</strong><br/>";
            previewHtml += "文件名：" + fileName + "<br/>";
            previewHtml += "文件类型：" + fileExtension.ToUpper() + "<br/>";

            if (fileExtension == ".jpg" || fileExtension == ".jpeg" ||
                fileExtension == ".png" || fileExtension == ".gif")
            {
                previewHtml += "<img src='" + fileUrl + "' alt='" + fileName + "' style='max-width:400px; max-height:300px;' />";
            }
            else if (fileExtension == ".pdf")
            {
                // PDF预览（简单链接）
                previewHtml += "PDF文件，请下载查看<br/>";
                previewHtml += "<a href='" + fileUrl + "' target='_blank'>在新窗口打开PDF</a>";
            }
            else
            {
                previewHtml += "不支持在线预览，请下载后查看";
            }

            previewHtml += "</div>";
            return previewHtml;
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            string recordId = Request.QueryString["id"];
            if (!string.IsNullOrEmpty(recordId))
            {
                DownloadFile(Convert.ToInt32(recordId));
            }
        }

        private void DownloadFile(int recordId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT FilePath, FileName FROM MedicalRecord WHERE RecordID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", recordId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string virtualPath = reader["FilePath"].ToString(); // 如：~/Uploads/MedicalRecords/xxx.pdf
                    string fileName = reader["FileName"].ToString();     // 原始文件名

                    // 获取物理路径
                    string physicalPath = Server.MapPath(virtualPath);

                    if (File.Exists(physicalPath))
                    {
                        // 设置下载响应头
                        Response.Clear();
                        Response.ContentType = GetContentType(Path.GetExtension(fileName));
                        Response.AppendHeader("Content-Disposition",
                            "attachment; filename=\"" + fileName + "\"");
                        Response.TransmitFile(physicalPath);
                        Response.End();
                    }
                    else
                    {
                        Response.Write("<script>alert('文件不存在：' + '" + physicalPath + "');</script>");
                    }
                }
                reader.Close();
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
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".txt": return "text/plain";
                default: return "application/octet-stream";
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("MedicalRecordList.aspx");
        }

    }
}