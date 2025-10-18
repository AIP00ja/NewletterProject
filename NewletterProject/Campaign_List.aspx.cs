using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace NewletterProject
{
    public partial class Campaign_List : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
                BindStatusDropDown();
            }

        }
        private void BindGrid(string selectedStatus = "")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT SendID, CampaignName, Status, CreatedDate FROM SendTemplatee";
                if (!string.IsNullOrEmpty(selectedStatus))
                {
                    query += " WHERE Status = @Status";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(selectedStatus))
                    {
                        cmd.Parameters.AddWithValue("@Status", selectedStatus);
                    }

                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvcamp.DataSource = dt;
                    gvcamp.DataBind();
                }
            }
        }

        private void BindStatusDropDown()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT DISTINCT Status FROM SendTemplatee";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlStatusFilter.Items.Clear();
                    ddlStatusFilter.Items.Add(new ListItem("Select Status", ""));

                    while (reader.Read())
                    {
                        ddlStatusFilter.Items.Add(new ListItem(reader["Status"].ToString(), reader["Status"].ToString()));
                    }
                }
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedStatus = ddlStatusFilter.SelectedValue;
            BindGrid(string.IsNullOrEmpty(selectedStatus) || selectedStatus == "Select Status" ? "" : selectedStatus);
        }

        protected void gvcamp_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SendCampaign")
            {
                int sendID = Convert.ToInt32(e.CommandArgument);
                try
                {
                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        string query = "SELECT Layout, SenderEmail, RecipientDetails, TicketID FROM SendTemplatee WHERE SendID = @SendID";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@SendID", sendID);
                            con.Open();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int layoutID = Convert.ToInt32(reader["Layout"]);
                                    string senderEmail = reader["SenderEmail"].ToString();
                                    string recipientDetails = reader["RecipientDetails"].ToString();
                                    int ticketID = Convert.ToInt32(reader["TicketID"]);

                                    GetEmailTemplate(layoutID, out string emailSubject, out string emailBody);
                                    // Convert recipientDetails JSON into Employee ID - Ticket ID Mapping
                                    Dictionary<string, string> recipients = JsonConvert.DeserializeObject<Dictionary<string, string>>(recipientDetails);
                                    List<int> employeeIDs = recipients.Keys.Select(int.Parse).ToList();

                                    bool isEmailSent = SendEmails(employeeIDs, emailSubject, emailBody, ticketID, recipients);

                                    // Update campaign status
                                    string newStatus = isEmailSent ? "Completed" : "Failed";
                                    UpdateCampaignStatus(sendID, newStatus, isEmailSent ? 0 : 1);

                                    lblmsg.Text = isEmailSent ? "Campaign sent successfully!" : "Failed to send campaign.";
                                    lblmsg.CssClass = isEmailSent ? "text-success" : "text-danger";

                                    BindGrid();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblmsg.Text = $"Error: {ex.Message}";
                    lblmsg.CssClass = "text-danger";
                }
            }
            else if (e.CommandName == "ViewCampaign")
            {
                Response.Redirect($"~/EmployeesStatus.aspx?SendID={e.CommandArgument}");
            }
        }
        private bool SendEmails(List<int> employeeIDs, string subject, string body, int ticketId, Dictionary<string, string> recipients)
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential("taskt4638@gmail.com", "kzex tzoj hnsm acuk"),
                    EnableSsl = true
                };
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    string query = "SELECT EMP_ID, EMP_EMAILID FROM EMPLOYEE WHERE EMP_ID IN (" + string.Join(",", employeeIDs) + ")";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int empID = Convert.ToInt32(reader["EMP_ID"]);
                                string email = reader["EMP_EMAILID"].ToString();

                                if (recipients.ContainsKey(empID.ToString()))
                                {
                                    string empTicketID = recipients[empID.ToString()];

                                    MailMessage mail = new MailMessage
                                    {
                                        From = new MailAddress("taskt4638@gmail.com"),
                                        Subject = $"Your Campaign Ticket ID {ticketId} - {empTicketID} - {subject}",
                                        Body = $@"
                                            <p>Dear Employee,</p>
                                            <p>Your campaign ticket ID is: <b>{ticketId}</b></p>
                                            <p>Your unique employee ticket ID is: <b>{empTicketID}</b></p>
                                            <p>{body}</p>",
                                        IsBodyHtml = true
                                    };
                                    mail.To.Add(email);
                                    client.Send(mail);
                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                lblmsg.Text = $"Email Sending Error: {ex.Message}";
                lblmsg.CssClass = "text-danger";
                return false;
            }
        }

        private void UpdateCampaignStatus(int sendID, string status, int isDraft)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE SendTemplatee SET Status = @Status, IsDraft = @IsDraft WHERE SendID = @SendID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@IsDraft", isDraft);
                    cmd.Parameters.AddWithValue("@SendID", sendID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void GetEmailTemplate(int layoutID, out string subject, out string body)
        {
            subject = "";
            body = "";
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT EmailTitle, ContentHTML FROM Templates WHERE TemplateID = @TemplateID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@TemplateID", layoutID);
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            subject = reader["EmailTitle"].ToString();
                            body = reader["ContentHTML"].ToString();
                        }
                    }
                }
            }
        }

        //protected void btnclear_Click(object sender, EventArgs e)
        //{
        //    ddlStatusFilter.ClearSelection();
        //    BindGrid();
        //}
    }
}
