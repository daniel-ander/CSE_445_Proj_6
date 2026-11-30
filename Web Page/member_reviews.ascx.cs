using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using CSE445_Proj_5_WebPage;

namespace review_app
{

    // review section user control for the member page (assignment 6)

    //  what it does
    //   - fills a dropdown with the facilities Global.asax loaded from Facilities.xml
    //     (facility id = the facility's permanent <Id> in that file)
    //   - picks the starting facility from session state, then the cookie, then the first one
    //   - shows the reviews and average rating from the review service for that facility
    //   - hands the facility to rating_form so the member can leave a review
    //   - the logged in member name goes into session state so reviews are saved under it
    public partial class member_reviews : UserControl
    {

        // name has to stay Page_Load, autoeventwireup looks for this exact name
        protected void Page_Load(object sender, EventArgs e)
        {
            // reviews are saved under whoever logged in on the login page
            if (Request.IsAuthenticated)
            {
                session_helper.set_user_name(Page.User.Identity.Name);
            }

            // review section only lets you pick a facility from the list
            rating_form1.facility_locked = true;

            if (!IsPostBack)
            {
                fill_facility_list();

                // my_var1 = facility to start on
                string my_var1 = pick_start_facility();

                if (ddl_facility.Items.FindByValue(my_var1) != null)
                {
                    ddl_facility.SelectedValue = my_var1;
                }

                // runs before rating_form's own Page_Load, so the form starts on this facility
                rating_form1.facility_id = ddl_facility.SelectedValue;
                session_helper.set_selected_facility(ddl_facility.SelectedValue);
            }
        }


        // member picked a different facility
        protected void on_facility_changed(object sender, EventArgs e)
        {
            rating_form1.facility_id = ddl_facility.SelectedValue;
            session_helper.set_selected_facility(ddl_facility.SelectedValue);
        }


        // runs after all button handlers (including the rating form's submit),
        // so the list below already has a review that was just added
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (ddl_facility.SelectedValue != "")
            {
                // facility is being viewed so remember it in the cookie
                cookie_helper.set_last_facility(ddl_facility.SelectedValue);
            }

            lbl_cookie_facility.Text = Server.HtmlEncode(facility_text(cookie_helper.get_last_facility()));

            show_reviews();
        }



        //  helpers

        // one dropdown item per facility, value = the facility's permanent Id in Facilities.xml
        private void fill_facility_list()
        {
            ddl_facility.Items.Clear();

            // list cached in Application state by Global.asax
            List<Facility> my_var1 = Application["Facilities"] as List<Facility>;

            if (my_var1 == null)
            {
                return;
            }

            for (int my_var2 = 0; my_var2 < my_var1.Count; my_var2++)
            {
                // my_var3 = id shown to the service: the facility's permanent Id from Facilities.xml,
                // so reviews stay on the right facility when staff add or remove facilities
                string my_var3 = my_var1[my_var2].Id.ToString();

                ddl_facility.Items.Add(new ListItem(
                    my_var3 + " - " + my_var1[my_var2].Name + " (" + my_var1[my_var2].City + ")",
                    my_var3));
            }
        }


        // session value wins (current visit), then the cookie (earlier visit)
        private string pick_start_facility()
        {
            string my_var1 = session_helper.get_selected_facility();

            if (my_var1 != "")
            {
                return my_var1;
            }

            return cookie_helper.get_last_facility();
        }


        // turns a facility id into the text shown in the dropdown, "none" when empty
        private string facility_text(string facility_id)
        {
            ListItem my_var1 = ddl_facility.Items.FindByValue(facility_id);

            if (my_var1 == null)
            {
                return "none";
            }

            return my_var1.Text;
        }


        // asks the review service for the selected facility's reviews and average
        private void show_reviews()
        {
            lst_facility_reviews.Items.Clear();
            lbl_average.Text = "";
            lbl_review_status.Text = "";

            int my_var1;

            if (!int.TryParse(ddl_facility.SelectedValue, out my_var1))
            {
                lbl_review_status.Text = "No facilities are loaded.";
                return;
            }

            try
            {
                // my_var2 = one formatted line per review
                string[] my_var2 = review_client.get_reviews(my_var1);

                foreach (string my_var3 in my_var2)
                {
                    lst_facility_reviews.Items.Add(my_var3);
                }

                if (my_var2.Length == 0)
                {
                    lbl_average.Text = "no reviews yet";
                }
                else
                {
                    lbl_average.Text = review_client.get_average_rating(my_var1) + " / 10 (" + my_var2.Length + " review(s))";
                }
            }
            catch (Exception my_var4)
            {
                lbl_review_status.Text = "Could not reach the review service: " + Server.HtmlEncode(my_var4.Message);
            }
        }

    }
}
