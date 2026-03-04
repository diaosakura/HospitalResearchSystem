using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HospitalResearchSystem
{
    public partial class PatientList : Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            // 检查登录
          
            // 1. 检查登录
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

           

            if (!IsPostBack)
            {
                BindPatients();
            }
        }

        private void BindPatients(string searchName = "")
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = @"SELECT PatientID, Name, DOB, PhoneNumber, Address, CreatedAt 
                      FROM Patient";

            if (!string.IsNullOrEmpty(searchName))
            {
                sql += " WHERE Name LIKE @Name";
            }

            sql += " ORDER BY CreatedAt DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(searchName))
                {
                    cmd.Parameters.AddWithValue("@Name", "%" + searchName + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvPatients.DataSource = dt;
                gvPatients.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindPatients(txtSearch.Text.Trim());
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            BindPatients();
        }

        protected void gvPatients_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvPatients.PageIndex = e.NewPageIndex;
            BindPatients(txtSearch.Text.Trim());
        }
    }
}
