using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace CSE445_Proj_5_WebPage
{
    /// <summary>
    /// One healthcare facility (hospital, clinic, urgent care, etc.).
    /// </summary>
    public class Facility
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
    }

    /// <summary>
    /// Loads and searches the facility list. Used by Global.asax (load at startup)
    /// and by the FacilitySearch user control (search).
    /// </summary>
    public static class FacilityData
    {
        /// <summary>
        /// Builds the facility list. Reads App_Data/Facilities.xml if it exists;
        /// otherwise falls back to a small hardcoded list so the app still works.
        /// </summary>
        /// <param name="xmlPath">Full path to Facilities.xml</param>
        /// <returns>List of facilities (never null)</returns>
        public static List<Facility> Load(string xmlPath)
        {
            var list = new List<Facility>();

            if (!string.IsNullOrEmpty(xmlPath) && File.Exists(xmlPath))
            {
                XDocument doc = XDocument.Load(xmlPath);
                foreach (XElement f in doc.Root.Elements("Facility"))
                {
                    list.Add(new Facility
                    {
                        Name = (string)f.Element("Name"),
                        Type = (string)f.Element("Type"),
                        Address = (string)f.Element("Address"),
                        City = (string)f.Element("City"),
                        Zip = (string)f.Element("Zip")
                    });
                }
            }

            if (list.Count == 0)
            {
                // Fallback sample data
                list.Add(new Facility { Name = "Desert Valley Medical Center", Type = "Hospital", Address = "100 Main St", City = "Tempe", Zip = "85281" });
                list.Add(new Facility { Name = "Lakeside Urgent Care", Type = "Urgent Care", Address = "220 Lake Dr", City = "Tempe", Zip = "85282" });
                list.Add(new Facility { Name = "Sunrise Family Clinic", Type = "Clinic", Address = "45 Sunrise Ave", City = "Mesa", Zip = "85201" });
                list.Add(new Facility { Name = "Mesa General Hospital", Type = "Hospital", Address = "900 Center Rd", City = "Mesa", Zip = "85202" });
                list.Add(new Facility { Name = "Phoenix Community Health", Type = "Clinic", Address = "12 Central Ave", City = "Phoenix", Zip = "85004" });
            }

            return list;
        }

        /// <summary>
        /// Writes the facility list to Facilities.xml (overwrites the file).
        /// Used by the Staff page when an admin adds or removes a facility.
        /// </summary>
        /// <param name="xmlPath">Full path to Facilities.xml</param>
        /// <param name="facilities">The full list to save</param>
        public static void Save(string xmlPath, List<Facility> facilities)
        {
            var doc = new XDocument(
                new XElement("Facilities",
                    facilities.Select(f => new XElement("Facility",
                        new XElement("Name", f.Name ?? ""),
                        new XElement("Type", f.Type ?? ""),
                        new XElement("Address", f.Address ?? ""),
                        new XElement("City", f.City ?? ""),
                        new XElement("Zip", f.Zip ?? "")))));
            doc.Save(xmlPath);
        }

        /// <summary>
        /// Finds facilities whose city contains the query (case-insensitive)
        /// or whose ZIP code matches it exactly.
        /// </summary>
        /// <param name="all">The full facility list</param>
        /// <param name="query">City name or ZIP code typed by the user</param>
        /// <returns>Matching facilities (empty list if none)</returns>
        public static List<Facility> Search(List<Facility> all, string query)
        {
            if (all == null || string.IsNullOrWhiteSpace(query))
                return new List<Facility>();

            string q = query.Trim();
            return all.Where(f =>
                    (f.City != null && f.City.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (f.Zip != null && f.Zip == q))
                .ToList();
        }
    }
}
