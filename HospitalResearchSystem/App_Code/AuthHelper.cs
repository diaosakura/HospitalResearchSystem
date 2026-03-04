using System;
using System.Web;


namespace HospitalResearchSystem
{

    public static class AuthHelper
    {
        // 检查是否登录
        public static bool IsLoggedIn()
        {
            return HttpContext.Current.Session["UserID"] != null;
        }

        // 获取当前用户ID
        public static int GetCurrentUserID()
        {
            if (HttpContext.Current.Session["UserID"] != null)
                return Convert.ToInt32(HttpContext.Current.Session["UserID"]);
            return 0;
        }

        // 获取当前用户名
        public static string GetCurrentUsername()
        {
            if (HttpContext.Current.Session["Username"] != null)
                return HttpContext.Current.Session["Username"].ToString();
            return "";
        }

        // 获取当前用户角色
        public static string GetCurrentRole()
        {
            if (HttpContext.Current.Session["Role"] != null)
                return HttpContext.Current.Session["Role"].ToString();
            return "";
        }

        // 检查角色权限
        public static bool HasRole(string role)
        {
            return GetCurrentRole() == role;
        }

        // 检查是否有权限（多个角色）
        public static bool HasAnyRole(params string[] roles)
        {
            string userRole = GetCurrentRole();
            foreach (string role in roles)
            {
                if (userRole == role)
                    return true;
            }
            return false;
        }

        // 页面权限检查
        public static void CheckLogin()
        {
            if (!IsLoggedIn())
            {
                HttpContext.Current.Response.Redirect("~/Account/Login.aspx");
            }
        }

        // 检查角色权限
        public static void CheckRole(params string[] requiredRoles)
        {
            CheckLogin();

            if (requiredRoles.Length > 0 && !HasAnyRole(requiredRoles))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }
    }
}