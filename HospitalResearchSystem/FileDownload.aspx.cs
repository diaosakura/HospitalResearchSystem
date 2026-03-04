using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI;
using System.Web;

namespace HospitalResearchSystem
{
    public partial class FileDownload : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string recordId = Request.QueryString["id"];

            if (!string.IsNullOrEmpty(recordId))
            {
                DownloadMedicalRecord(Convert.ToInt32(recordId));
            }
            else
            {
                Response.Write("无效的文件ID");
            }
        }

        private void DownloadMedicalRecord(int recordId)
        {
            try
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
                        string virtualPath = reader["FilePath"].ToString();
                        string fileName = reader["FileName"].ToString();
                        string physicalPath = Server.MapPath(virtualPath);

                        if (File.Exists(physicalPath))
                        {
                            // 设置下载头
                            Response.Clear();
                            Response.ContentType = GetContentType(Path.GetExtension(fileName));
                            Response.AppendHeader("Content-Disposition",
                                "attachment; filename=\"" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8) + "\"");
                            Response.TransmitFile(physicalPath);
                            Response.End();
                        }
                        else
                        {
                            Response.Write("文件不存在：" + physicalPath);
                        }
                    }
                    else
                    {
                        Response.Write("找不到对应的病历记录");
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                Response.Write("下载失败：" + ex.Message);
            }
        }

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
    }
}