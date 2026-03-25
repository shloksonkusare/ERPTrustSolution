using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.DataVisualization.Charting;
using System.Drawing;
using System.Threading;

namespace ERPTrust.Campus.Society
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string CollegeConnectionString;
        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            Session["Heading"] = "Detail Dashboard";

            try
            {
                if (!Page.IsPostBack)
                {
                    MultiView1.ActiveViewIndex = 0;

                    query = "select CollegeName,Id from TrustMaster";
                    BindControl.DropDownList(query, ddlClg, "CollegeName", "Id", false);

                    if (ddlClg.Items.Count > 0)
                    {
                        ChangeCollege(sender, e);
                    }
                }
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

        protected void Show()
        {
            if (ddlClg.Items.Count > 0 && ddlAcadYear.Items.Count > 0)
            {
                if (MultiView1.ActiveViewIndex == 0)
                {
                    BindAdmissionGraph();
                }
                else if (MultiView1.ActiveViewIndex == 1)
                {
                    CollegeConnectionString = GetCollegeConnectionString();

                    query = "select Description,DescriptionID from parametermaster where ReferenceID='CL' order by DescriptionID;";
                    BindControl.DropDownList(query, ddlClassLevel, "Description", "DescriptionID", false, CollegeConnectionString);

                    query = "select RptBookName,RptBookNo from receiptbook order by RptBookNo;";
                    BindControl.DropDownList(query, ddlFeeType, "RptBookName", "RptBookNo", false, CollegeConnectionString);

                    BindFeeGraph(); BindFeeTypeGV();
                }
                else if (MultiView1.ActiveViewIndex == 2)
                {
                    BindHistoryChart(); BindHistory();
                }
                else if (MultiView1.ActiveViewIndex == 3)
                {
                    BindOutstandingGrid();
                }
                else if (MultiView1.ActiveViewIndex == 4)
                {
                    BindCategoryDetailsChart();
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
                BindAcadYear(); Show();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void ChangeView(object sender, EventArgs e)
        {
            try
            {
                MultiView1.ActiveViewIndex = int.Parse((sender as Button).CommandArgument);
                Show();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        //Related To View 1
        protected void BindAdmissionGraph()
        {
            CollegeConnectionString = GetCollegeConnectionString();

            using (Server server = new Server(CollegeConnectionString))
            {
                Thread t = new Thread(BindInstitutionHealthData);
                t.Start();
                // Admission Menu
                string AcadYear = ddlAcadYear.SelectedValue;

                Chart1.Series[0].Name = AcadYear;

                DataSet ds = new DataSet();
                server.Parameters.Clear();
                server.Fill(ds, "Select_DashBoard", CommandType.StoredProcedure);

                if (ds.Tables.Count > 0 ? ds.Tables[0].Rows.Count > 0 : false)
                {
                    DataColumnCollection dcc = ds.Tables[0].Columns;
                    string boy = "B" + AcadYear.Replace('-', '_'), girl = "G" + AcadYear.Replace('-', '_');
                    AcadYear = "Tot" + AcadYear.Replace('-', '_');
                    if (dcc.Contains(AcadYear))
                    {
                        Chart1.ChartAreas[0].AxisX.Title = "Class";
                        Chart1.ChartAreas[0].AxisY.Title = "No of Students";

                        Chart1.DataSource = ds; Chart1.DataBind();

                        Chart1.Series[0].XValueMember = "Stud_Class";
                        Chart1.Series[0].YValueMembers = AcadYear;

                        Chart1.ChartAreas[0].AxisX.Interval = 1;

                        //for (int i = 0; i < ds.Tables[0].Rows.Count; ++i)
                        //{
                        //    string b = ds.Tables[0].Rows[i][boy].ToString();
                        //    string g = ds.Tables[0].Rows[i][girl].ToString();

                        //    Series s = Chart1.Series[i];
                        //    s.ToolTip = $"M : {b} F : {g}";
                        //}
                    }
                }
            }
        }

        //Related To View 1
        protected void BindInstitutionHealthData()
        {
            string health = "";
            CollegeConnectionString = GetCollegeConnectionString();

            using (Server server = new Server(CollegeConnectionString))
            {
                query = $@"select
                            --Total Admissions
                            cast((select COUNT(distinct studid) from studentacaddetails where StudStatus='A' and  
	                        convert(datetime,floor(cast(isnull(StudAdmissionDate,getdate()-1) as float)),103)<=convert(datetime,floor(cast(getdate() as float)),103) 
	                        and StudAcadYear='{ddlAcadYear.SelectedValue}') as nvarchar(20))
                            +'|'+
                            --Todays Admissions
                            cast((select COUNT(distinct studid) from studentacaddetails where StudStatus='A' and 
	                        convert(datetime,floor(cast(isnull(StudAdmissionDate,getdate()-1) as float)),103)=convert(datetime,floor(cast(getdate() as float)),103) 
	                        and StudAcadYear='{ddlAcadYear.SelectedValue}') as nvarchar(20))
                            +'|'+
                            --Total Fees Collection
                            cast((select cast(isnull(Sum(isnull(paidAmt,0)),0) as decimal(18,2)) from feescollectiondetails where  
	                        convert(datetime,floor(cast(receiptdate as float)),103)<=convert(datetime,floor(cast(getdate() as float)),103) --and rptbookno=1 
	                        and cancelled='N' and curracadyear='{ddlAcadYear.SelectedValue}') as nvarchar(20))
                            +'|'+
                            --Todays  Fees Collection
                            cast((select cast(isnull(Sum(isnull(paidAmt,0)),0) as decimal(18,2)) from feescollectiondetails where 
	                        convert(datetime,floor(cast(receiptdate as float)),103)=convert(datetime,floor(cast(getdate() as float)),103) --and rptbookno=1 
	                        and cancelled='N' and curracadyear='{ddlAcadYear.SelectedValue}') as nvarchar(20))";

                server.Parameters.Clear();
                health = server.ExecuteScalar(query, CommandType.Text).ToString();
            }

            if (health.ToString().Length == 0)
            {
                lblTotalAdmissions.Text = "00000";
                lblTodaysAdmissions.Text = "00000";
                lblTotalFeesCollection.Text = "00000";
                lblTodaysFeesCollection.Text = "00000";
            }
            else
            {
                string[] a = health.Split('|');
                lblTotalAdmissions.Text = a[0];
                lblTodaysAdmissions.Text = a[1];
                lblTotalFeesCollection.Text = a[2];
                lblTodaysFeesCollection.Text = a[3];
            }
        }

        //Related To View 2
        protected void BindFeeGraph()
        {
            try
            {
                CollegeConnectionString = GetCollegeConnectionString();

                using (Server server = new Server(CollegeConnectionString))
                {
                    List<string> feeType = new List<string>();
                    List<float> amount = new List<float>();
                    float amt;
                    string temp;

                    foreach (ListItem item in ddlFeeType.Items)
                    {
                        server.Parameters.Clear();
                        server.Parameters.AddWithValue("@year", ddlAcadYear.SelectedValue);
                        server.Parameters.AddWithValue("@FeeType", int.Parse(item.Value));
                        server.Parameters.AddWithValue("@ClassLevel", ddlClassLevel.SelectedItem.Value.ToString());
                        server.Parameters.AddWithValue("@StartDate", (string.IsNullOrEmpty(txtFromDate.Text) ? null : (DateTime?)DateTime.Parse(txtFromDate.Text)));
                        server.Parameters.AddWithValue("@EndDate", (string.IsNullOrEmpty(txtEndDate.Text) ? null : (DateTime?)DateTime.Parse(txtEndDate.Text)));

                        DataSet ds = new DataSet();
                        server.Fill(ds, "Bind_Fee_Graph_Trust", CommandType.StoredProcedure);

                        if (ds.Tables.Count > 0 ? ds.Tables[0].Rows.Count > 0 : false)
                        {
                            feeType.Add(item.Text); //Fee Type Name

                            temp = ds.Tables[0].Rows[0]["TotalAmount"].ToString();
                            amt = float.Parse(temp != string.Empty ? temp : "0");
                            amount.Add(amt);    // Fee Type Amount
                        }
                    }

                    Chart2.Series[0].Points.DataBindXY(feeType, amount);
                    Chart2.Series[0].Label = "Rs.#VALY\n#PERCENT{P2}";
                    Chart2.Series[0].LegendText = "#VALX";
                    Chart2.ChartAreas[0].AxisX.Interval = 1;
                    Chart2.Palette = ChartColorPalette.None;
                    Chart2.PaletteCustomColors = new Color[] { ColorTranslator.FromHtml("#8F84C2"), ColorTranslator.FromHtml("#6EB0D8"), ColorTranslator.FromHtml("#7CCBB2"),
                    ColorTranslator.FromHtml("#BAE3B5"),ColorTranslator.FromHtml("#EDF8B5"),ColorTranslator.FromHtml("#FEE9AE"),ColorTranslator.FromHtml("#FEC286"),
                    ColorTranslator.FromHtml("#F68765"),ColorTranslator.FromHtml("#DE6876"),ColorTranslator.FromHtml("#FE5DA0")};
                }
            }
            catch (Exception err)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('" + err.Message.ToString() + "');", true);
            }
        }

        //Related To View 2
        protected void BindFeeTypeGV()
        {
            try
            {
                CollegeConnectionString = GetCollegeConnectionString();
                using (Server server = new Server(CollegeConnectionString))
                {
                    FeeTypeGV.DataSource = null; FeeTypeGV.DataBind();

                    server.Parameters.Clear();
                    server.Parameters.AddWithValue("@year", ddlAcadYear.SelectedValue);
                    server.Parameters.AddWithValue("@FeeType", int.Parse(ddlFeeType.SelectedValue));
                    server.Parameters.AddWithValue("@ClassLevel", ddlClassLevel.SelectedItem.Value);
                    server.Parameters.AddWithValue("@StartDate", (string.IsNullOrEmpty(txtFromDate.Text) ? null : (DateTime?)DateTime.Parse(txtFromDate.Text)));
                    server.Parameters.AddWithValue("@EndDate", (string.IsNullOrEmpty(txtEndDate.Text) ? null : (DateTime?)DateTime.Parse(txtEndDate.Text)));

                    DataSet ds = new DataSet();
                    server.Fill(ds, "Bind_FeeType_Table_Trust", CommandType.StoredProcedure);

                    if (ds.Tables.Count > 0 ? ds.Tables[0].Rows.Count > 0 : false)
                    {
                        lblMsg.Visible = false;
                        FeeTypeGV.DataSource = ds;
                        FeeTypeGV.DataBind();
                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "For fee type " + ddlFeeType.SelectedItem.Text.ToString() + " there is no data";
                    }
                }
            }
            catch (Exception err)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Javascript", "alert('" + err.Message.ToString() + "');", true);
            }
        }

        protected void ddlClassLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindFeeGraph(); BindFeeTypeGV();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected DataTable getHistoryTable()
        {
            CollegeConnectionString = GetCollegeConnectionString();
            DataTable data = new DataTable();
            using (Server server = new Server(CollegeConnectionString))
            {
                server.Parameters.Clear();
                query = $@"select (select b.RptBookName from receiptbook b where b.RptBookNo=a.RptBookNo) as RptBookName, case when sum(a.PaidAmt) is null then 0 else sum(a.PaidAmt) end as Total
                            from feescollectiondetails a where a.Cancelled = 'N' and a.CashBank = 'bank' and a.AcadYear = '{ddlAcadYear.SelectedValue}' group by a.RptBookNo";
                server.Fill(data, query, CommandType.Text);
            }
            return data;
        }

        //Related To View 3
        protected void BindHistoryChart()
        {
            DataTable data = getHistoryTable();
            chartOnFeesColl.Series[0].Name = ddlAcadYear.SelectedValue;
            if (data != null ? data.Rows.Count > 0 : false)
            {
                chartOnFeesColl.ChartAreas[0].AxisX.Title = "Reciept Head";
                chartOnFeesColl.ChartAreas[0].AxisY.Title = "Online Fees Collected";

                chartOnFeesColl.DataSource = data; chartOnFeesColl.DataBind();

                chartOnFeesColl.Series[0].XValueMember = data.Columns[0].ColumnName;
                chartOnFeesColl.Series[0].YValueMembers = data.Columns[1].ColumnName;

                chartOnFeesColl.ChartAreas[0].AxisX.Interval = 1;
            }
        }

        //Related To View 3
        protected void BindHistory()
        {
            query = "";
            CollegeConnectionString = GetCollegeConnectionString();

            using (Server server = new Server(CollegeConnectionString))
            {
                DataTable data = new DataTable();
                query = $@"select 
	                    (select case when sum(PaidAmt) is null then 0 else sum(PaidAmt) end as Total from feescollectiondetails 
	                    where Cancelled='N' and CashBank='bank' and AcadYear='{ddlAcadYear.SelectedValue}') as Total,

	                    (select case when sum(a.PaidAmt) is null then 0 else sum(a.PaidAmt) end as Total from 
	                    ( 
		                    select PaidAmt,cast(ReceiptDate as date) as RptDate 
		                    from feescollectiondetails 
		                    where Cancelled='N' and CashBank='bank' and AcadYear='{ddlAcadYear.SelectedValue}'
	                    ) as a where a.RptDate=cast(GETDATE() as date)) as Today";

                server.Parameters.Clear();
                server.Fill(data, query, CommandType.Text);

                if (data.Rows.Count > 0)
                {
                    lblTotalFeeCollection.Text = data.Rows[0]["Total"]?.ToString();
                    lblTodayFeeCollection.Text = data.Rows[0]["Today"]?.ToString();
                }
            }

            gvOnlineFeesCollection.DataSource = getHistoryTable(); gvOnlineFeesCollection.DataBind();
        }

        //Related To View 4
        protected void BindOutstandingGrid()
        {
            CollegeConnectionString = GetCollegeConnectionString();
            query = $"select StudClass,sum(FeePayable) as FeePayable,sum(FeePayable) - sum(FeePaid) as Balance,sum(FeePaid) as FeePaid from studentacaddetails where StudAcadYear = '{ddlAcadYear.SelectedValue}' group by StudClass; ";
            BindControl.GridView(gvOutstanding, query, CollegeConnectionString);
        }

        //Related To View 5
        protected void BindCategoryDetailsChart()
        {
            CollegeConnectionString = GetCollegeConnectionString();
            using (Server server = new Server(CollegeConnectionString))
            {
                query = $@"select (select Description from parametermaster where ReferenceID='CT' and DescriptionID=b.StudCommunityID) as Category,
                            count(b.StudCommunityID) as Total from studentacaddetails a
                            inner join studentmaster b on a.StudID=b.StudID
                            where a.StudStatus='A' and  
                            convert(datetime,floor(cast(isnull(a.StudAdmissionDate,getdate()-1) as float)),103)<=convert(datetime,floor(cast(getdate() as float)),103) 
                            and a.StudAcadYear='{ddlAcadYear.SelectedValue}'
                            group by b.StudCommunityID
                            order By Category";

                DataTable data = new DataTable();
                server.Parameters.Clear();
                server.Fill(data, query, CommandType.Text);

                chCategoryDetails.Series[0].Name = ddlAcadYear.SelectedValue;
                if (data != null ? data.Rows.Count > 0 : false)
                {
                    chCategoryDetails.ChartAreas[0].AxisX.Title = "Category";
                    chCategoryDetails.ChartAreas[0].AxisY.Title = "Total Admissions";

                    chCategoryDetails.DataSource = data; chCategoryDetails.DataBind();

                    chCategoryDetails.Series[0].XValueMember = data.Columns[0].ColumnName;
                    chCategoryDetails.Series[0].YValueMembers = data.Columns[1].ColumnName;

                    chCategoryDetails.ChartAreas[0].AxisX.Interval = 1;
                }
            }
        }

        protected void gvOutstanding_DataBound(object sender, EventArgs e)
        {
            try
            {
                if (gvOutstanding.FooterRow != null)
                {
                    double FeePayable = 0, Balance = 0, FeePaid = 0;

                    foreach (GridViewRow row in gvOutstanding.Rows)
                    {
                        FeePayable += double.Parse((row.FindControl("lblFeePayable") as Label).Text);
                        Balance += double.Parse((row.FindControl("lblBalance") as Label).Text);
                        FeePaid += double.Parse((row.FindControl("lblFeePaid") as Label).Text);
                    }

                    Label lblfFeePayable = gvOutstanding.FooterRow.FindControl("lblfFeePayable") as Label;
                    Label lblfBalance = gvOutstanding.FooterRow.FindControl("lblfBalance") as Label;
                    Label lblfFeePaid = gvOutstanding.FooterRow.FindControl("lblfFeePaid") as Label;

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

        protected void ddlAcadYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Show();
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }
    }
}