using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;
using Quartz;
using System.Diagnostics;


namespace NewletterProject
{
    public class EmailJob : IJob
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        private const int BatchSize = 5;
        public async Task Execute(IJobExecutionContext context)
        {
            int sendID = context.JobDetail.JobDataMap.GetInt("SendID");

            try
            {
                UpdateStatus(sendID, "Running");

                Debug.WriteLine($"[DEBUG] SendID {sendID} status updated to 'Running'");
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "SELECT TicketID, CampaignName, RecipientDetails, Layout FROM SendTemplatee WHERE SendID = @SendID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SendID", sendID);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string campaignTicketID = reader["TicketID"].ToString();
                        string campaignName = reader["CampaignName"].ToString();
                        string recipientDetailsJson = reader["RecipientDetails"].ToString();
                        int layoutID = Convert.ToInt32(reader["Layout"]);
                        Debug.WriteLine($"[DEBUG] Processing campaign: {campaignName}, Ticket ID: {campaignTicketID}");
                        string emailSubject = "", emailBody = "";
                        using (SqlConnection conn2 = new SqlConnection(cs))
                        {
                            string emailQuery = "SELECT EmailTitle, ContentHTML FROM Templates WHERE TemplateID = @TemplateID";
                            SqlCommand cmd2 = new SqlCommand(emailQuery, conn2);
                            cmd2.Parameters.AddWithValue("@TemplateID", layoutID);
                            conn2.Open();
                            SqlDataReader reader2 = cmd2.ExecuteReader();
                            if (reader2.Read())
                            {
                                emailSubject = reader2["EmailTitle"].ToString();
                                emailBody = reader2["ContentHTML"].ToString();
                            }
                        }

                        Dictionary<int, string> recipientDetails = JsonConvert.DeserializeObject<Dictionary<int, string>>(recipientDetailsJson);
                        int totalRecipients = recipientDetails.Count;
                        int sentCount = 0;

                        SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
                        {
                            Credentials = new System.Net.NetworkCredential("taskt4638@gmail.com", "kzex tzoj hnsm acuk"),
                            EnableSsl = true
                        };

                        var recipientList = recipientDetails.ToList();
                        for (int i = 0; i < recipientList.Count; i += BatchSize)
                        {

                            while (true)
                            {
                                string currentStatus = GetCampaignStatus(sendID);
                                if (currentStatus == "Canceled")
                                {
                                    Debug.WriteLine($"[DEBUG] SendID {sendID} is canceled. Stopping email job.");
                                    UpdateStatus(sendID, "Canceled");
                                    return;
                                }
                                else if (currentStatus == "Paused")
                                {
                                    Debug.WriteLine($"[DEBUG] SendID {sendID} is paused. Waiting...");
                                    while (GetCampaignStatus(sendID) == "Paused")
                                    {
                                        await Task.Delay(2000);  // Keep checking status every 2 seconds
                                    }
                                }
                                else
                                {
                                    break; // Continue processing batch if not paused
                                }
                            }

                            var batch = recipientList.Skip(i).Take(BatchSize);
                            Debug.WriteLine($"[DEBUG] Sending batch {i / BatchSize + 1}");

                            foreach (var recipient in batch)
                            {
                                // Check Status Before Sending Each Email
                                while (true)
                                {
                                    string latestStatus = GetCampaignStatus(sendID);
                                    if (latestStatus == "Canceled")
                                    {
                                        Debug.WriteLine($"[DEBUG] SendID {sendID} is canceled. Stopping email job.");
                                        UpdateStatus(sendID, "Canceled");
                                        return;
                                    }
                                    else if (latestStatus == "Paused")
                                    {
                                        Debug.WriteLine($"[DEBUG] SendID {sendID} is paused. Waiting...");
                                        while (GetCampaignStatus(sendID) == "Paused")
                                        {
                                            await Task.Delay(2000);  // Wait until resumed
                                        }
                                    }
                                    else
                                    {
                                        break; // Continue sending if not paused
                                    }
                                }

                                // Send the Email
                                string email = GetEmailByEmployeeId(recipient.Key);
                                Debug.WriteLine($"sendin email{email}");
                                string employeeTicketID = recipient.Value;
                                if (!string.IsNullOrEmpty(email))
                                {
                                    MailMessage mail = new MailMessage
                                    {
                                        From = new MailAddress("taskt4638@gmail.com"),
                                        Subject = $"Your Campaign Ticket ID {campaignTicketID} - {employeeTicketID} - {campaignName}",
                                        Body = $"Hello, your campaign ticket ID is {campaignTicketID}. {emailBody}",
                                        IsBodyHtml = true
                                    };
                                    mail.To.Add(email);
                                    await client.SendMailAsync(mail);

                                    sentCount++;
                                    UpdateProgress(sendID, sentCount, totalRecipients);
                                }
                            }

                            // Pause-Friendly Delay Between Batches
                            Debug.WriteLine($"[DEBUG] Waiting 2 minutes before next batch...");
                            for (int j = 0; j < 120; j++) // 120 seconds check every second
                            {
                                string delayStatus = GetCampaignStatus(sendID);
                                if (delayStatus == "Canceled")
                                {
                                    Debug.WriteLine($"[DEBUG] SendID {sendID} is canceled. Stopping email job.");
                                    UpdateStatus(sendID, "Canceled");
                                    return;
                                }
                                else if (delayStatus == "Paused")
                                {
                                    Debug.WriteLine($"[DEBUG] SendID {sendID} is paused. Waiting...");
                                    while (GetCampaignStatus(sendID) == "Paused")
                                    {
                                        await Task.Delay(2000);  // Check status every 2 sec
                                    }
                                }
                                await Task.Delay(1000);
                            }
                        }
                    }
                }
                UpdateStatus(sendID, "Completed");
                Debug.WriteLine($"[DEBUG] SendID {sendID} status updated to 'Completed'");
            }
            catch (Exception ex)
            {
                if (sendID > 0)
                {
                    UpdateStatus(sendID, "Failed");
                }
                Debug.WriteLine($"[ERROR] Email job failed: {ex.Message}");
                throw new JobExecutionException($"EmailJob Error: {ex.Message}");
            }
        }
        private string GetCampaignStatus(int sendID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT Status FROM SendTemplatee WHERE SendID = @SendID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                con.Open();
                return cmd.ExecuteScalar()?.ToString() ?? "Unknown";
            }
        }

        private void UpdateProgress(int sendID, int sentCount, int totalRecipients)
        {
            int progress = (int)(((double)sentCount / totalRecipients) * 100);
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE SendTemplatee SET Progress = @Progress WHERE SendID = @SendID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Progress", progress);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            Debug.WriteLine($"[DEBUG] SendID {sendID} Progress Updated: {progress}%");
            if (progress >= 100)
            {
                UpdateStatus(sendID, "Completed");
                Debug.WriteLine($"[DEBUG] SendID {sendID} Marked as Completed.");
            }
        }
        private void UpdateStatus(int sendID, string status)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE SendTemplatee SET Status = @Status WHERE SendID = @SendID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        private string GetEmailByEmployeeId(int empID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT EMP_EMAILID FROM EMPLOYEE WHERE EMP_ID = @EmpID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EmpID", empID);
                con.Open();
                return cmd.ExecuteScalar()?.ToString();
            }
        }
    }

}