using System;
using System.Web.UI;

namespace review_app
{


    // rating form user control
    
    //  what it does


    //
    //   - shows facility id box, 1-10 rating dropdown, and a comment box
    //
    //
    //  - every postback copies whatever was typed into session state (auto save draft)
    //   - fresh page load puts the saved draft back in the boxes
    //  - submit sends the review to the review service under the session user name
    public partial class rating_form : UserControl
    {

        // lets the hosting page preset or read the facility
        //   (for when the facility finder picks one in assignment 6)
        public string facility_id
        {
            get { return txt_facility_id.Text.Trim(); }
            set { txt_facility_id.Text = value; }
        }


        // assignment 6: lets the hosting page lock the facility box
        //  (member page picks the facility from a dropdown so the box is read only there)
        public bool facility_locked
        {
            get { return txt_facility_id.ReadOnly; }
            set { txt_facility_id.ReadOnly = value; }
        }



        // name has to stay Page_Load, autoeventwireup looks for this exact name
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                // any postback on the page saves the draft, not just submit
                save_draft_to_session();

            }
            else
            {

                //first visit or reload so bring the draft back
                load_draft_from_session();
            }
        }


        // runs after all the button handlers on the page so a user name that
        // just got changed in session shows up right away
        //  name has to stay Page_PreRender, same autoeventwireup thing
        protected void Page_PreRender(object sender, EventArgs e)
        {

            lbl_user.Text = Server.HtmlEncode(session_helper.get_user_name());

        }



        //copy form fields into session state
        private void save_draft_to_session()
        {
            session_helper.set_selected_facility(txt_facility_id.Text.Trim());
            session_helper.save_draft(ddl_rating.SelectedValue, txt_comment.Text);
        }


        // copy session state back into the form fields
        private void load_draft_from_session()
        {

            // facility preset by the hosting page wins over the stored one
            if (txt_facility_id.Text == "")
            {
                txt_facility_id.Text = session_helper.get_selected_facility();
            }


            //  my_var1 = stored rating,  only used if its one of the dropdown values
            string my_var1 = session_helper.get_draft_rating();

            if (ddl_rating.Items.FindByValue(my_var1) != null)
            {


                ddl_rating.SelectedValue = my_var1;
            }

            txt_comment.Text = session_helper.get_draft_comment();
        }




        // submit button - validate what the control can then call the service
        protected void on_submit_click(object sender, EventArgs e)
        {
            // my_var1 = facility id as a number
            int my_var1;

            if (!int.TryParse(txt_facility_id.Text.Trim(), out my_var1))
            {

                lbl_status.Text = "Facility ID must be a whole number";
                return;
            }

            //my_var2 = rating. dropdown only has 1-10 so this always parses
            int my_var2 = int.Parse(ddl_rating.SelectedValue);

            try
            {

                // my_var3 = message back from the service, "Review saved" or why it got rejected
                string my_var3 = review_client.add_review(
                    my_var1,
                    session_helper.get_user_name(),
                    my_var2,
                    txt_comment.Text);


                if (my_var3 == "Review saved")
                {
                    // review is stored so the draft is done
                    session_helper.clear_draft();
                    txt_comment.Text = "";

                    //  my_var4 = new average for this facility, shown as feedback
                    double my_var4 = review_client.get_average_rating(my_var1);

                    my_var3 = my_var3 + ". Facility " + my_var1 + " average is now " + my_var4 + "/10";

                }

                lbl_status.Text = Server.HtmlEncode(my_var3);
            }
            catch (Exception my_var5)
            {
                lbl_status.Text = "Could not reach the review service: " + Server.HtmlEncode(my_var5.Message);
            }


        }


        // empties the form, hosting page calls this when it clears the session
        public void clear_form()
        {
            txt_facility_id.Text = "";
            txt_comment.Text = "";

            ddl_rating.SelectedIndex = 0;
            lbl_status.Text = "";
        }


    }
}