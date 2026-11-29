using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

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
    }
}
