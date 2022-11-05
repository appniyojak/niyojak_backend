<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NiyojakProdWeb.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script
        src="https://code.jquery.com/jquery-3.2.1.js"
        integrity="sha256-DZAnKJ/6XZ9si04Hgrsxu/8s717jcIzLy3oi35EouyE="
        crossorigin="anonymous"></script>
    <link href="https://use.fontawesome.com/releases/v5.0.1/css/all.css" rel="stylesheet"/>
    <link rel="icon" type="image/png" href="/Images/Logo/favicon.jpg"/>
    <title>Welcome To Niyojak Prod Portal</title>
</head>
<body style="background-color: #e5e4e0">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="scrMgr" runat="server" EnablePageMethods="true"></asp:ScriptManager>
        <div class="divLogin" style="padding-top: 20px; padding-bottom: 55px">
            <div style="display: inline-flex; width: 100%">
                <div style="width: 30%; top: 0px">
                    <asp:Image ID="imgLogo" Width="120px" runat="server" AlternateText="Logo Image" ClientIDMode="Static" ImageUrl="~/Images/Logo/SadyaSthitiLogo.png" />
                </div>
                <div class="divTitle" style="width: 70%; text-align: center; display: table-cell;">
                    <span style="margin-top:2%;font-family:Script MT Bold;font-size:30px;color:navy">Niyojak</span><br />
                    <span  style="margin-top:2%;font-family:Script MT Bold;font-size:30px;color:mediumaquamarine">Dev</span><br />
                </div>
            </div>
            <div class="errorText" id="dvError" style="text-align: center; min-height: 15px" runat="server"></div>
            <asp:Label runat="server" ID="lblOrgCode" CssClass="lblLogin" Text="Praant Code" ClientIDMode="static" onclick="setFocus(this.id);" Style="margin-left: 20px"></asp:Label>
            <br />
            <i class="fa-building"></i>
            <asp:TextBox runat="server" ID="txtOrgCode" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" Width="90%" onchange="validateUser();" MaxLength="50" EnableTheming="false" Style="margin-left: 5px"></asp:TextBox>
            <div class="focusline" id="dvOrgOrgCode" style="margin-left: 25px"></div>
            <br />
            <asp:Label runat="server" ID="lblUserName" CssClass="lblLogin" Text="User Name" ClientIDMode="static" onclick="setFocus(this.id);" Style="margin-left: 20px"></asp:Label>
            <br />
            <i class="fas fa-user"></i>
            <asp:TextBox runat="server" ID="txtUserName" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" Width="90%" onchange="validateUser();" MaxLength="50" EnableTheming="false" Style="margin-left: 5px"></asp:TextBox>
            <ajaxToolkit:FilteredTextBoxExtender ID="fteUserName" runat="server" ClientIDMode="Static" TargetControlID="txtUserName" FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers"></ajaxToolkit:FilteredTextBoxExtender>
            <div class="focusline" id="dvUserName" style="margin-left: 25px"></div>
            <br />
            <asp:Label runat="server" ID="lblPass" CssClass="lblLogin" Text="Password" ClientIDMode="static" onclick="setFocus(this.id);" Style="margin-left: 20px"></asp:Label>
            <br />
            <i class="fas fa-key"></i>
            <asp:TextBox runat="server" ID="txtPass" CssClass="txtLogin" onfocus="trans(this.id,'click');" onblur="trans(this.id,'blur');" ClientIDMode="static" TextMode="Password" Width="90%" MaxLength="50" onchange="clearError();" EnableTheming="false" Style="margin-left: 5px"></asp:TextBox>
            <div class="focusline" id="dvPass" style="margin-left: 25px"></div>
            <br />
            <br />
            <asp:Button runat="server" ID="btnLogin" Text="Log In" EnableTheming="false" CssClass="btnLogin" OnClientClick="return validate();" OnClick="btnLogin_Click" />
            <br />
        </div>

        <asp:HiddenField ID="hdnExpiryNotice" runat="server" ClientIDMode="Static" Value="" />

    </form>

    <script>
        var DefaultFocusColor = '<%=NiyojakProdWeb.CommonUtils.DefaultFocusColor%>';
        var ValidFocusColor = '<%=NiyojakProdWeb.CommonUtils.ValidFocusColor%>';
        var InvalidFocusColor = '<%=NiyojakProdWeb.CommonUtils.InvalidFocusColor%>';

        $(document).ready(function () {
            setFocus('txtOrgCode');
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
                $(focusline).css({ width: '272px' });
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
            $('#dvError').text('');
            $('#dvUserName').css({ background: DefaultFocusColor });
            $('#dvPass').css({ background: DefaultFocusColor });
            if ($('#txtUserName').val().trim() != '') {
                $.ajax({
                    type: "POST",
                    url: "./Login.aspx/ValidateUser",
                    data: "{'OrgCode':'" + $('#txtOrgCode').val().trim()+ "', 'UserName':'" + $('#txtUserName').val().trim() + "', 'Password': '" + $('#txtPass').val().trim() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success:
                    function (result) {
                        $('#dvError').text(result.d);
                        if (result.d == 'Invalid Praant') {
                            $('#dvOrgOrgCode').css({ background: InvalidFocusColor, width: '272px' });
                            $('#lblOrgCode').css({ color: InvalidFocusColor });
                        }
                        if (result.d == 'Invalid UserName') {
                            $('#dvUserName').css({ background: InvalidFocusColor, width: '272px' });
                            $('#lblUserName').css({ color: InvalidFocusColor });
                        }
                        else if (result.d == 'Invalid Password') {
                            $('#dvPass').css({ background: InvalidFocusColor, width: '272px' });
                            $('#lblPass').css({ color: InvalidFocusColor });
                        }
                        else if (result.d.startsWith('Your Password shall expire on ')) {
                            $('#hdnExpiryNotice').val(result.d);
                            ret = true;
                        }
                        else if (result.d != '') {
                            $('#dvUserName').css({ background: InvalidFocusColor, width: '272px' });
                            $('#lblUserName').css({ color: InvalidFocusColor });
                            $('#dvPass').css({ background: InvalidFocusColor, width: '272px' });
                            $('#lblPass').css({ color: InvalidFocusColor });
                        }
                        else {
                            $('#dvUserName').css({ background: ValidFocusColor, width: '272px' });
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
            if ($('#dvError').text() != '' && !$('#dvError').text().startsWith('Your Password shall expire on ')) {
                alert($('#dvError').text());
                if ($('#dvError').text() == 'Invalid UserName') {
                    txtUserName.focus();
                }
                else if ($('#dvError').text() == 'Invalid Password') {
                    txtPass.focus();
                }
                return false;
            }
            return validateUser();
        }

        function clearError() {
            if ($('#dvError').text() == 'Invalid Password') {
                $('#dvError').text($('#hdnExpiryNotice').val());
            }
        }
    </script>
</body>
</html>
