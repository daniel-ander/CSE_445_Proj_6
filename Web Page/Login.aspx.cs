using System;
using System.Web.Security;

namespace CSE445_Proj_5_WebPage
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Already logged-in users should not see the login page.
            if (Request.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // TODO: replace with XML helper (Member.xml / Staff.xml) and hashed password check.
            // Temporary hard-coded check so the redirect flow can be tested.
            if (txtUser.Text == "TA" && txtPass.Text == "Cse445!")
            {
                // Sends the user back to the page they originally requested (ReturnUrl).
                FormsAuthentication.RedirectFromLoginPage(txtUser.Text, false);
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}
