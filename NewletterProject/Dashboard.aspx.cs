using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.UI.WebControls;

namespace NewletterProject
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected string chartData { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            FillYearDropdown();
            DisplaycampaignAndTemplateCount();
        }
        private void FillYearDropdown()
        {
            ddlyear.Items.Clear(); // Clear existing items to avoid duplicates
            int startYear = 2024;
            int endYear = 2025;

            for (int i = startYear; i <= endYear; i++)
            {
                ddlyear.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }
            ddlyear.SelectedValue = DateTime.Now.Year.ToString();
        }

        private void DisplaycampaignAndTemplateCount()
        {
            int SelectedYear = int.Parse(ddlyear.SelectedValue);
            int SelectedMonth = int.Parse(ddlmonth.SelectedValue);

            int totalTemplates = 0, totalCampaigns = 0, totalCompleted = 0, totalEmployee = 0;
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("select Count(*)from SendTemplatee", con))
                {
                    cmd.Parameters.AddWithValue("@Year", SelectedYear);
                    cmd.Parameters.AddWithValue("@Month", SelectedMonth);
                    totalCampaigns = (int)cmd.ExecuteScalar();
                }
                using (SqlCommand cmd = new SqlCommand("select Count(*)from Templates", con))
                {
                    cmd.Parameters.AddWithValue("@Year", SelectedYear);
                    cmd.Parameters.AddWithValue("@Month", SelectedMonth);
                    totalTemplates = (int)cmd.ExecuteScalar();
                }
                using (SqlCommand cmd = new SqlCommand("select Count(*)  from SendTemplatee WHERE Status IN ('Completed','Sent')", con))
                {
                    cmd.Parameters.AddWithValue("@Year", SelectedYear);
                    cmd.Parameters.AddWithValue("@Month", SelectedMonth);
                    totalCompleted = (int)cmd.ExecuteScalar();
                }
                using (SqlCommand cmd = new SqlCommand("select Count(*) from EMPLOYEE", con))
                {
                    totalEmployee = (int)cmd.ExecuteScalar();
                }
            }
            chartData = $"[{totalCampaigns},{totalTemplates},{totalCompleted},{totalEmployee}]";

            campaignCount.InnerText = totalCampaigns.ToString();
            templatesCount.InnerText = totalTemplates.ToString();
            completedCount.InnerText = totalCompleted.ToString();
            Employeecount.InnerText = totalEmployee.ToString();
        }
        protected void ddlyear_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplaycampaignAndTemplateCount();

        }
        protected void ddlmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplaycampaignAndTemplateCount();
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