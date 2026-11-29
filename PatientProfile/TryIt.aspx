<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TryIt.aspx.cs" Inherits="PatientProfile.TryIt" %>
<%@ Register Src="~/LoginControl.ascx" TagPrefix="trevor" TagName="PatientLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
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
        <hr />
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
            <h2>Login User Control</h2>
            <trevor:PatientLogin runat="server" ID="Login" />
        </div>
        <hr /><hr /><hr />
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
    </form>
</body>
</html>
