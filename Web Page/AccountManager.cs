using PasswordSecurity;
using System;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;

namespace CSE445_Proj_5_WebPage
{
    /// <summary>
    /// Manages member and staff xml files
    /// </summary>
    public static class AccountManager
    {
        private static readonly object fileLock = new object();

        // xml file locations
        private static string MemberPath => HostingEnvironment.MapPath("~/App_Data/Member.xml");
        private static string StaffPath => HostingEnvironment.MapPath("~/App_Data/Staff.xml");
        
        /// <summary>
        /// Retrieve an account from an xml file using its name
        /// </summary>
        private static XElement FindAccount(string path, string username)
        {
            if(!File.Exists(path))
            {
                return null;
            }

            XDocument document = XDocument.Load(path);

            // return account with matching username in given file
            return document.Root.Elements("Account")
                .FirstOrDefault(account =>
                    string.Equals(
                        (string)account.Element("Username"),
                        username,
                        StringComparison.OrdinalIgnoreCase
                    )
                );
        }

        /// <summary>
        /// Validate credentials using password hashing
        /// </summary>
        public static string ValidateCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            username = username.Trim();

            lock (fileLock)
            {
                // if user is staff, get account to verify password. Return role
                XElement staff = FindAccount(StaffPath, username);
                if (staff != null)
                {
                    if (PasswordHasher.VerifyPassword(password, (string)staff.Element("PasswordHash")))
                    {
                        return "Staff";
                    }
                    return null;
                }

                // if user is member, get account to verify password. Return role
                XElement member = FindAccount(MemberPath, username);
                if (member != null)
                {
                    if (PasswordHasher.VerifyPassword(password, (string)member.Element("PasswordHash")))
                    {
                        return "Member";
                    }
                    return null;
                }
                return null;
            }
        }

        public static string GetRole(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            lock (fileLock)
            {
                // search file paths for the user and return their role
                if (FindAccount(StaffPath, username) != null)
                {
                    return "Staff";
                }
                if (FindAccount(MemberPath, username) != null)
                {
                    return "Member";
                }

                return null;
            }
        }

        /// <summary>
        /// Registers a new member and saves their hashed password
        /// </summary>
        public static bool RegisterMember(string username, string password)
        {
            if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            username = username.Trim();

            lock (fileLock)
            {
                // Return false if username already exists
                if (FindAccount(StaffPath, username) != null || FindAccount(MemberPath, username) != null)
                {
                    return false;
                }

                // Create new member in Member.xml for the new account 
                XDocument document = XDocument.Load(MemberPath);
                XElement account = new XElement(
                    "Account",
                    new XElement("Username", username),
                    new XElement("PasswordHash", PasswordHasher.HashPassword(password))
                );

                // save changes
                document.Root.Add(account);
                document.Save(MemberPath);

                return true;
            }
        }

        /// <summary>
        /// retrieves a members patient ID
        /// </summary>
        public static string GetPatientId(string username)
        {
            lock (fileLock)
            {
                // search for account and return their PatientId.
                XElement account = FindAccount(MemberPath, username);

                if (account == null)
                {
                    return null;
                }

                return (string)account.Element("PatientId");
            }
        }

        /// <summary>
        /// sets a patient identifier to a member in member.xml
        /// </summary>
        public static bool SetPatientId(string username, string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
            {
                return false;
            }

            lock (fileLock)
            {
                // search Member.xml for matching username to ensure user exists
                XDocument document = XDocument.Load(MemberPath);
                XElement account = document.Root.Elements("Account").FirstOrDefault(ac => 
                    string.Equals((string)ac.Element("Username"), username, StringComparison.OrdinalIgnoreCase)
                );

                if (account == null)
                {
                    return false;
                }

                /// patientId needs to already be empty so we do not override an ID
                if (!string.IsNullOrWhiteSpace((string)account.Element("PatientId")))
                {
                    return false;
                }

                // add a PatientId
                account.SetElementValue("PatientId", patientId);
                document.Save(MemberPath);

                return true;
            }
        }
    }
}