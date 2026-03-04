using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace HospitalResearchSystem
{
    public partial class MedicalRecordList : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRecords();
            }
        }

        private void BindRecords(string patientName = "", string diagnosis = "")
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"SELECT 
                    mr.RecordID,
                    p.Name AS PatientName,
                    mr.Diagnosis,
                    mr.FileName,
                    mr.FileSize / 1024 AS FileSize,
                    mr.UploadTime,
                    u.Username AS UploadedByName,
                    mr.IsDeidentified,
                    -- 添加脱敏次数信息
                    (SELECT COUNT(*) FROM DeidentifiedRecord dr WHERE dr.RecordID = mr.RecordID) AS DeidentifiedCount
                FROM MedicalRecord mr
                INNER JOIN Patient p ON mr.PatientID = p.PatientID
                INNER JOIN [User] u ON mr.UploadedBy = u.UserID
                WHERE 1=1";

            if (!string.IsNullOrEmpty(patientName))
            {
                sql += " AND p.Name LIKE @PatientName";
            }

            if (!string.IsNullOrEmpty(diagnosis))
            {
                sql += " AND mr.Diagnosis LIKE @Diagnosis";
            }

            sql += " ORDER BY mr.UploadTime DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(patientName))
                {
                    cmd.Parameters.AddWithValue("@PatientName", "%" + patientName + "%");
                }

                if (!string.IsNullOrEmpty(diagnosis))
                {
                    cmd.Parameters.AddWithValue("@Diagnosis", "%" + diagnosis + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvRecords.DataSource = dt;
                gvRecords.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindRecords(txtPatientName.Text.Trim(), txtDiagnosis.Text.Trim());
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtPatientName.Text = "";
            txtDiagnosis.Text = "";
            BindRecords();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("MedicalRecordUpload.aspx");
        }

        protected void gvRecords_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvRecords.PageIndex = e.NewPageIndex;
            BindRecords(txtPatientName.Text.Trim(), txtDiagnosis.Text.Trim());
        }

        protected void gvRecords_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int recordId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "View":
                    // 查看病历详情
                    Response.Redirect($"MedicalRecordView.aspx?id={recordId}");
                    break;

                case "Download":
                    // 下载病历文件
                    DownloadRecord(recordId);
                    break;

                case "Deidentify":
                    // 脱敏处理
                    Response.Redirect($"DeidentifyRecord.aspx?id={recordId}");
                    break;
            }
        }

        private void DownloadRecord(int recordId)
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
                    string filePath = reader["FilePath"].ToString();
                    string fileName = reader["FileName"].ToString();

                    // 设置下载响应头
                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AppendHeader("Content-Disposition", $"attachment; filename={fileName}");
                    Response.TransmitFile(filePath);
                    Response.End();
                }
                reader.Close();
            }
        }
    }
}