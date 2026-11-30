using CSE445_Proj_5_WebPage.PatientProfileReference;
using System;
using System.Web.Security;

namespace CSE445_Proj_5_WebPage
{
    public partial class Member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblUser.Text = User.Identity.Name;

            // ensures patient profile is only visible and loads for members and on GET requests
            pnlProfile.Visible = AccountManager.GetRole(User.Identity.Name) == "Member";
            if (Request.HttpMethod == "GET" && pnlProfile.Visible )
            {
                LoadProfile();
            }
        }

        protected void btnSignOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }

        /// <summary>
        /// loads patient profile information if the user is a member
        /// </summary>
        private void LoadProfile()
        {
            string patientId = AccountManager.GetPatientId(User.Identity.Name);

            if(string.IsNullOrWhiteSpace(patientId) )
            {
                lblMessage.Text = "This user does not have a patient profile";
                return;
            }

            try
            {
                // Use patientprofileservice to load patientprofile info
                using(PatientProfileService service = new PatientProfileService())
                {
                    PatientProfile profile = service.GetProfile(patientId);

                    if (profile == null)
                    {
                        lblMessage.Text = "Patient Profile could not be found.";
                        return;
                    } else
                    {
                        txtName.Text = profile.Name;
                        txtEmail.Text = profile.Email;
                        txtZipCode.Text = profile.ZipCode;
                    }
                }
            }
            catch
            {
                lblMessage.Text = "Loading profile failed.";
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string username = User.Identity.Name;

            // only members have access to modifying their patient profile
            if (AccountManager.GetRole(username) != "Member")
            {
                return;
            }

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string zipCode = txtZipCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(zipCode))
            {
                lblMessage.Text = "Please fill all fields.";
                return;
            }


            string patientId = AccountManager.GetPatientId(username);

            try
            {
                // use patientProfileService to save or update patient profile data
                using (PatientProfileService service = new PatientProfileService())
                {
                    // either create an account or update an existing one depending on if a matching patientId is present
                    if (string.IsNullOrWhiteSpace(patientId))
                    {
                        patientId = service.CreateProfile(name, email, zipCode);

                        if (AccountManager.SetPatientId(username, patientId))
                        {
                            lblMessage.Text = "Profile created successfully.";
                        }
                        else
                        {
                            lblMessage.Text = "Error creating profile.";
                        }
                    } else
                    {
                        bool updated = service.UpdateProfile(patientId, name, email, zipCode);

                        if (updated)
                        {
                            lblMessage.Text = "Profile updated successfully.";
                        }
                        else
                        {
                            lblMessage.Text = "Profile could not be updated.";
                        }
                    }
                }
            }
            catch
            {
                lblMessage.Text = "Something went wrong with the service.";
            }
        }
    }
}
