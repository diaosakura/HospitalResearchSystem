<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="MedicalRecordList.aspx.cs" 
    Inherits="HospitalResearchSystem.MedicalRecordList" %>

<asp:Content ID="TitleContent" ContentPlaceHolderID="PageTitle" runat="server">
    病历管理
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4">
        <h2 class="mb-4">病历管理</h2>
        
        <!-- 搜索区域 -->
        <div class="mb-4">
            <div class="row g-3 align-items-end">
                <div class="col-md-4">
                    <label class="form-label">患者姓名：</label>
                    <asp:TextBox ID="txtPatientName" runat="server" 
                        CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">诊断结果：</label>
                    <asp:TextBox ID="txtDiagnosis" runat="server" 
                        CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <div class="d-grid gap-2 d-md-flex">
                        <asp:Button ID="btnSearch" runat="server" 
                            Text="搜索" 
                            CssClass="btn btn-primary"
                            OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" runat="server" 
                            Text="重置" 
                            CssClass="btn btn-outline-secondary"
                            OnClick="btnReset_Click" />
                        <asp:Button ID="btnAdd" runat="server" 
                            Text="上传病历" 
                            CssClass="btn btn-success"
                            OnClick="btnAdd_Click" />
                    </div>
                </div>
            </div>
        </div>
        
        <!-- 病历列表 -->
        <asp:GridView ID="gvRecords" runat="server" 
            AutoGenerateColumns="False"
            DataKeyNames="RecordID"
            AllowPaging="True" 
            PageSize="10"
            OnPageIndexChanging="gvRecords_PageIndexChanging"
            OnRowCommand="gvRecords_RowCommand"
            CssClass="table table-striped">
            <Columns>
                <asp:BoundField DataField="RecordID" HeaderText="病历ID" />
                <asp:BoundField DataField="PatientName" HeaderText="患者姓名" />
                <asp:BoundField DataField="Diagnosis" HeaderText="诊断结果" />
                <asp:BoundField DataField="FileName" HeaderText="文件名" />
                <asp:BoundField DataField="FileSize" HeaderText="文件大小(KB)" 
                    DataFormatString="{0:N0}" />
                <asp:BoundField DataField="UploadTime" HeaderText="上传时间" 
                    DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:BoundField DataField="UploadedByName" HeaderText="上传人" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbView" runat="server" 
                            CommandName="View" 
                            CommandArgument='<%# Eval("RecordID") %>'
                            Text="查看" />
                        |
                        <asp:LinkButton ID="lbDownload" runat="server" 
                            CommandName="Download" 
                            CommandArgument='<%# Eval("RecordID") %>'
                            Text="下载" />
                        |
                        <asp:LinkButton ID="lbDeidentify" runat="server" 
                            CommandName="Deidentify" 
                            CommandArgument='<%# Eval("RecordID") %>'
                            Text='<%# Convert.ToBoolean(Eval("IsDeidentified")) ? "重新脱敏" : "脱敏" %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="快速下载">
                    <ItemTemplate>
                        <a href='FileDownload.aspx?id=<%# Eval("RecordID") %>' 
                           title='直接下载'>
                            ⬇️
                        </a>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" Width="60px" />
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>