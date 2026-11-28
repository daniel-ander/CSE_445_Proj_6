using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Hosting;
using System.Web.Optimization;
using System.Web.Routing;

namespace CSE445_Proj_5_WebPage
{
    /// <summary>
    /// Application-level event handlers.
    /// </summary>
    public class Global : HttpApplication
    {
        /// <summary>
        /// Runs once when the web application starts.
        /// </summary>
        protected void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Facility initialization (TryIt 1)
            string xmlPath = HostingEnvironment.MapPath("~/App_Data/Facilities.xml");

            List<Facility> facilities = FacilityData.Load(xmlPath);

            Application["Facilities"] = facilities;
            Application["FacilitiesLoadedAt"] = DateTime.Now;
        }
    }
}
