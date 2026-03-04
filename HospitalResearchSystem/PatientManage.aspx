<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="PatientManage.aspx.cs" 
    Inherits="HospitalResearchSystem.PatientManage" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    患者管理
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <div class="row justify-content-center">
            <div class="col-md-8 col-lg-6">
                <div class="card shadow-sm">
                    <div class="card-header bg-light">
                        <h4 class="mb-0">
                            <i class="bi bi-person-badge me-2"></i>
                            <asp:Label ID="lblFormTitle" runat="server" Text="患者管理"></asp:Label>
                        </h4>
                    </div>
                    <div class="card-body p-4">
                        <!-- 隐藏字段存储患者ID -->
                        <asp:HiddenField ID="hfPatientID" runat="server" Value="0" />
                        
                        <!-- 患者信息表单 -->
                        <div class="mb-3">
                            <label class="form-label fw-bold">患者姓名</label>
                            <div class="input-group">
                                <span class="input-group-text">
                                    <i class="bi bi-person"></i>
                                </span>
                                <asp:TextBox ID="txtName" runat="server" 
                                    CssClass="form-control"
                                    MaxLength="50"
                                    placeholder="请输入患者姓名"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                                ControlToValidate="txtName" ErrorMessage="姓名不能为空" 
                                CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label fw-bold">出生日期</label>
                            <div class="input-group">
                                <span class="input-group-text">
                                    <i class="bi bi-calendar"></i>
                                </span>
                                <asp:TextBox ID="txtDOB" runat="server" 
                                    CssClass="form-control"
                                    TextMode="Date"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvDOB" runat="server" 
                                ControlToValidate="txtDOB" ErrorMessage="出生日期不能为空" 
                                CssClass="text-danger small" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        
                        <div class="mb-3">
                            <label class="form-label fw-bold">联系电话</label>
                            <div class="input-group">
                                <span class="input-group-text">
                                    <i class="bi bi-phone"></i>
                                </span>
                                <asp:TextBox ID="txtPhone" runat="server" 
                                    CssClass="form-control"
                                    MaxLength="20"
                                    placeholder="请输入联系电话"></asp:TextBox>
                            </div>
                        </div>
                        
                        <div class="mb-4">
                            <label class="form-label fw-bold">联系地址</label>
                            <div class="input-group">
                                <span class="input-group-text">
                                    <i class="bi bi-geo-alt"></i>
                                </span>
                                <asp:TextBox ID="txtAddress" runat="server" 
                                    CssClass="form-control"
                                    MaxLength="200"
                                    placeholder="请输入联系地址"></asp:TextBox>
                            </div>
                        </div>
                        
                        <!-- 操作按钮 -->
                        <div class="d-grid gap-2 d-md-flex justify-content-between border-top pt-4">
                            <!-- 左侧：保存和取消 -->
                            <div>
                                <asp:Button ID="btnSave" runat="server" 
                                    Text="保存" 
                                    CssClass="btn btn-primary px-4"
                                    OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" 
                                    Text="取消" 
                                    CssClass="btn btn-outline-secondary px-4"
                                    OnClick="btnCancel_Click" CausesValidation="false" />
                            </div>
                            
                            <!-- 右侧：删除按钮（仅编辑模式显示） -->
                            <div>
                                <asp:Button ID="btnDelete" runat="server" 
                                    Text="删除患者" 
                                    CssClass="btn btn-outline-danger px-4"
                                    OnClick="btnDelete_Click" 
                                    CausesValidation="false" 
                                    OnClientClick="return confirm('确定要删除此患者吗？此操作不可撤销！');" />
                            </div>
                        </div>
                        
                        <!-- 提示信息 -->
                        <div class="mt-3">
                            <asp:Label ID="lblMessage" runat="server" 
                                CssClass="alert d-none"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        .input-group-text {
            min-width: 45px;
            justify-content: center;
        }
        .form-control:focus {
            box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.15);
            border-color: #86b7fe;
        }
        .btn {
            min-width: 80px;
        }
        .alert {
            display: block !important;
            padding: 0.75rem 1rem;
            border-radius: 0.375rem;
        }
        .alert-success {
            background-color: #d1e7dd;
            color: #0f5132;
            border: 1px solid #badbcc;
        }
        .alert-danger {
            background-color: #f8d7da;
            color: #842029;
            border: 1px solid #f5c2c7;
        }
        .alert-warning {
            background-color: #fff3cd;
            color: #664d03;
            border: 1px solid #ffecb5;
        }
    </style>
</asp:Content>
