<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Login</h2>
    <p>Sign in to reach the Member or Staff pages. (Stub: sign-up with captcha comes later.)</p>
    <div>
        <asp:Label ID="lblUserPrompt" runat="server" Text="Username: " AssociatedControlID="txtUser" />
        <asp:TextBox ID="txtUser" runat="server" />
    </div>
    <div>
        <asp:Label ID="lblPassPrompt" runat="server" Text="Password: " AssociatedControlID="txtPass" />
        <asp:TextBox ID="txtPass" runat="server" TextMode="Password" />
    </div>
    <asp:Button ID="btnLogin" runat="server" Text="Log in" OnClick="btnLogin_Click" />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
</asp:Content>
