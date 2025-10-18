using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;

namespace NewletterProject
{
    public class SendDraftEmailJob: IJob
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "SELECT SendID, Layout, SenderEmail, RecipientDetails, TicketID FROM SendTemplatee WHERE Status = 'Sending'";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<int> campaignIds = new List<int>();

                        while (reader.Read())
                        {
                            int sendID = Convert.ToInt32(reader["SendID"]);
                            int layoutID = Convert.ToInt32(reader["Layout"]);
                            string senderEmail = reader["SenderEmail"].ToString();
                            string recipientDetails = reader["RecipientDetails"].ToString();
                            string ticketID = reader["TicketID"].ToString();

                            campaignIds.Add(sendID);

                            // Fetch Email Template
                            string emailSubject, emailBody;
                            GetEmailTemplate(layoutID, out emailSubject, out emailBody);

                            // Convert JSON recipient list
                            List<string> recipientEmails = GetRecipientEmailsFromDetails(recipientDetails);

                            // Send Emails
                            bool isEmailSent = SendEmails(recipientEmails, emailSubject, emailBody, ticketID, sendID);

                            // Update Status
                            UpdateCampaignStatus(sendID, isEmailSent ? "Completed" : "Failed");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Draft Email Job Error: " + ex.Message);
            }
        }

        private void UpdateCampaignStatus(int sendID, string status)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE SendTemplatee SET Status = @Status WHERE SendID = @SendID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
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
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        subject = reader["EmailTitle"].ToString();
                        body = reader["ContentHTML"].ToString();
                    }
                }
            }
        }

        private List<string> GetRecipientEmailsFromDetails(string recipientDetails)
        {
            List<string> emails = new List<string>();

            var recipients = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(recipientDetails);

            if (recipients != null && recipients.Count > 0)
            {
                var recipientIDs = recipients.Keys;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "SELECT EMP_EMAILID FROM EMPLOYEE WHERE EMP_ID IN (" +
                                   string.Join(",", recipientIDs) + ")";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            emails.Add(reader["EMP_EMAILID"].ToString());
                        }
                    }
                }
            }

            return emails;
        }

        private bool SendEmails(List<string> recipientEmails, string subject, string body, string ticketId, int sendID)
        {
            try
            {
                using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.Credentials = new System.Net.NetworkCredential("your-email@gmail.com", "your-app-password");
                    client.EnableSsl = true;

                    int totalEmails = recipientEmails.Count;
                    int sentEmails = 0;

                    foreach (string recipientEmail in recipientEmails)
                    {
                        using (MailMessage mail = new MailMessage())
                        {
                            mail.From = new MailAddress("your-email@gmail.com");
                            mail.Subject = $"Your Campaign Ticket ID {ticketId} - {subject}";
                            mail.Body = $"Dear User,\n\nYour ticket ID is: {ticketId}\n\n{body}";
                            mail.IsBodyHtml = true;
                            mail.To.Add(recipientEmail);

                            client.Send(mail);
                        }

                        sentEmails++;
                        int progress = (sentEmails * 100) / totalEmails;
                        UpdateProgress(sendID, progress);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void UpdateProgress(int sendID, int progress)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE SendTemplatee SET Progress = @Progress WHERE SendID = @SendID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Progress", progress);
                    cmd.Parameters.AddWithValue("@SendID", sendID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}