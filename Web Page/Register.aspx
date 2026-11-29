<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Member Registration</h2>
    <p>Create an account to access healthcare services.</p>

    <asp:Label runat="server" Text="Username:" />
    <asp:TextBox runat="server" ID="txtUsername" />
    <br /><br />

    <asp:Label runat="server" Text="Password:" />
    <asp:TextBox runat="server" ID="txtPassword" TextMode="Password" />
    <br /><br />
    <asp:Label runat="server" Text="Confirm Password:" />
    <asp:TextBox runat="server" ID="txtConfirmPassword" TextMode="Password" />
    <br /><br />

    <asp:Button runat="server" ID="btnRegister" Text="Register" OnClick="btnRegister_Click" />
    <br /><br />

    <asp:Label runat="server" ID="lblMessage" />

</asp:Content>
