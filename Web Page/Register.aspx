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

    <%--    captcha (Nathan): image comes from captcha_image.ashx, code is kept in session state --%>
    <asp:Image runat="server" ID="img_captcha" AlternateText="captcha" />

    <asp:Button runat="server" ID="btn_new_captcha" Text="New code" OnClick="on_new_captcha_click" CausesValidation="false" />
    <br />

    <asp:Label runat="server" Text="Type the code above:" />

    <asp:TextBox runat="server" ID="txt_captcha" MaxLength="5" autocomplete="off" />
    <br /><br />

    <asp:Button runat="server" ID="btnRegister" Text="Register" OnClick="btnRegister_Click" />
    <br /><br />

    <asp:Label runat="server" ID="lblMessage" />


</asp:Content>
