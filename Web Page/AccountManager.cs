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
                XElement staff = FindAccount(StaffPath, username);
                if (staff != null)
                {
                    if (PasswordHasher.VerifyPassword(password, (string)staff.Element("PasswordHash")))
                    {
                        return "Staff";
                    }
                    return null;
                }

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
                // no duplicate usernames
                if (FindAccount(StaffPath, username) != null || FindAccount(MemberPath, username) != null)
                {
                    return false;
                }

                XDocument document = XDocument.Load(MemberPath);

                XElement account = new XElement(
                    "Account",
                    new XElement("Username", username),
                    new XElement("PasswordHash", PasswordHasher.HashPassword(password))
                );

                document.Root.Add(account);
                document.Save(MemberPath);

                return true;
            }
        }
    }
}