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
            // user should not access this page if they are already signed in
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        /// <summary>
        /// Checks if the data entered is valid and registers a member.
        /// </summary>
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

            // typed code must match the one captcha_image.ashx saved in session state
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

        /// <summary>
        /// Refreshes CAPTCHA image and input before page is rendered
        /// </summary>
        protected void Page_PreRender(object sender, EventArgs e)
        {
            img_captcha.ImageUrl = "~/captcha_image.ashx?t=" + DateTime.Now.Ticks;

            txt_captcha.Text = "";
        }


        /// <summary>
        /// Refreshes message txt box when a new captcha is requested.
        /// </summary>
        protected void on_new_captcha_click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        /// <summary>
        /// compares the typed code with the session one (not case sensitive).
        /// the session code is removed right away so each code only works once
        /// </summary>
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