<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.cs" Inherits="NiyojakProdWeb.ResetPassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="divMain">
        <fieldset style="width: 49%; float: left">
            <legend>Reset</legend>
            <div class="divNormal">
                <div class="dv20 divLeft pad10">User:</div>
                <div class="dv30 divLeft divTextLeft">
                    <asp:DropDownList runat="server" ID="ddlUser" ClientIDMode="Static" AppendDataBoundItems="true"></asp:DropDownList>
                </div>
                <div class="divLeft">
                    <asp:Button Text="Reset" runat="server" ClientIDMode="Static" ID="btnReset" OnClientClick="return validateReset();" OnClick="btnReset_Click" />
                    <asp:Button ID="btnCancel" Text="Cancel" runat="server" ClientIDMode="Static" OnClientClick="$('#ddlUser').val('0').trigger('change');return false;" />
                </div>
            </div>
        </fieldset>
        <fieldset style="width: 49%; float: right">
            <legend>Unlock</legend>
            <div class="divNormal">
                <div class="dv20 divLeft pad10">Locked User:</div>
                <div class="dv30 divLeft divTextLeft">
                    <asp:DropDownList runat="server" ID="ddlLockedUser" ClientIDMode="Static" AppendDataBoundItems="true"></asp:DropDownList>
                </div>
                <div class="divLeft">
                    <asp:Button Text="Unlock" runat="server" ClientIDMode="Static" ID="btnUnlock" OnClientClick="return validateUnlock();" OnClick="btnUnlock_Click" />
                    <asp:Button ID="btnCancelUL" Text="Cancel" runat="server" ClientIDMode="Static" OnClientClick="$('#ddlLockedUser').val('0').trigger('change');return false;" />
                </div>
            </div>
        </fieldset>
    </div>

    <script>

        function pageLoad() {
            //initBookmark();
            initSelect2($('.select2'));
        }

        function validateReset() {
            var ddlUser = $('#ddlUser');
            if (ddlUser.val() == '0') {
                alert('Please select User to reset Password');
                ddlUser.focus();
                return false;
            }
            return true;
        }

        function validateUnlock() {
            var ddlLockedUser = $('#ddlLockedUser');
            if (ddlLockedUser.val() == '0') {
                alert('Please select Locked User to Unlock');
                ddlLockedUser.focus();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
