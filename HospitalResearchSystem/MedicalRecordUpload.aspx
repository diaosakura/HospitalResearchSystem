<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="MedicalRecordUpload.aspx.cs" 
    Inherits="HospitalResearchSystem.MedicalRecordUpload" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    病历上传
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <h2 class="mb-4">病历上传 - 生成PDF病历</h2>
        
        <div class="form-container">
            <!-- 患者选择 - 保持原来的控件 -->
            <div class="form-group mb-3">
                <label class="form-label fw-bold">患者：</label>
                <asp:DropDownList ID="ddlPatient" runat="server" 
                    CssClass="form-control" 
                    style="width: 300px"></asp:DropDownList>
            </div>
            
            <!-- 诊断 - 保持原来的控件 -->
            <div class="form-group mb-3">
                <label class="form-label fw-bold">诊断：</label>
                <asp:TextBox ID="txtDiagnosis" runat="server" 
                    CssClass="form-control" 
                    style="width: 500px"
                    placeholder="如：高血压、糖尿病"></asp:TextBox>
            </div>
            
            <!-- 描述 - 原来的控件，但改个标签名 -->
            <div class="form-group mb-3">
                <label class="form-label fw-bold">病历详情：</label>
                <asp:TextBox ID="txtDescription" runat="server" 
                    TextMode="MultiLine" 
                    Rows="10" 
                    CssClass="form-control"
                    style="width: 500px"
                    placeholder="请详细描述病情、症状、检查结果、治疗方案等"></asp:TextBox>
                <div class="form-text">系统将根据这些信息生成PDF病历文件</div>
            </div>
            
            <!-- 不需要文件上传控件了，因为现在是自动生成PDF -->
            <input type="hidden" name="fileUpload" />
            
            <div class="alert alert-info mb-4">
                <i class="bi bi-info-circle"></i> 
                填写以上信息后，系统将自动生成标准格式的PDF病历文件
            </div>
            
            <div class="form-group">
                <!-- 修改按钮文本 -->
                <asp:Button ID="btnUpload" runat="server" 
                    Text="生成PDF病历并保存" 
                    CssClass="btn btn-primary btn-lg"
                    OnClick="btnUpload_Click" />
                <asp:Button ID="btnCancel" runat="server" 
                    Text="取消" 
                    CssClass="btn btn-outline-secondary btn-lg"
                    OnClick="btnCancel_Click" />
            </div>
            
            <div class="form-group mt-3">
                <asp:Label ID="lblMessage" runat="server" 
                    Text="" CssClass="alert"></asp:Label>
            </div>
        </div>
    </div>

    <style>
        .form-label {
            min-width: 120px;
        }
        .alert {
            display: block !important;
            padding: 1rem;
            border-radius: 0.375rem;
        }
    </style>
</asp:Content>