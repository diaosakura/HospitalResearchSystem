using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace HospitalResearchSystem
{
    public partial class PatientEdit : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 检查是添加还是编辑模式
                string action = Request.QueryString["action"];
                string patientId = Request.QueryString["id"];

                if (action == "edit" && !string.IsNullOrEmpty(patientId))
                {
                    // 编辑模式：加载患者数据
                    lblTitle.Text = "编辑患者信息";
                    hfPatientID.Value = patientId;
                    LoadPatientData(Convert.ToInt32(patientId));
                    btnDelete.Visible = true; // 显示删除按钮
                }
                else
                {
                    // 添加模式
                    lblTitle.Text = "添加新患者";
                    btnDelete.Visible = false; // 隐藏删除按钮
                }
            }
        }

        // 加载患者数据
        private void LoadPatientData(int patientId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT Name, DOB, PhoneNumber, Address FROM Patient WHERE PatientID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", patientId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();

                    if (reader["DOB"] != DBNull.Value)
                    {
                        DateTime dob = Convert.ToDateTime(reader["DOB"]);
                        txtDOB.Text = dob.ToString("yyyy-MM-dd");
                    }

                    txtPhone.Text = reader["PhoneNumber"].ToString();
                    txtAddress.Text = reader["Address"].ToString();
                }
                reader.Close();
            }
        }

        // 保存按钮点击事件
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int patientId = Convert.ToInt32(hfPatientID.Value);

                if (patientId > 0)
                {
                    // 更新现有患者
                    UpdatePatient(patientId);
                    lblMessage.Text = "患者信息更新成功！";
                    lblMessage.Style["color"] = "green";
                }
                else
                {
                    // 添加新患者
                    AddPatient();
                    lblMessage.Text = "患者添加成功！";
                    lblMessage.Style["color"] = "green";

                    // 清空表单
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "操作失败：" + ex.Message;
                lblMessage.Style["color"] = "red";
            }
        }

        // 添加新患者
        private void AddPatient()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"INSERT INTO Patient (Name, DOB, PhoneNumber, Address, CreatedAt) 
                          VALUES (@Name, @DOB, @Phone, @Address, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@DOB", Convert.ToDateTime(txtDOB.Text));
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 更新患者信息
        private void UpdatePatient(int patientId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"UPDATE Patient SET 
                          Name = @Name, 
                          DOB = @DOB, 
                          PhoneNumber = @Phone, 
                          Address = @Address 
                          WHERE PatientID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", patientId);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@DOB", Convert.ToDateTime(txtDOB.Text));
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 删除患者
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int patientId = Convert.ToInt32(hfPatientID.Value);

                string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
                string sql = "DELETE FROM Patient WHERE PatientID = @ID";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", patientId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = "患者删除成功！";
                        lblMessage.Style["color"] = "green";
                        ClearForm();
                        btnDelete.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "删除失败：" + ex.Message;
                lblMessage.Style["color"] = "red";
            }
        }

        // 取消按钮
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("PatientList.aspx");
        }

        // 清空表单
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