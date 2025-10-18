using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace NewletterProject
{
    public partial class EmailTrack : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string campaignName = Request.QueryString["CampaignName"] ?? "Campaign Details";
                int sendID;
                if (int.TryParse(Request.QueryString["SendID"], out sendID))
                {
                    BindEmployeeDetails(sendID);
                }
                else
                {
                    lblMessage.Text = "Invalid SendID provided.";
                }
            }
        }
        private void BindEmployeeDetails(int sendID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT 
                        s.RecipientDetails, 
                        e.EMP_ID, 
                        e.EMP_NAME, 
                        e.EMP_EMAILID 
                    FROM 
                        EMPLOYEE e
                    INNER JOIN 
                        SendTemplatee s ON s.RecipientDetails LIKE '%' + CAST(e.EMP_ID AS NVARCHAR) + '%'
                    WHERE 
                        s.SendID = @SendID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendID);

                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {

                        dt.Columns.Add("TicketID", typeof(string));


                        string recipientDetails = dt.Rows[0]["RecipientDetails"].ToString();
                        var ticketMappings = JObject.Parse(recipientDetails);

                        foreach (DataRow row in dt.Rows)
                        {
                            string empId = row["EMP_ID"].ToString();
                            row["TicketID"] = ticketMappings[empId]?.ToString() ?? "Not Found";
                        }

                        EmployeeGridView.DataSource = dt;
                        EmployeeGridView.DataBind();
                    }
                    else
                    {
                        lblMessage.Text = "No employees found for the selected campaign.";
                        EmployeeGridView.DataSource = null;
                        EmployeeGridView.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }
        protected string GetReplyEmailUrl(string recipientDetailsJson, string sendId, string empId)
        {
            string email = string.Empty;
            string employeeTicketId = string.Empty;

            if (!string.IsNullOrEmpty(recipientDetailsJson))
            {
                try
                {

                    var ticketDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(recipientDetailsJson);
                    if (ticketDict != null && ticketDict.ContainsKey(empId))
                    {
                        employeeTicketId = ticketDict[empId];
                        email = GetEmailForEmpId(empId);
                    }
                }
                catch (Exception ex)
                {

                    return "#";
                }
            }
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(employeeTicketId))
            {
                return "#";
            }

            // Build the URL with the email, sendId, and employeeTicketId
            return $"ReplyEmail.aspx?Email={HttpUtility.UrlEncode(email)}&SendID={sendId}&EmployeeTicketID={employeeTicketId}";
        }
        private string GetEmailForEmpId(string empId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT EMP_EMAILID FROM EMPLOYEE WHERE EMP_ID = @EMP_ID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@EMP_ID", empId);
                try
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : string.Empty;
                }
                catch
                {
                    return string.Empty;
                }
            }
        }


    }
}