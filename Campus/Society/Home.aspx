<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/Society/Mst_Society.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="ERPTrust.Campus.Society.Home" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/UserControls/PopUp.ascx" TagName="PopUp" TagPrefix="UC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <UC:PopUp ID="popUp" runat="server" lblMessageCssClass="text-danger" />
    <div class="container-fluid">
        <asp:GridView ID="gvClgNames" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover"
            HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White" OnRowDataBound="gvClgNames_RowDataBound" ShowFooter="true"
            OnDataBound="gvClgNames_DataBound" FooterStyle-CssClass="bg-secondary text-white">
            <Columns>
                <asp:TemplateField HeaderText="Sr No">
                    <ItemTemplate>
                        <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                        <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>' Visible="false"></asp:Label>
                        <asp:Label ID="lblCollegeConnectionString" runat="server" Text='<%# Bind("CollegeConnectionString") %>' Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="College Name">
                    <ItemTemplate>
                        <asp:HyperLink ID="hlClgName" runat="server" Target="_blank" Text='<%# Bind("CollegeName") %>' NavigateUrl='<%# Bind("CollegeLink") %>' ></asp:HyperLink>
                        <%--<asp:Label ID="lblClgName" runat="server" Text='<%# Bind("CollegeName") %>' Font-Size="Larger"></asp:Label>--%>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Academic Year" HeaderStyle-Width="120px">
                    <ItemTemplate>
                        <asp:DropDownList ID="ddlAcadYear" runat="server" CssClass="form-control form-control-sm rounded"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlAcadYear_SelectedIndexChanged">
                        </asp:DropDownList>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Admissions" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblTotalAdmissions" runat="server"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblAdmissionsTotal" runat="server" Text="0"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Todays Collection" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Button ID="btnTodaysFeesCollection" runat="server" CssClass="btn btn-warning" OnClick="btnTodaysFeesCollection_Click" />
                        <asp:Label ID="lblTodaysFeesCollection" runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTodaysFeesCollectionTotal" runat="server" Text="0"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Payable" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblPayable" runat="server"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblPayableTotal" runat="server" Text="0"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Paid" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblPaid" runat="server"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblPaidTotal" runat="server" Text="0"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Balance" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblBalance" runat="server"></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblBalanceTotal" runat="server" Text="0"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Button ID="btnDetails" runat="server" Text="Details" CssClass="btn btn-warning" OnClick="btnDetails_Click" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:HiddenField ID="hf1" runat="server" />
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel1"
        TargetControlID="hf1" CancelControlID="btnOk">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel ID="Panel1" runat="server">
        <div class="container bg-white border rounded shadow-lg">
            <div class="row">
                <div class="col-12" style="overflow: auto; height: 300px;">
                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="table-sm table-bordered h-100 w-100"
                        HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White">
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
                <div class="col-auto ml-auto my-2">
                    <asp:Button ID="btnOk" runat="server" Text="OK" CssClass="btn btn-warning ml-auto" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:HiddenField ID="hf2" runat="server" />
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" PopupControlID="Panel2"
        TargetControlID="hf2" CancelControlID="btnOk2">
    </ajaxToolkit:ModalPopupExtender>
    <asp:Panel ID="Panel2" runat="server">
        <div class="container bg-white border rounded shadow-lg">
            <div class="row">
                <div class="col-12" style="overflow: auto; height: 300px;">
                    <asp:GridView ID="gvTodaysCollection" runat="server" AutoGenerateColumns="false"
                        CssClass="table-sm table-bordered h-100 w-100"
                        HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Class">
                                <ItemTemplate>
                                    <asp:Label ID="lblClass" runat="server" Text='<%# Bind("ClassId") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Paid Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblPaidAmt" runat="server" Text='<%# Bind("PaidAmt") %>'></asp:Label>
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblfPaidAmt" runat="server" Text="0"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="col-auto ml-auto my-2">
                    <asp:Button ID="btnOk2" runat="server" Text="OK" CssClass="btn btn-warning ml-auto" />
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
