<%@ Page Title="Member" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Member" %>
<%@ Register Src="~/member_reviews.ascx" TagPrefix="uc" TagName="member_reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Member Page</h2>
    <p>This page is for registered members. Sign up from the Login page to get access. It offers two functions:</p>
    <ul>
        <li><strong>Patient profile:</strong> enter your name, email, and ZIP code and click <em>Save Profile</em>.
            The first save creates your profile through the Patient Profile Web service, and later saves update it.
            Your profile is loaded again the next time you log in.</li>
        <li><strong>Facility reviews:</strong> pick a facility from the facility list, see its reviews and average rating,
            and leave your own rating (1 to 10) with a comment. Reviews are saved under your username.
            An unsubmitted review is kept for your session, and a cookie remembers the last facility you viewed for your next visit.</li>
    </ul>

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
