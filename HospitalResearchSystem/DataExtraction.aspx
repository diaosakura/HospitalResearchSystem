<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="DataExtraction.aspx.cs" 
    Inherits="HospitalResearchSystem.DataExtraction" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    数据抽取
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <h2>科研数据抽取</h2>
        
        <!-- 模板管理 -->
        <div class="panel mb-4 p-3 border rounded" style="background-color: #f9f9f9;">
            <h3>📋 抽取模板管理</h3>
            
            <div class="field-row mb-3">
                <span class="field-label" style="display: inline-block; width: 150px; font-weight: bold;">选择模板：</span>
                <asp:DropDownList ID="ddlTemplates" runat="server" Width="300px" 
                    AutoPostBack="true" OnSelectedIndexChanged="ddlTemplates_SelectedIndexChanged">
                    <asp:ListItem Text="--选择或创建模板--" Value="0"></asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnNewTemplate" runat="server" Text="新建模板" 
                    OnClick="btnNewTemplate_Click" CssClass="btn btn-outline-primary" />
                <asp:Button ID="btnDeleteTemplate" runat="server" Text="删除模板" 
                    OnClick="btnDeleteTemplate_Click" CssClass="btn btn-outline-danger"
                    OnClientClick="return confirm('确定删除此模板吗？');" />
            </div>
            
            <!-- 模板编辑 -->
            <div class="field-row mb-3">
                <span class="field-label" style="display: inline-block; width: 150px; font-weight: bold;">模板名称：</span>
                <asp:TextBox ID="txtTemplateName" runat="server" Width="300px" CssClass="form-control d-inline-block"></asp:TextBox>
            </div>
            
            <div class="field-row mb-3">
                <span class="field-label" style="display: inline-block; width: 150px; font-weight: bold;">抽取字段：</span><br/>
                <asp:CheckBoxList ID="cblFields" runat="server" RepeatColumns="3" 
                    RepeatDirection="Horizontal" CellPadding="5">
                    <asp:ListItem Text="患者ID" Value="PatientID"></asp:ListItem>
                    <asp:ListItem Text="患者姓名" Value="PatientName"></asp:ListItem>
                    <asp:ListItem Text="出生日期" Value="DOB"></asp:ListItem>
                    <asp:ListItem Text="年龄" Value="Age"></asp:ListItem>
                    <asp:ListItem Text="性别" Value="Gender"></asp:ListItem>
                    <asp:ListItem Text="诊断结果" Value="Diagnosis"></asp:ListItem>
                    <asp:ListItem Text="治疗方式" Value="Treatment"></asp:ListItem>
                    <asp:ListItem Text="入院日期" Value="AdmissionDate"></asp:ListItem>
                    <asp:ListItem Text="出院日期" Value="DischargeDate"></asp:ListItem>
                    <asp:ListItem Text="住院天数" Value="HospitalDays"></asp:ListItem>
                    <asp:ListItem Text="联系电话" Value="PhoneNumber"></asp:ListItem>
                    <asp:ListItem Text="联系地址" Value="Address"></asp:ListItem>
                </asp:CheckBoxList>
            </div>
            
            <div class="field-row mb-3">
                <span class="field-label" style="display: inline-block; width: 150px; font-weight: bold;">筛选条件：</span><br/>
                <div class="d-flex align-items-center gap-3">
                    <span>诊断：</span>
                    <asp:TextBox ID="txtFilterDiagnosis" runat="server" Width="200px" CssClass="form-control"></asp:TextBox>
                    <span style="margin-left: 20px;">日期范围：</span>
                    <span>从<asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" Width="120px" CssClass="form-control d-inline-block"></asp:TextBox></span>
                    <span>到<asp:TextBox ID="txtDateTo" runat="server" TextMode="Date" Width="120px" CssClass="form-control d-inline-block"></asp:TextBox></span>
                </div>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnSaveTemplate" runat="server" Text="保存模板" 
                    OnClick="btnSaveTemplate_Click" CssClass="btn btn-primary" />
                <asp:Button ID="btnLoadTemplate" runat="server" Text="加载选中模板" 
                    OnClick="btnLoadTemplate_Click" CssClass="btn btn-secondary" />
            </div>
        </div>
        
        <!-- 数据抽取 -->
        <div class="panel mb-4 p-3 border rounded" style="background-color: #f0f8ff;">
            <h3>🔍 数据抽取</h3>
            
            <div class="field-row mb-3">
                <span class="field-label" style="display: inline-block; width: 150px; font-weight: bold;">数据范围：</span>
                <asp:RadioButtonList ID="rblDataScope" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="全部病历" Value="all" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="已脱敏病历" Value="deidentified"></asp:ListItem>
                    <asp:ListItem Text="未脱敏病历" Value="notdeidentified"></asp:ListItem>
                </asp:RadioButtonList>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnPreviewData" runat="server" Text="预览数据" 
                    OnClick="btnPreviewData_Click" CssClass="btn btn-info" />
                <asp:Button ID="btnExtractData" runat="server" Text="执行抽取" 
                    OnClick="btnExtractData_Click" CssClass="btn btn-success" />
                <asp:Button ID="btnExportCSV" runat="server" Text="导出CSV" 
                    OnClick="btnExportCSV_Click" Enabled="false" CssClass="btn btn-outline-secondary" />
                <asp:Button ID="btnExportExcel" runat="server" Text="导出Excel" 
                    OnClick="btnExportExcel_Click" Enabled="false" CssClass="btn btn-outline-secondary" />
            </div>
        </div>
        
        <!-- 抽取结果 -->
        <div class="panel p-3 border rounded" style="background-color: #fff8dc;">
            <h3>📊 抽取结果</h3>
            
            <div class="field-row mb-3">
                <asp:Label ID="lblResultCount" runat="server" Text="" Font-Bold="true"></asp:Label>
            </div>
            
            <asp:GridView ID="gvExtractedData" runat="server" 
                AutoGenerateColumns="true"
                CssClass="table table-striped"
                AllowPaging="True" PageSize="15"
                OnPageIndexChanging="gvExtractedData_PageIndexChanging">
                <PagerStyle HorizontalAlign="Center" />
            </asp:GridView>
            
            <div class="field-row mt-3">
                <asp:Label ID="lblExportInfo" runat="server" Text=""></asp:Label>
            </div>
        </div>
        
        <!-- 消息显示 -->
        <div class="message mt-3">
            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
        </div>
    </div>

    <style>
        .panel { margin: 15px 0; }
        .field-row { margin: 10px 0; }
        .field-label { display: inline-block; width: 150px; font-weight: bold; }
        .button-group { margin: 20px 0; }
        .button-group .btn { margin-right: 10px; margin-bottom: 10px; }
        .message { padding: 10px; margin: 10px 0; }
        .success { background-color: #dff0d8; color: #3c763d; }
        .error { background-color: #f2dede; color: #a94442; }
    </style>
</asp:Content>