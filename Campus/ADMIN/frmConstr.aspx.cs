using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERPTrust.Campus.ADMIN
{
    public partial class frmConstr : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserLogId"] == null)
                    Response.Redirect("~/Default.aspx");

                Session["Heading"] = "Trust Configuration";

                if (!IsPostBack)
                {
                    BindGridView(); txtClgName.Focus();
                }
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }            
        }

        protected void BindGridView()
        {
            BindControl.GridView(gvData, "select * from TrustMaster;");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {
                    using (Server server=new Server())
                    {
                        string query = "insert into TrustMaster values (@CollegeName,@DataSource,@InitialCatalog,@UserID,@Password);";
                        server.Parameters.Clear();
                        server.Parameters.AddWithValue("@CollegeName", txtClgName.Text);
                        server.Parameters.AddWithValue("@DataSource", txtDataSource.Text);
                        server.Parameters.AddWithValue("@InitialCatalog", txtInitialCatalog.Text);
                        server.Parameters.AddWithValue("@UserID", txtUserID.Text);
                        server.Parameters.AddWithValue("@Password", txtPassword.Text);
                        int i = server.ExecuteNonQuery(query,System.Data.CommandType.Text);
                        string msg = (i > 0 ? "Data Save Successfully." : "Fail to Save Data.");
                        popUp.Message = msg; popUp.Show();
                    }
                    txtClgName.Text = txtDataSource.Text = txtInitialCatalog.Text = txtUserID.Text = txtPassword.Text = "";
                    BindGridView();
                }
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }            
        }

        protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                gvData.EditIndex = e.NewEditIndex; BindGridView();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }            
        }

        protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvData.EditIndex = -1; BindGridView();
        }

        protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvData.Rows[e.RowIndex];

                string Id = (row.FindControl("lblId") as Label).Text;
                string CollegeName = (row.FindControl("txtClgName") as TextBox).Text;
                string DataSource = (row.FindControl("txtDataSource") as TextBox).Text;
                string InitialCatalog = (row.FindControl("txtInitialCatalog") as TextBox).Text;
                string UserID = (row.FindControl("txtUserID") as TextBox).Text;
                string Password = (row.FindControl("txtPassword") as TextBox).Text;

                string query = "update TrustMaster set CollegeName=@CollegeName,DataSource=@DataSource,InitialCatalog=@InitialCatalog,";
                query += " UserID=@UserID,Password=@Password where Id=@Id";
                using (Server server = new Server())
                {
                    server.Parameters.Clear();
                    server.Parameters.AddWithValue("@CollegeName", CollegeName);
                    server.Parameters.AddWithValue("@DataSource", DataSource);
                    server.Parameters.AddWithValue("@InitialCatalog", InitialCatalog);
                    server.Parameters.AddWithValue("@UserID", UserID);
                    server.Parameters.AddWithValue("@Password", Password);
                    server.Parameters.AddWithValue("@Id", Id);
                    int i = server.ExecuteNonQuery(query, System.Data.CommandType.Text);
                    string msg = (i > 0 ? "Data Updated Successfully." : "Fail to Update Data.");
                    popUp.Message = msg; popUp.Show();
                }
                gvData.EditIndex = -1; BindGridView();
            }
            catch(Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }            
        }

        protected void gvData_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                GridViewRow row = gvData.Rows[e.RowIndex];

                string Id = (row.FindControl("lblId") as Label).Text;

                string query = "delete from TrustMaster where Id=@Id";
                using (Server server = new Server())
                {
                    server.Parameters.Clear();
                    server.Parameters.AddWithValue("@Id", Id);
                    int i = server.ExecuteNonQuery(query, System.Data.CommandType.Text);
                    string msg = (i > 0 ? "Data Deleted Successfully." : "Fail to Delete Data.");
                    popUp.Message = msg; popUp.Show();
                }

                BindGridView();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }
    }
}