using System;
using System.Collections.Generic;
using System.Web.UI;

namespace CSE445_Proj_5_WebPage
{
    /// <summary>
    /// Searches the facility list (loaded by Global.asax at startup) by city or ZIP.
    /// Input: text in txtQuery. Output: matching facilities in gvResults.
    /// </summary>
    public partial class FacilitySearch : UserControl
    {
        /// <summary>
        /// Handles the Search button: reads the cached facility list, filters it,
        /// and shows the results and a count.
        /// </summary>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // List cached in Application state by Global.asax -> Application_Start
            List<Facility> all = Application["Facilities"] as List<Facility>;

            if (all == null)
            {
                lblStatus.Text = "Facility list is not loaded.";
                gvResults.DataSource = null;
                gvResults.DataBind();
                return;
            }

            List<Facility> matches = FacilityData.Search(all, txtQuery.Text);

            gvResults.DataSource = matches;
            gvResults.DataBind();

            lblStatus.Text = matches.Count + " facilit" + (matches.Count == 1 ? "y" : "ies") + " found.";
        }
    }
}
