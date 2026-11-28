using System.ServiceModel;

namespace PharmacyService {
    /// <summary>Contract for the nearest pharmacy/clinic finder (WSDL/SOAP).</summary>
    [ServiceContract]
    public interface IPharmacyFinder {
        /// <summary>
        /// Finds the nearest pharmacy, clinic, hospital, or doctor's office to a U.S. zip code.
        /// </summary>
        /// <param name="zipcode">string, a 5-digit U.S. zip code</param>
        /// <param name="type">string, one of: pharmacy, clinic, hospital, doctor</param>
        /// <returns>string: name, address, and distance in miles, or an error message</returns>
        [OperationContract]
        string FindNearestPharmacy(string zipcode, string type);
    }
}
