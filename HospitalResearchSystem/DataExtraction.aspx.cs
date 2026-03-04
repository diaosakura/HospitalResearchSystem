using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;
using System.IO;
using System.Web;
using System.Web.UI;


using HospitalResearchSystem;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace HospitalResearchSystem
{
    public partial class DataExtraction : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 检查登录和角色权限（研究员、管理员可以抽取数据）
            // 1. 检查登录
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            // 2. 检查角色
            string role = Session["Role"]?.ToString() ?? "";
            if (role != "Researcher" && role != "Admin")
            {
                Response.Redirect("~/AccessDenied.aspx");
                return;
            }


            if (!IsPostBack)
            {
                LoadTemplates();
                SetDefaultDates();
            }
        }

        // 加载模板列表
        private void LoadTemplates()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT TemplateID, TemplateName FROM ExtractionTemplate ORDER BY TemplateName";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlTemplates.DataSource = dt;
                ddlTemplates.DataTextField = "TemplateName";
                ddlTemplates.DataValueField = "TemplateID";
                ddlTemplates.DataBind();

                ddlTemplates.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--选择或创建模板--", "0"));
            }
        }

        // 设置默认日期范围
        private void SetDefaultDates()
        {
            txtDateFrom.Text = DateTime.Now.AddMonths(-6).ToString("yyyy-MM-dd");
            txtDateTo.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        // 保存模板
        protected void btnSaveTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTemplateName.Text.Trim()))
                {
                    ShowMessage("请输入模板名称", false);
                    return;
                }

                // 构建字段JSON
                StringBuilder fieldsJson = new StringBuilder();
                fieldsJson.Append("[");
                bool firstField = true;
                foreach (System.Web.UI.WebControls.ListItem item in cblFields.Items)
                {
                    if (item.Selected)
                    {
                        if (!firstField) fieldsJson.Append(",");
                        fieldsJson.Append("\"" + item.Value + "\"");
                        firstField = false;
                    }
                }
                fieldsJson.Append("]");

                // 构建条件JSON
                StringBuilder conditionsJson = new StringBuilder();
                conditionsJson.Append("{");
                conditionsJson.Append("\"Diagnosis\":\"" + txtFilterDiagnosis.Text.Trim() + "\",");
                conditionsJson.Append("\"DateFrom\":\"" + txtDateFrom.Text + "\",");
                conditionsJson.Append("\"DateTo\":\"" + txtDateTo.Text + "\"");
                conditionsJson.Append("}");

                string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
                string sql = @"INSERT INTO ExtractionTemplate 
                            (TemplateName, Fields, Conditions, CreatedBy)
                            VALUES 
                            (@TemplateName, @Fields, @Conditions, @UserID)";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TemplateName", txtTemplateName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Fields", fieldsJson.ToString());
                    cmd.Parameters.AddWithValue("@Conditions", conditionsJson.ToString());
                    cmd.Parameters.AddWithValue("@UserID", 2); // 当前用户

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMessage("✅ 模板保存成功", true);
                LoadTemplates();
                ClearTemplateForm();
            }
            catch (Exception ex)
            {
                ShowMessage("❌ 保存失败：" + ex.Message, false);
            }
        }

        // 加载模板
        protected void ddlTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTemplates.SelectedValue != "0")
            {
                LoadTemplateDetails(Convert.ToInt32(ddlTemplates.SelectedValue));
            }
        }

        // 加载模板详情
        // 加载模板详情
        private void LoadTemplateDetails(int templateId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT TemplateName, Fields, Conditions FROM ExtractionTemplate WHERE TemplateID = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", templateId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // 加载模板名称
                        txtTemplateName.Text = reader["TemplateName"].ToString();

                        // 加载字段选择
                        string fieldsJson = reader["Fields"].ToString();
                        LoadFieldsFromJson(fieldsJson);

                        // 加载筛选条件
                        string conditionsJson = reader["Conditions"].ToString();
                        LoadConditionsFromJson(conditionsJson);

                        ShowMessage("✅ 模板加载成功", true);
                    }
                    else
                    {
                        ShowMessage("⚠️ 未找到模板详情", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ 模板加载失败：" + ex.Message, false);
            }
        }

        // 从JSON加载字段选择
        private void LoadFieldsFromJson(string fieldsJson)
        {
            // 清空所有选择
            foreach (System.Web.UI.WebControls.ListItem item in cblFields.Items)
            {
                item.Selected = false;
            }

            // 解析JSON
            try
            {
                // 简单解析JSON，格式如：["PatientID","PatientName","DOB"]
                fieldsJson = fieldsJson.Trim('[', ']', '"', ' ');
                string[] fields = fieldsJson.Split(new[] { "\",\"" }, StringSplitOptions.None);

                foreach (string field in fields)
                {
                    string cleanField = field.Trim('"', ' ');
                    if (!string.IsNullOrEmpty(cleanField))
                    {
                        // 找到对应的CheckBox并选中
                        ListItem item = cblFields.Items.FindByValue(cleanField);
                        if (item != null)
                        {
                            item.Selected = true;
                        }
                    }
                }
            }
            catch
            {
                // 如果JSON解析失败，使用备用方法
                LoadFieldsFromText(fieldsJson);
            }
        }

        // 备用方法：从文本加载字段
        private void LoadFieldsFromText(string fieldsText)
        {
            foreach (System.Web.UI.WebControls.ListItem item in cblFields.Items)
            {
                item.Selected = fieldsText.Contains(item.Value);
            }
        }

        // 从JSON加载筛选条件
        private void LoadConditionsFromJson(string conditionsJson)
        {
            try
            {
                // 简单解析JSON，格式如：{"Diagnosis":"高血压","DateFrom":"2023-01-01","DateTo":"2023-12-31"}
                conditionsJson = conditionsJson.Trim('{', '}', '"', ' ');

                var conditions = new Dictionary<string, string>();
                string[] pairs = conditionsJson.Split(',');

                foreach (string pair in pairs)
                {
                    string[] keyValue = pair.Split(':');
                    if (keyValue.Length == 2)
                    {
                        string key = keyValue[0].Trim('"', ' ');
                        string value = keyValue[1].Trim('"', ' ');
                        conditions[key] = value;
                    }
                }

                // 设置筛选条件
                if (conditions.ContainsKey("Diagnosis"))
                    txtFilterDiagnosis.Text = conditions["Diagnosis"];
                if (conditions.ContainsKey("DateFrom"))
                    txtDateFrom.Text = conditions["DateFrom"];
                if (conditions.ContainsKey("DateTo"))
                    txtDateTo.Text = conditions["DateTo"];
            }
            catch
            {
                // 如果解析失败，显示错误但不影响主流程
                ShowMessage("⚠️ 部分条件加载失败，请手动检查", false);
            }
        }

        // 清空模板表单
        private void ClearTemplateForm()
        {
            txtTemplateName.Text = "";
            foreach (System.Web.UI.WebControls.ListItem item in cblFields.Items)
            {
                item.Selected = false;
            }
            txtFilterDiagnosis.Text = "";
            SetDefaultDates();
        }

        // 预览数据
        protected void btnPreviewData_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable extractedData = ExtractDataFromDatabase();

                if (extractedData.Rows.Count > 0)
                {
                    gvExtractedData.DataSource = extractedData;
                    gvExtractedData.DataBind();

                    lblResultCount.Text = "找到 " + extractedData.Rows.Count + " 条记录";
                    btnExportCSV.Enabled = true;
                    btnExportExcel.Enabled = true;

                    ShowMessage("✅ 数据预览成功", true);
                }
                else
                {
                    ShowMessage("⚠️ 没有找到匹配的数据", false);
                    lblResultCount.Text = "没有找到匹配的记录";
                    btnExportCSV.Enabled = false;
                    btnExportExcel.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ 数据抽取失败：" + ex.Message, false);
            }
        }

        // 从数据库抽取数据
        private DataTable ExtractDataFromDatabase()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

            // 构建查询字段
            StringBuilder selectFields = new StringBuilder();
            bool includePatientInfo = false;

            foreach (System.Web.UI.WebControls.ListItem item in cblFields.Items)
            {
                if (item.Selected)
                {
                    if (selectFields.Length > 0) selectFields.Append(", ");

                    switch (item.Value)
                    {
                        case "PatientID":
                            selectFields.Append("p.PatientID");
                            break;
                        case "PatientName":
                            selectFields.Append("p.Name AS PatientName");
                            includePatientInfo = true;
                            break;
                        case "DOB":
                            selectFields.Append("p.DOB");
                            includePatientInfo = true;
                            break;
                        case "Age":
                            selectFields.Append("DATEDIFF(year, p.DOB, GETDATE()) AS Age");
                            includePatientInfo = true;
                            break;
                        case "Diagnosis":
                            selectFields.Append("mr.Diagnosis");
                            break;
                        case "AdmissionDate":
                            selectFields.Append("mr.UploadTime AS AdmissionDate");
                            break;
                        case "PhoneNumber":
                            selectFields.Append("p.PhoneNumber");
                            includePatientInfo = true;
                            break;
                        case "Address":
                            selectFields.Append("p.Address");
                            includePatientInfo = true;
                            break;
                        default:
                            selectFields.Append("NULL AS " + item.Value);
                            break;
                    }
                }
            }

            if (selectFields.Length == 0)
            {
                selectFields.Append("mr.RecordID, p.Name AS PatientName, mr.Diagnosis, mr.UploadTime");
            }

            // 构建查询
            string sql = "SELECT " + selectFields.ToString() + " FROM MedicalRecord mr ";

            if (includePatientInfo)
            {
                sql += "INNER JOIN Patient p ON mr.PatientID = p.PatientID ";
            }
            else
            {
                sql += "LEFT JOIN Patient p ON mr.PatientID = p.PatientID ";
            }

            sql += "WHERE 1=1 ";

            // 添加数据范围条件
            string dataScope = rblDataScope.SelectedValue;
            if (dataScope == "deidentified")
            {
                sql += " AND mr.IsDeidentified = 1 ";
            }
            else if (dataScope == "notdeidentified")
            {
                sql += " AND mr.IsDeidentified = 0 ";
            }

            // 添加诊断筛选
            if (!string.IsNullOrEmpty(txtFilterDiagnosis.Text.Trim()))
            {
                sql += " AND mr.Diagnosis LIKE @Diagnosis ";
            }

            // 添加日期范围
            if (!string.IsNullOrEmpty(txtDateFrom.Text))
            {
                sql += " AND mr.UploadTime >= @DateFrom ";
            }
            if (!string.IsNullOrEmpty(txtDateTo.Text))
            {
                sql += " AND mr.UploadTime <= @DateTo ";
            }

            sql += " ORDER BY mr.UploadTime DESC";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(txtFilterDiagnosis.Text.Trim()))
                {
                    cmd.Parameters.AddWithValue("@Diagnosis", "%" + txtFilterDiagnosis.Text.Trim() + "%");
                }

                if (!string.IsNullOrEmpty(txtDateFrom.Text))
                {
                    cmd.Parameters.AddWithValue("@DateFrom", txtDateFrom.Text + " 00:00:00");
                }

                if (!string.IsNullOrEmpty(txtDateTo.Text))
                {
                    cmd.Parameters.AddWithValue("@DateTo", txtDateTo.Text + " 23:59:59");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        // 执行抽取
        protected void btnExtractData_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable extractedData = ExtractDataFromDatabase();

                if (extractedData.Rows.Count > 0)
                {
                    // 保存抽取记录到数据库
                    SaveExtractionRecord(extractedData);

                    gvExtractedData.DataSource = extractedData;
                    gvExtractedData.DataBind();

                    lblResultCount.Text = "成功抽取 " + extractedData.Rows.Count + " 条记录";
                    btnExportCSV.Enabled = true;
                    btnExportExcel.Enabled = true;

                    ShowMessage("✅ 数据抽取完成，已保存记录", true);
                }
                else
                {
                    ShowMessage("⚠️ 没有找到匹配的数据", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ 数据抽取失败：" + ex.Message, false);
            }
        }

        // 保存抽取记录

        // 保存抽取记录 - 完整版
        private bool SaveExtractionRecord(DataTable data)
        {
            try
            {
                string jsonData = DataTableToJson(data);
                string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;

                // 先检查表结构
                bool isIdentityColumn = CheckIfRecordIDIsIdentity();

                if (isIdentityColumn)
                {
                    // RecordID是自增列
                    string sql = @"INSERT INTO ExtractedData 
                        (TemplateID, ExtractedBy, ExtractionTime, Data)
                        VALUES 
                        (@TemplateID, @UserID, GETDATE(), @Data)";

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@TemplateID",
                            ddlTemplates.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlTemplates.SelectedValue));
                        cmd.Parameters.AddWithValue("@UserID", Session["UserID"] ?? 2);
                        cmd.Parameters.AddWithValue("@Data", jsonData);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
                else
                {
                    // RecordID不是自增列，需要提供值
                    int newRecordID = GetNewRecordID();

                    string sql = @"INSERT INTO ExtractedData 
                        (RecordID, TemplateID, ExtractedBy, ExtractionTime, Data)
                        VALUES 
                        (@RecordID, @TemplateID, @UserID, GETDATE(), @Data)";

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@RecordID", newRecordID);
                        cmd.Parameters.AddWithValue("@TemplateID",
                            ddlTemplates.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlTemplates.SelectedValue));
                        cmd.Parameters.AddWithValue("@UserID", Session["UserID"] ?? 2);
                        cmd.Parameters.AddWithValue("@Data", jsonData);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录错误但不影响主流程
                System.Diagnostics.Debug.WriteLine("保存抽取记录失败: " + ex.Message);
                return false;
            }
        }

        // 检查RecordID是否是自增列
        private bool CheckIfRecordIDIsIdentity()
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
                string sql = @"
            SELECT COLUMNPROPERTY(OBJECT_ID('ExtractedData'), 'RecordID', 'IsIdentity')
            AS IsIdentityColumn";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value && Convert.ToInt32(result) == 1;
                }
            }
            catch
            {
                // 如果查询失败，假设是自增列（最常见的情况）
                return true;
            }
        }

        // 获取新的RecordID
        private int GetNewRecordID()
        {
            // 安全的方法：从数据库获取最大值+1
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT ISNULL(MAX(RecordID), 0) + 1 FROM ExtractedData";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // 生成新的RecordID
        private int GenerateNewRecordID()
        {
            // 方法1：使用时间戳
            return int.Parse(DateTime.Now.ToString("yyMMddHHmmss"));

            // 方法2：从数据库获取最大值+1
            // return GetMaxRecordID() + 1;
        }

        // 从数据库获取最大RecordID
        private int GetMaxRecordID()
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "SELECT ISNULL(MAX(RecordID), 0) FROM ExtractedData";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // DataTable转JSON
        private string DataTableToJson(DataTable dt)
        {
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.Append("[");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i > 0) jsonBuilder.Append(",");
                jsonBuilder.Append("{");

                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (j > 0) jsonBuilder.Append(",");
                    jsonBuilder.Append("\"");
                    jsonBuilder.Append(dt.Columns[j].ColumnName);
                    jsonBuilder.Append("\":\"");

                    string value = dt.Rows[i][j].ToString();
                    // 转义特殊字符
                    value = value.Replace("\\", "\\\\")
                                 .Replace("\"", "\\\"")
                                 .Replace("\n", "\\n")
                                 .Replace("\r", "\\r")
                                 .Replace("\t", "\\t");

                    jsonBuilder.Append(value);
                    jsonBuilder.Append("\"");
                }

                jsonBuilder.Append("}");
            }

            jsonBuilder.Append("]");
            return jsonBuilder.ToString();
        }

        // 导出CSV
        protected void btnExportCSV_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable data = ExtractDataFromDatabase();

                if (data.Rows.Count > 0)
                {
                    string csvContent = DataTableToCsv(data);
                    string fileName = "ExtractedData_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                    Response.Write(csvContent);
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ 导出失败：" + ex.Message, false);
            }
        }

        // DataTable转CSV
        private string DataTableToCsv(DataTable dt)
        {
            StringBuilder csvBuilder = new StringBuilder();

            // 写入列名
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) csvBuilder.Append(",");
                csvBuilder.Append("\"" + dt.Columns[i].ColumnName + "\"");
            }
            csvBuilder.AppendLine();

            // 写入数据
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) csvBuilder.Append(",");
                    string value = row[i].ToString();
                    value = value.Replace("\"", "\"\""); // 转义双引号
                    csvBuilder.Append("\"" + value + "\"");
                }
                csvBuilder.AppendLine();
            }

            return csvBuilder.ToString();
        }

        // 其他按钮事件
        protected void btnNewTemplate_Click(object sender, EventArgs e)
        {
            ClearTemplateForm();
            ShowMessage("✅ 已清空表单，可以创建新模板", true);
        }

        protected void btnLoadTemplate_Click(object sender, EventArgs e)
        {
            if (ddlTemplates.SelectedValue != "0")
            {
                LoadTemplateDetails(Convert.ToInt32(ddlTemplates.SelectedValue));
            }
        }

        protected void btnDeleteTemplate_Click(object sender, EventArgs e)
        {
            if (ddlTemplates.SelectedValue != "0")
            {
                DeleteTemplate(Convert.ToInt32(ddlTemplates.SelectedValue));
            }
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            // Excel导出需要引用第三方库，暂时用CSV代替
            btnExportCSV_Click(sender, e);
        }

        protected void gvExtractedData_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvExtractedData.PageIndex = e.NewPageIndex;
            btnPreviewData_Click(sender, e); // 重新加载数据
        }

        // 删除模板
        private void DeleteTemplate(int templateId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["HCDMSConnection"].ConnectionString;
            string sql = "DELETE FROM ExtractionTemplate WHERE TemplateID = @ID";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", templateId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    ShowMessage("✅ 模板删除成功", true);
                    LoadTemplates();
                    ClearTemplateForm();
                }
            }
        }

        // 显示消息
        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "message success" : "message error";
        }
    }
}