using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace SpeakBook.AdminPanel
{
    public partial class Transactions : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SpeakBookConnectionString"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlStatusFilter.SelectedValue = "All";
                BindGrid();
            }
        }

        void BindGrid(string search = "", string status = "All")
        {
            string query = "SELECT * FROM Transactions WHERE 1=1";

            if (!string.IsNullOrEmpty(search))
            {
                query += " AND (TransactionID LIKE @search OR Phone LIKE @search)";
            }

            if (status != "All")
            {
                query += " AND Status = @status";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            if (!string.IsNullOrEmpty(search))
            {
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            }

            if (status != "All")
            {
                cmd.Parameters.AddWithValue("@status", status);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text.Trim(), ddlStatusFilter.SelectedValue);
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatusFilter.SelectedValue = "All";
            BindGrid();
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid(txtSearch.Text.Trim(), ddlStatusFilter.SelectedValue);
        }

        //protected void GridView1_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "Accept" || e.CommandName == "Decline")
        //    {
        //        int id = Convert.ToInt32(e.CommandArgument);
        //        string newStatus = e.CommandName == "Accept" ? "Accepted" : "Declined";

        //        string query = "UPDATE Transactions SET Status=@Status WHERE id=@id";
        //        SqlCommand cmd = new SqlCommand(query, con);
        //        cmd.Parameters.AddWithValue("@Status", newStatus);
        //        cmd.Parameters.AddWithValue("@id", id);

        //        con.Open();
        //        cmd.ExecuteNonQuery();
        //        con.Close();

        //        BindGrid(txtSearch.Text.Trim(), ddlStatusFilter.SelectedValue);
        //    }
        //}
    }
}
