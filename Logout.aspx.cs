using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERPTrust
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            //Session["UserLogId"] = "";
            Response.Expires = -1500;
            //string nextpage = "../../default.aspx";
            Response.Write("<script language=javascript>");
            Response.Write("var backlen= history.length;");
            //Response.Write("window.location.href='" + nextpage + "';");
            Response.Write("</script>");

            Response.Redirect("~/Default.aspx");
        }
    }
}