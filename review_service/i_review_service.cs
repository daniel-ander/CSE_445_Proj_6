using System.ServiceModel;

namespace review_service
{


    // service contract for the facility review service

    //  name and namespace are set on purpose so the copy of this interface
    // inside review_app makes the same soap actions
    [ServiceContract(Name = "review_service", Namespace = "http://tempuri.org/")]
    public interface i_review_service
    {
        // stores one review for a facility
        //  inputs: facility_id (int), user_name (string), rating (int 1-10), comment (string, max 500 chars)
        // output:  string message,  "Review saved" if it worked or the reason it got rejected


        [OperationContract]
        string add_review(int facility_id, string user_name, int rating, string comment);



        //returns every review stored for a facility
        // input:  facility_id (int)
        // output: string[] , each line is "user | rating/10 | comment | date"
        [OperationContract]
        string[] get_reviews(int facility_id);


        // returns the average rating for a facility
        //   input:  facility_id (int)


        // output:  double rounded to 2 decimals. 0 when the facility has no reviews
        [OperationContract]

        double get_average_rating(int facility_id);
    }

    //this is just how ive seen similar apps done.

}