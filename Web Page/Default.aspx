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

        <p><strong>Deployed Web services:</strong></p>
        <ul>
            <li>Pharmacy Finder: <a href="<%= new Uri(Request.Url, "../Page9/PharmacyFinder.svc").AbsoluteUri %>"><%= new Uri(Request.Url, "../Page9/PharmacyFinder.svc").AbsoluteUri %></a></li>
            <li>Patient Profile: <a href="<%= new Uri(Request.Url, "../Page7/PatientProfileService.asmx").AbsoluteUri %>"><%= new Uri(Request.Url, "../Page7/PatientProfileService.asmx").AbsoluteUri %></a></li>
            <li>Facility Reviews: <a href="<%= new Uri(Request.Url, "../Page10/review_service.svc").AbsoluteUri %>"><%= new Uri(Request.Url, "../Page10/review_service.svc").AbsoluteUri %></a></li>
        </ul>

        <h2>About</h2>
        <p>
            This application helps a user find nearby healthcare facilities and pharmacies,
            manage a patient profile, and review facilities. It is made of these components:
        </p>
        <ul>
            <li><strong>Global.asax</strong> loads a list of facilities when the application starts.</li>
            <li><strong>Facility Search</strong> (user control) lets a user search that list by city or ZIP code.</li>
            <li><strong>Pharmacy Search</strong> (Web service) finds the nearest pharmacy, clinic, hospital, or doctor's office to a ZIP code.</li>
            <li><strong>Staff page</strong> lets administrators add and remove facilities, saved to Facilities.xml.</li>
            <li><strong>Patient Profile</strong> (Web service) creates, retrieves, and updates patient profiles stored in XML.</li>
            <li><strong>Password Security</strong> (DLL) hashes passwords before they are stored in Member.xml and Staff.xml.</li>
            <li><strong>Login</strong> (user control) is a reusable login form that checks credentials with the Password Security DLL.</li>
            <li><strong>Sign up</strong> creates a member account, protected by an image captcha.</li>
            <li><strong>Facility Reviews</strong> (Web service, rating form user control, session state, and cookie) lets members rate facilities. Reviews are stored in Reviews.xml.</li>
        </ul>
        <h2>Access</h2>
        <p>
            The Member page is for registered users, and the Staff page is for administrators.
            If you are not logged in, you will be sent to the Login page first.
        </p>
        <asp:Label ID="lblDenied" runat="server" ForeColor="Red" Visible="false"
            Text="You do not have staff access. Log in with a staff account to use the Staff page." />
        <p><strong>How to sign up:</strong> click <em>Sign up</em> in the top bar, or <em>Create an account</em> on the Login page.
            Enter a username and password, type the code shown in the captcha image, and click <em>Register</em>.
            Then log in with the new account to reach the Member page.</p>
        <p><strong>Staff test account:</strong> username <code>TA</code>, password <code>Cse445!</code></p>
        <asp:Button ID="btnMember" runat="server" Text="Member page" PostBackUrl="~/Member.aspx" CssClass="btn btn-primary" />
        <asp:Button ID="btnStaff" runat="server" Text="Staff page" PostBackUrl="~/Staff.aspx" CssClass="btn btn-secondary" />
        <p><strong>Usage:</strong> every component has a TryIt, either further down this page or on the page linked in the Service Directory.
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
            <li>Facility reviews (TryIt 4 to 7): open the <a href="review_tryit.aspx">Facility Reviews TryIt page</a> and follow the test cases listed at the top of that page.</li>
            <li>Staff page (TryIt 8). Click <em>Staff page</em> and log in as <code>TA</code> / <code>Cse445!</code>.
                <ul>
                    <li>A wrong password, for example <code>TA</code> / <code>wrong</code>, shows "Invalid username or password."</li>
                    <li>Add a facility: <code>Test Clinic</code>, Clinic, <code>1 Test St</code>, <code>Tempe</code>, <code>85281</code>.
                        It appears in the list. Back on this page, TryIt 1 reports 6 facilities and TryIt 2 returns 3 for <code>Tempe</code>.</li>
                    <li>Add the same facility again. The page shows "A facility with that name and ZIP code already exists."</li>
                    <li>A ZIP code such as <code>123</code> shows "ZIP must be 5 digits."</li>
                    <li>Click <em>Remove</em> next to Test Clinic. The counts return to 5 and 2.</li>
                    <li>Each facility has a permanent ID shown in the list. Test Clinic gets ID 6. Add it again after removing it and it gets ID 7, because IDs are never reused. The other facilities keep their IDs, so their reviews on the Member page stay with the right facility.</li>
                    <li>A logged-in member who is not on the staff list is sent back to this page with a "no staff access" message.</li>
                </ul>
                The counts in steps 1 and 2 assume the default facility list. Staff changes are saved, so they change these counts.
            </li>
            <li>In TryIt 9 (Password Hash DLL):
                <ul>
                    <li>HashPassword: enter <code>Test123!</code>. It returns a Base64 SHA-256 hash.</li>
                    <li>VerifyPassword: enter <code>Test123!</code> and the hash from HashPassword. It returns "Password matches!"; any other password returns "Password does not match."</li>
                </ul>
            </li>
            <li>In TryIt 10 (Patient Profile service): CreateProfile returns a patient ID. Paste that ID into GetProfile to see the profile, or into UpdateProfile to change it.</li>
            <li>Sign up and login (TryIt 11):
                <ul>
                    <li>Click <em>Sign up</em>. A wrong captcha code shows "Captcha code is incorrect, try the new code." Mismatched passwords show "Passwords do not match".</li>
                    <li>Sign up with a new username, a matching password, and the correct code. You are sent to the Login page.</li>
                    <li>Signing up again with the same username shows "That username is already in use."</li>
                    <li>Log in with the new account. The Member page shows the patient profile form and the facility review section.</li>
                    <li>Enter a name, email, and ZIP code and click <em>Save Profile</em>. Reload the Member page and the profile is still there.</li>
                    <li>A wrong password shows "Invalid username or password."</li>
                </ul>
            </li>
        </ol>

        <h2>Service Directory (Application and Components Summary Table)</h2>
        <p><strong>Percentage of overall contribution:</strong>
            Daniel Anderson: 33.33%, Trevor DeMay: 33.33%, Nathan Gentala: 33.33%</p>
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
                <td>Nathan Gentala</td>
                <td>Web service (WCF/SOAP, review_service.svc)</td>
                <td>add_review</td>
                <td>facility_id (int): the facility's permanent ID in Facilities.xml (shown on the Staff page); user_name (string); rating (int): 1-10; comment (string): max 500 chars</td>
                <td>string: "Review saved" or the reason it was rejected</td>
                <td>Validates a review and stores it in Reviews.xml on the server (XML permanent storage). Used by the rating form on the Member page. Deployed at: <%= new Uri(Request.Url, "../Page10/review_service.svc").AbsoluteUri %></td>
                <td><a href="review_tryit.aspx#tryit_service">TryIt 4</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>Web service (WCF/SOAP, review_service.svc)</td>
                <td>get_reviews</td>
                <td>facility_id (int)</td>
                <td>string[]: one line per review, "user | rating/10 | comment | date"</td>
                <td>Reads every review of a facility from Reviews.xml. Listed under the selected facility on the Member page.</td>
                <td><a href="review_tryit.aspx#tryit_service">TryIt 4</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>Web service (WCF/SOAP, review_service.svc)</td>
                <td>get_average_rating</td>
                <td>facility_id (int)</td>
                <td>double: average rounded to 2 decimals, 0 when there are no reviews</td>
                <td>Average rating of a facility. Shown on the Member page and after a review is submitted.</td>
                <td><a href="review_tryit.aspx#tryit_service">TryIt 4</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>User control (rating_form.ascx)</td>
                <td>Submit review</td>
                <td>facility id (int); rating (int): 1-10 dropdown; comment (string)</td>
                <td>string message shown in the control</td>
                <td>Reusable review form. Restores an unsubmitted draft from session state and submits through add_review under the logged in member's name. Used on the Member page.</td>
                <td><a href="review_tryit.aspx#tryit_control">TryIt 5</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>Session state (session_helper.cs)</td>
                <td>get/set user_name, selected_facility_id, draft_rating, draft_comment</td>
                <td>string values</td>
                <td>string values</td>
                <td>Keeps the member name, the selected facility and the draft review for the browser session. The draft is saved on every postback, so a half written review survives page changes.</td>
                <td><a href="review_tryit.aspx#tryit_session">TryIt 6</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>Cookie (cookie_helper.cs)</td>
                <td>get/set/clear last_facility_id</td>
                <td>facility_id (string)</td>
                <td>string: stored facility id, empty when there is no cookie</td>
                <td>Remembers the last facility a member viewed for 30 days. The Member page review section opens on that facility on the next visit, even after the session ends.</td>
                <td><a href="review_tryit.aspx#tryit_cookie">TryIt 7</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>Member page section (member_reviews.ascx) + XML file (Reviews.xml)</td>
                <td>Facility reviews</td>
                <td>facility picked from Facilities.xml</td>
                <td>none (page section)</td>
                <td>Review section on the Member page: pick a facility from Facilities.xml, see its reviews and average, and leave a review. Ties together the service, rating form, session state and cookie.</td>
                <td><a href="Member.aspx">Member page</a> (log in first)</td>
            </tr>
            <tr>
                <td>Daniel Anderson</td>
                <td>ASPX page (Staff.aspx) with XML storage</td>
                <td>Add facility, Remove facility</td>
                <td>name, address, city (string); type (string, from a list); ZIP (string, 5 digits)</td>
                <td>Updated facility list (saved to Facilities.xml and Application state)</td>
                <td>Staff-only page that edits the facility list. Changes are written to Facilities.xml and appear right away in Facility Search. Members who are not staff are sent back to this page.</td>
                <td>TryIt 8: <a href="Staff.aspx">Staff page</a> (log in as TA)</td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>DLL function (PasswordSecurity)</td>
                <td>HashPassword</td>
                <td>password (string)</td>
                <td>string: Base64 SHA-256 hash</td>
                <td>Hashes a password locally so it is never stored or sent in clear text.</td>
                <td><a href="#tryit9">TryIt 9</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>DLL function (PasswordSecurity)</td>
                <td>VerifyPassword</td>
                <td>password (string), storedHash (string)</td>
                <td>bool</td>
                <td>Checks whether a password matches a stored hash.</td>
                <td><a href="#tryit9">TryIt 9</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Web service (ASMX/SOAP, PatientProfileService)</td>
                <td>CreateProfile</td>
                <td>name (string), email (string), zipCode (string)</td>
                <td>string: the new patient ID</td>
                <td>Creates a patient profile in Patients.xml and returns its unique ID. Deployed at: <%= new Uri(Request.Url, "../Page7/PatientProfileService.asmx").AbsoluteUri %></td>
                <td><a href="#tryit10">TryIt 10</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Web service (ASMX/SOAP, PatientProfileService)</td>
                <td>GetProfile</td>
                <td>patientId (string)</td>
                <td>PatientProfile (patientId, name, email, zipCode)</td>
                <td>Retrieves an existing patient profile by its ID.</td>
                <td><a href="#tryit10">TryIt 10</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Web service (ASMX/SOAP, PatientProfileService)</td>
                <td>UpdateProfile</td>
                <td>patientId (string), name (string), email (string), zipCode (string)</td>
                <td>bool: true if the update succeeded</td>
                <td>Updates an existing patient's information in Patients.xml.</td>
                <td><a href="#tryit10">TryIt 10</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>User control (LoginControl.ascx)</td>
                <td>Login</td>
                <td>username (string), password (string)</td>
                <td>none (logs the user in and redirects, or shows an error message)</td>
                <td>Reusable login form on Login.aspx. Checks credentials against Member.xml and Staff.xml through AccountManager and the PasswordSecurity DLL, then signs the user in with Forms authentication.</td>
                <td>TryIt 11: <a href="Login.aspx">Login page</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>Class library code (AccountManager.cs) with XML storage</td>
                <td>ValidateCredentials, GetRole, RegisterMember, GetPatientId, SetPatientId</td>
                <td>username (string), password (string), patientId (string)</td>
                <td>string role, bool, or patient ID (string)</td>
                <td>Reads and writes accounts in Member.xml and Staff.xml with hashed passwords, and links each member to a patient profile.</td>
                <td>TryIt 11: <a href="Register.aspx">Sign up</a> and <a href="Login.aspx">Login</a></td>
            </tr>
            <tr>
                <td>Trevor DeMay</td>
                <td>ASPX page (Register.aspx)</td>
                <td>Register</td>
                <td>username (string), password (string), confirm password (string), captcha code (string)</td>
                <td>none (creates the account and goes to the Login page, or shows an error message)</td>
                <td>Member sign up page. Saves the new account to Member.xml with a hashed password.</td>
                <td>TryIt 11: <a href="Register.aspx">Sign up</a></td>
            </tr>
            <tr>
                <td>Nathan Gentala</td>
                <td>HTTP handler (captcha_image.ashx) + session state</td>
                <td>Captcha image</td>
                <td>none</td>
                <td>PNG image of a random 5-character code (code kept in session state)</td>
                <td>Image verifier used on the sign up page. The typed code must match the code saved in session state.</td>
                <td>TryIt 11: <a href="Register.aspx">Sign up</a></td>
            </tr>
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

        <p>TryIt 4 to 7 (Facility Reviews) are on the <a href="review_tryit.aspx">Facility Reviews TryIt page</a>.
           TryIt 8 is the <a href="Staff.aspx">Staff page</a>. TryIt 11 is the <a href="Register.aspx">Sign up</a> and <a href="Login.aspx">Login</a> pages.</p>

        <hr />

        <h2 id="tryit9">TryIt 9: Password Hash DLL</h2>
        <div class="tryit">
            <h3>Hash Password</h3>
            <p>Enter a password to generate a SHA-256 hash.</p>

            <asp:Label runat="server" Text="Password: " />
            <asp:TextBox runat="server" ID="txtPassword" TextMode="Password" />
            <asp:Button runat="server" ID="btnHash" Text="Hash Password" OnClick="btnHash_Click" />
            <br /><br />
            <asp:Label runat="server" ID="lblHashResult" />
        </div>
        <div class="tryit">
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

        <h2 id="tryit10">TryIt 10: Patient Profile Web Service</h2>
        <div class="tryit">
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
