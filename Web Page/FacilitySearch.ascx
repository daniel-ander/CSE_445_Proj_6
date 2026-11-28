<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FacilitySearch.ascx.cs" Inherits="CSE445_Proj_5_WebPage.FacilitySearch" %>

<%-- User control: search facilities by city or ZIP code --%>
<div>
    <asp:Label ID="lblPrompt" runat="server" Text="City or ZIP code: " />
    <asp:TextBox ID="txtQuery" runat="server" />
    <asp:Button ID="btnSearch" runat="server" Text="Search facilities" OnClick="btnSearch_Click" />
    <br />
    <asp:Label ID="lblStatus" runat="server" />
    <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="true" />
</div>
