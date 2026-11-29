using PasswordSecurity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PasswordSecurity;
using CSE445_Proj_5_WebPage.PatientProfileReference;

namespace CSE445_Proj_5_WebPage {
    public partial class _Default : Page {

        /// <summary>
        /// Link to the Patient Profile TryIt page, which is hosted by the PatientProfileWeb project.
        /// Local: that project's IIS Express address. WebStrar: a sibling folder of this site.
        /// TODO: set the folder name once the profile service's WebStrar folder is decided.
        /// </summary>
        protected string ProfileTryItUrl {
            get {
                return Request.Url.IsLoopback
                    ? "https://localhost:44337/TryIt.aspx"
                    : new Uri(Request.Url, "../PatientProfile/TryIt.aspx").AbsoluteUri;
            }
        }

        /// <summary>
        /// Runs on every page load. (TryIt 1).
        /// </summary>
        protected void Page_Load(object sender, EventArgs e) {
            List<Facility> facilities = Application["Facilities"] as List<Facility>;
            object loadedAt = Application["FacilitiesLoadedAt"];

            // Staff.aspx sends non-staff users here with ?denied=staff
            lblDenied.Visible = Request.QueryString["denied"] == "staff";

            lblFacilityCount.Text = facilities == null
                ? "Facilities not loaded."
                : "Facilities loaded: " + facilities.Count + " (at " + loadedAt + ")";
        }

        /// <summary>
        /// TryIt 3: calls the PharmacyFinder Web service with the ZIP code and type
        /// the user chose, and shows the result.
        /// </summary>
        protected void btnPharmacy_Click(object sender, EventArgs e) {
            string zip = txtPharmacyZip.Text.Trim();
            string type = ddlPharmacyType.SelectedValue;

            ServiceReference1.PharmacyFinderClient client;
            if (Request.Url.IsLoopback) {
                // Local run: use the endpoint from web.config (localhost)
                client = new ServiceReference1.PharmacyFinderClient();
            } else {
                // Webstrar: the service is in Page9, default is on page 6
                var address = new EndpointAddress(new Uri(Request.Url, "../Page9/PharmacyFinder.svc"));
                client = new ServiceReference1.PharmacyFinderClient(new BasicHttpBinding(), address);
            }

            try {
                string result = client.FindNearestPharmacy(zip, type);
                client.Close();
                lblPharmacyResult.Text = Server.HtmlEncode(result);
            } catch (Exception ex) {
                client.Abort();
                lblPharmacyResult.Text = "Service error: " + Server.HtmlEncode(ex.Message);
            }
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
            catch (ArgumentException ex)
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

            if (result)
            {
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
                PatientProfileService service = new PatientProfileService();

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
                PatientProfileService service = new PatientProfileService();

                PatientProfile patient = service.GetProfile(txtGetId.Text);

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
                PatientProfileService service = new PatientProfileService();

                // tries updating the profile and returns true if it works
                bool updated = service.UpdateProfile(txtUpdateId.Text, txtUpdateName.Text, txtUpdateEmail.Text, txtUpdateZip.Text);

                if (updated)
                {
                    lblUpdateResult.Text = "Patient updated!";
                }
                else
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
