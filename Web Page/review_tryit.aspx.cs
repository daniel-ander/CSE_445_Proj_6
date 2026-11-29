using System;
using System.Web.UI;

namespace review_app
{

    // Code behind for the review TryIt page (was Default.aspx in assignment 5).
    // Holds the TryIt handlers for the review service, session state and the cookie.
    // The rating form user control handles its own Submit button.
    public partial class review_tryit : Page
    {

        // Name must stay Page_Load, AutoEventWireup looks for exactly this name.
        protected void Page_Load(object sender, EventArgs e)
        {
            // nothing to set up, the handlers below do the work
        }


        // Runs after all button handlers, so the table shows the newest session values.
        // Name must stay Page_PreRender for the same AutoEventWireup reason.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            lbl_session_user.Text = Server.HtmlEncode(session_helper.get_user_name());
            lbl_session_facility.Text = Server.HtmlEncode(session_helper.get_selected_facility());
            lbl_session_draft_rating.Text = Server.HtmlEncode(session_helper.get_draft_rating());
            lbl_session_draft_comment.Text = Server.HtmlEncode(session_helper.get_draft_comment());

            // my_var1 = cookie value, "none" when there is no cookie
            string my_var1 = cookie_helper.get_last_facility();
            lbl_cookie_value.Text = my_var1 == "" ? "none" : Server.HtmlEncode(my_var1);
        }



        // ===================== TryIt 4 : web service =====================

        // Calls add_review with exactly what was typed, so the
        // service side validation messages can be seen.
        protected void on_add_review_click(object sender, EventArgs e)
        {

            // my_var1 = facility id,  my_var2 = rating
            int my_var1;
            int my_var2;

            if (!int.TryParse(txt_add_facility_id.Text.Trim(), out my_var1))
            {
                lbl_add_result.Text = "Facility ID must be a whole number";
                return;
            }

            if (!int.TryParse(txt_add_rating.Text.Trim(), out my_var2))
            {
                lbl_add_result.Text = "Rating must be a whole number";
                return;
            }


            try
            {
                // my_var3 = message returned by the service
                string my_var3 = review_client.add_review(my_var1, txt_add_user_name.Text, my_var2, txt_add_comment.Text);

                lbl_add_result.Text = Server.HtmlEncode(my_var3);
            }
            catch (Exception my_var4)
            {
                lbl_add_result.Text = "Could not reach the review service: " + Server.HtmlEncode(my_var4.Message);
            }

        }


        // Calls get_reviews and lists the returned lines.
        protected void on_get_reviews_click(object sender, EventArgs e)
        {

            lst_reviews.Items.Clear();

            int my_var1;

            if (!int.TryParse(txt_get_facility_id.Text.Trim(), out my_var1))
            {
                lbl_get_result.Text = "Facility ID must be a whole number";
                return;
            }


            try
            {
                // my_var2 = one formatted line per review
                string[] my_var2 = review_client.get_reviews(my_var1);

                foreach (string my_var3 in my_var2)
                {
                    lst_reviews.Items.Add(my_var3);
                }

                lbl_get_result.Text = my_var2.Length + " review(s) for facility " + my_var1;
            }
            catch (Exception my_var4)
            {
                lbl_get_result.Text = "Could not reach the review service: " + Server.HtmlEncode(my_var4.Message);
            }

        }


        // Calls get_average_rating and shows the number.
        protected void on_get_average_click(object sender, EventArgs e)
        {

            int my_var1;

            if (!int.TryParse(txt_avg_facility_id.Text.Trim(), out my_var1))
            {
                lbl_avg_result.Text = "Facility ID must be a whole number";
                return;
            }


            try
            {
                double my_var2 = review_client.get_average_rating(my_var1);

                lbl_avg_result.Text = my_var2 + " / 10";
            }
            catch (Exception my_var3)
            {
                lbl_avg_result.Text = "Could not reach the review service: " + Server.HtmlEncode(my_var3.Message);
            }

        }



        // ===================== TryIt 6 : session state =====================

        // Stores the typed name in session state. Assignment 6 login will set the same value.
        protected void on_set_user_click(object sender, EventArgs e)
        {
            session_helper.set_user_name(txt_user_name.Text.Trim());
        }


        // Removes everything from session state and empties the rating form with it.
        protected void on_clear_session_click(object sender, EventArgs e)
        {
            session_helper.clear_all();

            rating_form1.clear_form();
        }



        // ===================== TryIt 7 : cookie =====================

        // Writes the typed facility id into the last_facility_id cookie (30 days).
        protected void on_set_cookie_click(object sender, EventArgs e)
        {
            int my_var1;

            if (!int.TryParse(txt_cookie_facility.Text.Trim(), out my_var1) || my_var1 <= 0)
            {
                lbl_cookie_result.Text = "Facility ID must be a positive whole number";
                return;
            }

            cookie_helper.set_last_facility(my_var1.ToString());
            lbl_cookie_result.Text = "Cookie saved for 30 days";
        }


        // Deletes the cookie.
        protected void on_clear_cookie_click(object sender, EventArgs e)
        {
            cookie_helper.clear_last_facility();
            lbl_cookie_result.Text = "Cookie cleared";
        }

    }
}
