<%@ Page Title="Member" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Member" %>
<%@ Register Src="~/member_reviews.ascx" TagPrefix="uc" TagName="member_reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Member Page</h2>
    <p>Manage your patient profile</p>

    <p>Signed in as: <asp:Label ID="lblUser" runat="server" /></p>
    <asp:Button ID="btnSignOut" runat="server" Text="Sign out" OnClick="btnSignOut_Click" />

    <hr />
    <asp:Panel runat="server" ID="pnlProfile">
        <h3>Patient Profile</h3>

        <asp:Label runat="server" Text="Name:" />
        <asp:TextBox runat="server" ID="txtName" />
        <br /><br />

        <asp:Label runat="server" Text="Email:" />
        <asp:TextBox runat="server" ID="txtEmail" />
        <br /><br />

        <asp:Label runat="server" Text="ZipCode:" />
        <asp:TextBox runat="server" ID="txtZipCode" />
        <br /><br />

        <asp:Button runat="server" ID="btnSaveProfile" Text="Save Profile" OnClick="btnSaveProfile_Click" />
        <br /><br />

        <asp:Label runat="server" ID="lblMessage" />
    </asp:Panel>
    <%-- Nathan: facility review section (member_reviews.ascx) --%>
    <hr />
    <uc:member_reviews ID="ucMemberReviews" runat="server" />
</asp:Content>
