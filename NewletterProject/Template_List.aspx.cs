using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NewletterProject
{
    public partial class Template_List : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["PageSize"] = 5;
                gv.PageSize = (int)ViewState["PageSize"];
                BindGridView();
                LoadFilterData();
            }

        }
        private void LoadFilterData()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string layoutQuery = "SELECT DISTINCT LayoutName FROM Templates";
                string emailTitleQuery = "SELECT DISTINCT EmailTitle FROM Templates";



                SqlDataAdapter layoutDa = new SqlDataAdapter(layoutQuery, con);
                SqlDataAdapter emailTitleDa = new SqlDataAdapter(emailTitleQuery, con);


                DataTable layoutDt = new DataTable();
                DataTable emailTitleDt = new DataTable();


                layoutDa.Fill(layoutDt);
                emailTitleDa.Fill(emailTitleDt);


                rptLayoutName.DataSource = layoutDt;
                rptLayoutName.DataBind();

                rptEmailTitle.DataSource = emailTitleDt;
                rptEmailTitle.DataBind();




            }
        }

        private void BindGridView()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Templates";
                using (SqlDataAdapter sda = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    if (ViewState["PageSize"] != null)
                    {
                        gv.PageSize = (int)ViewState["PageSize"];
                    }
                    gv.DataSource = dt;
                    gv.DataBind();
                }
            }
        }


        protected void gv_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gv.DataKeys[e.RowIndex].Value);
            DeleteTemplate(id);
        }

        private void DeleteTemplate(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {

                string deleteQuery = "DELETE FROM Templates WHERE TemplateID = @TemplateID";

                using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TemplateID", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            BindGridView();
        }

        protected void gv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "openCopyModal")
            {
                string templateId = e.CommandArgument.ToString();
                hiddenTemplateId.Value = templateId;


                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowModal", "var modal = new bootstrap.Modal(document.getElementById('myModal')); modal.show();", true);
            }
        }
        protected void btnCopy_Click(object sender, EventArgs e)
        {

            if (int.TryParse(hiddenTemplateId.Value, out int templateId))
            {
                string newLayoutName = txtLayout.Text.Trim();

                if (!string.IsNullOrEmpty(newLayoutName))
                {

                    CopyTemplate(templateId, newLayoutName);


                    ScriptManager.RegisterStartupScript(this, this.GetType(), "HideModal", "$('#myModal').modal('hide');", true);
                    BindGridView();
                }
                else
                {
                    Response.Write("Layout Name cannot be empty.");
                }
            }
            else
            {
                // Handle the case where TemplateID is not a valid number
                Response.Write("Invalid Template ID.");
            }
        }
        private void CopyTemplate(int templateId, string newLayoutName)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string selectQuery = "SELECT EmailTitle, HTMLHeader, ContentHTML, ContentText FROM Templates WHERE TemplateID = @TemplateID";
                string insertQuery = "INSERT INTO Templates (CreatedDate, ModifyDate, LayoutName, EmailTitle, HTMLHeader, ContentHTML, ContentText) " +
                                     "VALUES (@CreatedDate, @ModifyDate, @LayoutName, @EmailTitle, @HTMLHeader, @ContentHTML, @ContentText)";

                using (SqlCommand cmd = new SqlCommand(selectQuery, con))
                {
                    cmd.Parameters.AddWithValue("@TemplateID", templateId);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string emailTitle = reader["EmailTitle"].ToString();
                        string htmlHeader = reader["HTMLHeader"].ToString();
                        string contentHTML = reader["ContentHTML"].ToString();
                        string contentText = reader["ContentText"].ToString();

                        reader.Close();

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                        {
                            insertCmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                            insertCmd.Parameters.AddWithValue("@ModifyDate", DateTime.Now);
                            insertCmd.Parameters.AddWithValue("@LayoutName", newLayoutName);
                            insertCmd.Parameters.AddWithValue("@EmailTitle", emailTitle);
                            insertCmd.Parameters.AddWithValue("@HTMLHeader", htmlHeader);
                            insertCmd.Parameters.AddWithValue("@ContentHTML", contentHTML);
                            insertCmd.Parameters.AddWithValue("@ContentText", contentText);

                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        protected void btsearch_Click(object sender, EventArgs e)
        {
            // Retrieve search text
            string search = txtsearch.Text.Trim();

            // Build the query dynamically
            StringBuilder query = new StringBuilder("SELECT * FROM Templates WHERE 1=1");

            if (!string.IsNullOrEmpty(search))
            {
                // query.Append(" AND (LayoutName LIKE @searchText OR EmailTitle LIKE @searchText OR HTMLHeader LIKE @HTMLHeader)");
                query.Append(" AND (LayoutName LIKE @searchText OR EmailTitle LIKE @searchText OR TemplateID LIKE @searchText  )");
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(query.ToString(), con);
                cmd.Parameters.AddWithValue("@searchText", "%" + search + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);


                gv.DataSource = dt;
                gv.DataBind();
                lblmessage.Visible = dt.Rows.Count == 0;
                lblmessage.Text = dt.Rows.Count == 0 ? "No records found." : string.Empty;
            }
        }

        protected void gv_PageIndexChanging1(object sender, GridViewPageEventArgs e)
        {
            gv.PageIndex = e.NewPageIndex;
            BindGridView();
        }
        void AddFilterFromRepeater(Repeater repeater, string columnName, List<string> filters)
        {
            foreach (RepeaterItem item in repeater.Items)
            {
                CheckBox chk = (CheckBox)item.FindControl($"chk{columnName}");
                if (chk != null && chk.Checked)
                {
                    filters.Add($"{columnName} = '{chk.Text}'");
                }
            }
        }

        protected void btFilters_Click(object sender, EventArgs e)
        {
            // List to hold the filter conditions
            List<string> filters = new List<string>();

            AddFilterFromRepeater(rptLayoutName, "LayoutName", filters);
            AddFilterFromRepeater(rptEmailTitle, "EmailTitle", filters);
            string whereClause = filters.Count > 0 ? " WHERE " + string.Join(" AND ", filters) : string.Empty;


            string query = "SELECT * FROM Templates" + whereClause;

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                gv.DataSource = dt;
                gv.DataBind();


                lblmessage.Visible = dt.Rows.Count == 0;
                lblmessage.Text = dt.Rows.Count == 0 ? "No records found." : string.Empty;
            }
        }

        protected void btnSendTestEmail_Click(object sender, EventArgs e)
        {

            string templateId = hiddenTestTemplateId.Value;
            string recipientEmail = txtTestEmail.Text.Trim();

            if (string.IsNullOrEmpty(recipientEmail))
            {
                lblmessage.Text = "Please enter a valid email address.";
                lblmessage.CssClass = "alert-danger";
                return;
            }


            string emailContent = GetTemplateContent(templateId);

            if (!string.IsNullOrEmpty(emailContent))
            {

                try
                {

                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("taskt4638@gmail.com");
                    mail.To.Add(recipientEmail);
                    mail.Subject = "Test Email for Template";
                    mail.Body = emailContent;
                    mail.IsBodyHtml = true;

                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.Credentials = new NetworkCredential("taskt4638@gmail.com", "kzex tzoj hnsm acuk");
                    smtp.EnableSsl = true;

                    smtp.Send(mail);

                    lblmessage.Text = "Test email sent successfully.";
                    lblmessage.CssClass = "alert-success";
                }
                catch (Exception ex)
                {
                    lblmessage.Text = "Failed to send email. Error: " + ex.Message;
                    lblmessage.CssClass = "alert-danger";
                }
            }
            else
            {
                lblmessage.Text = "Template content could not be retrieved.";
                lblmessage.CssClass = "alert-danger";
            }


        }
        private string GetTemplateContent(string templateId)
        {
            string contentHtml = string.Empty;
            string query = "select ContentHtml from Templates where TemplateID=@TemplateID";


            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@TemplateID", templateId);

                    try
                    {
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            contentHtml = result.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        lblmessage.Text = "Database error: " + ex.Message;
                        lblmessage.CssClass = "alert-danger";
                    }
                }
            }

            return contentHtml;
        }

    }
}