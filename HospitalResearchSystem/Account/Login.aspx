<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" 
    Inherits="HospitalResearchSystem.Account.Login" %>

<!DOCTYPE html>
<html>
<head>
    <title>系统登录</title>
    <style>
        body { font-family: Arial; margin: 0; padding: 20px; background: #f5f5f5; }
        .login-box { width: 300px; margin: 100px auto; background: white; padding: 30px; border: 1px solid #ddd; }
        h2 { text-align: center; color: #333; }
        .form-group { margin: 15px 0; }
        input[type="text"], input[type="password"] { width: 100%; padding: 8px; box-sizing: border-box; }
        .btn-login { width: 100%; padding: 10px; background: #4CAF50; color: white; border: none; cursor: pointer; }
        .message { margin: 10px 0; padding: 10px; text-align: center; }
        .error { background: #ffebee; color: #c00; }
        .success { background: #e8f5e9; color: #2e7d32; }
    </style>
</head>
<body>
    <div class="login-box">
        <h2>系统登录</h2>
        <form id="form1" runat="server">
            <div class="form-group">
                <label>用户名：</label>
                <asp:TextBox ID="txtUsername" runat="server" Width="100%"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>密码：</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Width="100%"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:Button ID="btnLogin" runat="server" Text="登录" OnClick="btnLogin_Click" CssClass="btn-login" />
            </div>
            <div class="message">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </div>
        </form>
    </div>
</body>
</html>

