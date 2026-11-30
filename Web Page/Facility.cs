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
        /// <summary>
        /// Permanent ID. Reviews point to it, so it never changes and is never reused,
        /// even when other facilities are added or removed.
        /// </summary>
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
    }

    /// <summary>
    /// Loads, saves, and searches the facility list. Used by Global.asax (load at startup),
    /// the FacilitySearch user control (search), and the Staff page (add/remove).
    /// </summary>
    public static class FacilityData
    {
        /// <summary>
        /// Builds the facility list. Reads App_Data/Facilities.xml if it exists;
        /// otherwise falls back to a small hardcoded list so the app still works.
        /// A facility without an Id gets its position in the file (1 = first), which
        /// matches the IDs reviews used before Ids were added.
        /// </summary>
        /// <param name="xmlPath">Full path to Facilities.xml</param>
        /// <returns>List of facilities (never null)</returns>
        public static List<Facility> Load(string xmlPath)
        {
            var list = new List<Facility>();

            if (!string.IsNullOrEmpty(xmlPath) && File.Exists(xmlPath))
            {
                XDocument doc = XDocument.Load(xmlPath);
                int position = 0;
                foreach (XElement f in doc.Root.Elements("Facility"))
                {
                    position++;
                    int id;
                    if (!int.TryParse((string)f.Element("Id"), out id) || id <= 0)
                    {
                        id = position;
                    }

                    list.Add(new Facility
                    {
                        Id = id,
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
                list.Add(new Facility { Id = 1, Name = "Desert Valley Medical Center", Type = "Hospital", Address = "100 Main St", City = "Tempe", Zip = "85281" });
                list.Add(new Facility { Id = 2, Name = "Lakeside Urgent Care", Type = "Urgent Care", Address = "220 Lake Dr", City = "Tempe", Zip = "85282" });
                list.Add(new Facility { Id = 3, Name = "Sunrise Family Clinic", Type = "Clinic", Address = "45 Sunrise Ave", City = "Mesa", Zip = "85201" });
                list.Add(new Facility { Id = 4, Name = "Mesa General Hospital", Type = "Hospital", Address = "900 Center Rd", City = "Mesa", Zip = "85202" });
                list.Add(new Facility { Id = 5, Name = "Phoenix Community Health", Type = "Clinic", Address = "12 Central Ave", City = "Phoenix", Zip = "85004" });
            }

            return list;
        }

        /// <summary>
        /// Returns the ID to give the next new facility. It is one more than the highest ID
        /// ever used: the larger of the nextId stored in Facilities.xml and the highest ID
        /// in the list. Removed IDs are never reused, so old reviews never move to a new facility.
        /// </summary>
        /// <param name="xmlPath">Full path to Facilities.xml</param>
        /// <param name="facilities">The current list</param>
        /// <returns>A new, unused facility ID</returns>
        public static int NextId(string xmlPath, List<Facility> facilities)
        {
            int fromList = facilities.Count == 0 ? 1 : facilities.Max(f => f.Id) + 1;
            return Math.Max(fromList, StoredNextId(xmlPath));
        }

        /// <summary>
        /// Writes the facility list to Facilities.xml (overwrites the file), including each
        /// facility's Id and the nextId counter. Used by the Staff page when an admin adds
        /// or removes a facility.
        /// </summary>
        /// <param name="xmlPath">Full path to Facilities.xml</param>
        /// <param name="facilities">The full list to save</param>
        public static void Save(string xmlPath, List<Facility> facilities)
        {
            var doc = new XDocument(
                new XElement("Facilities",
                    new XAttribute("nextId", NextId(xmlPath, facilities)),
                    facilities.Select(f => new XElement("Facility",
                        new XElement("Id", f.Id),
                        new XElement("Name", f.Name ?? ""),
                        new XElement("Type", f.Type ?? ""),
                        new XElement("Address", f.Address ?? ""),
                        new XElement("City", f.City ?? ""),
                        new XElement("Zip", f.Zip ?? "")))));
            doc.Save(xmlPath);
        }

        /// <summary>
        /// Reads the nextId attribute from Facilities.xml, or 0 if the file or attribute is missing.
        /// </summary>
        private static int StoredNextId(string xmlPath)
        {
            if (string.IsNullOrEmpty(xmlPath) || !File.Exists(xmlPath))
                return 0;

            int stored;
            XAttribute attr = XDocument.Load(xmlPath).Root.Attribute("nextId");
            return attr != null && int.TryParse(attr.Value, out stored) ? stored : 0;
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
