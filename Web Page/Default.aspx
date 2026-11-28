<%@ Page Title="Facility and Pharmacy Finder" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CSE445_Proj_5_WebPage._Default" %>
<%@ Register Src="~/FacilitySearch.ascx" TagPrefix="uc" TagName="FacilitySearch" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .tryit { background: #f7f7f7; border: 1px solid #ddd; padding: 12px; margin-top: 12px; }
        table.dir td, table.dir th { vertical-align: top; }
    </style>

    <main>
        
        <h1>Facility and Pharmacy Finder</h1>

        <p><strong>WebStrar deployment URL:</strong><p><strong>WebStrar deployment URL:</strong>
   <a href="<%= Request.Url.AbsoluteUri %>"><%= Request.Url.AbsoluteUri %></a></p></p>

        <h2>About</h2>
        <p>
            This application helps a user find nearby healthcare facilities and pharmacies.
            It has two local components and one Web service:
        </p>
        <ul>
            <li><strong>Global.asax</strong> loads a list of facilities when the application starts.</li>
            <li><strong>Facility Search</strong> (user control) lets a user search that list by city or ZIP code.</li>
            <li><strong>Pharmacy Search</strong> (Web service) finds the nearest pharmacy, clinic, hospital, or doctor's office to a ZIP code.</li>
        </ul>
        <h2>Access</h2>
        <p>
            The Member page is for registered users, and the Staff page is for administrators.
            If you are not logged in, you will be sent to the Login page first.
        </p>
        <asp:Button ID="btnMember" runat="server" Text="Member page" PostBackUrl="~/Member.aspx" CssClass="btn btn-primary" />
        <asp:Button ID="btnStaff" runat="server" Text="Staff page" PostBackUrl="~/Staff.aspx" CssClass="btn btn-secondary" />
        <p><strong>Usage:</strong> every component has a TryIt section further down this page.
         </p>

        <p><strong>Testing</strong></p>
        <ol>
            <li>Check the "Facilities loaded" message under TryIt 1. It should report 5 facilities.</li>
            <li>In TryIt 2, search these inputs and compare with the expected results:
                <ul>
                    <li><code>Tempe</code> returns 2 facilities</li>
                    <li><code>Mesa</code> returns 2 facilities</li>
                    <li><code>Phoenix</code> returns 1 facility</li>
                    <li><code>85004</code> returns 1 facility</li>
                    <li><code>xyz</code> returns 0 facilities</li>
                </ul>
            </li>
            <li>In TryIt 3, enter a ZIP code, and pick a type. Results are live service, locations may vary.
                <ul>
                    <li><code>85281</code> with <code>pharmacy</code> returns an address, name, city, etc. </li>
                    <li><code>85281</code> with <code>hospital</code> returns an address, name, city, etc.</li>
                    <li><code>1234</code> with any type returns "Error: zipcode must be 5 digits."</li>
                </ul>
            </li>
        </ol>

        <h2>Service Directory</h2>
        <table class="table table-bordered dir">
            <tr>
                <th>Provider</th>
                <th>Component type</th>
                <th>Operation</th>
                <th>Parameters (type)</th>
                <th>Return type</th>
                <th>Description</th>
                <th>TryIt</th>
            </tr>
            <tr>
                <td>Daniel Andesron</td>
                <td>Global.asax</td>
                <td>Application_Start</td>
                <td>none</td>
                <td>none (stores list in Application state)</td>
                <td>Loads the facility list once when the site starts so all visitors share it.</td>
                <td><a href="#tryit1">TryIt 1</a></td>
            </tr>
            <tr>
                <td>Daniel Anderson</td>
                <td>User control (FacilitySearch.ascx)</td>
                <td>Search facilities</td>
                <td>query (string): city name or ZIP code</td>
                <td>List of facilities (name, type, address, city, ZIP)</td>
                <td>Filters the cached facility list by city or ZIP code.</td>
                <td><a href="#tryit2">TryIt 2</a></td>
            </tr>
            <tr>
                <td>Daniel ANderson</td>
                <td>Web service (WCF/SOAP, PharmacyFinder)</td>
                <td>FindNearestPharmacy</td>
                <td>zipcode (string): 5-digit U.S. ZIP code; type (string): pharmacy, clinic, hospital, or doctor</td>
                <td>string: "name, address (x.x miles away)" or an error message</td>
                <td>Finds the nearest place of the chosen type to a ZIP code. Uses zippopotam.us to convert the ZIP to latitude/longitude, OpenStreetMap Nominatim to list nearby places, and the Haversine formula to pick the nearest. Deployed at: <%= new Uri(Request.Url, "../Page9/PharmacyFinder.svc").AbsoluteUri %></td>
                <td><a href="#tryit3">TryIt 3</a></td>
            </tr>
        </table>

        <h2 id="tryit1">TryIt 1: Global.asax facility initialization</h2>
        <div class="tryit">
            <asp:Label ID="lblFacilityCount" runat="server" />
        </div>

        <h2 id="tryit2">TryIt 2: Facility search (user control)</h2>
        <div class="tryit">
            <uc:FacilitySearch ID="ucFacilitySearch" runat="server" />
        </div>

        <h2 id="tryit3">TryIt 3: Pharmacy search (Web service)</h2>
        <div class="tryit">
            <asp:Label ID="lblPharmacyZip" runat="server" Text="ZIP code: " />
            <asp:TextBox ID="txtPharmacyZip" runat="server" MaxLength="5" />
            <asp:Label ID="lblPharmacyType" runat="server" Text="Type: " />
            <asp:DropDownList ID="ddlPharmacyType" runat="server">
                <asp:ListItem Text="Pharmacy" Value="pharmacy" />
                <asp:ListItem Text="Clinic" Value="clinic" />
                <asp:ListItem Text="Hospital" Value="hospital" />
                <asp:ListItem Text="Doctor" Value="doctor" />
            </asp:DropDownList>
            <asp:Button ID="btnPharmacy" runat="server" Text="Find nearest" OnClick="btnPharmacy_Click" />
            <br />
            <asp:Label ID="lblPharmacyResult" runat="server" />
        </div>
    </main>

</asp:Content>
