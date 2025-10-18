using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;
using Newtonsoft.Json;

namespace NewletterProject
{
    public partial class EmailReply : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAllEmailReplies();  
            }
        }
        private void LoadAllEmailReplies()
        {
            string connStr = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = @"
        WITH LatestReplies AS (
            SELECT 
                RE.EmailID, 
                j.[key] AS EMP_ID, 
                j.[value] AS EmployeeTicketID, 
                EMP.EMP_NAME, 
                EMP.EMP_EMAILID,
                RE.Subject,
                RE.Body,
                RE.ReceivedDate,
                S.SendID,
                ROW_NUMBER() OVER (PARTITION BY RE.Subject ORDER BY RE.ReceivedDate DESC) AS RowNum
            FROM SendTemplatee S
            CROSS APPLY OPENJSON(S.RecipientDetails) AS j
            JOIN EMPLOYEE EMP ON EMP.EMP_ID = j.[key] 
            LEFT JOIN ReplyEmail RE 
                ON RE.TicketID = S.TicketID 
                AND RE.EmployeeTicketID = j.[value] 
                AND RE.SendID = S.SendID
            WHERE S.Status = 'Completed'  
            AND RE.EmailID IS NOT NULL
            AND RE.Sender <> 'taskt4638@gmail.com'
        )
        SELECT * FROM LatestReplies WHERE RowNum = 1
        ORDER BY ReceivedDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        EmployeeGridView.DataSource = dt;
                        EmployeeGridView.DataBind();
                    }
                    else
                    {
                        EmployeeGridView.DataSource = null;
                        EmployeeGridView.DataBind();
                    }
                }
            }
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
