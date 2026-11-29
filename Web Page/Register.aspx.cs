using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CSE445_Proj_5_WebPage
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassowrd = txtConfirmPassword.Text;

            if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Username and password are required.";
                return;
            }

            if (password != confirmPassowrd)
            {
                lblMessage.Text = "Passwords do not match";
                return;
            }

            // TODO: Nathan needs to implement captcha verification before member is registered

            if(!AccountManager.RegisterMember(username, password))
            {
                lblMessage.Text = "That username is already in use.";
                return;
            }

            Response.Redirect("~/Login.aspx");
        }
    }
}