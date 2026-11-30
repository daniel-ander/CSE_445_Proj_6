using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PasswordSecurity;

namespace PatientProfile
{
    public partial class LoginControl : System.Web.UI.UserControl
    {
        /// <summary>
        /// Reusable user control for logging in a user that tests credentials using the PasswordSecurity DLL
        /// </summary>
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // retrieves username and password from the text boxes
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblLoginResult.Text = "Username and password are required.";
                return;
            }

            // create test dummy credentials
            string testUsername = "testPatient";
            string storedHash = "n4bQgYhMfWWaL+qgxVrQFaO/TxsrC4Is0V1sFbDwCgg=";

            // if username and password match, then display a positive result
            if (username == testUsername && PasswordHasher.VerifyPassword(password, storedHash))
            {
                lblLoginResult.Text = "Login successful!!!";
            }
            else
            {
                lblLoginResult.Text = "Invalid username or password.";
            }
        }
    }
}