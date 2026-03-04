<%@ Page Language="C#" AutoEventWireup="true" 
    CodeBehind="MedicalRecordView.aspx.cs" 
    Inherits="HospitalResearchSystem.MedicalRecordView" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>病历详情</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>病历详情</h2>
        
        <div style="margin: 15px 0;">
            <asp:Button ID="btnBack" runat="server" Text="返回列表" OnClick="btnBack_Click" />
            <asp:Button ID="btnDownload" runat="server" Text="下载文件" OnClick="btnDownload_Click" />
        </div>
        
        <table border="1" cellpadding="10" style="border-collapse: collapse; width: 80%;">
            <tr>
                <td style="width: 150px; background-color: #f2f2f2;"><strong>病历ID：</strong></td>
                <td><asp:Label ID="lblRecordID" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>患者姓名：</strong></td>
                <td><asp:Label ID="lblPatientName" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>诊断结果：</strong></td>
                <td><asp:Label ID="lblDiagnosis" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>文件名：</strong></td>
                <td><asp:Label ID="lblFileName" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>文件大小：</strong></td>
                <td><asp:Label ID="lblFileSize" runat="server"></asp:Label> KB</td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>上传时间：</strong></td>
                <td><asp:Label ID="lblUploadTime" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>上传人：</strong></td>
                <td><asp:Label ID="lblUploadedBy" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td style="background-color: #f2f2f2;"><strong>是否已脱敏：</strong></td>
                <td><asp:Label ID="lblIsDeidentified" runat="server"></asp:Label></td>
            </tr>
        </table>
        
        <!-- 文件预览区域（如果是图片或PDF） -->
        <div style="margin-top: 20px;">
            <h3>文件预览</h3>
            <asp:Literal ID="litFilePreview" runat="server"></asp:Literal>
        </div>
    </form>
</body>
</html>