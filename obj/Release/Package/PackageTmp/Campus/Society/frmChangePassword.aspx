<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/Society/Mst_Society.Master" AutoEventWireup="true"
    CodeBehind="frmChangePassword.aspx.cs" Inherits="ERPTrust.Campus.Society.frmChangePassword" %>

<%@ Register Src="~/UserControls/PopUp.ascx" TagName="PopUp" TagPrefix="UC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <UC:PopUp ID="popUp" runat="server" lblMessageCssClass="text-danger" />
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="container-fluid h-100">
                <div class="row my-5">
                    <div class="col-md-4 m-md-auto col-sm-5 m-sm-auto">
                        <div class="card shadow">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <asp:Label ID="Label2" runat="server" Text="Old Password" CssClass="control-label"></asp:Label>
                                            <asp:TextBox ID="oldpwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="oldpwd_RequiredFieldValidator" runat="server" ControlToValidate="oldpwd"
                                                ErrorMessage="Enter Old Password" CssClass="text-danger" ValidationGroup="Register" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <asp:Label ID="Label3" runat="server" Text="New Password" CssClass="control-label"></asp:Label>
                                            <asp:TextBox ID="newpwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                            <asp:CustomValidator ID="PasswordValidator" runat="server" ControlToValidate="newpwd"
                                                ErrorMessage="Enter Correct Password." ValidationGroup="Register" CssClass="text-danger"
                                                OnServerValidate="PasswordValidator_ServerValidate" Display="Dynamic"></asp:CustomValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <asp:Label ID="Label1" runat="server" Text="Confirm Password" CssClass="control-label"></asp:Label>
                                            <asp:TextBox ID="confpwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm rounded"></asp:TextBox>

                                            <asp:RequiredFieldValidator ID="rfv4" runat="server" ValidationGroup="Register" Display="Dynamic"
                                                ControlToValidate="confpwd" ErrorMessage="Please Enter Password Again."
                                                CssClass="text-danger">
                                            </asp:RequiredFieldValidator>
                                            <asp:CompareValidator ID="CompareValidator2" runat="server" ValidationGroup="Register" Display="Dynamic"
                                                ControlToValidate="confpwd" ControlToCompare="newpwd"
                                                ErrorMessage="Passwords and Confirm Password must be same."
                                                ToolTip="Password must be the same" CssClass="text-danger" />
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <asp:Button ID="ImageButton1" runat="server" CssClass="btn btn-warning pull-right"
                                            Text="Change Password" OnClick="ImageButton1_Click" ValidationGroup="Register" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
