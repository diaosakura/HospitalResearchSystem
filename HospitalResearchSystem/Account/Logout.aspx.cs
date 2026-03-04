using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Web.UI;

namespace HospitalResearchSystem.Account
{
    public partial class Logout : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 清除Session
            Session.Clear();
            Session.Abandon();

            // 重定向到登录页面
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}