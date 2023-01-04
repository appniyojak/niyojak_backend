<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PraantData.aspx.cs" Inherits="NiyojakProdWeb.PraantData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="crb">
        <fieldset>
            <legend>Praant Details</legend>
            <div class="divNormal dv100">
                <div class="dv10 divLeft pad10">
                    <asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PraantName %>" /><span class="errorText">*</span>:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:TextBox ID="txtPraantName" runat="server" ClientIDMode="Static" Enabled="false"></asp:TextBox>
                </div>
                <div class="dv10 divLeft pad10">
                    <asp:Literal ID="Literal2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,UniquePasswordCount %>" /><span class="errorText">*</span>:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:TextBox ID="txtPassCnt" runat="server" ClientIDMode="Static"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="ftePassCnt" runat="server" ClientIDMode="Static" TargetControlID="txtPassCnt" FilterType="Numbers"></ajaxToolkit:FilteredTextBoxExtender>
                </div>
                <div class="dv10 divLeft pad10">
                    <asp:Literal ID="Literal3" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PasswordExpiryDayCount %>" /><span class="errorText">*</span>:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:TextBox ID="txtPasswordExpiryDayCount" runat="server" ClientIDMode="Static"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="ftePasswordExpiryDayCount" runat="server" ClientIDMode="Static" TargetControlID="txtPasswordExpiryDayCount" FilterType="Numbers"></ajaxToolkit:FilteredTextBoxExtender>
                </div>
                <div class="dv10 divLeft pad10">
                    <asp:Literal ID="Literal4" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Culture %>" /><span class="errorText">*</span>:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:DropDownList ID="ddlCulture" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%">
                        <asp:ListItem Text="Select" Value="0" />
                        <asp:ListItem Text="English" Value="en-US" />
                        <asp:ListItem Text="Marathi" Value="mr-IN" />
                        <asp:ListItem Text="Hindi" Value="hi-IN" />
                    </asp:DropDownList>

                </div>
            </div>
            <div class="divLeft pad10">
                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Save %>" OnClientClick="return validateSave();" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
            </div>
        </fieldset>
    </div>
    <script>
        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
            initDatepicker($('.datepicker'));
        }
        function validateSave() {
            var txtPassCnt = $('#txtPassCnt');
            if (txtPassCnt.val().trim() == '') {
                alert('Please enter Unique Password Count');
                txtPassCnt.focus();
                return false;
            }

            var txtPasswordExpiryDayCount = $('#PasswordExpiryDayCount');
            if (txtPasswordExpiryDayCount.val().trim() == '') {
                alert('Please enter Password Expiry Day Count');
                txtPasswordExpiryDayCount.focus();
                return false;
            }

            if ($('#ddlCulture').val() == '0') {
                alert('Please select Culture');
                $('#ddlCulture').focus();
                return false;
            }
            return true;
        }
    </script>

</asp:Content>
