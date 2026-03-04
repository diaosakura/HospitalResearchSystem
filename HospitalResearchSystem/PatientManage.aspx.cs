using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HospitalResearchSystem
{
    public partial class PatientManage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 检查是否传递了患者ID参数
                string patientId = Request.QueryString["id"];

                if (!string.IsNullOrEmpty(patientId))
                {
                    // 编辑模式：加载患者信息
                    hfPatientID.Value = patientId;
                    lblFormTitle.Text = "编辑患者信息";
                    LoadPatientData(patientId);
                    btnDelete.Visible = true; // 编辑模式显示删除按钮
                }
                else
                {
                    // 添加模式
                    lblFormTitle.Text = "添加新患者";
                    btnDelete.Visible = false; // 添加模式隐藏删除按钮
                }
            }
        }

        private void LoadPatientData(string patientId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT Name, DOB, PhoneNumber, Address FROM Patient WHERE PatientID = @PatientID";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PatientID", patientId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();

                        // 处理出生日期
                        if (reader["DOB"] != DBNull.Value)
                        {
                            DateTime dob = Convert.ToDateTime(reader["DOB"]);
                            txtDOB.Text = dob.ToString("yyyy-MM-dd");
                        }

                        txtPhone.Text = reader["PhoneNumber"].ToString();
                        txtAddress.Text = reader["Address"].ToString();
                    }
                    else
                    {
                        ShowMessage("未找到患者信息", "danger");
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string patientId = hfPatientID.Value;
            string name = txtName.Text.Trim();
            string dob = txtDOB.Text;
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    if (patientId == "0")
                    {
                        // 添加新患者
                        string sql = @"INSERT INTO Patient (Name, DOB, PhoneNumber, Address, CreatedAt) 
                                       VALUES (@Name, @DOB, @PhoneNumber, @Address, GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@DOB", string.IsNullOrEmpty(dob) ? DBNull.Value : (object)dob);
                            cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrEmpty(phone) ? DBNull.Value : (object)phone);
                            cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? DBNull.Value : (object)address);

                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                ShowMessage("患者添加成功", "success");
                                ClearForm();
                            }
                            else
                            {
                                ShowMessage("患者添加失败", "danger");
                            }
                        }
                    }
                    else
                    {
                        // 更新患者信息
                        string sql = @"UPDATE Patient 
                                       SET Name = @Name, 
                                           DOB = @DOB, 
                                           PhoneNumber = @PhoneNumber, 
                                           Address = @Address 
                                       WHERE PatientID = @PatientID";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@PatientID", patientId);
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@DOB", string.IsNullOrEmpty(dob) ? DBNull.Value : (object)dob);
                            cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrEmpty(phone) ? DBNull.Value : (object)phone);
                            cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(address) ? DBNull.Value : (object)address);

                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                ShowMessage("患者信息更新成功", "success");
                            }
                            else
                            {
                                ShowMessage("患者信息更新失败", "danger");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("操作失败：" + ex.Message, "danger");
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string patientId = hfPatientID.Value;

            if (patientId == "0")
            {
                ShowMessage("无法删除：患者ID无效", "danger");
                return;
            }

            // 先检查是否有相关病历记录
            string checkSql = "SELECT COUNT(*) FROM MedicalRecord WHERE PatientID = @PatientID";
            string deleteSql = "DELETE FROM Patient WHERE PatientID = @PatientID";
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 检查是否有病历记录
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@PatientID", patientId);
                        int recordCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (recordCount > 0)
                        {
                            ShowMessage($"无法删除患者：该患者有 {recordCount} 条病历记录，请先删除相关病历", "danger");
                            return;
                        }
                    }

                    // 删除患者
                    using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@PatientID", patientId);
                        int rows = deleteCmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("患者删除成功", "success");
                            ClearForm();
                            btnDelete.Visible = false;
                        }
                        else
                        {
                            ShowMessage("患者删除失败", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("删除失败：" + ex.Message, "danger");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("PatientList.aspx");
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = $"alert alert-{type}";
            lblMessage.Visible = true;
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtDOB.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            hfPatientID.Value = "0";
        }
    }
}