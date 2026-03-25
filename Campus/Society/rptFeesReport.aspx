<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="rptFeesReport.aspx.cs" Inherits="ERPTrust.Campus.Society.rptFeesReport" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<%@ OutputCache Duration="1" VaryByParam="*" %>
<!DOCTYPE html>

<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title></title>
</head>
<body>
    <form runat="server">
        <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" HasRefreshButton="True"
            GroupTreeImagesFolderUrl="  /" SeparatePages="True" DisplayToolbar="True"
            Font-Bold="False" BestFitPage="True" PrintMode="ActiveX" />
        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
    </form>
</body>
</html>
