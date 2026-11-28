<%@ Page Title="Staff" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Staff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Staff Page</h2>
    <p>This page is for administrative staff. (Stub: staff functions go here, e.g. managing facility data and staff accounts.)</p>
    <p>Signed in as: <asp:Label ID="lblUser" runat="server" /></p>
    <asp:Button ID="btnSignOut" runat="server" Text="Sign out" OnClick="btnSignOut_Click" />
</asp:Content>
