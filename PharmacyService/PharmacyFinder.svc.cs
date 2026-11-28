using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization; // needs a reference to System.Web.Extensions

namespace PharmacyService {
    /// <summary>
    /// Finds the nearest healthcare location by combining two public services:
    /// (1) zippopotam.us converts the zip code to latitude/longitude, and
    /// (2) OpenStreetMap Nominatim search lists matching places in a box around that point.
    /// The nearest place is chosen with the Haversine distance formula.
    /// </summary>
    public class PharmacyFinder : IPharmacyFinder {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>
        /// Finds the nearest place of the given type to the zip code.
        /// </summary>
        /// <param name="zipcode">string, a 5-digit U.S. zip code</param>
        /// <param name="type">string, one of: pharmacy, clinic, hospital, doctor</param>
        /// <returns>string: "name, address (x.x miles away)", or an error message</returns>
        public string FindNearestPharmacy(string zipcode, string type) {
            if (zipcode == null || !Regex.IsMatch(zipcode, @"^\d{5}$"))
                return "Error: zipcode must be 5 digits.";

            // Whitelist the type: it is placed inside the search URL.
            string searchWord;
            switch ((type ?? "").Trim().ToLowerInvariant()) {
                case "pharmacy": searchWord = "pharmacy"; break;
                case "clinic": searchWord = "clinic"; break;
                case "hospital": searchWord = "hospital"; break;
                case "doctor": searchWord = "doctors"; break;
                default: return "Error: type must be pharmacy, clinic, hospital, or doctor.";
            }

            try {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2

                double lat, lon;
                if (!GeocodeZip(zipcode, out lat, out lon)) return "Error: zipcode not found.";
                return SearchNearest(lat, lon, searchWord, type.Trim().ToLowerInvariant());
            } catch (Exception ex) {
                return "Error: lookup failed (" + ex.Message + ").";
            }
        }

        /// <summary>
        /// Searches OpenStreetMap Nominatim inside a box of about 10 miles around the point
        /// and returns the nearest match.
        /// </summary>
        /// <param name="lat">double, latitude of the zip code</param>
        /// <param name="lon">double, longitude of the zip code</param>
        /// <param name="searchWord">string, the search word (already whitelisted)</param>
        /// <param name="type">string, the type name shown to the user</param>
        /// <returns>string: "name, address (x.x miles away)" or a "No ... found" message</returns>
        private static string SearchNearest(double lat, double lon, string searchWord, string type) {
            double d = 0.15; // about 10 miles, in degrees
            // viewbox order is: left (lon), top (lat), right (lon), bottom (lat)
            string url = string.Format(Inv,
                "https://nominatim.openstreetmap.org/search?format=jsonv2&limit=40&bounded=1&q={0}&viewbox={1},{2},{3},{4}",
                Uri.EscapeDataString(searchWord), lon - d, lat + d, lon + d, lat - d);

            IEnumerable items = new JavaScriptSerializer().DeserializeObject(Get(url)) as IEnumerable;

            double bestMiles = double.MaxValue;
            string bestText = null;
            if (items != null) {
                foreach (object item in items) {
                    var place = item as Dictionary<string, object>;
                    if (place == null) continue;

                    double miles = HaversineMiles(lat, lon,
                        Convert.ToDouble(place["lat"], Inv), Convert.ToDouble(place["lon"], Inv));
                    if (miles < bestMiles) {
                        bestMiles = miles;
                        bestText = Convert.ToString(place["display_name"]);
                    }
                }
            }

            if (bestText == null) return "No " + type + " found near this zip code.";
            return string.Format(Inv, "{0} ({1:0.0} miles away)", bestText, bestMiles);
        }

        /// <summary>Converts a zip code to latitude/longitude using zippopotam.us. Returns false if not found.</summary>
        /// <param name="zipcode">string, a 5-digit U.S. zip code</param>
        /// <param name="lat">double, output latitude</param>
        /// <param name="lon">double, output longitude</param>
        /// <returns>bool: true if the zip code was found</returns>
        private static bool GeocodeZip(string zipcode, out double lat, out double lon) {
            lat = 0; lon = 0;
            try {
                string json = Get("https://api.zippopotam.us/us/" + zipcode);
                var root = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
                IEnumerator places = ((IEnumerable)root["places"]).GetEnumerator();
                if (!places.MoveNext()) return false;
                var place = (Dictionary<string, object>)places.Current;
                lat = double.Parse((string)place["latitude"], Inv);
                lon = double.Parse((string)place["longitude"], Inv);
                return true;
            } catch (WebException ex) {
                HttpWebResponse resp = ex.Response as HttpWebResponse;
                if (resp != null && resp.StatusCode == HttpStatusCode.NotFound)
                    return false; // 404 means the zip code does not exist
                throw;            // anything else is a real network problem
            }
        }

        /// <summary>Downloads a URL as text, sending a User-Agent header (public APIs require one).</summary>
        /// <param name="url">string, the address to download</param>
        /// <returns>string: the response body</returns>
        private static string Get(string url) {
            using (WebClient wc = new WebClient()) {
                wc.Encoding = Encoding.UTF8;
                wc.Headers[HttpRequestHeader.UserAgent] = "CareConnect-CSE445/1.0 (student project)";
                return wc.DownloadString(url);
            }
        }

        /// <summary>Great-circle distance in miles between two latitude/longitude points.</summary>
        /// <param name="lat1">double, first latitude</param>
        /// <param name="lon1">double, first longitude</param>
        /// <param name="lat2">double, second latitude</param>
        /// <param name="lon2">double, second longitude</param>
        /// <returns>double: distance in miles</returns>
        private static double HaversineMiles(double lat1, double lon1, double lat2, double lon2) {
            const double R = 3958.8; // Earth radius in miles
            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLon = (lon2 - lon1) * Math.PI / 180;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }
    }
}