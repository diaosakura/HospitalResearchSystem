<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="PatientEdit.aspx.cs" 
    Inherits="HospitalResearchSystem.PatientEdit" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    <asp:Label ID="lblTitle" runat="server" Text="添加新患者"></asp:Label>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <div class="row justify-content-center">
            <div class="col-md-8 col-lg-6">
                <div class="card shadow-sm">
                    <div class="card-header bg-light">
                        <h4 class="mb-0">
                            <i class="bi bi-person-badge me-2"></i>
                            <asp:Label ID="lblFormTitle" runat="server" Text="患者信息"></asp:Label>
                        </h4>
                    </div>
                    <div class="card-body p-4">
                        <!-- 隐藏字段存储患者ID -->
                        <asp:HiddenField ID="hfPatientID" runat="server" Value="0" />
                        
                        <!-- 表单 -->
                        <div class="form-container">
                            <div class="form-group mb-3">
                                <label class="form-label fw-bold">患者姓名：</label>
                                <asp:TextBox ID="txtName" runat="server" 
                                    CssClass="form-control"
                                    MaxLength="50" 
                                    required="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                                    ControlToValidate="txtName" ErrorMessage="姓名不能为空" 
                                    CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            
                            <div class="form-group mb-3">
                                <label class="form-label fw-bold">出生日期：</label>
                                <asp:TextBox ID="txtDOB" runat="server" 
                                    CssClass="form-control"
                                    TextMode="Date"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDOB" runat="server" 
                                    ControlToValidate="txtDOB" ErrorMessage="出生日期不能为空" 
                                    CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            
                            <div class="form-group mb-3">
                                <label class="form-label fw-bold">联系电话：</label>
                                <asp:TextBox ID="txtPhone" runat="server" 
                                    CssClass="form-control"
                                    MaxLength="20"></asp:TextBox>
                            </div>
                            
                            <div class="form-group mb-4">
                                <label class="form-label fw-bold">联系地址：</label>
                                <asp:TextBox ID="txtAddress" runat="server" 
                                    CssClass="form-control"
                                    MaxLength="200"></asp:TextBox>
                            </div>
                            
                            <!-- 操作按钮 -->
                            <div class="button-group d-grid gap-2 d-md-flex justify-content-md-end">
                                <asp:Button ID="btnSave" runat="server" 
                                    Text="保存" 
                                    CssClass="btn btn-primary"
                                    OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" 
                                    Text="取消" 
                                    CssClass="btn btn-outline-secondary"
                                    OnClick="btnCancel_Click" CausesValidation="false" />
                                <asp:Button ID="btnDelete" runat="server" 
                                    Text="删除" 
                                    CssClass="btn btn-outline-danger"
                                    OnClick="btnDelete_Click" 
                                    CausesValidation="false" 
                                    OnClientClick="return confirm('确定删除此患者吗？');" />
                            </div>
                            
                            <!-- 提示信息 -->
                            <div class="mt-3">
                                <asp:Label ID="lblMessage" runat="server" 
                                    Text="" 
                                    CssClass="text-danger"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
