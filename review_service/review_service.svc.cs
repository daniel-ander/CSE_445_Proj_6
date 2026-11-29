using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;

namespace review_service
{

    // facility review service
    //reviews are kept in app_data/Reviews.xml so they dont get lost on restart
    public class review_svc : i_review_service
    {
        // only one request can touch the xml file at a time
        private static readonly object file_lock = new object();


        //validation limits
        private const int min_rating = 1;
        private const int max_rating = 10;
        private const int max_comment_length = 500;



        // add_review
        //  checks the input then adds a <review> node to the xml file
        public string add_review(int facility_id, string user_name, int rating, string comment)
        {
            //validation stuff,  every fail returns a message you can read
            if (facility_id <= 0)
            {
                return "Facility id must be a positive number";
            }
            if (string.IsNullOrWhiteSpace(user_name))
            {
                return "User name is required";
            }

            if (rating < min_rating || rating > max_rating)
            {

                return "Rating must be " + min_rating + "-" + max_rating;
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                return "Comment is required";
            }
            if (comment.Length > max_comment_length)
            {
                return "Comment must be " + max_comment_length + " characters or less";
            }



            try
            {
                lock (file_lock)
                {
                    //my_var1 = whole xml doc
                    XDocument my_var1 = load_reviews();

                    // my_var2 = new review node
                    //  multiple reviews per user per facility is fine so nothing gets overwritten
                    XElement my_var2 = new XElement("review",
                        new XElement("facility_id", facility_id),
                        new XElement("user_name", user_name.Trim()),
                        new XElement("rating", rating),
                        new XElement("comment", comment.Trim()),
                        new XElement("date", DateTime.Now.ToString("yyyy-MM-dd")));

                    my_var1.Root.Add(my_var2);
                    my_var1.Save(get_xml_path());

                }

                return "Review saved";
            }
            catch (Exception my_var3)
            {
                // dont throw a soap fault at the caller just give a message back
                return "Error: could not save review (" + my_var3.Message + ")";
            }
        }




        //get_reviews
        // makes one formatted line per review for the facility
        public string[] get_reviews(int facility_id)
        {

            // my_var1 = list of lines that gets returned
            List<string> my_var1 = new List<string>();

            try
            {
                lock (file_lock)
                {
                    foreach (XElement my_var2 in find_reviews(facility_id))
                    {

                        //  line looks like: user | rating/10 | comment | date
                        string my_var3 = read_field(my_var2, "user_name")
                            + " | " + read_field(my_var2, "rating") + "/" + max_rating
                            + " | " + read_field(my_var2, "comment")
                            + " | " + read_field(my_var2, "date");
                        my_var1.Add(my_var3);
                    }
                }
            }
            catch (Exception)
            {
                //cant read the file,  return whatever we got (usually empty)
            }


            return my_var1.ToArray();
        }


        // get_average_rating
        // averages the rating of every review for the facility
        public double get_average_rating(int facility_id)
        {
            //my_var1 = sum of ratings   my_var2 = how many ratings
            double my_var1 = 0;
            int my_var2 = 0;


            try
            {
                lock (file_lock)
                {
                    foreach (XElement my_var3 in find_reviews(facility_id))
                    {
                        int my_var4;

                        // skip it if the rating isnt a number
                        if (int.TryParse(read_field(my_var3, "rating"), out my_var4))
                        {
                            my_var1 = my_var1 + my_var4;
                            my_var2 = my_var2 + 1;

                        }
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }

            //no reviews = no average
            if (my_var2 == 0)
            {
                return 0;
            }


            return Math.Round(my_var1 / my_var2, 2);

        }





        //  helpers

        // path of the xml file on whatever server is hosting this
        private static string get_xml_path()
        {
            return HostingEnvironment.MapPath("~/App_Data/Reviews.xml");
        }

        //loads the xml file, makes an empty one the first time
        private static XDocument load_reviews()
        {
            string my_var1 = get_xml_path();
            if (!File.Exists(my_var1))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(my_var1));

                XDocument my_var2 = new XDocument(new XElement("reviews"));
                my_var2.Save(my_var1);
            }


            return XDocument.Load(my_var1);
        }



        // all the <review> nodes for one facility
        private static List<XElement> find_reviews(int facility_id)
        {
            XDocument my_var1 = load_reviews();

            return my_var1.Root
                .Elements("review")
                .Where(my_var2 => read_field(my_var2, "facility_id") == facility_id.ToString())
                .ToList();
        }

        // reads a child element as text. empty string if its missing
        private static string read_field(XElement review_node, string field_name)
        {

            XElement my_var1 = review_node.Element(field_name);

            if (my_var1 == null)
            {
                return "";
            }
            return my_var1.Value;
        }


    }
}
