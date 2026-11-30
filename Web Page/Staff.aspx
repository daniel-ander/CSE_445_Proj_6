<%@ Page Title="Staff" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Staff.aspx.cs" Inherits="CSE445_Proj_5_WebPage.Staff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .staff-section { background: #f7f7f7; border: 1px solid #ddd; padding: 12px; margin-top: 16px; }
        .staff-section .row-field { margin-bottom: 6px; }
        .staff-section label { display: inline-block; min-width: 140px; }
    </style>

    <h2>Staff Page</h2>
    <p>
        Signed in as: <strong><asp:Label ID="lblUser" runat="server" /></strong>
        <asp:Button ID="btnSignOut" runat="server" Text="Sign out" OnClick="btnSignOut_Click" CausesValidation="false" CssClass="btn btn-sm btn-outline-secondary" />
    </p>
    <p>
        Staff can manage the facility list used by the Facility Search on the Default page.
        Changes are saved to App_Data/Facilities.xml.
    </p>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />

    <!-- Facility management: reads and writes App_Data/Facilities.xml -->
    <div class="staff-section">
        <h3>Facilities</h3>
        <asp:GridView ID="gvFacilities" runat="server" AutoGenerateColumns="false"
            DataKeyNames="Id,Name" CssClass="table table-sm table-bordered"
            OnRowDeleting="gvFacilities_RowDeleting" EmptyDataText="No facilities.">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="ID" />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Type" HeaderText="Type" />
                <asp:BoundField DataField="Address" HeaderText="Address" />
                <asp:BoundField DataField="City" HeaderText="City" />
                <asp:BoundField DataField="Zip" HeaderText="ZIP" />
                <asp:CommandField ShowDeleteButton="true" DeleteText="Remove" CausesValidation="false" />
            </Columns>
        </asp:GridView>

        <h4>Add a facility</h4>
        <div class="row-field">
            <asp:Label ID="lblFacName" runat="server" Text="Name:" AssociatedControlID="txtFacName" />
            <asp:TextBox ID="txtFacName" runat="server" MaxLength="100" />
            <asp:RequiredFieldValidator ID="rfvFacName" runat="server" ControlToValidate="txtFacName"
                ErrorMessage="Name is required." ForeColor="Red" Display="Dynamic" ValidationGroup="Facility" />
        </div>
        <div class="row-field">
            <asp:Label ID="lblFacType" runat="server" Text="Type:" AssociatedControlID="ddlFacType" />
            <asp:DropDownList ID="ddlFacType" runat="server">
                <asp:ListItem Text="Hospital" Value="Hospital" />
                <asp:ListItem Text="Clinic" Value="Clinic" />
                <asp:ListItem Text="Urgent Care" Value="Urgent Care" />
                <asp:ListItem Text="Pharmacy" Value="Pharmacy" />
            </asp:DropDownList>
        </div>
        <div class="row-field">
            <asp:Label ID="lblFacAddress" runat="server" Text="Address:" AssociatedControlID="txtFacAddress" />
            <asp:TextBox ID="txtFacAddress" runat="server" MaxLength="100" />
            <asp:RequiredFieldValidator ID="rfvFacAddress" runat="server" ControlToValidate="txtFacAddress"
                ErrorMessage="Address is required." ForeColor="Red" Display="Dynamic" ValidationGroup="Facility" />
        </div>
        <div class="row-field">
            <asp:Label ID="lblFacCity" runat="server" Text="City:" AssociatedControlID="txtFacCity" />
            <asp:TextBox ID="txtFacCity" runat="server" MaxLength="50" />
            <asp:RequiredFieldValidator ID="rfvFacCity" runat="server" ControlToValidate="txtFacCity"
                ErrorMessage="City is required." ForeColor="Red" Display="Dynamic" ValidationGroup="Facility" />
        </div>
        <div class="row-field">
            <asp:Label ID="lblFacZip" runat="server" Text="ZIP code:" AssociatedControlID="txtFacZip" />
            <asp:TextBox ID="txtFacZip" runat="server" MaxLength="5" />
            <asp:RequiredFieldValidator ID="rfvFacZip" runat="server" ControlToValidate="txtFacZip"
                ErrorMessage="ZIP is required." ForeColor="Red" Display="Dynamic" ValidationGroup="Facility" />
            <asp:RegularExpressionValidator ID="revFacZip" runat="server" ControlToValidate="txtFacZip"
                ValidationExpression="^\d{5}$" ErrorMessage="ZIP must be 5 digits." ForeColor="Red"
                Display="Dynamic" ValidationGroup="Facility" />
        </div>
        <asp:Button ID="btnAddFacility" runat="server" Text="Add facility" OnClick="btnAddFacility_Click"
            ValidationGroup="Facility" CssClass="btn btn-primary btn-sm" />
    </div>

    <%-- Staff accounts (list and add) go here once AccountManager has AddStaff and a list function. --%>
</asp:Content>
