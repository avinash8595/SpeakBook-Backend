using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SpeakBook.AdminPanel
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["UserID"] == null)
            {
                Response.Redirect("~/AdminPanel/index.aspx");
                return;
            }

            if (!IsPostBack)
            {
                GetUserCount();
                GetSubscriberCount();
                GetFeedbackCount();
                Expire();
            }
        }

        void Expire()
        {
            string strcon = ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand("Update Subscription set Status='"+"Expire"+ "' where ExpiryDate='"+DateTime.Now.ToString("yyyy-MM-dd")+"'", con);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void GetUserCount()
        {
            string strcon = ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Register", con);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                Labelll.Text = count.ToString();
            }
        }

        private void GetSubscriberCount()
        {
            string strcon = ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Subscription where Status = 'Active'", con);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                LinkButton2.Text = count.ToString();
            }
        }

        private void GetFeedbackCount()
        {
            string strcon = ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(strcon))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Feedback where reply = ''", con);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                LinkButton3.Text = count.ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // Optional logout logic
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}