using System;
using System.Web.Security;

namespace CSE445_Proj_5_WebPage
{
    public partial class Staff : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Authorization: Web.config already blocks anonymous users. This also blocks
            // logged-in members who are not listed in Staff.xml.
            if (AccountManager.GetRole(User.Identity.Name) != "Staff")
            {
                Response.Redirect("~/Default.aspx?denied=staff", true);
                return;
            }

            lblUser.Text = Server.HtmlEncode(User.Identity.Name);
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
