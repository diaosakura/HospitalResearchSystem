using System;
using System.Web.UI;

namespace HospitalResearchSystem
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UpdateLoginStatus();
            }
        }

        private void UpdateLoginStatus()
        {
            // 使用直接Session检查，不依赖AuthHelper
            if (Session["UserID"] != null)
            {
                string username = Session["Username"]?.ToString() ?? "";
                string role = Session["Role"]?.ToString() ?? "";
                lblWelcome.Text = $"欢迎，{username} ({role})";
                btnLogout.Visible = true;
            }
            else
            {
                lblWelcome.Text = "请先登录";
                btnLogout.Visible = false;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}