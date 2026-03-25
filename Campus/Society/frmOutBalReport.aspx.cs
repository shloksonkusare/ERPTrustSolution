using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERPTrust.Campus.Society
{
    public partial class frmOutBalReport : System.Web.UI.Page
    {
        string query, CollegeConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            Session["Heading"] = "Outstanding Balance Report";

            if (!Page.IsPostBack)
            {
                query = "select CollegeName,Id from TrustMaster";
                BindControl.DropDownList(query, ddlClg, "CollegeName", "Id", false);

                if (ddlClg.Items.Count > 0)
                {
                    ChangeCollege(sender, e);
                }
            }
        }

        protected string GetCollegeConnectionString()
        {
            if (ViewState["CollegeConnectionString"] == null)
            {
                using (Server server = new ERPTrust.Server())
                {
                    server.Parameters.Clear();
                    server.Parameters.AddWithValue("@Id", ddlClg.SelectedValue);
                    DataRow row = server.DataRow("select DataSource,InitialCatalog,UserID,Password from TrustMaster where Id=@Id;", CommandType.Text);

                    ViewState["CollegeConnectionString"] = $"Data Source={row["DataSource"]?.ToString()};Initial Catalog={row["InitialCatalog"]?.ToString()};User ID={row["UserID"]?.ToString()};Password={row["Password"]?.ToString()};Connection Timeout=3600";
                }
            }

            return ViewState["CollegeConnectionString"].ToString();
        }

        protected void ChangeCollege(object sender, EventArgs e)
        {
            ViewState["CollegeConnectionString"] = null;
            CollegeConnectionString = "";

            try
            {
                BindAcadYear(); BindClass(); BindBranch(); BindGrid();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void BindAcadYear()
        {
            CollegeConnectionString = GetCollegeConnectionString();
            query = "select distinct StudAcadYear from studentacaddetails order by StudAcadYear desc;";
            BindControl.DropDownList(query, ddlAcadYear, "StudAcadYear", "StudAcadYear", false, CollegeConnectionString);
        }

        protected void BindClass()
        {
            if (ddlClg.Items.Count > 0 && ddlAcadYear.Items.Count > 0)
            {
                CollegeConnectionString = GetCollegeConnectionString();
                BindControl.DropDownList($"select distinct StudClass from studentacaddetails where StudAcadYear='{ddlAcadYear.SelectedValue}'", ddlStudClass, "StudClass", "StudClass", true, CollegeConnectionString);
            }
        }

        protected void BindBranch()
        {
            if (ddlClg.Items.Count > 0)
            {
                CollegeConnectionString = GetCollegeConnectionString();
                query = "select BranchName,BranchCode from branchmaster order by BranchName";
                BindControl.DropDownList(query, ddlBranch, "BranchName", "BranchCode", true,CollegeConnectionString);
            }
        }

        protected void BindGrid()
        {
            if (ddlClg.Items.Count > 0 && ddlAcadYear.Items.Count > 0 && ddlStudClass.Items.Count > 0 && ddlBranch.Items.Count > 0)
            {
                CollegeConnectionString = GetCollegeConnectionString();
                
                query = "select b.studid,b.StudFirstName+' '+b.StudMiddleName+' '+b.StudLastName as Name,";
                query += " (select Description from Parametermaster where ReferenceID='CT' and DescriptionID=b.StudCommunityID) as Category,";
                query += " (select BranchName from branchmaster where BranchCode=a.BranchCode and ClassLevel=a.ClassLevel) as BranchName";
                query += " from studentacaddetails a inner join studentmaster b on a.studid=b.studid";
                query += " where a.StudAcadYear='" + ddlAcadYear.SelectedValue + "' ";
                query += (ddlStudClass.SelectedValue == "-1" ? "" : " and a.StudClass='" + ddlStudClass.SelectedValue + "' ");
                query += (ddlBranch.SelectedValue == "-1" ? "" : " and a.BranchCode=" + ddlBranch.SelectedValue);
                query += " order by Name";

                BindControl.GridView(gvDetails, query, CollegeConnectionString);
            }
            else
            {
                gvDetails.DataSource = null; gvDetails.DataBind();
            }
        }

        protected void ddlAcadYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindClass(); BindGrid();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void ddlStudClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void gvDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CollegeConnectionString = GetCollegeConnectionString();

                string studid = (e.Row.FindControl("lblstudid") as Label).Text;
                using (Server server = new Server(CollegeConnectionString))
                {
                    query = "select sum(FeePayable) as FeePayable,sum(FeePaid) as FeePaid,sum(FeePayable)-sum(FeePaid) as Balance";
                    query += " from studentacaddetails where StudAcadYear='" + ddlAcadYear.SelectedValue + "' and studid=" + studid;
                    query += (ddlStudClass.SelectedValue == "-1" ? "" : " and StudClass='" + ddlStudClass.SelectedValue + "' ");
                    query += (ddlBranch.SelectedValue == "-1" ? "" : " and BranchCode='" + ddlBranch.SelectedValue + "' ");

                    DataRow row = server.DataRow(query, CommandType.Text);
                    if (row != null)
                    {
                        (e.Row.FindControl("lblPayable") as Label).Text = row["FeePayable"].ToString();
                        (e.Row.FindControl("lblPaid") as Label).Text = row["FeePaid"].ToString();
                        (e.Row.FindControl("lblBalance") as Label).Text = row["Balance"].ToString();
                    }
                }
            }
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void gvDetails_DataBound(object sender, EventArgs e)
        {
            try
            {
                if (gvDetails.FooterRow != null)
                {
                    double FeePayable = 0, Balance = 0, FeePaid = 0;

                    foreach (GridViewRow row in gvDetails.Rows)
                    {
                        FeePayable += double.Parse((row.FindControl("lblPayable") as Label).Text);
                        Balance += double.Parse((row.FindControl("lblBalance") as Label).Text);
                        FeePaid += double.Parse((row.FindControl("lblPaid") as Label).Text);
                    }

                    Label lblfFeePayable = gvDetails.FooterRow.FindControl("lblPayableTotal") as Label;
                    Label lblfBalance = gvDetails.FooterRow.FindControl("lblBalanceTotal") as Label;
                    Label lblfFeePaid = gvDetails.FooterRow.FindControl("lblPaidTotal") as Label;

                    lblfFeePayable.Text = (double.Parse(lblfFeePayable.Text) + FeePayable).ToString();
                    lblfBalance.Text = (double.Parse(lblfBalance.Text) + Balance).ToString();
                    lblfFeePaid.Text = (double.Parse(lblfFeePaid.Text) + FeePaid).ToString();
                }
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }
    }
}