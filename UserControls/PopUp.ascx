<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PopUp.ascx.cs" Inherits="ERPTrust.UserControls.PopUp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<ajaxToolkit:ModalPopupExtender ID="PopUpScreen" runat="server" PopupControlID="PopUpPanel" CancelControlID="btnOk"
    TargetControlID="targetId">
</ajaxToolkit:ModalPopupExtender>
<asp:HiddenField ID="targetId" runat="server" />
<asp:Panel ID="PopUpPanel" runat="server">
    <div class="container bg-white border rounded shadow-lg">
        <div class="row m-2">
            <div class="col-md-12 mb-1">
                <asp:Label ID="lblHeading" runat="server" CssClass="h6 text-dark"></asp:Label>
            </div>
            <div class="col-md-12 mt-1">
                <div class="row">
                    <div class="col-md-12">
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    </div>
                    <div class="col-md-auto ml-auto">
                        <asp:Button ID="btnOk" runat="server" Text="Ok" CssClass="btn btn-warning" OnClick="btnOk_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Panel>
