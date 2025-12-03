<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="SpeakBook.AdminPanel.index" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link rel="stylesheet" href="Login.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="box">
            <div class="form">
                <h2>Login!</h2>
                <div class="inputbox">
                    <asp:TextBox ID="TextBox1" runat="server" placeholder="User ID"></asp:TextBox>
                    <i></i>
                </div>

                <div class="inputbox">
                    <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" placeholder="Password"></asp:TextBox>
                    <i></i>
                </div>

                <br />
                <asp:Button ID="Button1" CssClass="button1" runat="server" Text="Login" OnClick="Button1_Click" />
                <%--<asp:Button ID="Button2" CssClass="button1" runat="server" Text="Forgot" OnClick="Button2_Click" />--%>
            </div>
        </div>
    </form>
</body>
</html>
