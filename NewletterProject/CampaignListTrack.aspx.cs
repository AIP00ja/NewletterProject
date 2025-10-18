using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace NewletterProject
{
    public partial class CampaignListTrack : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCampaigns();
            }

        }
        private void BindCampaigns()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                // Updated query with JOIN to get TicketID and Subject (EmailTitle)
                string query = @"
        SELECT 
            s.SendID, 
            s.CampaignName, 
            s.CreatedDate, 
            s.TicketID, 
            t.EmailTitle AS Subject 
        FROM 
            SendTemplatee s
        LEFT JOIN 
            Templates t ON s.Layout = t.TemplateID
        WHERE 
            s.IsDraft = 0
        ORDER BY 
            s.CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        // Iterate through rows and format the Subject column
                        foreach (DataRow row in dt.Rows)
                        {
                            string ticketId = row["TicketID"].ToString();
                            string subject = row["Subject"].ToString();

                            // Format the subject as "Ticket ID #5479786786 - Campaign for Training"
                            row["Subject"] = $"Ticket ID #{ticketId} - {subject}";
                        }

                        gvDraftCampaigns.DataSource = dt;
                        gvDraftCampaigns.DataBind();
                    }
                    else
                    {
                        gvDraftCampaigns.DataSource = null;
                        gvDraftCampaigns.DataBind();
                        lblMessage.Text = "No campaigns found.";
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }
        protected void btnViewEmployees_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            string sendId = btn.CommandArgument;
            string campaignName = GetCampaignName(sendId);
            Response.Redirect($"EmailTrack.aspx?SendID={sendId}&CampaignName={HttpUtility.UrlEncode(campaignName)}");

        }
        private string GetCampaignName(string sendId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT CampaignName from SendTemplatee where SendID  = @SendID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendId);
                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "Unknown Campaigin ";

                }
                catch
                {
                    return "Unknown SendTemplatee";
                }
            }
        }

    }
}