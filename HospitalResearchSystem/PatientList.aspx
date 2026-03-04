<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="PatientList.aspx.cs" 
    Inherits="HospitalResearchSystem.PatientList" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    患者管理
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <h2 class="mb-4">👥 患者管理</h2>
        
        <!-- 搜索区域 -->
        <div class="card mb-4">
            <div class="card-body">
                <div class="row g-3 align-items-end">
                    <div class="col-md-6">
                        <label class="form-label fw-bold">患者姓名</label>
                        <div class="input-group">
                            <span class="input-group-text">
                                <i class="bi bi-search"></i>
                            </span>
                            <asp:TextBox ID="txtSearch" runat="server" 
                                CssClass="form-control"
                                placeholder="请输入患者姓名进行搜索"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="d-grid gap-2 d-md-flex">
                            <asp:Button ID="btnSearch" runat="server" 
                                Text="搜索" 
                                CssClass="btn btn-primary"
                                OnClick="btnSearch_Click" />
                            <asp:Button ID="btnReset" runat="server" 
                                Text="重置" 
                                CssClass="btn btn-outline-secondary"
                                OnClick="btnReset_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- 患者列表 -->
        <div class="card">
            <div class="card-header bg-light d-flex justify-content-between align-items-center">
                <h5 class="mb-0">患者信息列表</h5>
                <div>
                    <asp:Label ID="lblRecordCount" runat="server" 
                        CssClass="text-muted small"></asp:Label>
                </div>
            </div>
            <div class="card-body">
                <div class="table-responsive">
                    <asp:GridView ID="gvPatients" runat="server" 
                        AutoGenerateColumns="False"
                        DataKeyNames="PatientID"
                        AllowPaging="True" 
                        PageSize="10"
                        OnPageIndexChanging="gvPatients_PageIndexChanging"
                        CssClass="table table-hover"
                        GridLines="None">
                        <HeaderStyle CssClass="table-light" />
                        <PagerStyle CssClass="pagination justify-content-center" />
                        <EmptyDataTemplate>
                            <div class="text-center py-5">
                                <i class="bi bi-person-x display-4 text-muted"></i>
                                <p class="mt-3">暂无患者数据</p>
                            </div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:BoundField DataField="PatientID" HeaderText="患者ID" 
                                ItemStyle-CssClass="fw-bold" />
                            
                            <asp:TemplateField HeaderText="患者信息">
                                <ItemTemplate>
                                    <div class="d-flex align-items-center">
                                        <i class="bi bi-person-circle me-2 text-primary"></i>
                                        <div>
                                            <div class="fw-bold"><%# Eval("Name") %></div>
                                            <div class="text-muted small">
                                                <i class="bi bi-telephone me-1"></i>
                                                <%# Eval("PhoneNumber") %>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:BoundField DataField="DOB" HeaderText="出生日期" 
                                DataFormatString="{0:yyyy-MM-dd}"
                                ItemStyle-CssClass="text-nowrap" />
                            
                            <asp:TemplateField HeaderText="联系地址">
                                <ItemTemplate>
                                    <div class="text-truncate" style="max-width: 200px;">
                                        <i class="bi bi-geo-alt me-1 text-muted"></i>
                                        <%# Eval("Address") %>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:BoundField DataField="CreatedAt" HeaderText="创建时间" 
                                DataFormatString="{0:yyyy-MM-dd HH:mm}"
                                ItemStyle-CssClass="text-nowrap" />
                            
                            <asp:TemplateField HeaderText="操作" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                     <a href='PatientManage.aspx?id=<%# Eval("PatientID") %>' 
                                         class="btn btn-sm btn-outline-primary"
                                         title="管理患者">
                                         <i class="bi bi-gear"></i>
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
        
        <!-- 添加新患者按钮 -->
        <div class="text-center mt-4">
            <a href="PatientEdit.aspx" class="btn btn-success btn-lg" title="添加新患者">
                <i class="bi bi-plus-lg"></i> 添加新患者
            </a>
        </div>
    </div>

    <style>
        .table th {
            font-weight: 600;
            border-top: none;
            border-bottom: 2px solid #dee2e6;
        }
        .table td {
            vertical-align: middle;
            padding: 12px 8px;
        }
        .text-truncate {
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
        }
        .btn-sm {
            padding: 0.25rem 0.5rem;
        }
        .btn-lg {
            padding: 0.5rem 2rem;
        }
    </style>
</asp:Content>