using MailKit.Net.Imap;
using MailKit.Search;
using MailKit;
using MimeKit;
using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using MailKit.Security;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NewletterProject
{
    public class EmailFetcher
    {
        private readonly string _imapHost = "imap.gmail.com";
        private readonly int _imapPort = 993;
        private readonly string _email = "taskt4638@gmail.com";
        private readonly string _password = "kzex tzoj hnsm acuk"; // Use AppSettings in production
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        public void StartFetchingEmails()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        FetchAndStoreEmails();
                    }
                    catch (Exception ex)
                    {
                        // Log the error
                        Console.WriteLine($"Error fetching emails: {ex.Message}");
                    }

                    Thread.Sleep(60000); // Wait for 1 minute before next check
                }
            });
        }

        private void FetchAndStoreEmails()
        {
            using (var client = new ImapClient())
            {
                try
                {
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    client.Connect(_imapHost, _imapPort, SecureSocketOptions.SslOnConnect);
                    client.Authenticate(_email, _password);
                    client.Inbox.Open(FolderAccess.ReadWrite);

                    var uids = client.Inbox.Search(SearchQuery.NotSeen);
                    Console.WriteLine($"Total unread emails: {uids.Count}");

                    if (uids.Count == 0) return;

                    foreach (var uid in uids)
                    {
                        var message = client.Inbox.GetMessage(uid);
                        string sender = message.From.Mailboxes.FirstOrDefault()?.Address ?? "Unknown";
                        string subject = message.Subject ?? "No Subject";
                        string body = RemoveQuotedText(message.TextBody ?? message.HtmlBody ?? "No Body");
                        DateTime receivedDate = message.Date.DateTime;
                        string messageId = message.MessageId;
                        string inReplyTo = message.Headers["In-Reply-To"];

                        // Extract TicketID & EmployeeTicketID from Subject
                        string ticketID = ExtractTicketIDFromSubject(subject) ?? string.Empty;
                        string employeeTicketID = ExtractEmployeeTicketIDFromSubject(subject) ?? string.Empty;

                        Console.WriteLine($"Extracted TicketID: {ticketID}, EmployeeTicketID: {employeeTicketID}");

                        // Ensure Ticket ID is valid and check if email is already stored
                        if (!string.IsNullOrEmpty(ticketID) && !IsMessageAlreadySaved(messageId))
                        {
                            int? sendID = GetSendIDFromTicketID(ticketID, employeeTicketID);
                            Console.WriteLine($"SendID found: {sendID}");
                            // SaveEmailToDatabase(sender, subject, body, receivedDate, messageId, inReplyTo, ticketID, sendID.Value, employeeTicketID);


                            if (sendID.HasValue)
                            {
                                SaveEmailToDatabase(sender, subject, body, receivedDate, messageId, inReplyTo, ticketID, sendID.Value, employeeTicketID);
                                Console.WriteLine($"Email saved: From {sender}, Subject {subject}, TicketID {ticketID}, EmployeeTicketID {employeeTicketID}");
                            }
                            else
                            {
                                Console.WriteLine($"No matching SendID found for TicketID {ticketID} and EmployeeTicketID {employeeTicketID}. Email not saved.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Duplicate or no TicketID found for MessageId {messageId}");
                        }

                        client.Inbox.AddFlags(uid, MessageFlags.Seen, true);
                    }

                    client.Disconnect(true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private string RemoveQuotedText(string body)
        {
            if (string.IsNullOrEmpty(body)) return body;

            var lines = body.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var filteredLines = new List<string>();

            foreach (var line in lines)
            {
                if (line.TrimStart().StartsWith(">"))
                    continue;

                if (Regex.IsMatch(line, @"^On\s.+wrote:$", RegexOptions.IgnoreCase))
                    break;

                filteredLines.Add(line);
            }

            return string.Join("\n", filteredLines);
        }

        private int? GetSendIDFromTicketID(string ticketID, string employeeTicketID)
        {
            //string query = @"
            //SELECT SendID FROM dbo.SendTemplatee 
            //WHERE TicketID = @TicketID 
            //AND JSON_VALUE(RecipientDetails, '$.employeeTicketID') = @EmployeeTicketID";

            string query = @"
                        SELECT SendID 
                        FROM dbo.SendTemplatee 
                        WHERE TicketID = @TicketID 
                        AND RecipientDetails LIKE '%' + @EmployeeTicketID + '%'";




            using (var connection = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@TicketID", ticketID);
                cmd.Parameters.AddWithValue("@EmployeeTicketID", employeeTicketID);

                connection.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? (int?)Convert.ToInt32(result) : null;
            }
        }

        private bool IsMessageAlreadySaved(string messageId)
        {
            string query = "SELECT COUNT(*) FROM dbo.ReplyEmail WHERE MessageId = @MessageId";
            using (var connection = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@MessageId", messageId);
                connection.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private string ExtractTicketIDFromSubject(string subject)
        {
            if (string.IsNullOrEmpty(subject)) return null;

            // Match pattern like: "Your Campaign Ticket ID 0721686941 - 1001 - Beauty Bulletin"
            var match = Regex.Match(subject, @"Ticket ID\s+(\d+)\s+-");
            return match.Success ? match.Groups[1].Value : null;
        }

        private string ExtractEmployeeTicketIDFromSubject(string subject)
        {
            if (string.IsNullOrEmpty(subject)) return null;

            // Extract Employee Ticket ID (middle number in "Ticket ID 0721686941 - 1001 - ...")
            var match = Regex.Match(subject, @"Ticket ID\s+\d+\s+-\s+(\d+)\s+-");
            return match.Success ? match.Groups[1].Value : null;
        }

        private void SaveEmailToDatabase(string sender, string subject, string body, DateTime receivedDate, string messageId, string inReplyTo, string ticketID, int sendID, string employeeTicketID)
        {
            string query = @"
            INSERT INTO dbo.ReplyEmail (SendID, TicketID, EmployeeTicketID, Sender, Subject, Body, ReceivedDate, MessageId, InReplyTo, IsRead)
            VALUES (@SendID, @TicketID, @EmployeeTicketID, @Sender, @Subject, @Body, @ReceivedDate, @MessageId, @InReplyTo, 0)";

            using (var connection = new SqlConnection(cs))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@SendID", sendID);
                    cmd.Parameters.AddWithValue("@TicketID", ticketID);
                    cmd.Parameters.AddWithValue("@EmployeeTicketID", employeeTicketID ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sender", sender);
                    cmd.Parameters.AddWithValue("@Subject", subject);
                    cmd.Parameters.AddWithValue("@Body", body);
                    cmd.Parameters.AddWithValue("@ReceivedDate", receivedDate);
                    cmd.Parameters.AddWithValue("@MessageId", messageId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@InReplyTo", inReplyTo ?? (object)DBNull.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    Console.WriteLine("Email successfully inserted into database.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Database insert error: {ex.Message}");
                }
            }
        }

    }
}