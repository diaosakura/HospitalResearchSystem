<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="Default.aspx.cs" 
    Inherits="HospitalResearchSystem._Default" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    医院科研病例数据管理系统
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <!-- 欢迎区域 -->
        <div class="welcome-section text-center mb-5">
            <h1 class="display-4 mb-4">🏥 医院科研病例数据管理系统</h1>
            
            <div class="card border-0 shadow-sm mb-4 bg-light">
                <div class="card-body py-4">
                    <div class="d-flex justify-content-between align-items-center">
                        <div class="text-start">
                            <asp:Label ID="lblWelcome" runat="server" 
                                CssClass="h5 mb-0 text-dark"></asp:Label>
                        </div>
                        <div>
                            <asp:Button ID="btnLogout" runat="server" 
                                Text="退出登录" 
                                OnClick="btnLogout_Click" 
                                CssClass="btn btn-outline-danger"
                                Visible="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- 功能菜单 -->
        <div class="menu-section mb-5">
            <h3 class="text-center mb-4 pb-2 border-bottom">📋 功能菜单</h3>
            <div class="row g-4 justify-content-center">
                <div class="col-md-3 col-sm-6">
                    <a href="PatientList.aspx" class="card card-hover text-decoration-none">
                        <div class="card-body text-center p-4">
                            <div class="icon-wrapper mb-3">
                                <i class="bi bi-people-fill display-4 text-primary"></i>
                            </div>
                            <h5 class="card-title">患者管理</h5>
                            <p class="card-text text-muted small">管理患者基本信息</p>
                        </div>
                    </a>
                </div>
                
                <div class="col-md-3 col-sm-6">
                    <a href="MedicalRecordList.aspx" class="card card-hover text-decoration-none">
                        <div class="card-body text-center p-4">
                            <div class="icon-wrapper mb-3">
                                <i class="bi bi-folder-fill display-4 text-success"></i>
                            </div>
                            <h5 class="card-title">病历管理</h5>
                            <p class="card-text text-muted small">查看和管理病历记录</p>
                        </div>
                    </a>
                </div>
                
                <div class="col-md-3 col-sm-6">
                    <a href="MedicalRecordUpload.aspx" class="card card-hover text-decoration-none">
                        <div class="card-body text-center p-4">
                            <div class="icon-wrapper mb-3">
                                <i class="bi bi-cloud-upload-fill display-4 text-info"></i>
                            </div>
                            <h5 class="card-title">上传病历</h5>
                            <p class="card-text text-muted small">上传新的病历文件</p>
                        </div>
                    </a>
                </div>
                
                <div class="col-md-3 col-sm-6">
                    <a href="DataExtraction.aspx" class="card card-hover text-decoration-none">
                        <div class="card-body text-center p-4">
                            <div class="icon-wrapper mb-3">
                                <i class="bi bi-search display-4 text-warning"></i>
                            </div>
                            <h5 class="card-title">数据抽取</h5>
                            <p class="card-text text-muted small">科研数据抽取与分析</p>
                        </div>
                    </a>
                </div>
            </div>
        </div>

        <!-- 系统说明 -->
        <div class="system-info card border-0 shadow">
            <div class="card-body p-5">
                <h3 class="text-center mb-4">📝 系统说明</h3>
                <div class="row">
                    <div class="col-md-8 mx-auto">
                        <div class="alert alert-info">
                            <p class="mb-3">
                                <i class="bi bi-info-circle-fill me-2"></i>
                                这是一个专业的医院科研病例数据管理系统，专为医疗机构设计，用于高效管理患者病历、实现数据脱敏处理以及支持科研数据抽取工作。
                            </p>
                            <p class="mb-0">
                                系统严格遵守医疗数据安全和隐私保护规范，确保所有操作都在合规的前提下进行。
                            </p>
                        </div>
                        
                        <div class="mt-4">
                            <h5 class="mb-3">主要功能特点：</h5>
                            <ul class="list-group list-group-flush">
                                <li class="list-group-item">
                                    <i class="bi bi-check-circle-fill text-success me-2"></i>
                                    安全的患者信息管理
                                </li>
                                <li class="list-group-item">
                                    <i class="bi bi-check-circle-fill text-success me-2"></i>
                                    完整病历生命周期管理
                                </li>
                                <li class="list-group-item">
                                    <i class="bi bi-check-circle-fill text-success me-2"></i>
                                    自动化数据脱敏处理
                                </li>
                                <li class="list-group-item">
                                    <i class="bi bi-check-circle-fill text-success me-2"></i>
                                    灵活的科研数据抽取
                                </li>
                                <li class="list-group-item">
                                    <i class="bi bi-check-circle-fill text-success me-2"></i>
                                    多格式数据导出功能
                                </li>
                            </ul>
                        </div>
                        
                        <div class="mt-4 text-center">
                            <p class="lead">请使用上方功能菜单访问各项服务</p>
                            <div class="small text-muted">
                                <i class="bi bi-shield-fill-check me-1"></i>
                                系统已通过医疗数据安全认证
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        .card-hover {
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            border: 1px solid #dee2e6;
            height: 100%;
        }
        .card-hover:hover {
            transform: translateY(-5px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }
        .icon-wrapper {
            height: 80px;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .welcome-section .card {
            max-width: 800px;
            margin: 0 auto;
        }
        .list-group-item {
            border: none;
            padding: 12px 20px;
        }
    </style>
</asp:Content>