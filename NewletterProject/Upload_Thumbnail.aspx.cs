using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NewletterProject
{
    public partial class Upload_Thumbnail : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["myconstr"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUploadedFiles();
            }

        }
        private void LoadUploadedFiles()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT ID, FileName, FilePath, UploadTime FROM Thumbnail ORDER BY UploadTime DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                GridViewFiles.DataSource = dt;
                GridViewFiles.DataBind();
            }
        }

        protected void UploadImage(object sender, EventArgs e)
        {
            if (imageUpload.HasFile)
            {
                try
                {
                    string uploadPath = Server.MapPath("~/Uploads/");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    string fileName = Path.GetFileName(imageUpload.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);
                    string relativePath = "/Uploads/" + fileName;

                    imageUpload.SaveAs(filePath);

                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        string query = "INSERT INTO Thumbnail (FileName, FilePath, UploadTime) VALUES (@FileName, @FilePath, GETDATE())";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@FileName", fileName);
                        cmd.Parameters.AddWithValue("@FilePath", relativePath);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    LoadUploadedFiles();
                    Response.Write("<script>alert('Image uploaded successfully!');</script>");
                }
                catch (Exception ex)
                {
                    Response.Write($"<script>alert('Error uploading image: {ex.Message}');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Please select an image file.');</script>");
            }
        }

        protected void GridViewFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteFile")
            {
                int fileId = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = new SqlConnection(cs))
                {
                    string query = "SELECT FilePath FROM Thumbnail WHERE ID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", fileId);
                    conn.Open();

                    string filePath = cmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        string serverPath = Server.MapPath(filePath);
                        if (File.Exists(serverPath))
                        {
                            File.Delete(serverPath);
                        }

                        query = "DELETE FROM Thumbnail WHERE ID = @ID";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ID", fileId);
                        cmd.ExecuteNonQuery();

                        LoadUploadedFiles();
                        Response.Write("<script>alert('File deleted successfully!');</script>");
                    }
                    else
                    {
                        Response.Write("<script>alert('File not found.');</script>");
                    }
                }
            }
        }
    }
}