using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using System.Text;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace ERPTrust.Campus.Society
{
    public partial class frmAccountWiseAbstract : System.Web.UI.Page
    {
        ReportDocument crReportDocument;
        TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();

        string StrFilter;
        string Can;

        string CollegeConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserLogId"] == null)
                Response.Redirect("~/Default.aspx");

            Session["Heading"] = "Account Wise Abstract";

            if (!Page.IsPostBack)
            {
                BindDropDownList("select CollegeName,Id from TrustMaster", ddlClg, "CollegeName", "Id", false);
                ChangeCollege(sender, e);
            }
        }

        protected void BindDropDownList(string query, DropDownList ddl, string DataTextField, string DataValueField, bool selectOption)
        {
            try
            {
                using (Server server = new Server())
                {
                    DataTable data = new DataTable();
                    server.Fill(data, query, CommandType.Text);
                    BindControl.DropDownList(data, ddl, DataTextField, DataValueField, selectOption);
                }
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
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
                if (ddlClg.Items.Count > 0)
                {
                    CollegeConnectionString = GetCollegeConnectionString();

                    BindControl.DropDownList("select distinct studacadyear from(select distinct studAcadYear from studentacaddetails  where StudStatus<>'O' union all select DescriptionID as studAcadYear from parametermaster where ReferenceId = 'ACADYEAR') as temp order by studacadyear desc",
                         ddlAcadYr, "studacadyear", "studacadyear", false, CollegeConnectionString);

                    ddlAcadYr_SelectedIndexChanged(sender, e);
                    ddlRptBookTyp_SelectedIndexChanged(sender, e);
                }
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void ddlAcadYr_SelectedIndexChanged(object sender, EventArgs e)
        {
            CollegeConnectionString = GetCollegeConnectionString();
            ddlCourseLevel.Items.Clear();
            BindControl.DropDownList("select distinct Description,DescriptionID from Parametermaster where ReferenceID='CL'",
                ddlCourseLevel, "Description", "DescriptionID", false, CollegeConnectionString);
            ddlCourseLevel.Items.Insert(0, "-");

            ddlCourseLevel_SelectedIndexChanged(sender, e);
        }

        protected void ddlCourseLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            CollegeConnectionString = GetCollegeConnectionString();
            ddlClass.Items.Clear();
            BindControl.DropDownList("SELECT distinct ClassID From classmaster where ClassLevel='" + ddlCourseLevel.SelectedValue + "' order by ClassID ",
                ddlClass, "ClassID", "ClassID", false, CollegeConnectionString);
            ddlClass.Items.Insert(0, "-");

            ddlClass_SelectedIndexChanged(sender, e); ddlRptBookTyp_SelectedIndexChanged(sender, e);
        }

        protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            CollegeConnectionString = GetCollegeConnectionString();
            ddlBranch.Items.Clear();
            BindControl.DropDownList("Select BranchName,BranchCode from branchmaster where ClassLevel='" + ddlCourseLevel.SelectedValue + "' order by BranchName ",
                ddlBranch, "BranchName", "BranchCode", false, CollegeConnectionString);
            ddlBranch.Items.Insert(0, "-");

            ddlBranch_SelectedIndexChanged(sender, e);
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            CollegeConnectionString = GetCollegeConnectionString();
            ddlRptBookTyp.Items.Clear();
            BindControl.DropDownList("Select RptBookNo,RptBookName from receiptbook",
                ddlRptBookTyp, "RptBookName", "RptBookNo", false, CollegeConnectionString);
        }

        protected void FillTempFeeCollection()
        {
            CollegeConnectionString = GetCollegeConnectionString();
            using (Server server = new Server(CollegeConnectionString))
            {
                int c = server.ExecuteNonQuery("Delete from FeeExFeesCollection ", CommandType.Text);

                string sqlStr = " ";
                if (StrFilter == "")
                    sqlStr = "Insert feeexfeescollection Select  FeesID,Fee_Description,StudAdmnFormNo,StudStatus,FeesReceiptNo,Amount,Receiptdate,RptBookNo,BranchName,ConSch,ClassLevel,AdmType As AdmnType,CashBank,StudGrNo,Category As Catrgoty,PaidAmt,ClassID,BankAcNo,StudSemester,FeeType,Title,[Name],BankName,ChequeNo,ChqDDDate,NetAmt,Cancelled,AcadYear,CurrAcadYear,Flag,FeePayable,FeePaid,BaseAcadYear,UserStudID ,StudID ,FeeTypeName,Remark As Remarks,RptNos,ChqDDAmt,SrNo,AmountRefund,StudEnrollNo,ShortName,FeeNetAmt from qfees ";
                else
                    sqlStr = "Insert feeexfeescollection Select  FeesID,Fee_Description,StudAdmnFormNo,StudStatus,FeesReceiptNo,Amount,Receiptdate,RptBookNo,BranchName,ConSch,ClassLevel,AdmType As AdmnType,CashBank,StudGrNo,Category As Catrgoty,PaidAmt,ClassID,BankAcNo,StudSemester,FeeType,Title,[Name],BankName,ChequeNo,ChqDDDate,NetAmt,Cancelled,AcadYear,CurrAcadYear,Flag,FeePayable,FeePaid,BaseAcadYear,UserStudID ,StudID ,FeeTypeName,Remark As Remarks,RptNos,ChqDDAmt,SrNo,AmountRefund,StudEnrollNo,ShortName,FeeNetAmt from qfees where " + StrFilter;

                c = server.ExecuteNonQuery(sqlStr, CommandType.Text);

                sqlStr = " ";
                sqlStr = "Insert feeexfeescollection Select  FeesID,Fee_Description,StudAdmnFormNo,StudStatus,FeesReceiptNo,Amount,Receiptdate,RptBookNo,BranchName,ConSch,ClassLevel,AdmType As AdmnType,CashBank,StudGrNo,Category As Catrgoty,PaidAmt,ClassID,BankAcNo,StudSemester,FeeType,Title,[Name],BankName,ChequeNo,ChqDDDate,NetAmt,Cancelled,AcadYear,CurrAcadYear,Flag,FeePayable,FeePaid,BaseAcadYear,UserStudID ,StudID ,FeeTypeName,Remark As Remarks,RptNos,ChqDDAmt,SrNo,AmountRefund,StudEnrollNo,ShortName,FeeNetAmt From qExFees where " + (StrFilter == "" ? "" : StrFilter + " and ") + " StudID>0 and Amount>0";
                c = server.ExecuteNonQuery(sqlStr, CommandType.Text);
            }
        }

        protected bool FillTableFee()
        {
            if (ddlCourseLevel.Text != "" && ddlCourseLevel.Text != "-" && ddlClass.Text != "-"
                && ddlBranch.Text != "" && ddlBranch.Text != "-" && ddlAcadYr.Text != ""
                && ddlAcadYr.Text != "-" && ddlClass.Text != "-" && ddlClass.Text != "")
            {
                using (Server server = new Server(CollegeConnectionString))
                {
                    DataTable datas = new DataTable();
                    server.Fill(datas, "Select_Temp_Fee_Sch", CommandType.StoredProcedure, new Dictionary<string, object>()
                    {
                        { "@AcadYear", ddlAcadYr.SelectedItem.Text},
                        { "@ClassLevel", ddlCourseLevel.SelectedValue},
                        { "@StudClass", ddlClass.SelectedItem.Text},
                        { "@Branch", ddlBranch.SelectedValue}
                    });
                }
                return true;
            }
            else
                return false;
        }

        protected void chkbDate_CheckedChanged(object sender, EventArgs e)
        {
            txtDateFrom.Enabled = chkbDate.Checked; txtTo.Enabled = chkbDate.Checked;
        }

        protected void ddlRptBookTyp_SelectedIndexChanged(object sender, EventArgs e)
        {
            CollegeConnectionString = GetCollegeConnectionString();
            BindControl.CheckBoxList("select feename,feeid from feesmaster where classlevel='" + ddlCourseLevel.SelectedValue + "' and receiptbookno='" + ddlRptBookTyp.SelectedValue + "' order by feename",
                     ckbFeesList, "feename", "feeid", CollegeConnectionString);

            foreach (ListItem item in ckbFeesList.Items)
                item.Selected = true;
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            StrFilter = " ";
            DateTime DateFrom = DateTime.Now, DateTo = DateTime.Now;
            if (chkbDate.Checked)
            {
                txtDateFrom.Enabled = true; txtTo.Enabled = true;
                DateFrom = DateTime.Parse(txtDateFrom.Text);
                DateTo = DateTime.Parse(txtTo.Text);
            }
            else
            {
                txtDateFrom.Enabled = false; txtTo.Enabled = false;
            }

            if (ddlAcadYr.Text != "")
                StrFilter = "CurrAcadYear='" + ddlAcadYr.Text + "' and Cancelled='N' ";

            if (chkbDate.Checked)
            {
                if (Can == "Y")
                    StrFilter = (StrFilter == "" ? "" : StrFilter + " and ") + "Amount>0 and ReceiptDate>='" + DateFrom.ToString("yyyy-MM-dd") + "' And ReceiptDate<='" + DateTo.ToString("yyyy-MM-dd") + "'";
                else
                    StrFilter = (StrFilter == "" ? "" : StrFilter + " and ") + "Amount>0 and ReceiptDate>='" + DateFrom.ToString("yyyy-MM-dd") + "' And ReceiptDate<='" + DateTo.ToString("yyyy-MM-dd") + "'";
            }

            if (ddlCourseLevel.Text != "" && ddlCourseLevel.Text != "-")
                StrFilter = (StrFilter == "" ? "" : StrFilter + " and ") + "ClassLevel='" + ddlCourseLevel.SelectedValue.ToString() + "'";

            if (ddlClass.Text != "" && ddlClass.Text != "-")
                StrFilter = (StrFilter == "" ? "" : StrFilter + " and ") + "ClassID='" + ddlClass.SelectedItem.ToString() + "'";

            if (ddlBranch.Text != "" && ddlBranch.Text != "-")
                StrFilter = (StrFilter == "" ? "" : StrFilter + " and ") + "BranchName='" + ddlBranch.SelectedItem.ToString() + "'";

            if (ddlRptBookTyp.Text != "")
                StrFilter = (StrFilter == "" ? "" : StrFilter + " and ") + "RptBookNo=" + ddlRptBookTyp.SelectedValue.ToString() + "";

            StringBuilder feeIdList = new StringBuilder();
            foreach (ListItem item in ckbFeesList.Items)
            {
                if (item.Selected)
                    feeIdList.Append(item.Value + ",");
            }
            feeIdList.Remove(feeIdList.ToString().LastIndexOf(","), 1);
            if (feeIdList.Length > 0)
                StrFilter += " and FeesId IN (" + feeIdList.ToString() + " )";
            FillTempFeeCollection();

            try
            {
                ReportEngine("~\\Report\\rptEnggAccountWiseAbstract.rpt");
                crReportDocument.ExportToDisk(ExportFormatType.PortableDocFormat, Server.MapPath("~/application_.pdf"));
                //Response.Redirect("~/application_.pdf");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "str", "window.open('../../application_.pdf','_blank');", true);
            }
            catch (Exception er)
            {
                popUp.Message = er.Message; popUp.Show();
            }
        }

        protected void ReportEngine(string rptNm)
        {
            crReportDocument = new ReportDocument();
            string _ReportSource = System.Web.HttpContext.Current.Server.MapPath(rptNm);
            crReportDocument.Load(_ReportSource);

            ConnectionInfo crConnectionInfo = new ConnectionInfo();

            using (Server server = new ERPTrust.Server())
            {
                server.Parameters.Clear();
                server.Parameters.AddWithValue("@Id", ddlClg.SelectedValue);
                DataRow row = server.DataRow("select DataSource,InitialCatalog,UserID,Password from TrustMaster where Id=@Id;", CommandType.Text);

                crConnectionInfo.ServerName = row["DataSource"]?.ToString();
                crConnectionInfo.DatabaseName = row["InitialCatalog"]?.ToString();
                crConnectionInfo.UserID = row["UserID"]?.ToString();
                crConnectionInfo.Password = row["Password"]?.ToString();
            }

            Tables CrTables = crReportDocument.Database.Tables;
            foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            {
                crtableLogoninfo = CrTable.LogOnInfo;
                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                CrTable.ApplyLogOnInfo(crtableLogoninfo);
            }
        }
    }
}
