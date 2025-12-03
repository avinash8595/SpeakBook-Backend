using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace SpeakBook.AdminPanel
{
    public partial class Feedback : System.Web.UI.Page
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
                BindFeedbacks();
            }
        }

        void BindFeedbacks(string email = "")
        {
            string query = "SELECT * FROM Feedback";
            if (!string.IsNullOrEmpty(email))
            {
                query += " WHERE email LIKE @Email";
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

        protected void GridView1_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Reply")
            {
                string id = e.CommandArgument.ToString();
                hdnFeedbackID.Value = id;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openModal", "openModal();", true);
            }
        }

        protected void btnSubmitReply_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(hdnFeedbackID.Value))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Feedback SET Reply=@Reply WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@Reply", txtReply.Text);
                cmd.Parameters.AddWithValue("@ID", hdnFeedbackID.Value);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                txtReply.Text = "";
                hdnFeedbackID.Value = "";

                BindFeedbacks();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeModal", "closeModal();", true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindFeedbacks(txtSearchEmail.Text.Trim());
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearchEmail.Text = "";
            BindFeedbacks();
        }
    }
}
