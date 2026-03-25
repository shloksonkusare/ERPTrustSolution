using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace ERPTrust.Campus.Society
{
    public partial class Home : System.Web.UI.Page
    {
        string CollegeConnectionString;
        string query;

        //   protected void Page_Load(object sender, EventArgs e)
        //   {
        //       if (Session["UserLogId"] == null)
        //           Response.Redirect("~/Default.aspx");

        //       Session["Heading"] = "Quick Dashboard";

        //       if (!Page.IsPostBack)
        //       {
        //           BindControl.GridView(gvClgNames, "select *,'Data Source='+DataSource+';Initial Catalog='+InitialCatalog+';User ID='+UserID+';Password='+Password+';Connection Timeout=3600' as CollegeConnectionString from TrustMaster");
        //       }
        //   }

        //   protected void gvClgNames_RowDataBound(object sender, GridViewRowEventArgs e)
        //   {
        //       if (e.Row.RowType == DataControlRowType.DataRow)
        //       {
        //           CollegeConnectionString = (e.Row.FindControl("lblCollegeConnectionString") as Label).Text;
        //           DropDownList ddlAcadYear = e.Row.FindControl("ddlAcadYear") as DropDownList;

        //           BindControl.DropDownList("select distinct StudAcadYear from studentacaddetails order by StudAcadYear desc;",
        //               ddlAcadYear, "StudAcadYear", "StudAcadYear", false, CollegeConnectionString);

        //           BindData(e.Row);
        //       }
        //   }

        //   protected void BindData(GridViewRow row)
        //   {
        //       CollegeConnectionString = (row.FindControl("lblCollegeConnectionString") as Label).Text;
        //       using (Server server = new Server(CollegeConnectionString))
        //       {
        //           DropDownList ddlAcadYear = row.FindControl("ddlAcadYear") as DropDownList;
        //           Label lblTotalAdmissions = row.FindControl("lblTotalAdmissions") as Label;
        //           Label lblTodaysFeesCollection = row.FindControl("lblTodaysFeesCollection") as Label;
        //           Button btnTodaysFeesCollection = row.FindControl("btnTodaysFeesCollection") as Button;
        //           Label lblPayable = row.FindControl("lblPayable") as Label;
        //           Label lblPaid = row.FindControl("lblPaid") as Label;
        //           Label lblBalance = row.FindControl("lblBalance") as Label;

        //           if (ddlAcadYear.Items.Count > 0)
        //           {
        //               // Bind Total Admissions

        //               query = $@"select
        //                       --Total Admissions
        //                       cast((select COUNT(distinct studid) from studentacaddetails where StudStatus='A' and  
        //                    convert(datetime,floor(cast(isnull(StudAdmissionDate,getdate()-1) as float)),103)<=convert(datetime,floor(cast(getdate() as float)),103) 
        //                    and StudAcadYear='{ddlAcadYear.SelectedValue}') as nvarchar(20))
        //                       +'|'+
        //                       --Todays Admissions
        //                       cast((select COUNT(distinct studid) from studentacaddetails where StudStatus='A' and 
        //                    convert(datetime,floor(cast(isnull(StudAdmissionDate,getdate()-1) as float)),103)=convert(datetime,floor(cast(getdate() as float)),103) 
        //                    and StudAcadYear='{ddlAcadYear.SelectedValue}') as nvarchar(20))
        //                       +'|'+
        //                       --Total Fees Collection
        //                       cast((select cast(isnull(Sum(isnull(paidAmt,0)),0) as decimal(18,2)) from feescollectiondetails where  
        //                    convert(datetime,floor(cast(receiptdate as float)),103)<=convert(datetime,floor(cast(getdate() as float)),103) --and rptbookno=1 
        //                    and cancelled='N' and curracadyear='{ddlAcadYear.SelectedValue}') as nvarchar(20))
        //                       +'|'+
        //                       --Todays  Fees Collection
        //                       cast((select cast(isnull(Sum(isnull(paidAmt,0)),0) as decimal(18,2)) from feescollectiondetails where 
        //                    convert(datetime,floor(cast(receiptdate as float)),103)=convert(datetime,floor(cast(getdate() as float)),103) --and rptbookno=1 
        //                    and cancelled='N' and curracadyear='{ddlAcadYear.SelectedValue}') as nvarchar(20))";

        //               server.Parameters.Clear();
        //               string health = server.ExecuteScalar(query, CommandType.Text).ToString();

        //               if (health.ToString().Length == 0)
        //               {
        //                   lblTotalAdmissions.Text = "00000";
        //                   lblTodaysFeesCollection.Text = "00000";
        //                   btnTodaysFeesCollection.Text = "00000";
        //               }
        //               else
        //               {
        //                   string[] a = health.Split('|');
        //                   lblTotalAdmissions.Text = a[0];
        //                   lblTodaysFeesCollection.Text = a[3];
        //                   btnTodaysFeesCollection.Text = a[3];
        //               }

        //               //Bind Payable Paid Balance

        //               query = $@"select StudClass,sum(FeePayable) as FeePayable,sum(FeePayable) - sum(FeePaid) as Balance,sum(FeePaid) as FeePaid   
        //                           from studentacaddetails where StudAcadYear='{ddlAcadYear.SelectedValue}' group by StudClass;";

        //               DataTable data = new DataTable();
        //               server.Parameters.Clear();
        //               server.Fill(data, query, CommandType.Text);

        //               double FeePayable = 0, FeePaid = 0, Balance = 0;
        //               foreach (DataRow row1 in data.Rows)
        //               {
        //                   FeePayable += double.Parse(row1["FeePayable"].ToString());
        //                   FeePaid += double.Parse(row1["FeePaid"].ToString());
        //                   Balance += double.Parse(row1["Balance"].ToString());
        //               }
        //               lblPayable.Text = FeePayable.ToString();
        //               lblPaid.Text = FeePaid.ToString();
        //               lblBalance.Text = Balance.ToString();
        //           }
        //       }
        //   }

        //   protected void ddlAcadYear_SelectedIndexChanged(object sender, EventArgs e)
        //   {
        //       GridViewRow row = (sender as DropDownList).Parent.Parent as GridViewRow;
        //       BindData(row); gvClgNames_DataBound(sender, e);
        //   }

        //   protected void btnDetails_Click(object sender, EventArgs e)
        //   {
        //       GridViewRow row = (sender as Button).Parent.Parent as GridViewRow;
        //       DropDownList ddlAcadYear = row.FindControl("ddlAcadYear") as DropDownList;

        //       if (ddlAcadYear.Items.Count > 0)
        //       {
        //           CollegeConnectionString = (row.FindControl("lblCollegeConnectionString") as Label).Text;

        //           query = $"select StudClass,sum(FeePayable) as FeePayable,sum(FeePayable) - sum(FeePaid) as Balance,sum(FeePaid) as FeePaid from studentacaddetails where StudAcadYear = '{ddlAcadYear.SelectedValue}' group by StudClass; ";
        //           BindControl.GridView(gvDetails, query, CollegeConnectionString);

        //           ModalPopupExtender1.Show();
        //       }
        //   }

        //   protected void gvClgNames_DataBound(object sender, EventArgs e)
        //   {
        //       try
        //       {
        //           if (gvClgNames.FooterRow != null)
        //           {
        //               double TotalAdmissions = 0, TodaysFeesCollection = 0, FeePayable = 0, Balance = 0, FeePaid = 0;

        //               foreach (GridViewRow row in gvClgNames.Rows)
        //               {
        //                   TotalAdmissions += double.Parse((row.FindControl("lblTotalAdmissions") as Label).Text);
        //                   TodaysFeesCollection += double.Parse((row.FindControl("lblTodaysFeesCollection") as Label).Text);
        //                   FeePayable += double.Parse((row.FindControl("lblPayable") as Label).Text);
        //                   Balance += double.Parse((row.FindControl("lblBalance") as Label).Text);
        //                   FeePaid += double.Parse((row.FindControl("lblPaid") as Label).Text);
        //               }

        //               Label lblTotalAdmissions = gvClgNames.FooterRow.FindControl("lblAdmissionsTotal") as Label;
        //               Label lblTodaysFeesCollectionTotal = gvClgNames.FooterRow.FindControl("lblTodaysFeesCollectionTotal") as Label;
        //               Label lblfFeePayable = gvClgNames.FooterRow.FindControl("lblPayableTotal") as Label;
        //               Label lblfBalance = gvClgNames.FooterRow.FindControl("lblBalanceTotal") as Label;
        //               Label lblfFeePaid = gvClgNames.FooterRow.FindControl("lblPaidTotal") as Label;

        //               lblTotalAdmissions.Text = (TotalAdmissions).ToString();
        //               lblTodaysFeesCollectionTotal.Text = (TodaysFeesCollection).ToString();
        //               lblfFeePayable.Text = (FeePayable).ToString();
        //               lblfBalance.Text = (Balance).ToString();
        //               lblfFeePaid.Text = (FeePaid).ToString();

        //               //lblTotalAdmissions.Text = (double.Parse(lblTotalAdmissions.Text) + TotalAdmissions).ToString();
        //               //lblTodaysFeesCollectionTotal.Text = (double.Parse(lblTodaysFeesCollectionTotal.Text) + TodaysFeesCollection).ToString();
        //               //lblfFeePayable.Text = (double.Parse(lblfFeePayable.Text) + FeePayable).ToString();
        //               //lblfBalance.Text = (double.Parse(lblfBalance.Text) + Balance).ToString();
        //               //lblfFeePaid.Text = (double.Parse(lblfFeePaid.Text) + FeePaid).ToString();
        //           }
        //       }
        //       catch (Exception er)
        //       {
        //           popUp.Message = er.Message; popUp.Show();
        //       }
        //   }

        //   protected void btnTodaysFeesCollection_Click(object sender, EventArgs e)
        //   {
        //       GridViewRow row = (sender as Button).Parent.Parent as GridViewRow;
        //       CollegeConnectionString = (row.FindControl("lblCollegeConnectionString") as Label).Text;

        //       query = @"select c.ClassId,isnull(d.paidAmt,0) as PaidAmt from classmaster c
        //left join(
        //	select b.StudClass,sum(a.paidAmt) as paidAmt from feescollectiondetails a
        //	left join studentacaddetails b on a.studid=b.studid and a.acadyear=b.studacadyear
        //	where a.Cancelled='N' 
        //	and convert(datetime,floor(cast(a.receiptdate as float)),103)=convert(datetime,floor(cast(getdate() as float)),103) 
        //	group by b.StudClass
        //) as d on c.ClassId=d.StudClass
        //order by c.ClassId;";

        //       BindControl.GridView(gvTodaysCollection, query, CollegeConnectionString);

        //       ModalPopupExtender2.Show();
        //   }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            Session["Heading"] = "Quick Dashboard";

            if (!IsPostBack)
            {
                BindControl.GridView(gvClgNames,
                    @"SELECT *,
                    'Data Source=' + DataSource + 
                    ';Initial Catalog=' + InitialCatalog +
                    ';User ID=' + UserID + 
                    ';Password=' + Password + 
                    ';Connection Timeout=5'
                    AS CollegeConnectionString
                    FROM TrustMaster");
            }
        }

        protected void gvClgNames_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string conn = (e.Row.FindControl("lblCollegeConnectionString") as Label).Text;
                DropDownList ddlAcadYear = e.Row.FindControl("ddlAcadYear") as DropDownList;

                try
                {
                    BindControl.DropDownList(
                        "SELECT DISTINCT StudAcadYear FROM studentacaddetails ORDER BY StudAcadYear DESC",
                        ddlAcadYear, "StudAcadYear", "StudAcadYear", false, conn);

                    if (!IsPostBack)
                    {
                        BindData(e.Row, conn);
                    }
                }
                catch
                {
                    SetErrorValues(e.Row);
                }
            }
        }

        protected void BindData(GridViewRow row, string conn)
        {
            try
            {
                using (Server server = new Server(conn))
                {
                    DropDownList ddlAcadYear = row.FindControl("ddlAcadYear") as DropDownList;
                    if (ddlAcadYear == null || ddlAcadYear.Items.Count == 0)
                        return;

                    string year = ddlAcadYear.SelectedValue;

                    Label lblTotalAdmissions = row.FindControl("lblTotalAdmissions") as Label;
                    Label lblTodaysFeesCollection = row.FindControl("lblTodaysFeesCollection") as Label;
                    Button btnTodaysFeesCollection = row.FindControl("btnTodaysFeesCollection") as Button;
                    Label lblPayable = row.FindControl("lblPayable") as Label;
                    Label lblPaid = row.FindControl("lblPaid") as Label;
                    Label lblBalance = row.FindControl("lblBalance") as Label;

                    // =============================
                    // MAIN DASHBOARD QUERY
                    // =============================
                    string query = $@"
                    SELECT 
                        COUNT(DISTINCT CASE WHEN s.StudStatus='A' 
                            AND CAST(ISNULL(s.StudAdmissionDate, GETDATE()) AS DATE) <= CAST(GETDATE() AS DATE)
                            THEN s.studid END) AS TotalAdmissions,

                        SUM(CASE WHEN CAST(f.receiptdate AS DATE) = CAST(GETDATE() AS DATE)
                            THEN ISNULL(f.paidAmt,0) ELSE 0 END) AS TodaysFees

                    FROM studentacaddetails s
                    LEFT JOIN feescollectiondetails f 
                        ON s.studid = f.studid 
                        AND s.StudAcadYear = f.curracadyear

                    WHERE s.StudAcadYear = '{year}'";

                    DataTable dt = new DataTable();
                    server.Fill(dt, query, CommandType.Text);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        lblTotalAdmissions.Text = Convert.ToString(dr["TotalAdmissions"]);
                        lblTodaysFeesCollection.Text = Convert.ToString(dr["TodaysFees"]);
                        btnTodaysFeesCollection.Text = Convert.ToString(dr["TodaysFees"]);
                    }

                    // =============================
                    // FEES SUMMARY
                    // =============================
                    string feeQuery = $@"
                    SELECT 
                        SUM(FeePayable) AS FeePayable,
                        SUM(FeePaid) AS FeePaid,
                        SUM(FeePayable - FeePaid) AS Balance
                    FROM studentacaddetails
                    WHERE StudAcadYear = '{year}'";

                    DataTable feeDt = new DataTable();
                    server.Fill(feeDt, feeQuery, CommandType.Text);

                    if (feeDt.Rows.Count > 0)
                    {
                        DataRow dr = feeDt.Rows[0];

                        lblPayable.Text = Convert.ToDouble(dr["FeePayable"] ?? 0).ToString("0.00");
                        lblPaid.Text = Convert.ToDouble(dr["FeePaid"] ?? 0).ToString("0.00");
                        lblBalance.Text = Convert.ToDouble(dr["Balance"] ?? 0).ToString("0.00");
                    }
                }
            }
            catch
            {
                SetErrorValues(row);
            }
        }

        private void SetErrorValues(GridViewRow row)
        {
            (row.FindControl("lblTotalAdmissions") as Label).Text = "-";
            (row.FindControl("lblTodaysFeesCollection") as Label).Text = "-";
            (row.FindControl("btnTodaysFeesCollection") as Button).Text = "-";
            (row.FindControl("lblPayable") as Label).Text = "0";
            (row.FindControl("lblPaid") as Label).Text = "0";
            (row.FindControl("lblBalance") as Label).Text = "0";
        }

        protected void ddlAcadYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = (sender as DropDownList).NamingContainer as GridViewRow;
            string conn = (row.FindControl("lblCollegeConnectionString") as Label).Text;

            BindData(row, conn);
        }

        protected void btnDetails_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as Button).NamingContainer as GridViewRow;
            DropDownList ddlAcadYear = row.FindControl("ddlAcadYear") as DropDownList;

            if (ddlAcadYear.Items.Count > 0)
            {
                string conn = (row.FindControl("lblCollegeConnectionString") as Label).Text;

                string query = $@"
                SELECT StudClass,
                       SUM(FeePayable) AS FeePayable,
                       SUM(FeePaid) AS FeePaid,
                       SUM(FeePayable - FeePaid) AS Balance
                FROM studentacaddetails
                WHERE StudAcadYear = '{ddlAcadYear.SelectedValue}'
                GROUP BY StudClass";

                BindControl.GridView(gvDetails, query, conn);

                ModalPopupExtender1.Show();
            }
        }

        protected void btnTodaysFeesCollection_Click(object sender, EventArgs e)
        {
            GridViewRow row = (sender as Button).NamingContainer as GridViewRow;
            string conn = (row.FindControl("lblCollegeConnectionString") as Label).Text;

            string query = @"
            SELECT c.ClassId,
                   ISNULL(d.paidAmt,0) AS PaidAmt
            FROM classmaster c
            LEFT JOIN (
                SELECT b.StudClass, SUM(a.paidAmt) AS paidAmt
                FROM feescollectiondetails a
                LEFT JOIN studentacaddetails b 
                    ON a.studid = b.studid AND a.acadyear = b.studacadyear
                WHERE a.Cancelled='N'
                AND CAST(a.receiptdate AS DATE) = CAST(GETDATE() AS DATE)
                GROUP BY b.StudClass
            ) d ON c.ClassId = d.StudClass
            ORDER BY c.ClassId";

            BindControl.GridView(gvTodaysCollection, query, conn);

            ModalPopupExtender2.Show();
        }
        protected void gvClgNames_DataBound(object sender, EventArgs e)
        {
            if (gvClgNames.FooterRow == null) return;

            double TotalAdmissions = 0, TodaysFees = 0, Payable = 0, Paid = 0, Balance = 0;

            foreach (GridViewRow row in gvClgNames.Rows)
            {
                TotalAdmissions += SafeToDouble(row.FindControl("lblTotalAdmissions") as Label);
                TodaysFees += SafeToDouble(row.FindControl("lblTodaysFeesCollection") as Label);
                Payable += SafeToDouble(row.FindControl("lblPayable") as Label);
                Paid += SafeToDouble(row.FindControl("lblPaid") as Label);
                Balance += SafeToDouble(row.FindControl("lblBalance") as Label);
            }

            (gvClgNames.FooterRow.FindControl("lblAdmissionsTotal") as Label).Text = TotalAdmissions.ToString();
            (gvClgNames.FooterRow.FindControl("lblTodaysFeesCollectionTotal") as Label).Text = TodaysFees.ToString();
            (gvClgNames.FooterRow.FindControl("lblPayableTotal") as Label).Text = Payable.ToString("0.00");
            (gvClgNames.FooterRow.FindControl("lblPaidTotal") as Label).Text = Paid.ToString("0.00");
            (gvClgNames.FooterRow.FindControl("lblBalanceTotal") as Label).Text = Balance.ToString("0.00");
        }
        private double SafeToDouble(Label lbl)
        {
            if (lbl == null || string.IsNullOrWhiteSpace(lbl.Text))
                return 0;

            double val;
            return double.TryParse(lbl.Text, out val) ? val : 0;
        }
    }
}