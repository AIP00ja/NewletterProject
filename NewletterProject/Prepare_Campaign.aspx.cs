using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Quartz;
using System.Web;
using System.Diagnostics;

namespace NewletterProject
{
    public partial class Prepare_Campaign : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView("SELECT * FROM EMPLOYEE");
                PopulateDropdown("SELECT DISTINCT DEPARTMENT FROM EMPLOYEE", ddlDepartment, "DEPARTMENT", "DEPARTMENT");
                Timer1.Enabled = false;
                schedulePanel.Visible = false;

            }

        }
        private void BindGridView(string query)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable data = new DataTable();
                sda.Fill(data);
                gridData.DataSource = data;
                gridData.DataBind();
            }
        }
        private void PopulateDropdown(string query, DropDownList dropdown, string textField, string valueField)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    dropdown.DataSource = reader;
                    dropdown.DataTextField = textField;
                    dropdown.DataValueField = valueField;
                    dropdown.DataBind();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
                finally
                {
                    conn.Close();
                }
            }
            dropdown.Items.Insert(0, new ListItem("Select", "0"));
        }
        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDepartment = ddlDepartment.SelectedValue;


            string query = $"SELECT DISTINCT DESIGNATION FROM EMPLOYEE WHERE DEPARTMENT = '{selectedDepartment}'";

            PopulateDropdown(query, ddlDesignation, "DESIGNATION", "DESIGNATION");
        }

        protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDesignation = ddlDesignation.SelectedValue;
            string query = $"SELECT DISTINCT LOCATION FROM EMPLOYEE WHERE DESIGNATION = '{selectedDesignation}'";
            PopulateDropdown(query, ddlLocation, "Location", "Location");
        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedLocation = ddlLocation.SelectedValue;
            string query = $"SELECT DISTINCT Region FROM EMPLOYEE WHERE Location = '{selectedLocation}'";
            PopulateDropdown(query, ddlRegion, "Region", "Region");
        }

        protected void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedRegion = ddlRegion.SelectedValue;
            string query = $"SELECT DISTINCT Country FROM EMPLOYEE WHERE Region = '{selectedRegion}'";
            PopulateDropdown(query, ddlCountry, "Country", "Country");
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCountry = ddlCountry.SelectedValue;
            string query = $"SELECT DISTINCT Gender FROM EMPLOYEE WHERE Country = '{selectedCountry}'";
            PopulateDropdown(query, ddlGender, "Gender", "Gender");
        }
        protected void ddlGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDepartment = ddlGender.SelectedValue;
            string query = $"SELECT * FROM  EMPLOYEE WHERE Gender = '{selectedDepartment}'";
            BindGridView(query);
        }
        protected void btnGo_Click(object sender, EventArgs e)
        {
            string department = ddlDepartment.SelectedValue;
            string designation = ddlDesignation.SelectedValue;
            string location = ddlLocation.SelectedValue;
            string region = ddlRegion.SelectedValue;
            string country = ddlCountry.SelectedValue;
            string gender = ddlGender.SelectedValue;
            string query = "SELECT * FROM EMPLOYEE WHERE " +
                           "(Department = @Department OR @Department = '0') " +
                           "AND (Designation = @Designation OR @Designation = '0') " +
                           "AND (Location = @Location OR @Location = '0') " +
                           "AND (Region = @Region OR @Region = '0') " +
                           "AND (Country = @Country OR @Country = '0') " +
                           "AND (Gender = @Gender OR @Gender = '0')";
            using (SqlConnection conn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Department", string.IsNullOrEmpty(department) ? "0" : department);
                cmd.Parameters.AddWithValue("@Designation", string.IsNullOrEmpty(designation) ? "0" : designation);
                cmd.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(location) ? "0" : location);
                cmd.Parameters.AddWithValue("@Region", string.IsNullOrEmpty(region) ? "0" : region);
                cmd.Parameters.AddWithValue("@Country", string.IsNullOrEmpty(country) ? "0" : country);
                cmd.Parameters.AddWithValue("@Gender", string.IsNullOrEmpty(gender) ? "0" : gender);
                try
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable data = new DataTable();
                    sda.Fill(data);
                    if (data.Rows.Count > 0)
                    {
                        gridData.DataSource = data;
                        gridData.DataBind();
                        lblMessage.Text = "";
                    }
                    else
                    {
                        gridData.DataSource = null;
                        gridData.DataBind();
                        lblMessage.Text = "No data found for the selected filters.";
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlDepartment.SelectedIndex = 0;
            ddlDesignation.Items.Clear();
            ddlLocation.Items.Clear();
            ddlRegion.Items.Clear();
            ddlCountry.Items.Clear();
            ddlGender.Items.Clear();
            ddlDesignation.Items.Insert(0, new ListItem("Select", "0"));
            ddlLocation.Items.Insert(0, new ListItem("Select", "0"));
            ddlRegion.Items.Insert(0, new ListItem("Select", "0"));
            ddlCountry.Items.Insert(0, new ListItem("Select", "0"));
            ddlGender.Items.Insert(0, new ListItem("Select", "0"));
            gridData.DataSource = null;
            gridData.DataBind();
        }
        protected void btnNext_Click(object sender, EventArgs e)
        {
            List<int> selectedEmpIds = new List<int>();
            foreach (GridViewRow row in gridData.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.FindControl("ChkEmpty");
                if (chkSelect != null && chkSelect.Checked)
                {
                    int employeeId = Convert.ToInt32(gridData.DataKeys[row.RowIndex].Value);
                    selectedEmpIds.Add(employeeId);
                }
            }
            if (selectedEmpIds.Count > 0)
            {
                Session["SelectedEmp"] = selectedEmpIds;
                Session["SelectedEmpCount"] = selectedEmpIds.Count;
                txtRecipientQty.Text = selectedEmpIds.Count.ToString();
                PopulateLayoutDropdown();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SwitchTab", "switchToTab2();", true);
            }
            else
            {
                lblMessage.Visible = true;
                lblMessage.Text = "Please select at least one employee.";
            }
        }
        private void PopulateLayoutDropdown()
        {
            string query = "SELECT TemplateID, LayoutName FROM Templates";
            using (SqlConnection conn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlLayout.Items.Clear();
                    ddlLayout.Items.Add(new ListItem("Select", "0"));
                    while (reader.Read())
                    {
                        ddlLayout.Items.Add(new ListItem(reader["LayoutName"].ToString(), reader["TemplateID"].ToString()));
                    }
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        protected void ddlLayout_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedTemplateID = int.Parse(ddlLayout.SelectedValue);
            if (selectedTemplateID == 0)
            {
                ImageThumbnail.ImageUrl = "assets/img/JLR-Logo.png";
                return;
            }
            using (SqlConnection conn = new SqlConnection(cs))
            {
                string query = "SELECT Thumbnail FROM Templates WHERE TemplateID = @TemplateID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TemplateID", selectedTemplateID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string thumbnail = reader["Thumbnail"].ToString();
                    ImageThumbnail.ImageUrl = !string.IsNullOrEmpty(thumbnail) ? ResolveUrl(thumbnail) : "assets/img/JLR-Logo.png";
                }
                else
                {
                    ImageThumbnail.ImageUrl = "assets/img/JLR-Logo.png";
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "toggleThumbnail", "toggelThumbnail();", true);
            }
        }
        protected void ChkHeader_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkHeader = (CheckBox)gridData.HeaderRow.FindControl("ChkHeader");
            foreach (GridViewRow row in gridData.Rows)
            {
                CheckBox chkRow = (CheckBox)row.FindControl("ChkEmpty");
                if (chkRow != null)
                {
                    chkRow.Checked = chkHeader.Checked;
                }
            }
        }
        protected void btnSendCampaign_Click(object sender, EventArgs e)
        {
            try
            {
                int templateID = int.Parse(ddlLayout.SelectedValue);
                if (templateID == 0)
                {
                    lblmsg.Text = "Please select a layout.";
                    lblmsg.CssClass = "text-danger";
                    UpdatePanel2.Update();
                    return;
                }
                string emailSubject = "", emailBody = "";
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    string query = "SELECT EmailTitle, ContentHTML FROM Templates WHERE TemplateID = @TemplateID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TemplateID", templateID);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        emailSubject = reader["EmailTitle"].ToString();
                        emailBody = reader["ContentHTML"].ToString();
                    }
                }

                if (string.IsNullOrEmpty(emailBody))
                {
                    lblmsg.Text = "The selected layout does not have email content.";
                    lblmsg.CssClass = "text-danger";
                    UpdatePanel2.Update();
                    return;
                }

                if (Session["SelectedEmp"] == null || !(Session["SelectedEmp"] is List<int> selectedEmployees) || selectedEmployees.Count == 0)
                {
                    lblmsg.Text = "No recipients found.";
                    lblmsg.CssClass = "text-danger";
                    UpdatePanel2.Update();
                    return;
                }
                int ticketID;
                Sendtemplate(false, "Scheduled", out ticketID);
                Session["LastSentTicketID"] = ticketID;

                lblStatus.Text = "Status: Scheduled";
                progressBar.Style["width"] = "0%";
                lblProgress.Text = "0%";

                Timer1.Enabled = true;  // Start UI updates
                schedulePanel.Visible = true;

                UpdatePanel2.Update();
                System.Threading.Thread.Sleep(500);
                ScheduleEmailJob(ticketID);
            }
            catch (Exception ex)
            {
                lblmsg.Text = $"Error: {ex.Message}";
                lblmsg.CssClass = "text-danger";
                UpdatePanel2.Update();
            }
        }
        protected void btnPause_Click(object sender, EventArgs e)
        {
            int sendID = GetCurrentSendID();
            UpdateStatus(sendID, "Paused");
            Timer1.Enabled = true;  // Keep updating UI while paused
            UpdatePanel2.Update();
        }
        protected void btnResume_Click(object sender, EventArgs e)
        {
            int sendID = GetCurrentSendID();
            UpdateStatus(sendID, "Running");
            Timer1.Enabled = true;
            UpdatePanel2.Update();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            int sendID = GetCurrentSendID();
            UpdateStatus(sendID, "Canceled");
            Timer1.Enabled = false;
            schedulePanel.Visible = false;
            UpdatePanel2.Update();
        }
        protected void Timer1_Tick(object sender, EventArgs e)
        {
            int sendID = GetCurrentSendID();
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT Status, Progress FROM SendTemplatee WHERE SendID = @SendID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SendID", sendID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string status = reader["Status"].ToString();
                    int progress = Convert.ToInt32(reader["Progress"]);

                    lblStatus.Text = "Status: " + status;
                    progressBar.Style["width"] = progress + "%";
                    lblProgress.Text = progress + "%";
                    if (status == "Scheduled")
                    {
                        progressBar.Style["width"] = "0%";
                        lblProgress.Text = "0%";
                    }
                    else
                    {
                        progressBar.Style["width"] = progress + "%";
                        lblProgress.Text = progress + "%";
                    }

                    schedulePanel.Visible = (status != "Canceled");

                    btnPause.Enabled = (status == "Running");
                    btnResume.Enabled = (status == "Paused");
                    btnCancel.Enabled = (status == "Running" || status == "Paused");
                    if (status == "Completed" && progress == 100)
                    {
                        Timer1.Enabled = false;
                        schedulePanel.Visible = false;
                        UpdatePanel2.Update();
                        //Use setTimeout to delay alert until the UI updates
                        ScriptManager.RegisterStartupScript(this, GetType(), "CampaignComplete",
                            "setTimeout(function() { alert('Campaign has been successfully completed 100%'); $('#tab1').click(); }, 500);", true);

                    }
                    else if (status == "Canceled")
                    {

                        Timer1.Enabled = false;
                        schedulePanel.Visible = false;

                    }
                }
            }

            UpdatePanel2.Update();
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
            if (HttpContext.Current.Application["Scheduler"] == null)
            {
                Debug.WriteLine("[ERROR] Quartz Scheduler is not initialized.");
                return;
            }
            IScheduler scheduler = (IScheduler)HttpContext.Current.Application["Scheduler"];
            JobKey jobKey = new JobKey($"job_{sendID}", "email_jobs");
            if (!scheduler.CheckExists(jobKey).Result)
            {
                Debug.WriteLine($"[ERROR] Job {sendID} does not exist in the scheduler.");
                return;
            }

            try
            {
                switch (status)
                {
                    case "Paused":
                        Debug.WriteLine($"[DEBUG] Pausing job {sendID}");
                        scheduler.PauseJob(jobKey).Wait();
                        break;

                    case "Running":
                        Debug.WriteLine($"[DEBUG] Resuming job {sendID}");
                        scheduler.ResumeJob(jobKey).Wait();
                        break;

                    case "Canceled":
                        Debug.WriteLine($"[DEBUG] Cancelling job {sendID}");
                        scheduler.DeleteJob(jobKey).Wait();
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] Quartz job operation failed: {ex.Message}");
            }
        }
        private int GetCurrentSendID()
        {
            if (Session["LastSentTicketID"] != null)
            {
                return (int)Session["LastSentTicketID"];
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT TOP 1 SendID FROM SendTemplatee ORDER BY SendID DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
        public void ScheduleEmailJob(int sendID)
        {
            try
            {
                if (HttpContext.Current.Application["Scheduler"] == null)
                {
                    throw new Exception("Quartz Scheduler is not running. Ensure it's initialized in Global.asax.");
                }

                IScheduler scheduler = (IScheduler)HttpContext.Current.Application["Scheduler"];

                JobKey jobKey = new JobKey($"job_{sendID}", "email_jobs");
                if (scheduler.CheckExists(jobKey).Result)
                {
                    throw new Exception($"Job {sendID} already exists.");
                }
                UpdateStatus(sendID, "Scheduled");
                IJobDetail job = JobBuilder.Create<EmailJob>()
                    .WithIdentity(jobKey)
                    .UsingJobData("SendID", sendID)
                    .Build();
                ITrigger trigger = TriggerBuilder.Create()
                    .WithIdentity($"trigger_{sendID}", "email_triggers")
                    .StartNow()
                    .Build();

                scheduler.ScheduleJob(job, trigger).Wait();

                Debug.WriteLine($"[DEBUG] Email job {sendID} scheduled.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error scheduling email job: " + ex.Message);
            }
        }
        private void Sendtemplate(bool isDraft, string status, out int ticketID)
        {
            ticketID = 0;
            if (Session["SelectedEmp"] == null || !(Session["SelectedEmp"] is List<int> selectedEmployees))
            {
                throw new Exception("No employees selected for the campaign.");
            }

            Dictionary<int, string> ticketDetails = GenerateUniqueTicketIDs(selectedEmployees);
            string recipientDetails = JsonConvert.SerializeObject(ticketDetails);

            using (SqlConnection con = new SqlConnection(cs))
            {
                try
                {
                    string campaignTicketID = DateTime.Now.Ticks.ToString().Substring(8);
                    string query = @"
IF EXISTS (SELECT 1 FROM SendTemplatee WHERE CampaignName = @CampaignName AND IsDraft = 1)
BEGIN
    UPDATE SendTemplatee
    SET Recipients = @Recipients,
        Layout = @Layout,
        CreatedDate = @CreatedDate,
        Status = CASE WHEN @IsDraft = 1 THEN 'Draft' ELSE 'Scheduled' END,
        RecipientDetails = @RecipientDetails,
        IsDraft = @IsDraft,
Progress = 0
    OUTPUT INSERTED.SendID
    WHERE CampaignName = @CampaignName AND IsDraft = 1
END
ELSE
BEGIN
    INSERT INTO SendTemplatee
        (TicketID, Recipients, Layout, CreatedDate, CampaignName, IsDraft, Status, RecipientDetails,Progress)
    OUTPUT INSERTED.SendID
    VALUES (@TicketID, @Recipients, @Layout, @CreatedDate, @CampaignName, @IsDraft, @Status, @RecipientDetails,0)
END";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@TicketID", campaignTicketID);
                    cmd.Parameters.AddWithValue("@Recipients", selectedEmployees.Count);
                    cmd.Parameters.AddWithValue("@Layout", ddlLayout.SelectedValue);
                    cmd.Parameters.AddWithValue("@CampaignName", txtCampaignName.Text);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@IsDraft", isDraft ? 1 : 0);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@RecipientDetails", recipientDetails);                 
                    con.Open();
                    ticketID = (int)cmd.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error while saving the campaign: " + ex.Message);
                }
            }

            if (!isDraft)
            {
                ScheduleEmailJob(ticketID);
            }
        }
        private Dictionary<int, string> GenerateUniqueTicketIDs(List<int> employeeIDs)
        {
            Dictionary<int, string> ticketDetails = new Dictionary<int, string>();
            using (SqlConnection con = new SqlConnection(cs))
            {
                int baseTicketNumber = 1001;
                try
                {
                    string query = "SELECT TOP 1 TicketID FROM SendTemplatee ORDER BY SendID DESC";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string lastTicketID = reader["TicketID"].ToString();
                        if (lastTicketID.StartsWith("#") && int.TryParse(lastTicketID.Substring(1), out int lastNumber))
                        {
                            baseTicketNumber = lastNumber + 1;
                        }
                    }
                    reader.Close();
                    foreach (var empID in employeeIDs)
                    {
                        ticketDetails[empID] = baseTicketNumber++.ToString();
                    }
                }
                finally
                {
                    con.Close();
                }
            }
            return ticketDetails;
        }
        
        protected void btnnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCampaignName.Text))
                {
                    lblmsg.Text = "Please enter a campaign name.";
                    lblmsg.CssClass = "text-danger";
                    return;
                }
                if (Session["SelectedEmp"] == null || ((List<int>)Session["SelectedEmp"]).Count == 0)
                {
                    lblmsg.Text = "No recipients selected.";
                    lblmsg.CssClass = "text-danger";
                    return;
                }
                List<int> selectedEmpIds = (List<int>)Session["SelectedEmp"];
                int selectedCount = (int)Session["SelectedEmpCount"];
                int ticketID;
                Sendtemplate(true, "Draft", out ticketID);
                lblmsg.Text = $"Campaign saved as draft successfully with {selectedCount} recipients!";
                lblmsg.CssClass = "text-success";
            }
            catch (Exception ex)
            {
                lblmsg.Text = $"Error: {ex.Message}";
                lblmsg.CssClass = "text-danger";
            }
        }

    }
}