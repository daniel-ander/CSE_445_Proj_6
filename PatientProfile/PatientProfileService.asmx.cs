using System;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.IO;

namespace PatientProfile
{
    public class PatientProfile
    {
        public string PatientId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ZipCode { get; set; }
    }

    /// <summary>
    /// SOAP web service for creating, retrieving, and updating patient profiles in the Patients.xml file
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class PatientProfileService : System.Web.Services.WebService
    {
        // Prevents multiple requests from accessing the xml file at the same time
        private static readonly object FileLock = new object();

        /// <summary>
        /// Creates a new patient entry in Patients.xml and returns its ID
        /// </summary>
        [WebMethod]
        public string CreateProfile(string name, string email, string zipCode)
        {
            // All fields must have values
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(zipCode))
            {
                throw new ArgumentException("Error: All fields are required");
            }

            // gets file and a new ID for the new patient
            string filePath = Server.MapPath("~/App_Data/Patients.xml");
            string patientId = Guid.NewGuid().ToString();

            // adds patient element to xml document
            lock (FileLock)
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Error: Patients.xml not found.");
                }

                XDocument document = XDocument.Load(filePath);

                XElement patient = new XElement("Patient",
                    new XElement("PatientId", patientId),
                    new XElement("Name", name.Trim()),
                    new XElement("Email", email.Trim()),
                    new XElement("ZipCode", zipCode.Trim())
                );

                document.Root.Add(patient);

                document.Save(filePath);
            }

            return patientId;
        }

        /// <summary>
        /// Retrieves all info for a patient from Patients.xml using their ID
        /// </summary>
        [WebMethod]
        public PatientProfile GetProfile(string patientId)
        {
            // The paramater must have a valid Guid
            if (!Guid.TryParse(patientId, out Guid id))
            {
                throw new ArgumentException("Error: GetProfile needs a valid ID.");
            }

            // gets the xml file
            string filePath = Server.MapPath("~/App_Data/Patients.xml");

            // checks if the file exists and returns the patient entry with teh matching ID
            lock(FileLock)
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Error: Patients.xml not found.");
                }

                XDocument document = XDocument.Load(filePath);

                XElement patient = document.Root
                    .Elements("Patient")
                    .FirstOrDefault(p => (string)p.Element("PatientId") == id.ToString());
                
                if (patient == null)
                {
                    throw new KeyNotFoundException("Error: Patient not found.");
                }

                return new PatientProfile
                {
                    PatientId = (string)patient.Element("PatientId"),
                    Name = (string)patient.Element("Name"),
                    Email = (string)patient.Element("Email"),
                    ZipCode = (string)patient.Element("ZipCode")
                };
            }
        }

        /// <summary>
        /// Updates a patients info in Patients.xml and returns true if successful.
        /// </summary>
        [WebMethod]
        public bool UpdateProfile(string patientId, string name, string email, string zipCode)
        {
            // The paramater must have a valid Guid
            if (!Guid.TryParse(patientId, out Guid id))
            {
                throw new ArgumentException("Error: UpdateProfile needs a valid ID.");
            }

            // All fields must have values
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(zipCode))
            {
                throw new ArgumentException("Error: All fields are required");
            }

            // gets the xml file
            string filePath = Server.MapPath("~/App_Data/Patients.xml");

            // checks if the file exists and returns the patient entry with teh matching ID
            lock (FileLock)
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Error: Patients.xml not found.");
                }

                XDocument document = XDocument.Load(filePath);

                XElement patient = document.Root
                    .Elements("Patient")
                    .FirstOrDefault(p => (string)p.Element("PatientId") == id.ToString());

                if (patient == null)
                {
                    throw new KeyNotFoundException("Error: Patient not found.");
                }

                patient.Element("Name").Value = name.Trim();
                patient.Element("Email").Value = email.Trim();
                patient.Element("ZipCode").Value = zipCode.Trim();

                document.Save(filePath);
            }

            return true;
        }
    }
}
