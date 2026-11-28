<%@ Page Title="Member" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Member" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Member Page</h2>
    <p>This page is for registered members. (Stub: member functions go here, e.g. saved facilities and reviews.)</p>
    <p>Signed in as: <asp:Label ID="lblUser" runat="server" /></p>
    <asp:Button ID="btnSignOut" runat="server" Text="Sign out" OnClick="btnSignOut_Click" />
</asp:Content>
