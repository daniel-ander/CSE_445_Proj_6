using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace CSE445_Proj_5_WebPage
{
    /// <summary>
    /// Staff-only page. Lets an administrator add and remove facilities in App_Data/Facilities.xml.
    /// Web.config already blocks anonymous users; this page also blocks logged-in users
    /// who are not listed in Staff.xml.
    /// </summary>
    public partial class Staff : System.Web.UI.Page
    {
        private string FacilitiesPath
        {
            get { return Server.MapPath("~/App_Data/Facilities.xml"); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Authorization: Web.config already blocks anonymous users. This also blocks
            // logged-in members who are not listed in Staff.xml.
            if (AccountManager.GetRole(User.Identity.Name) != "Staff")
            {
                Response.Redirect("~/Default.aspx?denied=staff", true);
                return;
            }

            lblUser.Text = Server.HtmlEncode(User.Identity.Name);

            if (!IsPostBack)
            {
                BindFacilities();
            }
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }

        private void BindFacilities()
        {
            gvFacilities.DataSource = Application["Facilities"] as List<Facility> ?? new List<Facility>();
            gvFacilities.DataBind();
        }

        /// <summary>
        /// Applies a change to a copy of the facility list, saves it to Facilities.xml,
        /// and replaces the shared list in Application state. The Application lock keeps
        /// two staff members from overwriting each other's changes.
        /// </summary>
        /// <param name="change">Edits the list; returns an error message, or null on success.</param>
        /// <returns>Error message, or null on success.</returns>
        private string UpdateFacilities(Func<List<Facility>, string> change)
        {
            Application.Lock();
            try
            {
                var current = Application["Facilities"] as List<Facility> ?? FacilityData.Load(FacilitiesPath);
                var updated = new List<Facility>(current);

                string error = change(updated);
                if (error != null) return error;

                FacilityData.Save(FacilitiesPath, updated);
                Application["Facilities"] = updated;
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return "Could not save Facilities.xml. Check that App_Data is writable on the server.";
            }
            catch (IOException ex)
            {
                return "Could not save Facilities.xml: " + ex.Message;
            }
            finally
            {
                Application.UnLock();
            }
        }

        protected void btnAddFacility_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var facility = new Facility
            {
                Name = txtFacName.Text.Trim(),
                Type = ddlFacType.SelectedValue,
                Address = txtFacAddress.Text.Trim(),
                City = txtFacCity.Text.Trim(),
                Zip = txtFacZip.Text.Trim()
            };

            string error = UpdateFacilities(list =>
            {
                bool duplicate = list.Any(f =>
                    string.Equals(f.Name, facility.Name, StringComparison.OrdinalIgnoreCase) && f.Zip == facility.Zip);
                if (duplicate) return "A facility with that name and ZIP code already exists.";
                // new permanent ID, never reused (reviews point to it)
                facility.Id = FacilityData.NextId(FacilitiesPath, list);
                list.Add(facility);
                return null;
            });

            if (error == null)
            {
                ShowMessage("Added " + facility.Name + " (ID " + facility.Id + ").", false);
                txtFacName.Text = txtFacAddress.Text = txtFacCity.Text = txtFacZip.Text = "";
                BindFacilities();
            }
            else
            {
                ShowMessage(error, true);
            }
        }

        protected void gvFacilities_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = (int)gvFacilities.DataKeys[e.RowIndex].Values["Id"];
            string name = (string)gvFacilities.DataKeys[e.RowIndex].Values["Name"];

            string error = UpdateFacilities(list =>
            {
                // remove by permanent ID; the other facilities keep their IDs
                int removed = list.RemoveAll(f => f.Id == id);
                return removed == 0 ? "That facility was already removed." : null;
            });

            ShowMessage(error ?? "Removed " + name + ".", error != null);
            BindFacilities();
        }

        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text = Server.HtmlEncode(text);
            lblMessage.ForeColor = isError ? Color.Red : Color.Green;
        }
    }
}
