using System;
using System.Web;

namespace review_app
{

    // cookie component (assignment 6)

    // remembers the last facility a member looked at on the member page.
    // unlike session state this is kept in the browser, so it is still there
    // after the session times out or the browser is closed and opened again.
    //
    //   cookie name:  last_facility_id
    //   value:        facility id (the facility's permanent <Id> in Facilities.xml)
    //   expires:      30 days after the last time it was written
    public static class cookie_helper
    {

        private const string cookie_name = "last_facility_id";
        private const int days_to_keep = 30;


        // returns the stored facility id, empty string when there is no cookie
        public static string get_last_facility()
        {
            // a cookie written earlier in this same request is not sent back by the
            // browser yet, so check what is about to go out first
            if (Array.IndexOf(HttpContext.Current.Response.Cookies.AllKeys, cookie_name) >= 0)
            {
                HttpCookie my_var2 = HttpContext.Current.Response.Cookies.Get(cookie_name);

                // an expired outgoing cookie means it was just cleared
                if (my_var2.Expires != DateTime.MinValue && my_var2.Expires < DateTime.Now)
                {
                    return "";
                }

                return my_var2.Value ?? "";
            }

            // my_var1 = cookie the browser sent with this request
            HttpCookie my_var1 = HttpContext.Current.Request.Cookies[cookie_name];

            if (my_var1 == null || my_var1.Value == null)
            {
                return "";
            }

            return my_var1.Value;
        }


        // writes (or overwrites) the cookie and pushes the expiry date out again
        public static void set_last_facility(string facility_id)
        {
            HttpCookie my_var1 = new HttpCookie(cookie_name, facility_id);

            my_var1.Expires = DateTime.Now.AddDays(days_to_keep);
            my_var1.HttpOnly = true;

            HttpContext.Current.Response.Cookies.Set(my_var1);
        }


        // deletes the cookie. browsers drop a cookie when it comes back already expired
        public static void clear_last_facility()
        {
            HttpCookie my_var1 = new HttpCookie(cookie_name, "");

            my_var1.Expires = DateTime.Now.AddDays(-1);

            HttpContext.Current.Response.Cookies.Set(my_var1);
        }

    }
}
