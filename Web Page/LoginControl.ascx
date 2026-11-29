<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LoginControl.ascx.cs" Inherits="CSE445_Proj_5_WebPage.LoginControl" %>

<h2>Login</h2>
<p>Enter your account credentials.</p>

<asp:Label runat="server" Text="Username: " />
<asp:TextBox runat="server" ID="txtUsername" />
<br /><br />

<asp:Label runat="server" Text="Password: " />
<asp:TextBox runat="server" ID="txtPassword" TextMode="Password" />
<br /><br />

<asp:Button runat="server" ID="btnLogin" Text="Login" OnClick="btnLogin_Click" />
<br /><br />

<asp:HyperLink runat="server" NavigateUrl="~/Register.aspx" Text="Create an account" />

<asp:Label runat="server" ID="lblLoginResult" />