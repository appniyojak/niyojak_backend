<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserBasicInfo.aspx.cs" Inherits="NiyojakProdWeb.UserBasicInfo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <script src="../../Javascript/CommonFunctions.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="divLeft">
        <niyojakProdControls:UserNavigator ID="ung" runat="server" EnableLnkbBasicInfo="false" SetLnkbBasicInfoCSSClass="active" />
    </div>
    <div class="divMain crb">
        <fieldset>
            <legend><asp:Literal ID="Literal4" runat="server" ClientIDMode="Static" Text="User" /> <asp:Literal ID="Literal5" runat="server" ClientIDMode="Static" Text="Details " /></legend>
            <div class="divNormal dv100">
                <div class="dv10 divLeft pad10"> <asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="UserName " /><span class="errorText">*</span>:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:TextBox ID="txtUsername" runat="server" ClientIDMode="Static" onchange="checkUsername();"></asp:TextBox>
                </div>
                <div class="dv15 divLeft divTextLeft pad10" id="dvAvailable" style="display: none; color: green">Username available&nbsp<span id="spnAvailable" class="fa fa-check-circle"></span></div>
                <div class="dv15 divLeft divTextLeft pad10" id="dvTaken" style="display: none; color: red">Username already taken&nbsp<span id="spnTaken" class="fa fa-exclamation-circle"></span></div>
            </div>
            <div class="divAlternate dv100">
                <div class="dv10 divLeft pad10"> <asp:Literal ID="Literal2" runat="server" ClientIDMode="Static" Text="FullName" /><span class="errorText">*</span>:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:TextBox ID="txtFName" runat="server" ClientIDMode="Static"></asp:TextBox>
                </div>
                <div class="dv10 divLeft pad10"> <asp:Literal ID="Literal3" runat="server" ClientIDMode="Static" Text="Manager" />:</div>
                <div class="dv15 divLeft divTextLeft pad10">
                    <asp:Label ID="lblManager" runat="server" ClientIDMode="Static"></asp:Label>
                </div>
                <div class="dv10 divLeft">
                    <asp:CheckBox ID="chkIsLocked" runat="server" ClientIDMode="Static" Text="IsLocked" EnableTheming="false" />
                </div>
                <div class="dv10 divLeft divTextLeft">
                    <asp:CheckBox ID="chkIsActive" runat="server" ClientIDMode="Static" Text="IsActive" EnableTheming="false" Enabled="false" Checked="true" />
                </div>
            </div>
            <div class="divLeft pad10">
                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="Save" OnClientClick="return validateSave();" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="Cancel" OnClientClick="return cancel();" />
                <asp:Button ID="btnBack" runat="server" ClientIDMode="Static" Text="Back" PostBackUrl="~/SearchUser" />
            </div>
        </fieldset>
    </div>

    <asp:HiddenField ID="hdnUserID" runat="server" ClientIDMode="Static" Value="0" />

    <style>
        input[type="checkbox"] {
            margin: 5px;
        }
    </style>

    <script>

        function validateSave() {
            var txtUsername = $('#txtUsername');
            if (txtUsername.val().trim() == '') {
                alert('Please enter Username');
                txtUsername.focus();
                return false;
            }

            var txtFName = $('#txtFName');
            if (txtFName.val().trim() == '') {
                alert('Please enter Full Name');
                txtFName.focus();
                return false;
            }
            return true;
        }

        function cancel() {
            if ($('#hdnUserID').val() == '0') {
                $('#txtUsername').val('');
                $('#txtFName').val('');
                $('#lblManager').text('');
                $('#chkIsLocked').prop('checked', false);
                $('#chkIsActive').prop('checked', true);
                $('#chkIsActive').prop('disabled', true);
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "./Webservices/CommonService.asmx/GetUsers",
                    data: JSON.stringify({ userID: $('#hdnUserID').val(), branchID: null, isActive: null }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                $('#txtUsername').val(data[0].UserName);
                                $('#txtFName').val(data[0].Name);
                                $('#lblManager').text(data[0].Manager);
                                $('#chkIsLocked').prop('checked', data[0].IsLocked);
                                $('#chkIsActive').prop('checked', data[0].IsActive);
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread was being aborted.') {
                            alert("Your Session has been Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert(error);
                        return false;
                    }
                });
            }
            return false;
        }

        function checkUsername() {
            if ($('#txtUsername').val().trim() != '') {
                $.ajax({
                    type: "POST",
                    url: "./Webservices/CommonService.asmx/CheckUsername",
                    data: JSON.stringify({ username: $('#txtUsername').val().trim() }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            if (result.d) {
                                $('#dvAvailable').hide();
                                $('#dvTaken').fadeIn('slow');
                                $('#btnSave').prop('disabled', true);
                            }
                            else {
                                $('#dvTaken').hide();
                                $('#dvAvailable').fadeIn('slow');
                                $('#btnSave').prop('disabled', false);
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread was being aborted.') {
                            alert("Your Session has been Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert(error);
                        return false;
                    }
                });
            }
            else {
                $('#dvAvailable').fadeOut('slow');
                $('#dvTaken').fadeOut('slow');
            }
        }
    </script>
</asp:Content>
