<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/Society/Mst_Society.Master" AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs" Inherits="ERPTrust.Campus.Society.Dashboard" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/PopUp.ascx" TagName="PopUp" TagPrefix="UC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <UC:PopUp ID="popUp" runat="server" lblMessageCssClass="text-danger" />
    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
        <ProgressTemplate>
            <asp:Image ID="imgWaitIcon" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/Images/Loading.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="container-fluid">
                <div class="row my-2">
                    <div class="col-lg-6 mx-auto">
                        <div class="form-group">
                            <asp:Label ID="lblClg" runat="server" Text="College Name" CssClass="control-label"></asp:Label>
                            <asp:DropDownList ID="ddlClg" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnSelectedIndexChanged="ChangeCollege">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-lg-6 mx-auto">
                        <div class="form-group">
                            <asp:Label ID="lblAcadYear" runat="server" Text="Academic Year" CssClass="control-label"></asp:Label>
                            <asp:DropDownList ID="ddlAcadYear" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlAcadYear_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-12">
                        <asp:Button ID="btnAdmission" runat="server" Text="Admission" CssClass="btn btn-warning" OnClick="ChangeView"
                            CommandArgument="0" />
                        <asp:Button ID="btnFees" runat="server" Text="Fees" CssClass="btn btn-warning" OnClick="ChangeView"
                            CommandArgument="1" />
                        <asp:Button ID="btnOnlineFeesColl" runat="server" Text="Online Fees Colection" CssClass="btn btn-warning"
                            OnClick="ChangeView" CommandArgument="2" />
                        <asp:Button ID="Button1" runat="server" Text="Collection & Outstanding Status" CssClass="btn btn-warning"
                            OnClick="ChangeView" CommandArgument="3" />
                        <asp:Button ID="Button2" runat="server" Text="Categorywise Admissions" CssClass="btn btn-warning"
                            OnClick="ChangeView" CommandArgument="4" />
                    </div>
                </div>

                <div class="row mt-2">
                    <div class="col-lg-12">
                        <asp:MultiView ID="MultiView1" runat="server">
                            <asp:View ID="View1" runat="server">
                                <div class="container-fluid border rounded">
                                    <div class="row">
                                        <div class="col-lg-auto">
                                            <asp:Chart ID="Chart1" runat="server" Height="450px" Width="700px">
                                                <Series>
                                                    <asp:Series Name="Series1" Color="74, 105, 133" Font="Arial, 9pt"
                                                        IsValueShownAsLabel="true"
                                                        IsXValueIndexed="true" Legend="Legend1">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="ChartArea1">
                                                        <AxisY LineColor="White" TitleFont="Arial, 12pt">
                                                            <MajorGrid LineColor="Silver" />
                                                            <MajorTickMark LineColor="Silver" />
                                                        </AxisY>
                                                        <AxisX TitleFont="Arial, 12pt" IsLabelAutoFit="false">
                                                            <MajorGrid Enabled="false" />
                                                            <MajorTickMark IntervalOffsetType="Auto" LineColor="Silver" />
                                                            <LabelStyle Angle="45" Font="Arial, 9pt" />
                                                        </AxisX>
                                                    </asp:ChartArea>
                                                </ChartAreas>
                                                <Legends>
                                                    <asp:Legend BorderColor="Silver" Font="Arial, 9.75pt" IsTextAutoFit="false" Name="Legend1">
                                                        <Position Height="7" Width="20" X="82" Y="4" />
                                                    </asp:Legend>
                                                </Legends>
                                                <Titles>
                                                    <asp:Title Font="Arial, 12pt, style=Bold" Name="Title1" Text="Student Academic Information">
                                                    </asp:Title>
                                                </Titles>
                                            </asp:Chart>
                                        </div>
                                        <div class="col-lg-auto p-3">
                                            <div class="card bg-warning shadow" style="width: 220px;">
                                                <div class="card-body">
                                                    <center>
                                                        <asp:Label ID="lblTotalAdmissions" runat="server" CssClass="h2 text-dark"
                                                            Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <span class="h5 text-dark">Total admissions</span>
                                                    </center>
                                                </div>
                                            </div>
                                            <div class="card bg-warning shadow my-2" style="width: 220px;">
                                                <div class="card-body">
                                                    <center>
                                                        <asp:Label ID="lblTodaysAdmissions" runat="server" CssClass="h2 text-dark" Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <span class="h5 text-dark">Todays admissions</span>
                                                    </center>
                                                </div>
                                            </div>
                                            <div class="card bg-warning shadow" style="width: 220px;">
                                                <div class="card-body">
                                                    <center>
                                                        <asp:Label ID="lblTotalFeesCollection" runat="server" CssClass="h2 text-dark" Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <span class="h5 text-dark">Total collection</span>
                                                    </center>
                                                </div>
                                            </div>
                                            <div class="card bg-warning shadow my-2" style="width: 220px;">
                                                <div class="card-body">
                                                    <center>
                                                        <asp:Label ID="lblTodaysFeesCollection" runat="server" CssClass="h2 text-dark" Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <span class="h5 text-dark">Todays Collection</span>
                                                    </center>
                                                </div>
                                            </div>

                                            <%--<div class="card">
                                        <div class="card-header">
                                            <font style="font-family: Arial; font-size: 14pt;color:black;">Admissions</font>
                                            <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="frmAdmissionsDetailsDashboard.aspx"
                                                Style="font-family: Arial; font-size: 13pt; padding-left: 100px;" CssClass="btn-link" Text="Details"></asp:LinkButton>
                                        </div>
                                        <div class="card-body">
                                            <font style="font-family: Arial; font-size: 12pt; font-weight: bold;"></font>
                                            <div style="text-align: right; width: 100%; height: 28px;">
                                                
                                            </div>


                                            <font style="font-family: Arial; font-size: 12pt; font-weight: bold; padding-left: 10px;"></font>
                                            <div style="text-align: right; width: 100%; height: 28px;">
                                                
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card mt-2">
                                        <div class="card-header">
                                            <font style="font-family: Arial; font-size: 14pt;color:black;">Fees</font>
                                            <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="frmFeesDetailsDashboard.aspx"
                                                Style="font-family: Arial; font-size: 13pt; padding-left: 150px;">Details</asp:LinkButton>
                                        </div>
                                        <div class="card-body">
                                            <font style="font-family: Arial; font-size: 12pt; font-weight: bold;"></font>
                                            <div style="text-align: right; width: 100%; height: 28px;">
                                                
                                            </div>


                                            <font style="font-family: Arial; font-size: 12pt; font-weight: bold; padding-left: 10px;"></font>
                                            <div style="text-align: right; width: 100%; height: 28px;">
                                                
                                            </div>
                                        </div>
                                    </div>--%>
                                        </div>
                                    </div>
                                </div>
                            </asp:View>
                            <asp:View ID="View2" runat="server">
                                <div class="container-fluid border rounded p-3">
                                    <div class="row my-2">
                                        <div class="col-lg-auto">
                                            <asp:Label ID="lblClassLevel" runat="server" Text="Class Level" CssClass="control-label"></asp:Label>
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlClassLevel" runat="server" AutoPostBack="true" CssClass="form-control rounded"
                                                        OnSelectedIndexChanged="ddlClassLevel_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="col-lg-auto">
                                            <asp:Label ID="lblFeeType" runat="server" Text="Fee Type" CssClass="control-label"></asp:Label>
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlFeeType" runat="server" AutoPostBack="true" CssClass="form-control rounded"
                                                        OnSelectedIndexChanged="ddlClassLevel_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        </div>
                                        <div class="row">
                                        <div class="col-lg-auto">
                                            <asp:Label ID="lblFromDate" runat="server" Text="From Date" CssClass="control-label"></asp:Label>
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control rounded"
                                                        OnTextChanged="ddlClassLevel_SelectedIndexChanged" AutoPostBack="true"></asp:TextBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="col-lg-auto">
                                            <asp:Label ID="lblEndDate" runat="server" Text="End Date" CssClass="control-label"></asp:Label>
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtEndDate" runat="server" TextMode="Date" CssClass="form-control rounded"
                                                        OnTextChanged="ddlClassLevel_SelectedIndexChanged" AutoPostBack="true"></asp:TextBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <div class="row my-2">
                                        <div class="col-lg">
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                <ContentTemplate>
                                                    <asp:Chart ID="Chart2" runat="server" Height="400px" Width="500px" ImageType="Png">
                                                        <Legends>
                                                            <asp:Legend Alignment="Center" Docking="Right" IsTextAutoFit="false" Name="Default"
                                                                LegendStyle="Column" Title="Fees Type\n\n" Font="Arial, 11pt" TitleFont="Arial, 12pt, style=Bold">
                                                            </asp:Legend>
                                                        </Legends>
                                                        <Series>
                                                            <asp:Series Name="Series1" ChartType="Pie" Font="Arial, 12pt"
                                                                CustomProperties="Exploded=true">
                                                            </asp:Series>
                                                        </Series>
                                                        <ChartAreas>
                                                            <asp:ChartArea Name="ChartArea1" BorderWidth="0">
                                                                <Area3DStyle Enable3D="true" />
                                                            </asp:ChartArea>
                                                        </ChartAreas>
                                                    </asp:Chart>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="col">
                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblMsg" runat="server" Visible="false" Text="" Font-Size="11pt" Font-Names="Arial" ForeColor="Red" Font-Bold="true"></asp:Label>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <div align="center" style="overflow-y: auto; height: 400px; width: 100%;">
                                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                    <ContentTemplate>
                                                        <asp:GridView ID="FeeTypeGV" runat="server" AutoGenerateColumns="false"
                                                            CssClass="table-sm table-bordered" HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White">
                                                            <Columns>
                                                                <asp:BoundField DataField="FeesHead" HeaderText="Fees Head"></asp:BoundField>
                                                                <asp:BoundField DataField="CashTotal" HeaderText="Cash Total"
                                                                    ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                                                <asp:BoundField DataField="BankTotal" HeaderText="Bank Total"
                                                                    ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                                                <asp:BoundField DataField="ChalTotal" HeaderText="Chalan Total"
                                                                    ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                                                <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount"
                                                                    ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:View>
                            <asp:View ID="View3" runat="server">
                                <div class="container-fluid border">
                                    <asp:LinkButton ID="lbtnOnFeesDetails" runat="server" Text="Online Fees Collection Details"
                                        CssClass="btn btn-link"></asp:LinkButton>
                                    <div class="row">
                                        <div class="col-md-auto">
                                            <asp:Chart ID="chartOnFeesColl" runat="server" Height="450px" Width="700px" CssClass="w-100">
                                                <Series>
                                                    <asp:Series Name="Series1" Color="74, 105, 133" Font="Arial, 9pt" IsValueShownAsLabel="true"
                                                        IsXValueIndexed="true" Legend="Legend1">
                                                    </asp:Series>
                                                </Series>
                                                <ChartAreas>
                                                    <asp:ChartArea Name="ChartArea1">
                                                        <AxisY LineColor="White" TitleFont="Arial, 12pt">
                                                            <MajorGrid LineColor="Silver" />
                                                            <MajorTickMark LineColor="Silver" />
                                                        </AxisY>
                                                        <AxisX TitleFont="Arial, 12pt" IsLabelAutoFit="false">
                                                            <MajorGrid Enabled="false" />
                                                            <MajorTickMark IntervalOffsetType="Auto" LineColor="Silver" />
                                                            <LabelStyle Angle="45" Font="Arial, 9pt" />
                                                        </AxisX>
                                                    </asp:ChartArea>
                                                </ChartAreas>
                                                <Legends>
                                                    <asp:Legend BorderColor="Silver" Font="Arial, 9.75pt" IsTextAutoFit="false" Name="Legend1">
                                                        <Position Height="7" Width="20" X="82" Y="4" />
                                                    </asp:Legend>
                                                </Legends>
                                                <Titles>
                                                    <asp:Title Font="Arial, 12pt, style=Bold" Name="Title1" Text="Online Fees Collection">
                                                    </asp:Title>
                                                </Titles>
                                            </asp:Chart>
                                        </div>
                                        <div class="col-md-auto p-3">
                                            <div class="card bg-warning shadow" style="width: 250px;">
                                                <div class="card-body">
                                                    <center>
                                                        <asp:Label ID="lblTotalFeeCollection" runat="server" CssClass="h2 text-dark"
                                                            Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <span class="h5 text-dark">Total Fees Collection</span>
                                                    </center>
                                                </div>
                                            </div>
                                            <div class="card bg-warning shadow my-2" style="width: 250px;">
                                                <div class="card-body">
                                                    <center>
                                                        <asp:Label ID="lblTodayFeeCollection" runat="server" CssClass="h2 text-dark" Font-Bold="true"></asp:Label>
                                                        <br />
                                                        <span class="h5 text-dark">Todays Fees Collection</span>
                                                    </center>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel1"
                                    TargetControlID="lbtnOnFeesDetails"
                                    CancelControlID="imgbtnCancel">
                                </ajaxToolkit:ModalPopupExtender>

                                <asp:Panel ID="Panel1" runat="server">
                                    <div class="card shadow-lg w-auto" style="background-color: whitesmoke">
                                        <div class="card-body">
                                            <div class="card-header">
                                                <span class="h5">Online Fees Collection Details</span>
                                                <asp:ImageButton ID="imgbtnCancel" runat="server" AlternateText="Close" CssClass="pull-right"
                                                    ImageUrl="~/Images/cancel_btn1.jpg" Width="20px" />
                                            </div>
                                            <asp:GridView ID="gvOnlineFeesCollection" runat="server" CssClass="table table-bordered table-hover"
                                                AutoGenerateColumns="false" EmptyDataText="Data Not Found" EmptyDataRowStyle-ForeColor="Red">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr No">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Receipt Head">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRptBookName" runat="server" Text='<%# Bind("RptBookName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Collection">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("Total") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </asp:View>
                            <asp:View ID="View4" runat="server">
                                <div class="container-fluid">
                                    <div style="overflow: auto; height: 300px">
                                        <asp:GridView ID="gvOutstanding" runat="server" CssClass="table table-sm table-bordered table-hover"
                                            AutoGenerateColumns="false" ShowFooter="true" OnDataBound="gvOutstanding_DataBound"
                                            FooterStyle-CssClass="bg-secondary text-white" HeaderStyle-BackColor="#4a6985"
                                            HeaderStyle-ForeColor="White">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Class">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblClass" runat="server" Text='<%# Bind("StudClass") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="FeePayable">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFeePayable" runat="server" Text='<%# Bind("FeePayable") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblfFeePayable" runat="server" Text="0"></asp:Label>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="FeePaid">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFeePaid" runat="server" Text='<%# Bind("FeePaid") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblfFeePaid" runat="server" Text="0"></asp:Label>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Balance">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBalance" runat="server" Text='<%# Bind("Balance") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lblfBalance" runat="server" Text="0"></asp:Label>
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </asp:View>

                            <asp:View ID="View5" runat="server">
                                <div class="container-fluid">
                                    <asp:Chart ID="chCategoryDetails" runat="server" Height="450px" Width="900px">
                                        <Series>
                                            <asp:Series Name="Series1" Color="74, 105, 133" Font="Arial, 9pt" IsValueShownAsLabel="true"
                                                IsXValueIndexed="true" Legend="Legend1">
                                            </asp:Series>
                                        </Series>
                                        <ChartAreas>
                                            <asp:ChartArea Name="ChartArea1">
                                                <AxisY LineColor="White" TitleFont="Arial, 12pt">
                                                    <MajorGrid LineColor="Silver" />
                                                    <MajorTickMark LineColor="Silver" />
                                                </AxisY>
                                                <AxisX TitleFont="Arial, 12pt" IsLabelAutoFit="false">
                                                    <MajorGrid Enabled="false" />
                                                    <MajorTickMark IntervalOffsetType="Auto" LineColor="Silver" />
                                                    <LabelStyle Angle="45" Font="Arial, 9pt" />
                                                </AxisX>
                                            </asp:ChartArea>
                                        </ChartAreas>
                                        <Legends>
                                            <asp:Legend BorderColor="Silver" Font="Arial, 9.75pt" IsTextAutoFit="false" Name="Legend1">
                                                <Position Height="7" Width="15" X="82" Y="4" />
                                            </asp:Legend>
                                        </Legends>
                                        <Titles>
                                            <asp:Title Font="Arial, 12pt, style=Bold" Name="Title1" Text="Categorywise Admissions">
                                            </asp:Title>
                                        </Titles>
                                    </asp:Chart>
                                </div>
                            </asp:View>
                        </asp:MultiView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
