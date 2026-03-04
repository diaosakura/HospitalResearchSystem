using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace HospitalResearchSystem.Account
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] != null)
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "用户名和密码不能为空";
                lblMessage.CssClass = "error";
                return;
            }

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
                string sql = "SELECT UserID, Username, Role FROM [User] WHERE Username = @Username AND Password = @Password";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // 设置Session
                        Session["UserID"] = reader["UserID"];
                        Session["Username"] = reader["Username"];
                        Session["Role"] = reader["Role"];

                        // 跳转到首页
                        Response.Redirect("~/Default.aspx");
                    }
                    else
                    {
                        lblMessage.Text = "用户名或密码错误";
                        lblMessage.CssClass = "error";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "登录失败：" + ex.Message;
                lblMessage.CssClass = "error";
            }
        }
    }
}