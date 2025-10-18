using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NewletterProject
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public class Notification
        {
            public int EmailID { get; set; }
            public string Sender { get; set; }
            public string Subject { get; set; }
            public int SendID { get; set; }
            public string EmployeeTicketID { get; set; }
        }
        [WebMethod]
        public static List<Notification> GetUnreadNotifications()
        {
            List<Notification> notifications = new List<Notification>();
            string connStr = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT EmailID, Sender, Subject, SendID, EmployeeTicketID FROM ReplyEmail WHERE IsRead = 0", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            notifications.Add(new Notification
                            {
                                EmailID = Convert.ToInt32(reader["EmailID"]),
                                Sender = reader["Sender"].ToString(),
                                Subject = reader["Subject"].ToString(),
                                SendID = Convert.ToInt32(reader["SendID"]),
                                EmployeeTicketID = reader["EmployeeTicketID"].ToString()
                            });
                        }
                    }
                }
            }
            return notifications;
        }

        [WebMethod]
        public static void MarkAsRead(int EmailID)
        {
            string connStr = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE ReplyEmail SET IsRead = 1 WHERE EmailID = @EmailID", conn))
                {
                    cmd.Parameters.AddWithValue("@EmailID", EmailID);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}