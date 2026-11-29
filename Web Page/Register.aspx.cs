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

            // captcha check (Nathan): typed code must match the one captcha_image.ashx saved in session
            if (!check_captcha(txt_captcha.Text))
            {
                lblMessage.Text = "Captcha code is incorrect, try the new code.";
                return;
            }

            if(!AccountManager.RegisterMember(username, password))
            {
                lblMessage.Text = "That username is already in use.";
                return;
            }

            Response.Redirect("~/Login.aspx");
        }


        // ==== captcha (Nathan) ===================>

        // runs after the click handlers, so every time the page is shown

        // the image url changes and the browser asks for a brand new code
        protected void Page_PreRender(object sender, EventArgs e)
        {
            img_captcha.ImageUrl = "~/captcha_image.ashx?t=" + DateTime.Now.Ticks;

            txt_captcha.Text = "";
        }


        // "New code" button, the PreRender above already loads a new image
        protected void on_new_captcha_click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }


        // compares the typed code with the session one (not case sensitive).

        // the session code is removed right away so each code only works once
        private bool check_captcha(string typed_code)
        {

            // my_var1 = code the image handler stored
            string my_var1 = Session[review_app.captcha_image.session_key] as string;

            Session.Remove(review_app.captcha_image.session_key);

            if (string.IsNullOrEmpty(my_var1) || string.IsNullOrWhiteSpace(typed_code))
            {


                return false;
            }

            return string.Equals(my_var1, typed_code.Trim(), StringComparison.OrdinalIgnoreCase);
        }


    }
}