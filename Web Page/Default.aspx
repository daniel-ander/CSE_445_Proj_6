<%@ Page Title="Facility and Pharmacy Finder" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CSE445_Proj_5_WebPage._Default" %>
<%@ Register Src="~/FacilitySearch.ascx" TagPrefix="uc" TagName="FacilitySearch" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .tryit { background: #f7f7f7; border: 1px solid #ddd; padding: 12px; margin-top: 12px; }
        table.dir td, table.dir th { vertical-align: top; }
    </style>

    <main>
        
        <h1>Facility and Pharmacy Finder</h1>

        <p><strong>WebStrar deployment URL:</strong>
            <a href="<%= Request.Url.AbsoluteUri %>"><%= Request.Url.AbsoluteUri %></a></p>

        <p><strong>WebStar Patient Profile Web Service:</strong>
            <a href="<%= new Uri(Request.Url, "../Page7/PatientProfileService.asmx").AbsoluteUri %>">Patient Profile Web Service</a>
        </p>

        <h2>About</h2>
        <p>
            This application helps a user find nearby healthcare facilities and pharmacies,
            and manage a patient profile. It is made of these components:
        </p>
        <ul>
            <li><strong>Global.asax</strong> loads a list of facilities when the application starts.</li>
            <li><strong>Facility Search</strong> (user control) lets a user search that list by city or ZIP code.</li>
            <li><strong>Pharmacy Search</strong> (Web service) finds the nearest pharmacy, clinic, hospital, or doctor's office to a ZIP code.</li>
            <li><strong>Patient Profile</strong> (Web service) creates, retrieves, and updates patient profiles stored in XML.</li>
            <li><strong>Password Security</strong> (DLL) hashes passwords before they are stored in Member.xml and Staff.xml.</li>
            <li><strong>Patient Login</strong> (user control) is a reusable login form that checks credentials with the Password Security DLL.</li>
        </ul>
        <h2>Access</h2>
        <p>
            The Member page is for registered users, and the Staff page is for administrators.
            If you are not logged in, you will be sent to the Login page first.
        </p>
        <asp:Label ID="lblDenied" runat="server" ForeColor="Red" Visible="false"
            Text="You do not have staff access. Log in with a staff account to use the Staff page." />
        <p><strong>Staff test account:</strong> username <code>TA</code>, password <code>Cse445!</code></p>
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
            <li>Staff page (TryIt 4). Click <em>Staff page</em> and log in as <code>TA</code> / <code>Cse445!</code>.
                <ul>
                    <li>A wrong password, for example <code>TA</code> / <code>wrong</code>, shows "Invalid username or password."</li>
                    <li>Add a facility: <code>Test Clinic</code>, Clinic, <code>1 Test St</code>, <code>Tempe</code>, <code>85281</code>.
                        It appears in the list. Back on this page, TryIt 1 reports 6 facilities and TryIt 2 returns 3 for <code>Tempe</code>.</li>
                    <li>Add the same facility again. The page shows "A facility with that name and ZIP code already exists."</li>
                    <li>A ZIP code such as <code>123</code> shows "ZIP must be 5 digits."</li>
                    <li>Click <em>Remove</em> next to Test Clinic. The counts return to 5 and 2.</li>
                    <li>A logged-in member who is not on the staff list is sent back to this page with a "no staff access" message.</li>
                </ul>
                The counts in steps 1 and 2 assume the default facility list. Staff changes are saved, so they change these counts.
            </li>
            <li>On the <a href="<%= ProfileTryItUrl %>">Patient Profile TryIt page</a>:
                <ul>
                    <li>HashPassword: enter <code>Test123!</code>. It returns a Base64 SHA-256 hash.</li>
                    <li>VerifyPassword: enter <code>Test123!</code> and the hash from HashPassword. It returns true; any other password returns false.</li>
                    <li>Patient Login: <code>testPatient</code> / <code>test</code> returns "Login successful!!!". Anything else returns "Invalid username or password."</li>
                    <li>CreateProfile returns a patient ID. Paste that ID into GetProfile to see the profile, or into UpdateProfile to change it.</li>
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
                <td>Daniel Anderson</td>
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
                <td>Daniel Anderson</td>
                <td>Web service (WCF/SOAP, PharmacyFinder)</td>
                <td>FindNearestPharmacy</td>
                <td>zipcode (string): 5-digit U.S. ZIP code; type (string): pharmacy, clinic, hospital, or doctor</td>
                <td>string: "name, address (x.x miles away)" or an error message</td>
                <td>Finds the nearest place of the chosen type to a ZIP code. Uses zippopotam.us to convert the ZIP to latitude/longitude, OpenStreetMap Nominatim to list nearby places, and the Haversine formula to pick the nearest. Deployed at: <%= new Uri(Request.Url, "../Page9/PharmacyFinder.svc").AbsoluteUri %></td>
                <td><a href="#tryit3">TryIt 3</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Web service (ASMX/SOAP, PatientProfileService)</td>
                <td>CreateProfile</td>
                <td>name (string), email (string), zipCode (string)</td>
                <td>string: the new patient ID</td>
                <td>Creates a patient profile in Patients.xml and returns its unique ID.</td>
                <td><a href="<%= ProfileTryItUrl %>">Patient Profile TryIt</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Web service (ASMX/SOAP, PatientProfileService)</td>
                <td>GetProfile</td>
                <td>patientId (string)</td>
                <td>PatientProfile (patientId, name, email, zipCode)</td>
                <td>Retrieves an existing patient profile by its ID.</td>
                <td><a href="<%= ProfileTryItUrl %>">Patient Profile TryIt</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Web service (ASMX/SOAP, PatientProfileService)</td>
                <td>UpdateProfile</td>
                <td>patientId (string), name (string), email (string), zipCode (string)</td>
                <td>bool: true if the update succeeded</td>
                <td>Updates an existing patient's information in Patients.xml.</td>
                <td><a href="<%= ProfileTryItUrl %>">Patient Profile TryIt</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>DLL function (PasswordSecurity)</td>
                <td>HashPassword</td>
                <td>password (string)</td>
                <td>string: Base64 SHA-256 hash</td>
                <td>Hashes a password locally so it is never stored or sent in clear text.</td>
                <td><a href="<%= ProfileTryItUrl %>">Patient Profile TryIt</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>DLL function (PasswordSecurity)</td>
                <td>VerifyPassword</td>
                <td>password (string), storedHash (string)</td>
                <td>bool</td>
                <td>Checks whether a password matches a stored hash.</td>
                <td><a href="<%= ProfileTryItUrl %>">Patient Profile TryIt</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>User control (LoginControl.ascx)</td>
                <td>PatientLogin</td>
                <td>username (string), password (string)</td>
                <td>none (shows a result message in the control)</td>
                <td>Reusable login form that verifies credentials with the PasswordSecurity DLL. Test credentials: testPatient / test.</td>
                <td><a href="<%= ProfileTryItUrl %>">Patient Profile TryIt</a></td>
            </tr>
            <tr>
                <td>Daniel Anderson</td>
                <td>ASPX page (Staff.aspx) with XML storage</td>
                <td>Add facility, Remove facility</td>
                <td>name, address, city (string); type (string, from a list); ZIP (string, 5 digits)</td>
                <td>Updated facility list (saved to Facilities.xml and Application state)</td>
                <td>Staff-only page that edits the facility list. Changes are written to Facilities.xml and appear right away in Facility Search. Members who are not staff are sent back to this page.</td>
                <td>TryIt 4: <a href="Staff.aspx">Staff page</a> (log in as TA)</td>
            </tr>
            <%-- Nathan: facility review service and rating control rows go here. --%>
        </table>

        <hr /><hr />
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




        <hr />




        <h2>Password Hash DLL</h2>
        <div>
            <h3>Hash Password</h3>
            <p>Enter a password to generate a SHA-256 hash.</p>
    
            <asp:Label runat="server" Text="Password: " />
            <asp:TextBox runat="server" ID="txtPassword" TextMode="Password" />
            <asp:Button runat="server" ID="btnHash" Text="Hash Password" OnClick="btnHash_Click" />
            <br /><br />
            <asp:Label runat="server" ID="lblHashResult" />
        </div>
        <div>
            <h3>Verify Password</h3>
            <p>Enter a password and hash to check if they match.</p>

            <asp:Label runat="server" Text="Password: " />
            <asp:TextBox runat="server" ID="txtVerifyPassword" TextMode="Password" />
            <br /><br />
            <asp:Label runat="server" Text="Stored Hash: " />
            <asp:TextBox runat="server" ID="txtStoredHash" Width="500px" />
            <br /><br />
            <asp:Button runat="server" ID="btnVerify" Text="Verify Password" OnClick="btnVerify_Click" />

            <br /><br />
            <asp:Label runat="server" ID="lblVerifyResult" />
        </div>
        <hr /><hr />
        <div>
            <h2>Patient Profile Web Service</h2>
            <div>
                <h3>Create Profile</h3>
                <asp:TextBox runat="server" ID="txtCreateName" placeholder="Name" />
                <asp:TextBox runat="server" ID="txtCreateEmail" placeholder="Email" />
                <asp:TextBox runat="server" ID="txtCreateZip" placeholder="ZipCode" />

                <asp:Button runat="server" ID="btnCreateProfile" Text="Create Profile" OnClick="btnCreateProfile_Click" />
                <br />
                <asp:Label runat="server" ID="lblCreateResult" />
            </div>
            <div>
                <h3>Get Profile</h3>
                <asp:TextBox runat="server" ID="txtGetId" placeholder="Patient ID" />

                <asp:Button runat="server" ID="btnGetProfile" Text="Get Profile" OnClick="btnGetProfile_Click" />
                <br />
                <asp:Label runat="server" ID="lblGetResult" />
            </div>
            <div>
                <h3>Update Profile</h3>
                <asp:TextBox runat="server" ID="txtUpdateId" placeholder="ID" />
                <asp:TextBox runat="server" ID="txtUpdateName" placeholder="Name" />
                <asp:TextBox runat="server" ID="txtUpdateEmail" placeholder="Email" />
                <asp:TextBox runat="server" ID="txtUpdateZip" placeholder="ZipCode" />

                <asp:Button runat="server" ID="btnUpdateProfile" Text="Update Profile" OnClick="btnUpdateProfile_Click" />
                <br />
                <asp:Label runat="server" ID="lblUpdateResult" />
            </div>
        </div>
    </main>

</asp:Content>
