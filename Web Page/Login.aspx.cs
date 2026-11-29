using System;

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
    }
}
