<%@ Page Title="Patient Profile Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PatientProfile._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <h1>Patient Profile Management</h1>

        <h2>Deployment</h2>
        <p>Patient Profile Web Service: <a href="PatientProfileService.asmx" target="_blank">View Deployed Web Service</a></p>

        <h2>About</h2>
        <p>A healthcare application for managing patient profiles. It can create, retrieve, and update patient profiles</p>
        <p>Patient information, such as name, email, and ZipCode are stored in an XML file. Each patient recieves a unique ID that can be used for profile updates or retrieval.</p>
        <p>This application also includes a <b>password hashing DLL</b> and a reusable login <b>user control</b>.</p>
    
        <h2>Service Directory</h2>
        <table class="table table-bordered table-striped">
            <thead>
                <tr>
                    <th>Provider</th>
                    <th>Component Type</th>
                    <th>Operation</th>
                    <th>Parameters</th>
                    <th>Return Type</th>
                    <th>Description</th>
                    <th>TryIt</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>Trevor DeMay</td>
                    <td>WSDL Web Service</td>
                    <td>CreateProfile</td>
                    <td>name(string)<br />email(string)<br />zipCode(string)</td>
                    <td>string</td>
                    <td>Creates a patient profile in Patients.xml and returns the unique patient ID.</td>
                    <td><a href="TryIt.aspx">TryIt Page</a></td>
                </tr>
                <tr>
                    <td>Trevor DeMay</td>
                    <td>WSDL Web Service</td>
                    <td>UpdateProfile</td>
                    <td>patientId(string)<br />name(string)<br />email(string)<br />zipCode(string)</td>
                    <td>bool</td>
                    <td>Updates an existing patient's information in Patients.xml. Returns a bool if successful.</td>
                    <td><a href="TryIt.aspx">TryIt Page</a></td>
                </tr>
                <tr>
                    <td>Trevor DeMay</td>
                    <td>WSDL Web Service</td>
                    <td>GetProfile</td>
                    <td>patientId(string)</td>
                    <td>PatientProfile(object containing patientId, name, email, and zipCode)</td>
                    <td>Retrieves an existing patient profile using its ID.</td>
                    <td><a href="TryIt.aspx">TryIt Page</a></td>
                </tr>
                <tr>
                    <td>Trevor DeMay</td>
                    <td>DLL function</td>
                    <td>HashPassword</td>
                    <td>password(string)</td>
                    <td>string</td>
                    <td>Generates a SHA-256 hash from a provided password.</td>
                    <td><a href="TryIt.aspx">TryIt Page</a></td>
                </tr>
                <tr>
                    <td>Trevor DeMay</td>
                    <td>DLL function</td>
                    <td>VerifyPassword</td>
                    <td>password(string)<br />storedHash(string)</td>
                    <td>bool</td>
                    <td>Checks whether a password matches an existing hash.</td>
                    <td><a href="TryIt.aspx">TryIt Page</a></td>
                </tr>
                <tr>
                    <td>Trevor DeMay</td>
                    <td>User Control</td>
                    <td>PatientLogin</td>
                    <td>username(string)<br />password(string)</td>
                    <td>void (Displays a result message in the User Control)</td>
                    <td>Provides a reusable login form that uses test credentials for verification<br /><strong>Test Credentials:</strong><br />Username: testPatient<br />Password: test</td>
                    <td><a href="TryIt.aspx">TryIt Page</a></td>
                </tr>
            </tbody>
        </table>

        <hr />
        <h2>Testing Instructions</h2>
        <p>All services can be tested on the TryIt page located at this <a href="TryIt.aspx">link</a>.</p>

        <h3>Patient Profile Web Service</h3>
        <h4>CreateProfile</h4>
        <p>Create Profile should be tested first as you will need an ID to test the rest</p>
        <p>Example inputs for CreateProfile:</p>
        <ul>
            <li>Name: John Smith</li>
            <li>Email: john.smith@example.com</li>
            <li>ZipCode: 12345</li>
        </ul>
        <p>This will return a unique patient ID which can be used for GetProfile and UpdateProfile. The entered info will be saved to Patients.xml</p>

        <h4>GetProfile</h4>
        <p>Enter the patient ID returned by CreateProfile</p>
        <p>This will give you the information that is saved to that patient.</p>

        <h4>UpdateProfile</h4>
        <p>Example inputs for UpdateProfile:</p>
        <ul>
            <li>ID: <em>Enter the ID retrieved from CreateProfile</em></li>
            <li>Name: John Smith</li>
            <li>Email: john.smith@example.com</li>
            <li>ZipCode: 54321</li>
        </ul>
        <p>Returns true if successful and updates the patient information in Patients.xml (You can use GetProfile with the same ID to verify results).</p>

        <hr />
        <h3>Password Hashing DLL</h3>
        <h4>HashPassword</h4>
        <p>Enter the password <em>Test123!</em> and click HashPassword</p>
        <p>This will return a Base64 encoded SHA-256 hash</p>

        <h4>VerifyPassword</h4>
        <p>Enter the password <em>Test123!</em> and the generated hash from HashPassword.</p>
        <p>This will return true if the password matches the hash and false otherwise.</p>

        <hr />
        <h3>User Login User Control</h3>
        <h4>PatientLogin</h4>
        <p>Enter the following test credentials</p>
        <ul>
            <li>Username: testPatient</li>
            <li>Password: test</li>
        </ul>
        <p>This will return "Login successful!!!" if the credentials are correct. Otherwise, it will return "Invalid username or password."</p>


    
    
    </main>

</asp:Content>
