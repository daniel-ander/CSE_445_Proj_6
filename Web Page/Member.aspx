<%@ Page Title="Member" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Member" %>
<%@ Register Src="~/member_reviews.ascx" TagPrefix="uc" TagName="member_reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Member Page</h2>
    <p>This page is for registered members. (Stub: member functions go here, e.g. saved facilities and reviews.)</p>
    <p>Signed in as: <asp:Label ID="lblUser" runat="server" /></p>
    <asp:Button ID="btnSignOut" runat="server" Text="Sign out" OnClick="btnSignOut_Click" />

    <%-- Nathan: facility review section (member_reviews.ascx) --%>
    <hr />
    <uc:member_reviews ID="ucMemberReviews" runat="server" />
</asp:Content>
