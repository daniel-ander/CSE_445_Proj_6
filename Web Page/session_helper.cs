using System.Web;

namespace review_app
{

    // ession state component.


    // every read and write of Session for the review feature goes through here,
    // so the key names live in one place and other pages (Assignment 6) can reuse them.
    
    
    //
    
    
    // what is stored per browser session:
    //   user_name             who is writing reviews, "guest" until a login sets it
    
    //   selected_facility_id  the facility the user is currently looking at
    //   draft_rating          rating of a review that was typed but not submitted
    
    //   draft_comment         comment of a review that was typed but not submitted
    public static class session_helper
    {


        private const string user_key = "user_name";
        private const string facility_key = "selected_facility_id";

            private const string draft_rating_key = "draft_rating";
        private const string draft_comment_key = "draft_comment";




        private const string default_user = "guest";


        // Reads one session value as text, empty string when nothing is stored.
        private static string read_value(string key_name)
        {
            object my_var1 = HttpContext.Current.Session[key_name];

            if (my_var1 == null)
            {
                return "";
            }



            return my_var1.ToString();
        }


        // ----- user name -----

        // returns the stored user name, or "guest" when nobody set one yet.
        public static string get_user_name()
        {
            string my_var1 = read_value(user_key);

            if (my_var1.Trim() == "")
            {
                return default_user;
            }

            return my_var1;
        }

        public static void set_user_name(string user_name)
        {
            HttpContext.Current.Session[user_key] = user_name;
        }


        //            ----- selected facility -----

       
        
        public static string get_selected_facility()
        {



            return read_value(facility_key);
        }

        public static void set_selected_facility(string facility_id)
        {
            HttpContext.Current.Session[facility_key] = facility_id;
        }





        // ----- draft review -----

        public static void save_draft(string rating, string comment)
        {
            HttpContext.Current.Session[draft_rating_key] = rating;
            HttpContext.Current.Session[draft_comment_key] = comment;
        }

        public static string get_draft_rating()
        {
            return read_value(draft_rating_key);
        }

        public static string get_draft_comment()
        {
            return read_value(draft_comment_key);
        }

        // called after a review was submitted, the draft is no longer needed.
        public static void clear_draft()
        {



            HttpContext.Current.Session.Remove(draft_rating_key);



            HttpContext.Current.Session.Remove(draft_comment_key);
        }


        // ipes everything this component stored (used by the TryIt "Clear session" button).
        public static void clear_all()
        {
            HttpContext.Current.Session.Remove(user_key);
            HttpContext.Current.Session.Remove(facility_key);




            clear_draft();
        }

    }

}


