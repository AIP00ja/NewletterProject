using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Net.Mail;

namespace NewletterProject
{
    public partial class ReplyEmail : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string email = Request.QueryString["Email"];
                string sendID = Request.QueryString["SendID"];
                string employeeTicketID = Request.QueryString["EmployeeTicketID"];

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sendID) || string.IsNullOrEmpty(employeeTicketID))
                {
                    lblMessage.Text = "Missing required parameters!";
                    return;
                }
                // Get TicketID and Subject from ReplyEmail table
                string ticketID, subject;
                GetTicketDetails(sendID, employeeTicketID, out ticketID, out subject);
                if (string.IsNullOrEmpty(ticketID))
                {
                    lblMessage.Text = "No valid TicketID found for this conversation!";
                    return;
                }
                ViewState["SendID"] = sendID;
                ViewState["EmployeeTicketID"] = employeeTicketID;
                ViewState["TicketID"] = ticketID;
                ViewState["Email"] = email;
                ViewState["Subject"] = subject; // Store the original subject
                // Load previous conversation
                BindEmailThread(sendID, employeeTicketID);
            }

        }
        private void BindEmailThread(string sendID, string employeeTicketID)
        {
            string query = @"
        SELECT EmailID, Sender, Subject, Body, ReceivedDate, MessageId
        FROM ReplyEmail
        WHERE SendID = @SendID AND EmployeeTicketID = @EmployeeTicketID
        ORDER BY ReceivedDate ASC";

            using (SqlConnection conn = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SendID", sendID);
                    cmd.Parameters.AddWithValue("@EmployeeTicketID", employeeTicketID);

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                dr["Body"] = Server.HtmlDecode(dr["Body"].ToString().Replace("\n", "<br />"));
                            }

                            EmailRepeater.DataSource = dt;
                            EmailRepeater.DataBind();
                        }
                        else
                        {
                            lblMessage.Text = "No previous replies found for this ticket.";
                        }
                    }
                }
            }
        }
        protected void btnSendReply_Click(object sender, EventArgs e)
        {
            string email = ViewState["Email"] as string;
            string sendID = ViewState["SendID"] as string;
            string employeeTicketID = ViewState["EmployeeTicketID"] as string;
            string ticketID = ViewState["TicketID"] as string;
            string subject = ViewState["Subject"] as string; // Use the stored subject
            string replyMessage = txtReplyMessage.Text.Trim();

            if (string.IsNullOrEmpty(replyMessage) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(sendID))
            {
                lblMessage.Text = "Reply message is required.";
                return;
            }

            string originalMessageId = GetLastMessageId(sendID, employeeTicketID);

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO ReplyEmail (SendID, EmployeeTicketID, TicketID, Sender, Subject, Body, ReceivedDate, IsRead, InReplyTo, MessageId)
                    VALUES (@SendID, @EmployeeTicketID, @TicketID, @Sender, @Subject, @Body, GETDATE(), 1, @InReplyTo, NEWID())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                cmd.Parameters.AddWithValue("@EmployeeTicketID", employeeTicketID);
                cmd.Parameters.AddWithValue("@TicketID", ticketID);
                cmd.Parameters.AddWithValue("@Sender", "taskt4638@gmail.com"); // Admin email
                cmd.Parameters.AddWithValue("@Subject", subject); // Keep the same subject
                cmd.Parameters.AddWithValue("@Body", replyMessage);
                cmd.Parameters.AddWithValue("@InReplyTo", (object)originalMessageId ?? DBNull.Value);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    lblMessage.Text = "Reply sent successfully!";
                    txtReplyMessage.Text = string.Empty;

                    BindEmailThread(sendID, employeeTicketID);
                    SendEmail(email, subject, replyMessage, originalMessageId);
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }
        private void GetTicketDetails(string sendID, string employeeTicketID, out string ticketID, out string subject)
        {
            ticketID = null;
            subject = null;
            string query = @"
                SELECT TOP 1 TicketID, Subject
                FROM ReplyEmail
                WHERE SendID = @SendID AND EmployeeTicketID = @EmployeeTicketID";

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                cmd.Parameters.AddWithValue("@EmployeeTicketID", employeeTicketID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ticketID = reader["TicketID"].ToString();
                    subject = reader["Subject"].ToString();
                }
            }
        }
        private string GetLastMessageId(string sendID, string employeeTicketID)
        {
            string messageId = null;
            string query = @"
                SELECT TOP 1 MessageId 
                FROM ReplyEmail 
                WHERE SendID = @SendID AND EmployeeTicketID = @EmployeeTicketID
                ORDER BY ReceivedDate DESC";

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                cmd.Parameters.AddWithValue("@EmployeeTicketID", employeeTicketID);

                con.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    messageId = result.ToString();
                }
            }
            return messageId;
        }
        private void SendEmail(string to, string subject, string body, string inReplyTo)
        {
            string smtpServer = "smtp.gmail.com";
            string smtpUser = "taskt4638@gmail.com";
            string smtpPassword = "kzex tzoj hnsm acuk";
            string fmbody = body.Replace("\n", "<br/>");
            int smtpPort = 587;

            using (SmtpClient client = new SmtpClient(smtpServer, smtpPort))
            {
                client.Credentials = new System.Net.NetworkCredential(smtpUser, smtpPassword);
                client.EnableSsl = true;

                MailMessage message = new MailMessage
                {
                    From = new MailAddress(smtpUser),
                    Subject = subject,
                    Body = fmbody,
                    IsBodyHtml = true
                };

                message.To.Add(to);

                if (!string.IsNullOrEmpty(inReplyTo))
                {
                    message.Headers.Add("In-Reply-To", inReplyTo);
                    message.Headers.Add("References", inReplyTo);
                }

                try
                {
                    client.Send(message);
                    lblMessage.Text = "Email sent successfully!";
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error sending email: " + ex.Message;
                }
            }
        }

    }
}