<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/Society/Mst_Society.Master" AutoEventWireup="true" CodeBehind="frmOutBalReport.aspx.cs" Inherits="ERPTrust.Campus.Society.frmOutBalReport" %>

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
                    <div class="col-lg-5">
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
                    <div class="col-lg-2">
                        <div class="form-group">
                            <asp:Label ID="lblStudClass" runat="server" Text="Stud Class" CssClass="control-label"></asp:Label>
                            <asp:DropDownList ID="ddlStudClass" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlStudClass_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-lg-3">
                        <div class="form-group">
                            <asp:Label ID="lblBranch" runat="server" Text="Branch" CssClass="control-label"></asp:Label>
                            <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col" style="overflow: auto; height: 400px;">
                        <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover"
                            HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White" OnRowDataBound="gvDetails_RowDataBound"
                            OnDataBound="gvDetails_DataBound" ShowFooter="true" FooterStyle-CssClass="bg-secondary text-white">
                            <Columns>
                                <asp:TemplateField HeaderText="Sr. No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                        <asp:Label ID="lblstudid" runat="server" Text='<%# Bind("studid") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Student Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStudName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Branch">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBranch" runat="server" Text='<%# Bind("BranchName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Category">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCategory" runat="server" Text='<%# Bind("Category") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Payable">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPayable" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblPayableTotal" runat="server" Text="0"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Paid">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPaid" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblPaidTotal" runat="server" Text="0"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Balance">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBalance" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lblBalanceTotal" runat="server" Text="0"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
