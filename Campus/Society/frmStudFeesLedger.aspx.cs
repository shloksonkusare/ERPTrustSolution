using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ERPTrust.Campus.Society
{
    public partial class frmStudFeesLedger : System.Web.UI.Page
    {
        string sqlStr = "", studid = "", studusername = "", query, CollegeConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            Session["Heading"] = "Student Fees Ledger";

            if (!Page.IsPostBack)
            {
                query = "select CollegeName,Id from TrustMaster";
                BindControl.DropDownList(query, ddlClg, "CollegeName", "Id", false);

                if (ddlClg.Items.Count > 0)
                {
                    ChangeCollege(sender, e);
                }

                BindContextKey();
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

        protected void BindAcadYear()
        {
            query = "select distinct StudAcadYear from studentacaddetails order by StudAcadYear desc;";
            CollegeConnectionString = GetCollegeConnectionString();
            BindControl.DropDownList(query, ddlAcadYear, "StudAcadYear", "StudAcadYear", false, CollegeConnectionString);
        }

        protected void BindContextKey()
        {
            if (ddlClg.Items.Count > 0 && ddlAcadYear.Items.Count > 0)
                aceStudName.ContextKey = ddlClg.SelectedValue + "," + ddlAcadYear.SelectedValue;
            else
                aceStudName.ContextKey = "";
        }

        protected void ChangeCollege(object sender, EventArgs e)
        {
            ViewState["CollegeConnectionString"] = null;
            CollegeConnectionString = "";

            Clear();
            try
            {
                BindAcadYear(); BindContextKey();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void ddlAcadYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            Clear();
            try
            {
                BindContextKey();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void txtStudName_TextChanged(object sender, EventArgs e)
        {
            lblName.Text = lblBranch.Text = "";

            GetStudId();
            DataSet ds = new DataSet();
            CollegeConnectionString = GetCollegeConnectionString();
            using (Server server = new Server(CollegeConnectionString))
            {
                server.Parameters.AddWithValue("@PRN", studusername.Trim());
                server.Fill(ds, "FeesPaidAbstract_Select_StudData", CommandType.StoredProcedure);
            }

            if (ds.Tables.Count > 0 ? ds.Tables[0].Rows.Count > 0 : false)
            {
                ViewState["ClassLevel"] = ds.Tables[0].Rows[0][5].ToString();
                ViewState["StudId"] = ds.Tables[0].Rows[0][6].ToString();
                DataTable dtg = new DataTable();
                dtg = ds.Tables[0];
                Repeater1.DataSource = dtg;
                Repeater1.DataBind();
                Context.Session["studphoto"] = ds.Tables[1].Rows[0][1].ToString();
                lblName.Text = ds.Tables[1].Rows[0][0].ToString();
                lblBranch.Text = ds.Tables[1].Rows[0][2].ToString();
                //Image1.ImageUrl = "handler.ashx";
            }
            else
            {
                Repeater1.DataSource = null; Repeater1.DataBind();
                GVDetail.DataSource = null; GVDetail.DataBind();
                txtStudName.Text = "";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "str", "alert('Please Check Name');", true);
            }
        }

        protected void GetStudId()
        {
            try
            {
                string[] arr;
                if (txtStudName.Text != "-" && txtStudName.Text != "")
                {
                    txtStudName.Text = txtStudName.Text.Trim();
                    arr = txtStudName.Text.Split(' ');
                    arr[0] = arr[0].Replace("_", " ");
                    arr[1] = arr[1].Replace("_", " ");
                    arr[2] = arr[2].Replace("_", " ");

                    if (arr.Length == 3)
                    {
                        sqlStr = "select distinct a.studusername,a.StudID from StudentMaster a inner join studentacaddetails b on a.Studid=b.StudId where StudFirstName='"
                            + arr[1] + "' and StudMiddleName='" + arr[2] + "' and StudLastName='" + arr[0] + "' and studStatus='A' and b.StudAcadYear='" + ddlAcadYear.SelectedValue + "'";
                        if (sqlStr != "")
                        {
                            CollegeConnectionString = GetCollegeConnectionString();
                            using (Server server = new Server(CollegeConnectionString))
                            {
                                server.Parameters.Clear();
                                server.ExecuteReader(sqlStr, CommandType.Text);
                                if (server.DataReader.HasRows)
                                {
                                    while (server.DataReader.Read())
                                    {
                                        studusername = server.DataReader[0].ToString();
                                        studid = server.DataReader[1].ToString();
                                    }
                                }
                                else
                                    studusername = "";
                                server.closeDataReader();
                            }
                        }
                    }
                    else
                        txtStudName.Text = "";
                }
            }
            catch (Exception er)
            { }
        }

        protected void GVDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (double.Parse(e.Row.Cells[2].Text) > 0)
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                else
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
            }
        }

        protected void Clear()
        {
            txtStudName.Text = lblName.Text = lblBranch.Text = "";
            Repeater1.DataSource = null; Repeater1.DataBind();
            GVDetail.DataSource = null; GVDetail.DataBind();
        }

        protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            GridView gv = e.Item.FindControl("GVMain") as GridView;
            DataSet ds = new DataSet();

            CollegeConnectionString = GetCollegeConnectionString();
            using (Server server = new Server(CollegeConnectionString))
            {
                server.Parameters.AddWithValue("@StudId", ViewState["StudId"].ToString());
                server.Parameters.AddWithValue("@ClsLevel", ViewState["ClassLevel"].ToString());
                server.Parameters.AddWithValue("@AcadYear", (e.Item.FindControl("lblAcadYear") as Label).Text);
                server.Fill(ds, "FeesPaidAbstract_Select_FeesMain", CommandType.StoredProcedure);
            }

            gv.DataSource = ds; gv.DataBind();
        }

        protected void CheckBox_CheckedChange(object sender, EventArgs e)
        {
            CheckBox ckb = sender as CheckBox;
            string sen = ckb.ClientID;
            GridViewRow gvrow = ckb.Parent.Parent as GridViewRow;
            GridView gv = ckb.Parent.Parent.Parent.Parent as GridView;

            DataSet ds = new DataSet();
            try
            {
                CollegeConnectionString = GetCollegeConnectionString();
                using (Server server = new Server(CollegeConnectionString))
                {
                    server.Parameters.AddWithValue("@StudId", ViewState["StudId"].ToString());
                    server.Parameters.AddWithValue("@AcadYear", (Repeater1.Items[int.Parse(gv.ClientID.Substring(37, 1))].FindControl("lblAcadYear") as Label).Text);
                    server.Parameters.AddWithValue("@ClsLevel", ViewState["ClassLevel"].ToString());
                    server.Parameters.AddWithValue("@FeeRecNo", int.Parse((gvrow.FindControl("lblreciptno") as Label).Text));
                    server.Parameters.AddWithValue("@RptBookNo", int.Parse((gvrow.FindControl("lblRptBookNo") as Label).Text));
                    server.Fill(ds, "FeesPaidAbstract_Select_FeesDetails", CommandType.StoredProcedure);
                }
            }
            catch (Exception er)
            {
                ds = null;
            }

            GVDetail.DataSource = ds; GVDetail.DataBind();

            foreach (RepeaterItem item in Repeater1.Items)
            {
                gv = item.FindControl("GVMain") as GridView;
                foreach (GridViewRow row in gv.Rows)
                {
                    ckb = row.FindControl("CheckBox1") as CheckBox;
                    if (ckb.ClientID != sen)
                        ckb.Checked = false;
                }
            }
        }
    }
}