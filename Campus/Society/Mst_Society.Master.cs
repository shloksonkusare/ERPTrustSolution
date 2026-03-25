using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERPTrust.Campus.Society
{
    public partial class Mst_Society : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            lblHeading.Text = (Session["Heading"] != null ? Session["Heading"].ToString() : "");
            if (Session["Heading"] != null)
                Session.Remove("Heading");

            if (!Page.IsPostBack)
            {

            }
        }
    }
}