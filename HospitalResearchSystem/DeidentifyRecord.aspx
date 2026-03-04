<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="DeidentifyRecord.aspx.cs" 
    Inherits="HospitalResearchSystem.DeidentifyRecord" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    数据脱敏处理
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <h2 class="mb-4">📝 病历数据脱敏处理</h2>
        
        <!-- 病历基本信息 -->
        <div class="card mb-4">
            <div class="card-header bg-light">
                <h5 class="mb-0"><i class="bi bi-file-medical"></i> 病历信息</h5>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfRecordID" runat="server" />
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <div class="d-flex">
                            <span class="fw-bold me-3" style="min-width: 100px;">病历ID：</span>
                            <asp:Label ID="lblRecordID" runat="server" CssClass="text-primary"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-6 mb-3">
                        <div class="d-flex">
                            <span class="fw-bold me-3" style="min-width: 100px;">患者姓名：</span>
                            <asp:Label ID="lblPatientName" runat="server" CssClass="text-dark"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-6 mb-3">
                        <div class="d-flex">
                            <span class="fw-bold me-3" style="min-width: 100px;">诊断结果：</span>
                            <asp:Label ID="lblDiagnosis" runat="server" CssClass="text-dark"></asp:Label>
                        </div>
                    </div>
                    <div class="col-md-6 mb-3">
                        <div class="d-flex">
                            <span class="fw-bold me-3" style="min-width: 100px;">文件：</span>
                            <asp:Label ID="lblFileName" runat="server" CssClass="text-dark"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- 脱敏选项 -->
        <div class="card mb-4">
            <div class="card-header bg-info bg-opacity-10">
                <h5 class="mb-0"><i class="bi bi-shield-check"></i> 脱敏选项</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-check mb-3">
                            <asp:CheckBox ID="cbRemoveName" runat="server" 
                                CssClass="form-check-input" Checked="true" />
                            <label class="form-check-label fw-bold" for="cbRemoveName">
                                <i class="bi bi-person-x-fill text-danger me-2"></i>
                                移除患者姓名
                            </label>
                        </div>
                        <div class="form-check mb-3">
                            <asp:CheckBox ID="cbRemoveAddress" runat="server" 
                                CssClass="form-check-input" Checked="true" />
                            <label class="form-check-label fw-bold" for="cbRemoveAddress">
                                <i class="bi bi-house-x-fill text-danger me-2"></i>
                                移除联系地址
                            </label>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-check mb-3">
                            <asp:CheckBox ID="cbRemovePhone" runat="server" 
                                CssClass="form-check-input" Checked="true" />
                            <label class="form-check-label fw-bold" for="cbRemovePhone">
                                <i class="bi bi-telephone-x-fill text-danger me-2"></i>
                                移除电话号码
                            </label>
                        </div>
                        <div class="form-check mb-3">
                            <asp:CheckBox ID="cbRemoveID" runat="server" 
                                CssClass="form-check-input" Checked="false" />
                            <label class="form-check-label fw-bold" for="cbRemoveID">
                                <i class="bi bi-id-card text-warning me-2"></i>
                                移除患者ID
                                <small class="text-muted d-block ms-4 mt-1">（谨慎选择，可能导致数据无法关联）</small>
                            </label>
                        </div>
                    </div>
                </div>
                
                <div class="mt-3">
                    <label class="form-label fw-bold">
                        <i class="bi bi-arrow-repeat me-2"></i>替换文本
                    </label>
                    <div class="input-group" style="max-width: 400px;">
                        <asp:TextBox ID="txtReplacement" runat="server" 
                            CssClass="form-control" 
                            Text="[已脱敏]"></asp:TextBox>
                        <span class="input-group-text bg-light">
                            <i class="bi bi-info-circle" 
                                title="敏感信息将替换为此文本"></i>
                        </span>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- 脱敏前后对比 -->
        <div class="row">
            <div class="col-md-6 mb-4">
                <div class="card border-warning h-100">
                    <div class="card-header bg-warning bg-opacity-10">
                        <h5 class="mb-0">
                            <i class="bi bi-file-earmark-text text-warning me-2"></i>
                            原始数据
                        </h5>
                    </div>
                    <div class="card-body">
                        <asp:TextBox ID="txtOriginalContent" runat="server" 
                            TextMode="MultiLine" 
                            Rows="12" 
                            CssClass="form-control font-monospace" 
                            ReadOnly="true"
                            Style="resize: none;"></asp:TextBox>
                    </div>
                </div>
            </div>
            
            <div class="col-md-6 mb-4">
                <div class="card border-success h-100">
                    <div class="card-header bg-success bg-opacity-10">
                        <h5 class="mb-0">
                            <i class="bi bi-file-earmark-check text-success me-2"></i>
                            脱敏后数据预览
                        </h5>
                    </div>
                    <div class="card-body">
                        <asp:TextBox ID="txtDeidentifiedPreview" runat="server" 
                            TextMode="MultiLine" 
                            Rows="12" 
                            CssClass="form-control font-monospace" 
                            ReadOnly="true"
                            Style="resize: none;"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- 操作按钮 -->
        <div class="card">
            <div class="card-body text-center">
                <div class="button-group">
                    <asp:Button ID="btnPreview" runat="server" 
                        Text="预览脱敏效果" 
                        CssClass="btn btn-info btn-lg"
                        OnClick="btnPreview_Click" />
                    <asp:Button ID="btnDeidentify" runat="server" 
                        Text="执行脱敏" 
                        CssClass="btn btn-success btn-lg"
                        OnClick="btnDeidentify_Click" />
                    <asp:Button ID="btnDownload" runat="server" 
                        Text="下载脱敏文件" 
                        CssClass="btn btn-primary btn-lg"
                        OnClick="btnDownload_Click" 
                        Visible="false" />
                    <asp:Button ID="btnBack" runat="server" 
                        Text="返回列表" 
                        CssClass="btn btn-secondary btn-lg"
                        OnClick="btnBack_Click" />
                </div>
            </div>
        </div>
        
        <!-- 消息显示 -->
        <div class="mt-3">
            <asp:Label ID="lblMessage" runat="server" 
                CssClass="alert d-none"></asp:Label>
        </div>
    </div>

    <style>
        .button-group .btn {
            margin: 5px;
            min-width: 150px;
        }
        .font-monospace {
            font-family: 'Courier New', monospace;
            font-size: 0.9em;
            line-height: 1.4;
        }
        .form-check-input:checked {
            background-color: #0d6efd;
            border-color: #0d6efd;
        }
        .input-group-text {
            cursor: help;
        }
    </style>
</asp:Content>
