using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SpeakBook.AdminPanel
{
    public partial class Users : System.Web.UI.Page
    {
        string strcon = ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/AdminPanel/index.aspx");
                return;
            }

            if (!IsPostBack)
            {
                Bind();
            }
        }

        protected void Bind(string searchTerm = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(strcon))
                {
                    con.Open();
                    string query = @"
                        SELECT 
                            ID, Name, Email, Phone, Dob
                        FROM 
                            Register";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " WHERE Phone LIKE @SearchTerm OR Email LIKE @SearchTerm";
                    }

                    query += " ORDER BY ID ASC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(strcon))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Register WHERE ID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
            }

            Bind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Bind(txtSearch.Text.Trim());
        }
    }
}
