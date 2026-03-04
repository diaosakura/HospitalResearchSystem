<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="AccessDenied.aspx.cs" Inherits="HospitalResearchSystem.AccessDenied" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    访问拒绝
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="text-center py-5">
        <div class="card border-danger mx-auto" style="max-width: 500px;">
            <div class="card-body p-5">
                <i class="bi bi-shield-exclamation display-1 text-danger"></i>
                <h1 class="text-danger mt-4">⚠️ 访问拒绝</h1>
                <p class="lead">您没有权限访问此页面。</p>
                
                <div class="mt-4">
                    <a href="Default.aspx" class="btn btn-primary me-2">
                        <i class="bi bi-house-door"></i> 返回首页
                    </a>
                    <a href="Account/Logout.aspx" class="btn btn-outline-secondary">
                        <i class="bi bi-box-arrow-right"></i> 重新登录
                    </a>
                </div>
                
                <div class="mt-4 text-muted small">
                    <p>如果需要访问此页面，请联系系统管理员调整权限。</p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

