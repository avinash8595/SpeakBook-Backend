using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace SpeakBook.AdminPanel
{
    public partial class Subscription : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/AdminPanel/index.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindSubscriptions();
            }
        }

        void BindSubscriptions(string email = "")
        {
            string query = "SELECT * FROM Subscription";
            if (!string.IsNullOrEmpty(email))
            {
                query += " WHERE Email LIKE @Email";
            }
            query += " ORDER BY ID DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            if (!string.IsNullOrEmpty(email))
            {
                da.SelectCommand.Parameters.AddWithValue("@Email", "%" + email + "%");
            }

            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindSubscriptions(txtSearchEmail.Text.Trim());
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearchEmail.Text = "";
            BindSubscriptions();
        }
    }
}
