<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NiyojakProdWeb.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script
        src="https://code.jquery.com/jquery-3.2.1.js"
        integrity="sha256-DZAnKJ/6XZ9si04Hgrsxu/8s717jcIzLy3oi35EouyE="
        crossorigin="anonymous"></script>
    <link href="https://use.fontawesome.com/releases/v5.0.1/css/all.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css"/>
    <link rel="icon" type="image/png" href="/Images/Logo/favicon.jpg" />
    <title>Welcome To Niyojak Prod Portal</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="scrMgr" runat="server" EnablePageMethods="true"></asp:ScriptManager>
        <div class="login-page">
            <div class="login-form">
                <div class="form-title">
                    Niyojak
                </div>
                <div class="form-content">
                <asp:Label ID="lblError" runat="server"></asp:Label>
                <div class="form-inline">
                    <asp:Label runat="server" ID="lblOrgCode" CssClass="lblLogin" Text="Praant Code" ClientIDMode="static" onclick="setFocus(this.id);"></asp:Label>
                    <i id="iOrgCode" class="fa fa-sitemap" aria-hidden="true"></i>
                    <asp:TextBox runat="server" ID="txtOrgCode" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" onchange="validateUser();" EnableTheming="false"></asp:TextBox>
                    <div class="focusline" id="dvOrgCode"></div>
                </div>

                <div class="form-inline">
                    <asp:Label runat="server" ID="lblUserName" CssClass="lblLogin" Text="User Name" ClientIDMode="static" onclick="setFocus(this.id);"></asp:Label>
                    <i id="iUserName" class="fa fa-user" aria-hidden="true"></i>
                    <asp:TextBox runat="server" ID="txtUserName" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" onchange="validateUser();" EnableTheming="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="fteUserName" runat="server" ClientIDMode="Static" TargetControlID="txtUserName" FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers"></ajaxToolkit:FilteredTextBoxExtender>
                    <div class="focusline" id="dvUserName"></div>
                </div>

                <div class="form-inline">
                    <asp:Label runat="server" ID="lblPass" CssClass="lblLogin" Text="Password" ClientIDMode="static" onclick="setFocus(this.id);"></asp:Label>
                    <i id="iPass" class="fa fa-key" aria-hidden="true"></i>
                    <asp:TextBox runat="server" ID="txtPass" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" TextMode="Password" onchange="clearError();" EnableTheming="false"></asp:TextBox>
                    <div class="focusline" id="dvPass"></div>
                </div>

                <asp:Button runat="server" ID="btnLogin" Text="Log In" EnableTheming="false" CssClass="defaultBtn" OnClientClick="return validate();" OnClick="btnLogin_Click" />
                    </div>
            </div>
        </div>

        <asp:HiddenField ID="hdnExpiryNotice" runat="server" ClientIDMode="Static" Value="" />

    </form>

    <script>
        var DefaultFocusColor = '<%=NiyojakProdWeb.CommonUtils.DefaultFocusColor%>';
        var ValidFocusColor = '<%=NiyojakProdWeb.CommonUtils.ValidFocusColor%>';
        var InvalidFocusColor = '<%=NiyojakProdWeb.CommonUtils.InvalidFocusColor%>';

        //$(document).ready(function () {
        //    setFocus('txtOrgCode');
        //});

        function setFocus(sender) {
            var txt = document.getElementById((sender).replace('lbl', 'txt'));
            txt.focus();
        }

        function trans(sender, event) {
            var txt = document.getElementById(sender);
            var focusline = document.getElementById((sender).replace('txt', 'dv'));
            var lbl = document.getElementById((sender).replace('txt', 'lbl'));
            var icon = document.getElementById((sender).replace('txt', 'i'));
            if (event == 'click') {
                $(lbl).css({ 'font-size': '10px', 'bottom': '35px', 'color':'#9326a6' });
                $(focusline).css({ width: '100%' });
                $(icon).css({ 'color': '#9326a6' });
            }
            else if (txt.value == '') {
                $(lbl).css({ 'font-size': '14px', 'bottom': '20px', 'color':'#A8A8A8' });
                $(focusline).css({ width: '0px' });
                $(icon).css({ 'color': '#A8A8A8' });
            }
            else {
                $(lbl).css({ color: focusline.style.backgroundColor });
            }
        }

        function validateUser() {
            var ret = false;
            $('#lblError').text('');
            $('#dvUserName').css({ background: DefaultFocusColor });
            $('#dvPass').css({ background: DefaultFocusColor });
            if ($('#txtUserName').val().trim() != '') {
                $.ajax({
                    type: "POST",
                    url: "./Login.aspx/ValidateUser",
                    data: "{'OrgCode':'" + $('#txtOrgCode').val().trim() + "', 'UserName':'" + $('#txtUserName').val().trim() + "', 'Password': '" + $('#txtPass').val().trim() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success:
                        function (result) {
                            $('#lblError').text(result.d);
                            if (result.d == 'Invalid Praant') {
                                $('#dvOrgOrgCode').css({ background: InvalidFocusColor, width: '100%' });
                                $('#lblOrgCode').css({ color: InvalidFocusColor });
                            }
                            if (result.d == 'Invalid UserName') {
                                $('#dvUserName').css({ background: InvalidFocusColor, width: '100%' });
                                $('#lblUserName').css({ color: InvalidFocusColor });
                            }
                            else if (result.d == 'Invalid Password') {
                                $('#dvPass').css({ background: InvalidFocusColor, width: '100%' });
                                $('#lblPass').css({ color: InvalidFocusColor });
                            }
                            else if (result.d.startsWith('Your Password shall expire on ')) {
                                $('#hdnExpiryNotice').val(result.d);
                                ret = true;
                            }
                            else if (result.d != '') {
                                $('#dvUserName').css({ background: InvalidFocusColor, width: '100%' });
                                $('#lblUserName').css({ color: InvalidFocusColor });
                                $('#dvPass').css({ background: InvalidFocusColor, width: '100%' });
                                $('#lblPass').css({ color: InvalidFocusColor });
                            }
                            else {
                                $('#dvUserName').css({ background: ValidFocusColor, width: '100%' });
                                $('#lblUserName').css({ color: ValidFocusColor });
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

        function validate() {
            //debugger;
            var txtUserName = $('#txtUserName');
            if (txtUserName.val().trim() == '') {
                alert('Please enter UserName');
                txtUserName.focus();
                return false;
            }
            var txtPass = $('#txtPass');
            if (txtPass.val().trim() == '') {
                alert('Please enter Password');
                txtPass.focus();
                return false;
            }
            if ($('#lblError').text() != '' && !$('#lblError').text().startsWith('Your Password shall expire on ')) {
                alert($('#lblError').text());
                if ($('#lblError').text() == 'Invalid UserName') {
                    txtUserName.focus();
                }
                else if ($('#lblError').text() == 'Invalid Password') {
                    txtPass.focus();
                }
                return false;
            }
            return validateUser();
        }

        function clearError() {
            if ($('#lblError').text() == 'Invalid Password') {
                $('#lblError').text($('#hdnExpiryNotice').val());
            }
        }
    </script>
</body>
</html>
