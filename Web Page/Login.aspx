<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Login" %>

<%@ Register Src="~/LoginControl.ascx" TagPrefix="trev" TagName="LoginControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <trev:LoginControl ID="LoginControl1" runat="server" />
</asp:Content>
