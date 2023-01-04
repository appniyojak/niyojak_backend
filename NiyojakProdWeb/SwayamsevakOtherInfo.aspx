<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SwayamsevakOtherInfo.aspx.cs" Inherits="NiyojakProdWeb.SwayamsevakOtherInfo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="divMain">
    <div class="divAlternate dv100" style="clear: both;">
                    <div class="divLeft divTextLeft">
                        <i class="fa fa-arrow-left backBtn" aria-hidden="true"></i>
                        <asp:Button ID="btnBack" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Back %>" CssClass="backBtn" OnClick="btnBack_Click" />
                    </div>
                    <div class="divLeft dv100" style="margin-top: -5px">
                        <h3 id="formTitle" runat="server" clientidmode="static" class="modal-title" style="text-align: center"></h3>
                    </div>
                </div>
                <fieldset>
                    <legend>Other Info</legend>
                    <asp:UpdatePanel ID="updPanel3" runat="server">
                        <Triggers>
                            <asp:PostBackTrigger ControlID="ddlCurrState" />
                            <asp:PostBackTrigger ControlID="ddlPermState" />
                        </Triggers>
                        <ContentTemplate>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblCurrAddr" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,CurrentAddress %>"></asp:Label>
                                </div>
                                <div class="dv50 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrAdd1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AddressLine1 %>" />:
                                    </div>
                                    <asp:TextBox ID="txtCurrAdd1" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv50 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrAdd2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AddressLine2 %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtCurrAdd2" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrGraam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Graam/City %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtCurrGraam" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrPO" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PostOffice %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtCurrPO" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrState" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,State %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlCurrState" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlCurrState_SelectedIndexChanged" AutoPostBack="true" style="width:75%;">
                                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="12" Text="MAHARASHTRA"></asp:ListItem>
                                        <asp:ListItem Value="25" Text="GOA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrDist" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,District %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlCurrDist" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblCurrPin" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Pincode %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtCurrPin" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblPermAddr" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PermanentAddress %>"></asp:Label>
                                </div>
                                <div class="dv100 divLeft divTextLeft pad5">
                                    <asp:CheckBox ID="chkSameAsCurr" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,SameAsCurrentAddress %>" />
                                </div>
                                <div class="dv50 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermAdd1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AddressLine1 %>" />:
                                    </div>
                                    <asp:TextBox ID="txtPermAdd1" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv50 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermAdd2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AddressLine2 %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtPermAdd2" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermGraam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Graam/City %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtPermGraam" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermPO" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PostOffice %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtPermPO" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermState" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,State %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlPermState" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlPermState_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermDist" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,District %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlPermDist" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPermPin" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Pincode %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtPermPin" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblOthContDet" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,OtherContactDetails %>"></asp:Label>
                                </div>
                                <div class="dv100 divLeft divTextLeft pad5">
                                    <a href="javascript:AddOtherPhone()" class="pad5"><i class="fa fa-plus-circle" aria-hidden="true"></i>&nbsp;<asp:Label ID="lblOthPhNum" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,OtherPhoneNumbers %>"></asp:Label></a>
                                </div>
                                <div id="dvPhNum" class="dv40 divLeft divTextLeft pad5">                                    
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblPratidnyaDet" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PratidnyaDetails %>"></asp:Label>
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkIsPratidnyit" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsPratidnyit %>" />
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblPratidnyaYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PratidnyaYear %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtPratidnyaYear" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblGanveshDet" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,GanveshDetails %>"></asp:Label>
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkCap" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasCap %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkShirt" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasShirt %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkPant" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasPant %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkBelt" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasBelt %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkShoes" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasShoes %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkSocks" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasSocks %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkDanda" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasDanda %>" />
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblVehicleDet" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,VehicleDetails %>"></asp:Label>
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chk2Wheel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Has2Wheeler %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chk3Wheel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Has3Wheeler %>" />
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chk4Wheel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Has4Wheeler %>" />
                                </div>
                                <div id="divVehDriver" class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkVehDriver" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasVehicleDriver %>" />
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblOtherInfo" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,OtherInfo %>"></asp:Label>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblBloodGrp" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,BloodGroup %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlBloodGrp" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblMotherTng" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,MotherTongue %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlMotherTng" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblBirthDate" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,BirthDate %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtBirthDate" runat="server" ClientIDMode="Static" TextMode="Date" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblSanghaYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,SanghaPraveshYear %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtSanghaYear" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv10 divLeft divTextLeft pad10">
                                    <asp:CheckBox ID="chkShakhaExp" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasShaakhaaSanchalanExp %>" />
                                </div>
                                <div id="divShakhaExp">
                                    <div class="dv10 divLeft divTextLeft pad10">
                                        <asp:CheckBox ID="chkBaal" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Baal %>" />
                                    </div>
                                    <div class="dv10 divLeft divTextLeft pad10">
                                        <asp:CheckBox ID="chkTVidyarthi" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,TarunVidyarthi %>" />
                                    </div>
                                    <div class="dv10 divLeft divTextLeft pad10">
                                        <asp:CheckBox ID="chkTVyavasayi" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,TarunVyavasayi %>" />
                                    </div>
                                    <div class="dv10 divLeft divTextLeft pad10">
                                        <asp:CheckBox ID="chkProudh" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,ProudhVyavasayi %>" />
                                    </div>
                                    <div class="dv10 divLeft divTextLeft pad10">
                                        <asp:CheckBox ID="chkNewShakhaExp" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,HasNewShaakhaaExp %>" />
                                    </div>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblShakhaExp" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,ShaakhaaSanchalanExp %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlShakhaExp" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblSocialMedia" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,SocialMedia %>"></asp:Label>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblFbPage" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,FacebookPage %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtFbPage" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblIgHandle" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,InstagramHandle %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtIgHandle" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblTwHandle" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,TwitterHandle %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtTwHandle" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblKooHandle" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,KooHandle %>"></asp:Label>:
                                    </div>
                                    <asp:TextBox ID="txtKooHandle" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblFbUsage" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,FacebookUsage %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlFbUsage" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="None" Text="None"></asp:ListItem>
                                        <asp:ListItem Value="Low" Text="Low"></asp:ListItem>
                                        <asp:ListItem Value="Medium" Text="Medium"></asp:ListItem>
                                        <asp:ListItem Value="High" Text="High"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblIgUsage" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,InstagramUsage %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlIgUsage" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="None" Text="None"></asp:ListItem>
                                        <asp:ListItem Value="Low" Text="Low"></asp:ListItem>
                                        <asp:ListItem Value="Medium" Text="Medium"></asp:ListItem>
                                        <asp:ListItem Value="High" Text="High"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblTwUsage" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,TwitterUsage %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlTwUsage" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="None" Text="None"></asp:ListItem>
                                        <asp:ListItem Value="Low" Text="Low"></asp:ListItem>
                                        <asp:ListItem Value="Medium" Text="Medium"></asp:ListItem>
                                        <asp:ListItem Value="High" Text="High"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblKooUsage" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,KooUsage %>"></asp:Label>:
                                    </div>
                                    <asp:DropDownList ID="ddlKooUsage" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="None" Text="None"></asp:ListItem>
                                        <asp:ListItem Value="Low" Text="Low"></asp:ListItem>
                                        <asp:ListItem Value="Medium" Text="Medium"></asp:ListItem>
                                        <asp:ListItem Value="High" Text="High"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblAreaofInt" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AreasOfInterest %>"></asp:Label>
                                </div>
                                <div class="dv100 divLeft divTextLeft pad10">
                                    <asp:CheckBoxList ID="chkLstAreaofInt" runat="server" RepeatLayout="Flow" RepeatColumns="5">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="lblAreaofExp" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AreasOfExpertise %>"></asp:Label>
                                </div>
                                <div class="dv100 divLeft divTextLeft pad10">
                                    <asp:CheckBoxList ID="chkLstAreaofExp" runat="server" RepeatLayout="Flow" RepeatColumns="5">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" CssClass="defaultBtn" Text="<%$ resources:LanguageResource,Save %>" OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" CssClass="cancelBtn" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
    </div>
    
    <script type="text/javascript">
        $(document).ready(function () {

            $.each($('select'), function (i, control) {

                var controlid = control.id;
                var divid = controlid.replace('ddl', 'div');

                if (control.length > 0) {
                    ShowDiv(divid);
                }
                else {
                    HideDiv(divid);
                }
            });

            $('#divVehDriver').hide();
            $('#chk4Wheel').on('change', function (e) {
                var chk4Wheel = e.target;

                if (chk4Wheel.checked) {
                    $('#divVehDriver').show();
                }
                else {
                    $('#divVehDriver').hide();
                }
            });

            $('#divShakhaExp').hide();
            $('#chkShakhaExp').on('change', function (e) {
                var chkShakhaExp = e.target;

                if (chkShakhaExp.checked) {
                    $('#divShakhaExp').show();
                }
                else {
                    $('#divShakhaExp').hide();
                }
            });
        });

        function ShowDiv(id) {
            $('#' + id).show();
        }

        function HideDiv(id) {
            $('#' + id).hide();
        }

        function AddOtherPhone() {
            var divOthPhNum = document.getElementById('dvPhNum');

            var divCnt = divOthPhNum.getElementsByClassName('dvOthNum').length;

            var ddlid = 'ddlType' + (divCnt + 1);

            divOthPhNum.innerHTML += '<div class="dvOthNum">' +
                '<div class="dv45 divLeft divTextLeft pad5">' +
                '<div class="divLeft pad5"><span id="lblType">Type</span>:</div>' +
                '<select class="select2" id="' + ddlid + '" style="width: 60%;" tabindex="-1" aria-hidden="true">' +
                '<option selected="selected" value="0">Select</option>' +
                '<option value="1">Secondary Mobile</option>' +
                '<option value="2">Office Phone</option>' +
                '<option value="3">Home Phone</option>' +
                '<option value="4">WhatsApp Number</option>' +
                '</select>' +
                '</div>' +
                '<div class="dv50 divLeft divTextLeft pad5">' +
                '<div class="divLeft pad5"><span id="lblNumber">Number</span>:</div>' +
                '<input type="text" id="txtNumber" class="form-control" style="width: 70%;">' +
                '</div>' +
                '<div class="dv5 divLeft divTextLeft pad10">' +
                '<a onclick="RemoveOtherPhone(this)"><i class="fa fa-minus-circle" aria-hidden="true"></i></a>' +
                '</div>' +
                '<div class="crb"></div>' +
                '</div>';

            initSelect2($("#" + ddlid));
        }

        function RemoveOtherPhone(aEle) {
            aEle.parentElement.parentElement.remove();
        }

        
    </script>
</asp:Content>
