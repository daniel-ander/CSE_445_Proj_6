using System;
using System.Configuration;
using System.ServiceModel;
using System.Web;

namespace review_app
{

    // copy of the service contract from the review_service project.

    // name and namespace must match the service side exactly.
    [ServiceContract(Name = "review_service", Namespace = "http://tempuri.org/")]
    public interface i_review_service
    {
        [OperationContract]


        string add_review(int facility_id, string user_name, int rating, string comment);

        [OperationContract]
        string[] get_reviews(int facility_id);

        [OperationContract]
        double get_average_rating(int facility_id);

        //i decied to o it this way because rating sites ive noticed all do something like this...
    }



    // small client for the review web service.


    // pages and the rating_form user control call these three methods
    // and never deal with the wcf channel themselves.
    public static class review_client
    {

        public static string add_review(int facility_id, string user_name, int rating, string comment)
        {
            return call_service(my_var1 => my_var1.add_review(facility_id, user_name, rating, comment));
        }

        public static string[] get_reviews(int facility_id)
        {
            return call_service(my_var1 => my_var1.get_reviews(facility_id));
        }

        public static double get_average_rating(int facility_id)
        {
            return call_service(my_var1 => my_var1.get_average_rating(facility_id));
        }


        // address of the service, read from <appsettings> in web.config.

        // a value starting with http is used as is (localhost or the webstrar address).


        // anything else is treated as a path relative to the current page,
        // for example ../page1/review_service.svc, so no host name is hardcoded.
        public static string get_service_url()
        {
            string my_var1 = ConfigurationManager.AppSettings["service_url"];

            if (my_var1.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                return my_var1;
            }

            Uri my_var2 = new Uri(HttpContext.Current.Request.Url, my_var1);

            return my_var2.AbsoluteUri;
        }


        // opens a channel, runs one service call, then closes the channel.
        // my_func1 is the call to make on the channel.
        private static my_type1 call_service<my_type1>(Func<i_review_service, my_type1> my_func1)
        {

            // my_var1 = factory that builds the soap channel (basichttpbinding is the service default)
            ChannelFactory<i_review_service> my_var1 = new ChannelFactory<i_review_service>(
                new BasicHttpBinding(),
                new EndpointAddress(get_service_url()));

            try
            {
                i_review_service my_var2 = my_var1.CreateChannel();

                my_type1 my_var3 = my_func1(my_var2);

                my_var1.Close();

                return my_var3;
            }
            catch (Exception)
            {
                // a failed channel can not be closed normally
                my_var1.Abort();
                throw;
            }

        }

    }
}