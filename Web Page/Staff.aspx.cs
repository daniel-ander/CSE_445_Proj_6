using System;
using System.Web.Security;

namespace CSE445_Proj_5_WebPage
{
    public partial class Staff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO: authorization check. Confirm the signed-in user is listed in Staff.xml
            // (e.g. via the XML helper) and redirect members who are not staff.
            lblUser.Text = User.Identity.Name;
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
