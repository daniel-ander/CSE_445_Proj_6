using System;
using System.Web.Security;

namespace CSE445_Proj_5_WebPage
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
            string role = AccountManager.ValidateCredentials(username, password);

            if (role != null)
            {
                FormsAuthentication.RedirectFromLoginPage(username, false);
            } else
            {
                lblLoginResult.Text = "Invalid username or password.";
            }
        }
    }
}