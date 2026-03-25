<%@ Page Title="" Language="C#" MasterPageFile="~/Campus/ADMIN/AdminMasterPage.master" AutoEventWireup="true" CodeBehind="frmConstr.aspx.cs" Inherits="ERPTrust.Campus.ADMIN.frmConstr" %>

<%@ Register Src="~/UserControls/PopUp.ascx" TagName="PopUp" TagPrefix="UC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <UC:PopUp ID="popUp" runat="server" />
            <div class="container-fluid h-100">
                <div class="row">
                    <div class="col-md">
                        <div class="form-group">
                            <asp:Label ID="lblClgName" runat="server" Text="College Name" CssClass="control-label"></asp:Label>
                            <asp:TextBox ID="txtClgName" runat="server" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvClgName" runat="server" CssClass="text-danger" ControlToValidate="txtClgName"
                                ErrorMessage="Enter College Name" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md">
                        <div class="form-group">
                            <asp:Label ID="lblDataSource" runat="server" Text="Data Source" CssClass="control-label"></asp:Label>
                            <asp:TextBox ID="txtDataSource" runat="server" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDataSource" runat="server" CssClass="text-danger" ControlToValidate="txtDataSource"
                                ErrorMessage="Enter Data Source" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md">
                        <div class="form-group">
                            <asp:Label ID="lblInitialCatalog" runat="server" Text="Initial Catalog" CssClass="control-label"></asp:Label>
                            <asp:TextBox ID="txtInitialCatalog" runat="server" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvInitialCatalog" runat="server" CssClass="text-danger" ControlToValidate="txtInitialCatalog"
                                ErrorMessage="Enter Initial Catalog" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
            <div class="row">
                <div class="col-md-4">
                    <div class="form-group">
                        <asp:Label ID="lblUserID" runat="server" Text="User ID" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" CssClass="text-danger" ControlToValidate="txtUserID"
                            ErrorMessage="Enter User ID" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="form-group">
                        <asp:Label ID="lblPassword" runat="server" Text="Password" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control form-control-sm rounded"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" CssClass="text-danger" ControlToValidate="txtPassword"
                            ErrorMessage="Enter Password" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="col-auto ml-auto align-self-end">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-warning" OnClick="btnSave_Click"
                        ValidationGroup="Save" />
                </div>
            </div>
            <div class="row">
                <div class="col">
                    <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="false" CssClass="table table-sm table-bordered table-hover"
                        OnRowEditing="gvData_RowEditing" OnRowCancelingEdit="gvData_RowCancelingEdit" OnRowUpdating="gvData_RowUpdating"
                        OnRowDeleting="gvData_RowDeleting" HeaderStyle-BackColor="#4a6985" HeaderStyle-ForeColor="White">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr No">
                                <ItemTemplate>
                                    <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="College Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblClgName" runat="server" Text='<%# Bind("CollegeName") %>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtClgName" runat="server" Text='<%# Bind("CollegeName") %>' CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvClgName" runat="server" CssClass="text-danger" ControlToValidate="txtClgName"
                                        ErrorMessage="Enter College Name" Display="Dynamic" ValidationGroup="Update"></asp:RequiredFieldValidator>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Data Source">
                                <ItemTemplate>
                                    <asp:Label ID="lblDataSource" runat="server" Text='<%# Bind("DataSource") %>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtDataSource" runat="server" Text='<%# Bind("DataSource") %>' CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDataSource" runat="server" CssClass="text-danger" ControlToValidate="txtDataSource"
                                        ErrorMessage="Enter Data Source" Display="Dynamic" ValidationGroup="Update"></asp:RequiredFieldValidator>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Initial Catalog">
                                <ItemTemplate>
                                    <asp:Label ID="lblInitialCatalog" runat="server" Text='<%# Bind("InitialCatalog") %>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtInitialCatalog" runat="server" Text='<%# Bind("InitialCatalog") %>' CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvInitialCatalog" runat="server" CssClass="text-danger" ControlToValidate="txtInitialCatalog"
                                        ErrorMessage="Enter Initial Catalog" Display="Dynamic" ValidationGroup="Update"></asp:RequiredFieldValidator>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="User ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblUserID" runat="server" Text='<%# Bind("UserID") %>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtUserID" runat="server" Text='<%# Bind("UserID") %>' CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvUserId" runat="server" CssClass="text-danger" ControlToValidate="txtUserID"
                                        ErrorMessage="Enter User ID" Display="Dynamic" ValidationGroup="Update"></asp:RequiredFieldValidator>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Password">
                                <ItemTemplate>
                                    <asp:Label ID="lblPassword" runat="server" Text='<%# Bind("Password") %>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtPassword" runat="server" Text='<%# Bind("Password") %>' CssClass="form-control form-control-sm rounded"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" CssClass="text-danger" ControlToValidate="txtPassword"
                                        ErrorMessage="Enter Password" Display="Dynamic" ValidationGroup="Update"></asp:RequiredFieldValidator>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowEditButton="true" ShowCancelButton="true" ShowDeleteButton="true" ControlStyle-CssClass="btn-warning"
                                ValidationGroup="Update" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
