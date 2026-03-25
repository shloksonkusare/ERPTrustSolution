<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/Society/Mst_Society.Master" AutoEventWireup="true"
    CodeBehind="frmAccountWiseAbstract.aspx.cs" Inherits="ERPTrust.Campus.Society.frmAccountWiseAbstract" %>

<%@ Register Src="~/UserControls/PopUp.ascx" TagName="PopUp" TagPrefix="UC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <UC:PopUp ID="popUp" runat="server" lblMessageCssClass="text-danger" />
    <div class="container-fluid  bg-white h-auto">
        <div class="row my-2">
            <div class="col">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-lg-5">
                                <div class="form-group">
                                    <asp:Label ID="lblClg" runat="server" Text="College Name" CssClass="control-label"></asp:Label>
                                    <asp:DropDownList ID="ddlClg" runat="server" CssClass="form-control form-control-sm rounded" AutoPostBack="true"
                                        OnSelectedIndexChanged="ChangeCollege">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label1" runat="server" Text="Academic Year" CssClass="control-label"> </asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlAcadYr" runat="server" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlAcadYr_SelectedIndexChanged" CssClass="form-control rounded">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label2" runat="server" Text="Course Level" CssClass="control-label"></asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlCourseLevel" runat="server" CssClass="form-control rounded"
                                                AutoPostBack="true" OnSelectedIndexChanged="ddlCourseLevel_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label3" runat="server" Text="Class" CssClass="control-label"></asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlClass" runat="server" AutoPostBack="true" CssClass="form-control rounded"
                                                OnSelectedIndexChanged="ddlClass_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label4" runat="server" Text="Branch" CssClass="control-label">
                                    </asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlBranch" runat="server" AutoPostBack="true"
                                                CssClass="form-control rounded" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <label class="control-label"></label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox runat="server" ID="chkbDate" Text="Select Date" AutoPostBack="true"
                                                OnCheckedChanged="chkbDate_CheckedChanged" CssClass="form-control border-0" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label5" runat="server" Text="Date From" CssClass="control-label"> </asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtDateFrom" runat="server" TextMode="Date" Enabled="false" CssClass="form-control rounded"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label6" runat="server" Text="Date To" CssClass="control-label"></asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtTo" runat="server" TextMode="Date" Enabled="false" CssClass="form-control rounded"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <div class="form-group">
                                    <asp:Label ID="Label7" runat="server" Text="Rpt Book  Type" CssClass="control-label"></asp:Label>
                                    <asp:UpdatePanel runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlRptBookTyp" runat="server" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlRptBookTyp_SelectedIndexChanged" CssClass="form-control rounded">
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="col-3">
                                <asp:UpdatePanel runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBoxList ID="ckbFeesList" runat="server" RepeatColumns="5">
                                        </asp:CheckBoxList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-auto ml-auto">
                                <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="btn btn-warning" OnClick="btnPrint_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
