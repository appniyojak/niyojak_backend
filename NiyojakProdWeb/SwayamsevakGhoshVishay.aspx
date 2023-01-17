<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SwayamsevakGhoshVishay.aspx.cs" Inherits="NiyojakProdWeb.SwayamsevakGhoshVishay" %>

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
            <legend>Ghosh Vishay</legend>
            <div class="divNormal dv100">
                <div class="dv50 divLeft">
                    <div class="dv100 subTitle">
                        <asp:Label ID="lblGhoshPraVaa" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,GhoshPramukhVaadya %>"></asp:Label>
                    </div>
                    <asp:Literal ID="ltlPramukhVaadya" runat="server"></asp:Literal>
                    <div id="divPramukhVaadya"></div>
                </div>
                <div class="dv50 divLeft">
                    <div class="dv100 subTitle">
                        <asp:Label ID="lblGhoshDwiVaa" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,GhoshDwitiyaVaadya %>"></asp:Label>
                    </div>
                    <asp:Literal ID="ltlDwitiyaVaadya" runat="server"></asp:Literal>
                    <div id="divDwitiyaVaadya"></div>
                </div>
                <div class="dv50 divLeft">
                    <div class="dv100 subTitle">
                        <asp:Label ID="lblGhoshTruVaa" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,GhoshTrutiyaVaadya %>"></asp:Label>
                    </div>
                    <asp:Literal ID="ltlTrutiyaVaadya" runat="server"></asp:Literal>
                    <div id="divTrutiyaVaadya"></div>
                </div>
                <div class="dv50 divLeft">
                    <div class="dv100 subTitle">
                        <asp:Label ID="lblGhoshAnyaVaa" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,GhoshAnyaVaadya %>"></asp:Label>
                    </div>
                    <asp:Literal ID="ltlAnyaVaadya" runat="server"></asp:Literal>
                    <div id="divAnyaVaadya"></div>
                </div>
            </div>
        </fieldset>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            $.ajax({
                type: 'POST',
                url: './SwayamsevakGhoshVishay.aspx/GetVaadyaList',
                data: '',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: false,
                success: function (result) {
                    var strVaadyaList = result.d;

                    let arrVaadyaList = strVaadyaList.split(',');

                    $('#divPramukhVaadya')[0].innerHTML = PopulateVaadya('Pramukh', arrVaadyaList);
                    $('#divDwitiyaVaadya')[0].innerHTML = PopulateVaadya('Dwitiya', arrVaadyaList);
                    $('#divTrutiyaVaadya')[0].innerHTML = PopulateVaadya('Trutiya', arrVaadyaList);
                    $('#divAnyaVaadya')[0].innerHTML = PopulateVaadya('Anya', arrVaadyaList);
                }
            })
        });

        function PopulateVaadya(VaadyaType, arrVaadyaList) {
            var strEle = '';
            for (i = 0; i < arrVaadyaList.length; i++) {
                strEle += CreateElements(VaadyaType, arrVaadyaList[i]);
            }
            return strEle;
        }

        function CreateElements(VaadyaType, VaadyaName) {
            var strEle = '<div class="dv100 divLeft divTextLeft pad5">' +
                '<div class="dv20 divLeft divTextLeft pad5">' +
                '<input id="rd' + VaadyaType.substring(0, 3) + VaadyaName + '" type="radio" name="' + VaadyaType + VaadyaName + '" value="rd' + VaadyaType.substring(0, 3) + VaadyaName + '"><label for="rd' + VaadyaType.substring(0, 3) + VaadyaName + '">' + VaadyaName + '</label>' +
                '</div>' +
                '<div class="dv30 divLeft divTextLeft pad5">' +
                '<div class="divLeft pad5">' +
                '<span id="lbl' + VaadyaType.substring(0, 3) + VaadyaName + '">Sankhyaa</span>:' +
                '</div>' +
                '<input type="text" id="txt' + VaadyaType.substring(0, 3) + VaadyaName + '" class="form-control" style="width: 50%;">' +
                '</div>' +
                '<div class="dv40 divLeft divTextLeft pad5">' +
                '<input id="chk' + VaadyaType.substring(0, 3) + VaadyaName + '" type="checkbox"><label for="chk' + VaadyaType.substring(0, 3) + VaadyaName + '">Understands Lipi?</label>' +
                '</div>' +
                '</div>';

            return strEle;
        }

    </script>
</asp:Content>
