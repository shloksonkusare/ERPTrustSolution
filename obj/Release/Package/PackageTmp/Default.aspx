<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ERPTrust._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row my-5">
            <div class="col-auto mx-auto">
                <asp:Label ID="lblTrustName" runat="server" CssClass="h1 text-white" Font-Names="Poppins"></asp:Label>
            </div>
        </div>
        <div class="row" style="height:400px;">
            <div class="col-md-3 col-sm-6 col-7 mx-auto p-3 border h-auto rounded shadow align-self-center">
                <div class="row">
                    <div class="col-auto mx-auto">
                        <span class="h4 text-white">Login</span>
                    </div>
                    <div class="col-12 my-2">
                        <span class="control-label text-white">Username</span>
                    </div>
                    <div class="col-12">
                        <asp:TextBox ID="txtUserId" runat="server" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                    </div>
                    <div class="col-12 my-2">
                        <span class="control-label text-white">Password</span>
                    </div>
                    <div class="col-12">
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control form-control-sm rounded" TextMode="Password"></asp:TextBox>
                    </div>
                    <div class="col-auto ml-auto my-2">
                        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-warning" OnClick="btnLogin_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
