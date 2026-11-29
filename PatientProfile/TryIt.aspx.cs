using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PasswordSecurity;

namespace PatientProfile
{
    /// <summary>
    /// TryIt page for testing the password hashing DLL and Patient Profile Web service
    /// </summary>
    public partial class TryIt : System.Web.UI.Page
    {
        // helper function for creating a client using current url
        private PatientServiceRef.PatientProfileService GetPatientProfileService()
        {
            return new PatientServiceRef.PatientProfileService
            {
                Url = new Uri(Request.Url, "PatientProfileService.asmx").AbsoluteUri
            };
        }

        /// <summary>
        /// Submits the HashPassword DLL function and displays the generated hash.
        /// </summary>
        protected void btnHash_Click(object sender, EventArgs e)
        {
            try
            {
                string password = txtPassword.Text;
                string hash = PasswordHasher.HashPassword(password);

                lblHashResult.Text = hash;
            }
            catch(ArgumentException ex)
            {
                lblHashResult.Text = ex.Message;
            }
        }

        /// <summary>
        /// Submits the VerifyPassword DLL function and displays if the password matchs the entered hash.
        /// </summary>
        protected void btnVerify_Click(object sender, EventArgs e)
        {
            // gets password and storedHash from text boxes.
            string password = txtVerifyPassword.Text;
            string storedHash = txtStoredHash.Text;
                
            bool result = PasswordHasher.VerifyPassword(password, storedHash);

            if (result) {
                lblVerifyResult.Text = "Password matches!";
            } 
            else
            {
                lblVerifyResult.Text = "Password does not match.";
            }
        }

        /// <summary>
        /// Submits the CreateProfile function from the webservice to create a patient. Displays the new ID
        /// </summary>
        protected void btnCreateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                var service = GetPatientProfileService();

                string id = service.CreateProfile(txtCreateName.Text, txtCreateEmail.Text, txtCreateZip.Text);

                lblCreateResult.Text = "Patient created: " + id;
            }
            catch (Exception ex)
            {
                lblCreateResult.Text = ex.Message;
            }
        }

        /// <summary>
        /// Submits the GetProfile web service function to retrieve patient info.
        /// </summary>
        protected void btnGetProfile_Click(object sender, EventArgs e)
        {
            try
            {
                var service = GetPatientProfileService();

                var patient = service.GetProfile(txtGetId.Text);

                // formats and displays the profile info
                lblGetResult.Text =
                    "ID: " + patient.PatientId + "<br />" +
                    "Name: " + patient.Name + "<br />" +
                    "Email: " + patient.Email + "<br />" +
                    "ZipCode: " + patient.ZipCode + "<br />";
                    
            }
            catch (Exception ex)
            {
                lblGetResult.Text = ex.Message;
            }
        }

        /// <summary>
        /// Submits the UpdateProfile request to the webservice to update patient info.
        /// </summary>
        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                var service = GetPatientProfileService();

                // tries updating the profile and returns true if it works
                bool updated = service.UpdateProfile(txtUpdateId.Text, txtUpdateName.Text, txtUpdateEmail.Text, txtUpdateZip.Text);

                if (updated) {
                    lblUpdateResult.Text = "Patient updated!";
                } else
                {
                    lblUpdateResult.Text = "Patient update failed";
                }
            }
            catch (Exception ex)
            {
                lblUpdateResult.Text = ex.Message;
            }
        }
    }
}