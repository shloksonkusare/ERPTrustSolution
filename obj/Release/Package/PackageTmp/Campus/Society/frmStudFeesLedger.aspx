<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/Society/Mst_Society.Master" AutoEventWireup="true" CodeBehind="frmStudFeesLedger.aspx.cs" Inherits="ERPTrust.Campus.Society.frmStudFeesLedger" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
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
                    <div class="col-lg-6">
                        <div class="form-group">
                            <asp:Label ID="lblClg" runat="server" Text="College Name" CssClass="control-label"></asp:Label>
                            <asp:DropDownList ID="ddlClg" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnSelectedIndexChanged="ChangeCollege">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-lg-2">
                        <div class="form-group">
                            <asp:Label ID="lblAcadYear" runat="server" Text="Academic Year" CssClass="control-label"></asp:Label>
                            <asp:DropDownList ID="ddlAcadYear" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlAcadYear_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <div class="form-group">
                            <asp:Label ID="lblStudName" runat="server" Text="Student Name" CssClass="control-label"></asp:Label>
                            <asp:TextBox ID="txtStudName" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnTextChanged="txtStudName_TextChanged"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="aceStudName" runat="server" CompletionInterval="10"
                                CompletionSetCount="1" ContextKey="" MinimumPrefixLength="1" ServiceMethod="SearchName"
                                ServicePath="~/WebService.asmx" TargetControlID="txtStudName"
                                CompletionListCssClass="bg-white shadow border-dark"
                                CompletionListElementID="divtxtAppCast">
                            </ajaxToolkit:AutoCompleteExtender>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-auto col-sm-auto">
                        <asp:Label ID="Label13" runat="server" Text="Name"></asp:Label>
                    </div>
                    <div class="col-md col-sm">
                        <asp:Label ID="lblName" runat="server" Font-Size="Large" CssClass="text-danger"></asp:Label>
                    </div>
                    <div class="col-md-auto col-sm-auto">
                        <asp:Label ID="Label12" runat="server" CssClass="control-label" Text="Branch"></asp:Label>
                    </div>
                    <div class="col-md col-sm">
                        <asp:Label ID="lblBranch" runat="server" Font-Size="Large" CssClass="text-danger"></asp:Label>
                    </div>
                </div>

                <div class="card my-2">
                    <div class="card-body">
                        <asp:Panel runat="server" ScrollBars="Both" Height="350px">
                            <div class="row">
                                <div class="col-md">
                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                        <ContentTemplate>
                                            <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="Repeater1_ItemDataBound">
                                                <ItemTemplate>
                                                    <table style="width: 100%">
                                                        <tr>
                                                            <td width="100%">
                                                                <table style="width: 100%">
                                                                    <tr>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label3" runat="server" Text="Class : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblStudClass" runat="server" Text='<%# Eval("StudClass") %>' CssClass="LabelValue" />
                                                                        </td>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label11" runat="server" Text="AcadYear : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblAcadYear" runat="server" Text='<%# Eval("StudAcadYear") %>' CssClass="LabelValue"></asp:Label>
                                                                        </td>
                                                                        <td></td>
                                                                        <td></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label2" runat="server" Text="Admission Type : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblAdmnType" runat="server" Text='<%# Eval("AdmnType") %>' CssClass="LabelValue"></asp:Label>
                                                                        </td>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label4" runat="server" Text="Category : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label5" runat="server" Text='<%# Eval("Category") %>' CssClass="LabelValue"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label16" runat="server" Text="Sch Type : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label15" runat="server" Text='<%# Eval("schtype") %>' CssClass="LabelValue"></asp:Label>
                                                                        </td>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label6" runat="server" Text="Remarks : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="Label14" runat="server" Text='<%# Eval("Remarks") %>' CssClass="LabelValue"></asp:Label>
                                                                        </td>

                                                                    </tr>
                                                                    <tr>
                                                                        <td colspan="6">
                                                                            <asp:GridView ID="GVMain" runat="server" AutoGenerateColumns="False" Caption="List Of Receipt Drawn"
                                                                                CssClass="table-sm table-bordered table-hover" HorizontalAlign="Center" HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White">
                                                                                <Columns>
                                                                                    <asp:TemplateField HeaderText="Select">
                                                                                        <ItemTemplate>
                                                                                            <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="true" OnCheckedChanged="CheckBox_CheckedChange" />
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField HeaderText="Receipt No" ItemStyle-HorizontalAlign="Left">
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblreciptno" runat="server" Text='<%# Bind("FeesReceiptNo") %>' />
                                                                                            <asp:Label ID="lblRptBookNo" runat="server" Text='<%# Bind("RptBookNo") %>' />
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <ItemStyle HorizontalAlign="Center" />
                                                                                    </asp:TemplateField>
                                                                                    <asp:BoundField DataField="ReceiptDate" HeaderText=" Date">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="FeePaid" HeaderText="Fee Paid">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="FeeType" HeaderText="Fee Type">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="PayMode" HeaderText=" Mode">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="Cancelled" HeaderText="Cancelled">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="BankName" HeaderText="Bank Name">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="ChequeNo" HeaderText="Cheque No">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                        <ItemStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="Remark" HeaderText="Remark">
                                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                                    </asp:BoundField>
                                                                                </Columns>
                                                                                <HeaderStyle HorizontalAlign="Left" />
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label7" runat="server" Text="Fee Payable : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblPayable" runat="server" Text='<%# Eval("FeePayable") %>' CssClass="text-danger" />
                                                                        </td>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label8" runat="server" Text="Fee Paid : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblPaid" runat="server" Text='<%# Eval("FeePaid") %>' ForeColor="Green" />
                                                                        </td>
                                                                        <td align="right">
                                                                            <asp:Label ID="Label9" runat="server" Text="Balance : " CssClass="control-label"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblBalance" runat="server" Text='<%# Eval("Balance") %>' CssClass="text-danger" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <hr />
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-md">
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="GVDetail" runat="server" AutoGenerateColumns="False"
                                                Caption="Details Of Selected Receipt" CellPadding="4" CssClass="table-sm table-bordered table-hover"
                                                GridLines="None" HorizontalAlign="Center" HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White"
                                                OnRowDataBound="GVDetail_RowDataBound">
                                                <Columns>
                                                    <asp:BoundField DataField="Particular" HeaderText="Particular">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="FeePaid" HeaderText="Fee Paid">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Balance" HeaderText="Balance">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
