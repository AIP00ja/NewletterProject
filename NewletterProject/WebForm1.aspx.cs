using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Org.BouncyCastle.Asn1.Cmp;
using System.Diagnostics;
using System.Net.Mail;

namespace NewletterProject
{
    public partial class WebForm1 : System.Web.UI.Page
    {

        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCampaigns();
            }

        }
        private void LoadCampaigns()
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT SendID, CampaignName, Status, Progress FROM SendTemplatee";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvcamp.DataSource = dt;
                gvcamp.DataBind();
            }
        }

        protected void gvcamp_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateCampaignStatus")
            {
                int sendID = Convert.ToInt32(e.CommandArgument);
                UpdateCampaignStatus(sendID);
            }
        }

        private void UpdateCampaignStatus(int sendID)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();
                string query = "UPDATE SendTemplatee SET Status = 'Scheduled', IsDraft = 0 WHERE SendID = @SendID AND Status = 'Draft'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SendID", sendID);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblmsg.Text = "Campaign scheduled successfully!";
                        lblmsg.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblmsg.Text = "Campaign already scheduled or completed.";
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }

            LoadCampaigns(); // Refresh the GridView
        }

        public string GetButtonText(string status)
        {
            if (status == "Draft") return "Send";
            if (status == "Scheduled") return "Resend";
            if (status == "Completed") return "Completed";
            return "Send";
        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            LoadCampaigns(); // Update progress bar dynamically
        }
    }
}