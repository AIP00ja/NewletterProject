using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NewletterProject
{
    public partial class EmployeesStatus : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["SendID"] != null)
                {
                    int sendID = int.Parse(Request.QueryString["SendID"]);
                    LoadEmployeeDetails(sendID);
                }
            }

        }
        private void LoadEmployeeDetails(int sendID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = "SELECT RecipientDetails, Status FROM SendTemplatee WHERE SendID = @SendID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SendID", sendID);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string recipientDetails = reader["RecipientDetails"].ToString();
                            string status = reader["Status"].ToString();

                            if (!string.IsNullOrEmpty(recipientDetails))
                            {

                                var recipients = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(recipientDetails);
                                string employeeIDs = string.Join(",", recipients.Keys);


                                LoadEmployees(employeeIDs, status);
                            }
                            else
                            {
                                lblError.Text = "No employees found for this campaign.";
                                lblError.CssClass = "text-warning";
                            }
                        }
                        else
                        {
                            lblError.Text = "Invalid campaign ID.";
                            lblError.CssClass = "text-warning";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error: {ex.Message}";
                lblError.CssClass = "text-danger";
            }
        }

        private void LoadEmployees(string employeeIDs, string campaignStatus)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = $"SELECT EMP_ID, EMP_NAME, EMP_EMAILID, DEPARTMENT,COUNTRY FROM EMPLOYEE WHERE EMP_ID IN ({employeeIDs})";
                    SqlCommand cmd = new SqlCommand(query, con);

                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);


                        dt.Columns.Add("Status", typeof(string));
                        foreach (DataRow row in dt.Rows)
                        {
                            row["Status"] = campaignStatus;
                        }

                        gvEmployeeStatus.DataSource = dt;
                        gvEmployeeStatus.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error loading employees: {ex.Message}";
                lblError.CssClass = "text-danger";
            }
        }

    }
}