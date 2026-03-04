using System;
using System.Web.UI;

namespace HospitalResearchSystem
{
    public partial class Site : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UpdateUserInfo();
            }
        }

        protected void UpdateUserInfo()
        {
            // 检查用户是否登录
            if (Session["UserID"] != null)
            {
                string username = Session["Username"]?.ToString() ?? "用户";
                string role = Session["Role"]?.ToString() ?? "";

                lblUsername.Text = username;
                lblUserRole.Text = role;

                // 根据角色隐藏某些菜单项
                ControlMenuByRole(role);
            }
            else
            {
                lblUsername.Text = "未登录";
                lblUserRole.Text = "请登录";
                btnLogout.Visible = false;
            }
        }

        // 根据角色控制菜单显示
        private void ControlMenuByRole(string role)
        {
            // 可以在这里根据角色隐藏或显示某些菜单项
            // 例如：只有研究员和管理员可以看到数据抽取
            // 这个功能可以后续添加
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // 清除Session
            Session.Clear();
            Session.Abandon();

            // 清除Cookie
            Response.Cookies.Clear();

            // 重定向到登录页面
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}