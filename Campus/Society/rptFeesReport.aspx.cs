using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
//using CrystalDecisions.Enterprise;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.Reporting;
using System.Configuration;

namespace ERPTrust.Campus.Society
{
    public partial class rptFeesReport : System.Web.UI.Page
    {
        ReportDocument crReportDocument;
        TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
        int Rbook = 0;  // temporary, check in source file, it is a shared variable, which page assign value to it check and use

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    ReportEngine("~\\Report\\rptEnggAccountWiseAbstract.rpt");

                    CrystalReportViewer1.ReportSource = crReportDocument;

                    crReportDocument.ExportToDisk(ExportFormatType.PortableDocFormat, Server.MapPath("~/application_.pdf"));

                    Response.Redirect("~/application_.pdf");
                }
                catch (Exception er)
                {
                    lblMsg.Text = er.Message;
                }
            }
        }

        protected void ReportEngine(string rptNm)
        {
            crReportDocument = new ReportDocument();
            string _ReportSource = System.Web.HttpContext.Current.Server.MapPath(rptNm);
            crReportDocument.Load(_ReportSource);

            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["DBServerName"].ToString();
            crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["ErpDB"].ToString();
            crConnectionInfo.UserID = ConfigurationSettings.AppSettings["DBUserName"].ToString();
            crConnectionInfo.Password = ConfigurationSettings.AppSettings["DBPassword"].ToString();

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