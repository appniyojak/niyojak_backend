<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="NiyojakProdWeb.ChangePassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Change Password</title>
    <script
        src="https://code.jquery.com/jquery-3.2.1.js"
        integrity="sha256-DZAnKJ/6XZ9si04Hgrsxu/8s717jcIzLy3oi35EouyE="
        crossorigin="anonymous"></script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="scrMgr" runat="server" EnablePageMethods="true"></asp:ScriptManager>
        <div class="divLogin" style="height: 375px; padding-top: 20px">
            <div style="text-align: center">
                <asp:Image ID="imgLogo" Width="200px" Height="100px" runat="server" />
            </div>
            <div class="divTitle" style="padding-bottom: 5px">Change Password</div>
            <div class="errorText" id="dvError" style="text-align: center; min-height: 15px" runat="server"></div>
            <asp:Label runat="server" ID="lblOldPass" CssClass="lblLogin" Text="Old/One Time Password" ClientIDMode="static" onclick="setFocus(this.id);"></asp:Label>
            <br />
            <asp:TextBox runat="server" ID="txtOldPass" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" Width="100%" onchange="validateUser();" MaxLength="50" TextMode="Password" EnableTheming="false"></asp:TextBox>
            <div class="focusline" id="dvOldPass"></div>
            <br />
            <asp:Label runat="server" ID="lblNewPass" CssClass="lblLogin" Text="New Password" ClientIDMode="static" onclick="setFocus(this.id);"></asp:Label>
            <br />
            <asp:TextBox runat="server" ID="txtNewPass" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" TextMode="Password" Width="100%" MaxLength="50" onchange="comparePass();" EnableTheming="false"></asp:TextBox>
            <div class="focusline" id="dvNewPass"></div>
            <br />
            <asp:Label runat="server" ID="lblConfirm" CssClass="lblLogin" Text="Confirm Password" ClientIDMode="static" onclick="setFocus(this.id);"></asp:Label>
            <br />
            <asp:TextBox runat="server" ID="txtConfirm" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" TextMode="Password" Width="100%" MaxLength="50" onchange="comparePass();" EnableTheming="false"></asp:TextBox>
            <div class="focusline" id="dvConfirm"></div>
            <br />
            <asp:Button runat="server" ID="btnChangePass" Text="Change Password" EnableTheming="false" CssClass="btnLogin" OnClientClick="return validate();" OnClick="btnChangePass_Click" />
            <asp:Button runat="server" ID="btnCancel" Text="Cancel" EnableTheming="false" CssClass="btnLogin" OnClick="btnCancel_Click" />
        </div>
        <asp:HiddenField ID="hdnOrgCode" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnUserName" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnExpiryNotice" runat="server" ClientIDMode="Static" Value="" />
    </form>

    <script>
        var DefaultFocusColor = '<%=NiyojakProdWeb.CommonUtils.DefaultFocusColor%>';
        var ValidFocusColor = '<%=NiyojakProdWeb.CommonUtils.ValidFocusColor%>';
        var InvalidFocusColor = '<%=NiyojakProdWeb.CommonUtils.InvalidFocusColor%>';

        $(document).ready(function () {
            setFocus('txtOldPass');
        });

        function setFocus(sender) {
            var txt = document.getElementById((sender).replace('lbl', 'txt'));
            txt.focus();
        }

        function trans(sender, event) {
            var txt = document.getElementById(sender);
            var focusline = document.getElementById((sender).replace('txt', 'dv'));
            var lbl = document.getElementById((sender).replace('txt', 'lbl'));
            if (event == 'click') {
                $(lbl).css({ 'padding-top': '2px', 'font-size': 'small', 'font-weight': 'bold', color: DefaultFocusColor });
                $(focusline).css({ width: '301px' });
            }
            else if (txt.value == '') {
                $(lbl).css({ 'padding-top': '25px', 'font-size': 'large', 'font-weight': 'normal', color: '#A8A8A8' });
                $(focusline).css({ width: '0px' });
                //$(txt).css({ 'border-bottom': 'none' });
            }
            else {
                $(lbl).css({ color: focusline.style.backgroundColor });
            }
        }

        function validateUser() {
            var ret = false;
            $('#dvError').text($('#dvNewPass').css('background-color') == 'rgb(242, 86, 77)' ? 'New Password & Confirm Password does not match' : '');
            $('#dvOldPass').css({ background: DefaultFocusColor });
            if ($('#txtOldPass').val().trim() != '') {
                $.ajax({
                    type: "POST",
                    url: "./Login.aspx/ValidateUser",
                    data: "{'OrgCode':'" + $('#hdnOrgCode').val().trim() + "','UserName':'" + $('#hdnUserName').val() + "', 'Password': '" + $('#txtOldPass').val().trim() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success:
                         function (result) {
                             if (result.d == 'Invalid Password') {
                                 $('#dvError').text(result.d);
                                 $('#dvOldPass').css({ background: InvalidFocusColor, width: '301px' });
                                 $('#lblOldPass').css({ color: InvalidFocusColor });
                             }
                             else {
                                 $('#dvError').text($('#hdnExpiryNotice').val());
                                 $('#dvOldPass').css({ background: ValidFocusColor, width: '301px' });
                                 $('#lblOldPass').css({ color: ValidFocusColor });
                                 ret = true;
                             }
                         },
                    error:
                        function (error) {
                            alert(error);
                            return false;
                        }
                });
            }
            return ret;
        }

        function comparePass() {
            $('#dvError').text($('#dvOldPass').css('background-color') == 'rgb(242, 86, 77)' ? 'Invalid Password' : $('#hdnExpiryNotice').val());
            $('#dvNewPass').css({ background: DefaultFocusColor });
            $('#dvConfirm').css({ background: DefaultFocusColor });
            $('#lblNewPass').css({ color: DefaultFocusColor });
            $('#lblConfirm').css({ color: DefaultFocusColor });
            var NewPass = $('#txtNewPass').val().trim();
            var ConfPass = $('#txtConfirm').val().trim();
            if (NewPass != '') {
                if ($('#txtOldPass').val().trim() == NewPass) {
                    $('#dvError').text('New Password can not be same as Old/One Time Password');
                    $('#dvNewPass').css({ background: InvalidFocusColor, width: '301px' });
                    $('#lblNewPass').css({ color: InvalidFocusColor });
                    $('#dvConfirm').css({ background: InvalidFocusColor, width: '301px' });
                    $('#lblConfirm').css({ color: InvalidFocusColor });
                    return false;
                }
                else if (NewPass == 'abcd') {
                    $('#dvError').text('New Password can not be the Default Password');
                    $('#dvNewPass').css({ background: InvalidFocusColor, width: '301px' });
                    $('#lblNewPass').css({ color: InvalidFocusColor });
                    $('#dvConfirm').css({ background: InvalidFocusColor, width: '301px' });
                    $('#lblConfirm').css({ color: InvalidFocusColor });
                    return false;
                }
            }
            if (ConfPass != '') {
                if (NewPass != ConfPass) {
                    $('#dvError').text('New Password & Confirm Password does not match');
                    $('#dvNewPass').css({ background: InvalidFocusColor, width: '301px' });
                    $('#lblNewPass').css({ color: InvalidFocusColor });
                    $('#dvConfirm').css({ background: InvalidFocusColor, width: '301px' });
                    $('#lblConfirm').css({ color: InvalidFocusColor });
                    return false;
                }
                else {
                    $('#dvNewPass').css({ background: ValidFocusColor, width: '301px' });
                    $('#lblNewPass').css({ color: ValidFocusColor });
                    $('#dvConfirm').css({ background: ValidFocusColor, width: '301px' });
                    $('#lblConfirm').css({ color: ValidFocusColor });
                }
            }
        }

        function validate() {
            var txtOldPass = $('#txtOldPass');
            if (txtOldPass.val().trim() == '') {
                alert('Please enter Old Password');
                txtOldPass.focus();
                return false;
            }
            var txtNewPass = $('#txtNewPass');
            if (txtNewPass.val().trim() == '') {
                alert('Please enter New Password');
                txtNewPass.focus();
                return false;
            }
            var txtConfirm = $('#txtConfirm');
            if (txtConfirm.val().trim() == '') {
                alert('Please enter New Password again');
                txtConfirm.focus();
                return false;
            }
            if (txtNewPass.val().trim() != txtConfirm.val().trim()) {
                alert('New Password & Confirm Password does not match');
                return false;
            }
            if ($('#dvError').text() != '' && !$('#dvError').text().startsWith('Your Password shall expire on ')) {
                alert($('#dvError').text());
                if ($('#dvError').text() == 'Invalid Password') {
                    txtOldPass.focus();
                }
                return false;
            }
            return validateUser();
        }
    </script>
</body>
</html>