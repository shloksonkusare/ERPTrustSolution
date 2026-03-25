using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using PASSWORDSVR;

namespace ERPTrust
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                lblTrustName.Text = System.Configuration.ConfigurationManager.AppSettings["TrustName"].ToString();
            }

            Password pass = new Password("dotamt");
            string encrypted = pass.EncryptPassword("admin123");
            Response.Write(encrypted);
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            using (Server server = new Server())
            {
                Password pass = new Password("dotamt");
                string Password = pass.EncryptPassword(txtPassword.Text),query="";

                query = "select Userlogin,(select Category from User_Category where Catg_code=Specategory) as Category from ";
                query += " loginid where Userlogin=@Userlogin and Password1=@Password1";

                server.Parameters.Clear();
                server.Parameters.AddWithValue("@Userlogin",txtUserId.Text);
                server.Parameters.AddWithValue("@Password1", Password);
                DataRow row = server.DataRow(query, CommandType.Text);

                if (row != null)
                {
                    Session["UserLogId"] = row["Userlogin"].ToString();

                    if (row["Category"].ToString() == "Society")
                        Response.Redirect("~/Campus/Society/Home.aspx");
                    else if(row["Category"].ToString() == "Administrator")
                        Response.Redirect("~/Campus/ADMIN/Home.aspx");
                }
                else
                {
                    txtUserId.Text = txtPassword.Text = "";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('User Id or Password is Wrong.');", true);
                }
            }
        }
    }
}