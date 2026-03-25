using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI.HtmlControls;

namespace ERPTrust.Campus.ADMIN
{
    public partial class AdminMasterPage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            lblHeading.Text = (Session["Heading"] != null ? Session["Heading"].ToString() : "");
            if (Session["Heading"] != null)
                Session.Remove("Heading");

            if (!IsPostBack)
            {
                lblName.Text = Session["UserLogId"].ToString();
            }
        }
    }
}