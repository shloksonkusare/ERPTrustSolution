using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PASSWORDSVR;

namespace ERPTrust.Campus.Society
{
    public partial class frmChangePassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");
            
            Session["Heading"] = "Change Password";
            
            oldpwd.Focus();
        }

        protected void ImageButton1_Click(object sender, EventArgs e)
        {
            if(Page.IsValid)
            {
                try
                {
                    Password obj = new Password("dotamt");
                    string oldPass = obj.EncryptPassword(oldpwd.Text);

                    string query = "select COUNT(*) from loginid where UserLogin='" + Session["UserLogId"].ToString() + "' and Password1='" + oldPass + "'";
                    Server server = new Server();
                    string count = server.ExecuteScalar(query,CommandType.Text)?.ToString();
                    if (int.Parse(count) > 0)
                    {
                        string newPass = obj.EncryptPassword(newpwd.Text);

                        query = "update loginid set Password1='" + newPass + "', Confirmpassword1='" + newPass + "' where UserLogin='" + Session["UserLogId"].ToString() + "'";
                        if (server.ExecuteNonQuery(query,CommandType.Text) > 0)
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('Password Change Successfully.');", true);
                        else
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('Password Does Not Change.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('Old Password is wrong. Cannot update password.');", true);
                    }
                }
                catch (Exception er)
                {
                    popUp.Message = er.Message; popUp.Show();
                    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('Error : Enable to change passwword.');", true);
                }
            }
        }

        protected void PasswordValidator_ServerValidate(object source, ServerValidateEventArgs args)
        {
            try
            {
                ChechPassword.Check(PasswordValidator, args);
            }
            catch (Exception er)
            {
                popUp.Message = er.Message;popUp.Show();
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('Error : Enable to check passwword.');", true);
            }
        }
    }
}