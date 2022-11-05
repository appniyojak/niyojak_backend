<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="Reports.aspx.cs" Inherits="NiyojakProdWeb.Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="divMain">
        <fieldset>
            <legend>Detailed Reports</legend>
            <div runat="server" id="divFilters">
                <div class="divNormal dv100">
                    <div id="divVibhaag">
                        <div class="dv10 pad10 divLeft">Vibhaag :</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlVibhaag" onchange="GetChild()" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                        </div>
                    </div>
                    <div id="divBhaag">
                        <div class="dv10 pad10 divLeft">Bhaag/Jilha :</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlBhaag" onchange="SetBhaagVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            <asp:HiddenField ID="hdnBhaagName" ClientIDMode="Static" runat="server" Value="" />
                            <asp:HiddenField ID="hdnBhaag" ClientIDMode="Static" runat="server" Value="0" />
                        </div>
                    </div>
                    <div id="divShahar">
                        <div class="dv10 pad10 divLeft">Shahar:</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlShahar" onchange="SetShaharVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            <asp:HiddenField ID="hdnShaharName" ClientIDMode="Static" runat="server" Value="" />
                            <asp:HiddenField ID="hdnShahar" ClientIDMode="Static" runat="server" Value="0" />
                        </div>
                    </div>
                    <div id="divNagar">
                        <div class="dv10 pad10 divLeft">Nagar/Taaluka :</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlNagar" onchange="SetNagarVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            <asp:HiddenField ID="hdnNagarName" ClientIDMode="Static" runat="server" Value="" />
                            <asp:HiddenField ID="hdnNagar" ClientIDMode="Static" runat="server" Value="0" />
                        </div>
                    </div>

                </div>
                <div class="divNormal dv100">
                    <div id="divMandal">
                        <div class="dv10 pad10 divLeft">Mandal:</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlMandal" onchange="SetMandalVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            <asp:HiddenField ID="hdnMandalName" ClientIDMode="Static" runat="server" Value="" />
                            <asp:HiddenField ID="hdnMandal" ClientIDMode="Static" runat="server" Value="0" />
                        </div>
                    </div>
                    <div id="divGraam">
                        <div class="dv10 pad10 divLeft">Graam:</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlGraam" onchange="SetGraamVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            <asp:HiddenField ID="hdnGraamName" ClientIDMode="Static" runat="server" Value="" />
                            <asp:HiddenField ID="hdnGraam" ClientIDMode="Static" runat="server" Value="0" />
                        </div>
                    </div>
                    <div id="divVasti">
                        <div class="dv10 pad10 divLeft">Vasti:</div>
                        <div class="divTextLeft divLeft dv15">
                            <asp:DropDownList ID="ddlVasti" onchange="SetVastiVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            <asp:HiddenField ID="hdnVastiName" ClientIDMode="Static" runat="server" Value="" />
                            <asp:HiddenField ID="hdnVasti" ClientIDMode="Static" runat="server" Value="0" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="divAlternate dv100" style="clear: both;">
                <div class="divTextLeft divLeft dv100">
                    <asp:Button ID="btnSwayamsevakReport" runat="server" Text="Swayamsevak Summary" OnClick="btnSwayamsevakReport_Click" OnClientClick="return validate()" />
                    <asp:Button ID="btnVruttaSummary" runat="server" Text="Abhiyaan Vrutta Summary" OnClick="btnVruttaSummary_Click" OnClientClick="return validate()" />
                    <asp:Button ID="btnVruttaComparativeSummary" runat="server" Text="Abhiyaan Vrutta Comparative Summary" OnClick="btnVruttaComparativeSummary_Click" OnClientClick="return validate()" />
                    <asp:Button ID="btnVruttaDetailed" runat="server" Text="Abhiyaan Vrutta Details" OnClick="btnVruttaDetailed_Click" OnClientClick="return validate()" />
                    <asp:Button ID="btnAbhiyaanAttendance" runat="server" Text="Attendance Summary" OnClick="btnAbhiyaanAttendance_Click" OnClientClick="return validate()" />
                    <asp:Button ID="btnVisheshVyakti" runat="server" Text="Vishesh Vyakti Summary" OnClick="btnVisheshVyakti_Click" OnClientClick="return validate()" />
                    <asp:Button ID="btnGeoUnits" runat="server" Text="Geo Units Summary" OnClick="btnGeoUnits_Click" OnClientClick="return validate()" />
                </div>
            </div>
        </fieldset>
    </div>
    <script>
        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
            initDatepicker($('.datepicker'));

        }

        function GetChild() {
            SetDefault("Vibhaag");
            Getbhaag();
        }

        function ChkLvl() {

            var hdnBhaag = $('#hdnBhaag');
            var hdnShahar = $('#hdnShahar');
            var hdnNagar = $('#hdnNagar');
            var hdnMandal = $('#hdnMandal');
            var hdnGraam = $('#hdnGraam');
            var hdnVasti = $('#hdnVasti');

            if (hdnVasti.val() != "0" && hdnVasti.val() != "") {
                SetDefault("Vasti");
                Getbhaag();
                GetShahar();
                GetNagar();
                GetMandal();
                GetVasti();
            }
            else if (hdnGraam.val() != "0" && hdnGraam.val() != "") {
                SetDefault("Graam");
                Getbhaag();
                GetShahar();
                GetNagar();
                GetMandal();
                GetGraam();
            }
            else if (hdnMandal.val() != "0" && hdnMandal.val() != "") {
                SetDefault("Mandal");
                Getbhaag();
                GetShahar();
                GetNagar();
                GetMandal();
            }
            else if (hdnNagar.val() != "0" && hdnNagar.val() != "") {
                SetDefault("Nagar");
                Getbhaag();
                GetShahar();
                GetNagar();
            }
            else if (hdnShahar.val() != "0" && hdnShahar.val() != "") {
                SetDefault("Shahar");
                Getbhaag();
                GetShahar();
            }
            else if (hdnBhaag.val() != "0" && hdnBhaag.val() != "") {
                SetDefault("Bhaag");
                Getbhaag();
            }
            else {
                SetDefault("Vibhaag");
            }
        }

        function SetDefault(LevelName) {
            var hdnBhaag = $('#hdnBhaag');
            var hdnShahar = $('#hdnShahar');
            var hdnNagar = $('#hdnNagar');
            var hdnMandal = $('#hdnMandal');
            var hdnGraam = $('#hdnGraam');
            var hdnVasti = $('#hdnVasti');

            var hdnBhaagName = $('#hdnBhaagName');
            var hdnShaharName = $('#hdnShaharName');
            var hdnNagarName = $('#hdnNagarName');
            var hdnMandalName = $('#hdnMandalName');
            var hdnGraamName = $('#hdnGraamName');
            var hdnVastiName = $('#hdnVastiName');

            if (LevelName == "Vibhaag") {
                $('#divBhaag').hide();
                $('#divNagar').hide();
                $('#divShahar').hide();
                $('#divMandal').hide();
                $('#divGraam').hide();
                $('#divVasti').hide();

                hdnBhaag.val("0");
                hdnShahar.val("0");
                hdnNagar.val("0");
                hdnMandal.val("0");
                hdnGraam.val("0");
                hdnVasti.val("0");

                hdnBhaagName.val("");
                hdnShaharName.val("");
                hdnNagarName.val("");
                hdnMandalName.val("");
                hdnGraamName.val("");
                hdnVastiName.val("");
            }
            else if (LevelName == "Bhaag") {
                $('#divNagar').hide();
                $('#divShahar').hide();
                $('#divMandal').hide();
                $('#divGraam').hide();
                $('#divVasti').hide();

                hdnShahar.val("0");
                hdnNagar.val("0");
                hdnMandal.val("0");
                hdnGraam.val("0");
                hdnVasti.val("0");

                hdnShaharName.val("");
                hdnNagarName.val("");
                hdnMandalName.val("");
                hdnGraamName.val("");
                hdnVastiName.val("");
            }
            else if (LevelName == "Shahar") {
                $('#divNagar').hide();
                $('#divMandal').hide();
                $('#divGraam').hide();
                $('#divVasti').hide();

                hdnNagar.val("0");
                hdnMandal.val("0");
                hdnGraam.val("0");
                hdnVasti.val("0");

                hdnNagarName.val("");
                hdnMandalName.val("");
                hdnGraamName.val("");
                hdnVastiName.val("");
            }
            else if (LevelName == "Nagar") {
                $('#divMandal').hide();
                $('#divGraam').hide();
                $('#divVasti').hide();

                hdnMandal.val("0");
                hdnGraam.val("0");
                hdnVasti.val("0");

                hdnMandalName.val("");
                hdnGraamName.val("");
                hdnVastiName.val("");
            }
            else if (LevelName == "Mandal") {
                $('#divGraam').hide();
                $('#divVasti').hide();

                hdnGraam.val("0");
                hdnVasti.val("0");

                hdnGraamName.val("");
                hdnVastiName.val("");
            }
            else if (LevelName == "Graam") {
                $('#divVasti').hide();
                hdnVasti.val("0");
                hdnVastiName.val("");
            }
            else if (LevelName == "Vasti") {
                $('#divGraam').hide();
                hdnGraam.val("0");
                hdnGraamName.val("");
            }
            else {
                $('#divNagar').hide();
                $('#divShahar').hide();
                $('#divMandal').hide();
                $('#divGraam').hide();
                $('#divVasti').hide();

                hdnShahar.val("0");
                hdnNagar.val("0");
                hdnMandal.val("0");
                hdnGraam.val("0");
                hdnVasti.val("0");

                hdnBhaagName.val("");
                hdnShaharName.val("");
                hdnNagarName.val("");
                hdnMandalName.val("");
                hdnGraamName.val("");
                hdnVastiName.val("");
            }
        }

        function Getbhaag() {
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var hdnBhaag = $('#hdnBhaag');
            $('#divBhaag').hide();
            ddlBhaag.attr("disabled", "disabled");
            //if (ddlMahaNagar.val() == "0" || ddlVibhaag.val() == "0") {
            if (ddlVibhaag.val() == "0") {
                ddlBhaag.empty().append('<option selected="selected" value="0">Select</option>');
                $('#divBhaag').hide();
            }
            else {
                ddlBhaag.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Bhaag", MahaanagarID: "0", VibhaagID: ddlVibhaag.val(), BhaagID: "0", NagarID: "0", ShaharID: "0", MandalID: "0",
                        GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlBhaag.removeAttr("disabled");
                                ddlBhaag.empty().append('<option selected="selected" value="0">Select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnBhaag.val() == data[i].GeoUnitID) {
                                        ddlBhaag.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlBhaag.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                                $('#divBhaag').show();
                            }
                            else {
                                ddlBhaag.empty().append('<option selected="selected" value="0">Select<option>');
                                $('#divBhaag').hide();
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
        }

        function SetBhaagVal(control) {
            var hdnBhaagName = $('#hdnBhaagName');
            var hdnBhaag = $('#hdnBhaag');
            var ddlBhaag = $('#ddlBhaag');
            hdnBhaag.val(ddlBhaag.val());
            hdnBhaagName.val($("#ddlBhaag option:selected").text());
            SetDefault("Bhaag");
            GetShahar();
            GetNagar();
        }

        function GetShahar() {
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var ddlShahar = $('#ddlShahar');
            var hdnShahar = $('#hdnShahar');
            $('#divShahar').hide();

            ddlShahar.attr("disabled", "disabled");
            if (ddlVibhaag.val() == "0" || ddlBhaag.val() == "0") {
                ddlShahar.empty().append('<option selected="selected" value="0">Select</option>');
                $('#divShahar').hide();
            }
            else {
                ddlShahar.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Shahar", MahaanagarID: "0", VibhaagID: ddlVibhaag.val(), BhaagID: ddlBhaag.val(), NagarID: "0", ShaharID: "0", MandalID: "0",
                        GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlShahar.removeAttr("disabled");
                                ddlShahar.empty().append('<option selected="selected" value="0">Select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnShahar.val() == data[i].GeoUnitID) {
                                        ddlShahar.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlShahar.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                                $('#divShahar').show();
                            }
                            else {
                                ddlShahar.empty().append('<option selected="selected" value="0">Select<option>');
                                $('#divShahar').hide();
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

        }

        function SetShaharVal(control) {
            var hdnShaharName = $('#hdnShaharName');
            var hdnShahar = $('#hdnShahar');
            var ddlShahar = $('#ddlShahar');
            hdnShahar.val(ddlShahar.val());
            hdnShaharName.val($("#ddlShahar option:selected").text());
            SetDefault("Shahar");
            GetNagar();
        }

        function GetNagar() {
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var hdnNagar = $('#hdnNagar');
            var ddlShahar = $('#ddlShahar');
            $('#divNagar').hide();
            ddlNagar.attr("disabled", "disabled");
            //if (ddlMahaNagar.val() == "0" || ddlVibhaag.val() == "0" || ddlBhaag.val() == "0") {
            if (ddlVibhaag.val() == "0" || ddlBhaag.val() == "0") {
                ddlNagar.empty().append('<option selected="selected" value="0">Select</option>');
                $('#divNagar').hide();
            }
            else {
                ddlNagar.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Nagar", MahaanagarID: "0", VibhaagID: ddlVibhaag.val(), BhaagID: ddlBhaag.val(), NagarID: "0", ShaharID: ddlShahar.val() == null ? "0" : ddlShahar.val(), MandalID: "0",
                        GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlNagar.removeAttr("disabled");
                                ddlNagar.empty().append('<option selected="selected" value="0">Select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnNagar.val() == data[i].GeoUnitID) {
                                        ddlNagar.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlNagar.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                                $('#divNagar').show();
                            }
                            else {
                                ddlNagar.empty().append('<option selected="selected" value="0">Select<option>');
                                $('#divNagar').hide();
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
        }

        function SetNagarVal(control) {
            var hdnNagarName = $('#hdnNagarName');
            var hdnNagar = $('#hdnNagar');
            var ddlNagar = $('#ddlNagar');
            hdnNagar.val(ddlNagar.val());
            hdnNagarName.val($("#ddlNagar option:selected").text());
            SetDefault("Nagar");
            GetMandal();
            GetVasti();
        }

        function GetMandal() {
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlMandal = $('#ddlMandal');
            var hdnMandal = $('#hdnMandal');
            $('#divMandal').hide();
            ddlMandal.attr("disabled", "disabled");
            //if (ddlMahaNagar.val() == "0" || ddlVibhaag.val() == "0" || ddlBhaag.val() == "0" || ddlNagar.val() == "0" || ddlShahar.val() == "0") {
            if (ddlVibhaag.val() == "0" || ddlBhaag.val() == "0" || ddlNagar.val() == "0") {
                ddlMandal.empty().append('<option selected="selected" value="0">Select</option>');
                $('#divMandal').hide();
            }
            else {
                ddlMandal.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Mandal", MahaanagarID: "0", VibhaagID: ddlVibhaag.val(), BhaagID: ddlBhaag.val(), NagarID: ddlNagar.val(), ShaharID: "0",
                        MandalID: "0", GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlMandal.removeAttr("disabled");
                                ddlMandal.empty().append('<option selected="selected" value="0">Select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnMandal.val() == data[i].GeoUnitID) {
                                        ddlMandal.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlMandal.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                                $('#divMandal').show();
                            }
                            else {
                                ddlMandal.empty().append('<option selected="selected" value="0">Select<option>');
                                $('#divMandal').hide();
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
        }

        function SetMandalVal(control) {
            var hdnMandalName = $('#hdnMandalName');
            var hdnMandal = $('#hdnMandal');
            var ddlMandal = $('#ddlMandal');
            hdnMandal.val(ddlMandal.val());
            hdnMandalName.val($("#ddlMandal option:selected").text());
            SetDefault("Mandal");
            GetGraam();
        }

        function GetGraam() {
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlMandal = $('#ddlMandal');
            var ddlGraam = $('#ddlGraam');
            var hdnGraam = $('#hdnGraam');
            $('#divGraam').hide();
            ddlGraam.attr("disabled", "disabled");
            //if (ddlMahaNagar.val() == "0" || ddlVibhaag.val() == "0" || ddlBhaag.val() == "0" || ddlNagar.val() == "0" || ddlShahar.val() == "0" || ddlMandal.val() == "0") {
            if (ddlVibhaag.val() == "0" || ddlBhaag.val() == "0" || ddlNagar.val() == "0" || ddlMandal.val() == "0") {
                ddlGraam.empty().append('<option selected="selected" value="0">Select</option>');
                $('#divGraam').hide();
            }
            else {
                ddlGraam.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Graam", MahaanagarID: ddlMahaNagar.val(), VibhaagID: ddlVibhaag.val(), BhaagID: ddlBhaag.val(), NagarID: ddlNagar.val(), ShaharID: "0",
                        MandalID: ddlMandal.val(), GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlGraam.removeAttr("disabled");
                                ddlGraam.empty().append('<option selected="selected" value="0">Select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnGraam.val() == data[i].GeoUnitID) {
                                        ddlGraam.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlGraam.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                                $('#divGraam').show();
                            }
                            else {
                                ddlGraam.empty().append('<option selected="selected" value="0">Select<option>');
                                $('#divGraam').hide();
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
        }

        function GetVasti() {
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlVasti = $('#ddlVasti');
            var hdnVasti = $('#hdnVasti');

            $('#divVasti').hide();
            ddlVasti.attr("disabled", "disabled");
            //if (ddlMahaNagar.val() == "0" || ddlVibhaag.val() == "0" || ddlBhaag.val() == "0" || ddlNagar.val() == "0" || ddlShahar.val() == "0" || ddlMandal.val() == "0" || ddlGraam.val() == "0") {
            if (ddlVibhaag.val() == "0" || ddlBhaag.val() == "0" || ddlNagar.val() == "0") {
                ddlVasti.empty().append('<option selected="selected" value="0">Select</option>');
                $('#divVasti').hide();
            }
            else {
                ddlVasti.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Vasti", MahaanagarID: "0", VibhaagID: ddlVibhaag.val(), BhaagID: ddlBhaag.val(), NagarID: ddlNagar.val(),
                        ShaharID: "0", MandalID: "0",
                        GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlVasti.removeAttr("disabled");
                                ddlVasti.empty().append('<option selected="selected" value="0">Select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnVasti.val() == data[i].GeoUnitID) {
                                        ddlVasti.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlVasti.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                                $('#divVasti').show();
                            }
                            else {
                                ddlVasti.empty().append('<option selected="selected" value="0">Select<option>');
                                $('#divVasti').hide();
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
        }

        function SetGraamVal(control) {
            var hdnGraamName = $('#hdnGraamName');
            var hdnGraam = $('#hdnGraam');
            var ddlGraam = $('#ddlGraam');
            hdnGraam.val(ddlGraam.val());
            hdnGraamName.val($("#ddlGraam option:selected").text());
        }

        function SetVastiVal(control) {
            var hdnVastiName = $('#hdnVastiName');
            var hdnVasti = $('#hdnVasti');
            var ddlVasti = $('#ddlVasti');
            hdnVasti.val(ddlVasti.val());
            hdnVastiName.val($("#ddlVasti option:selected").text());
        }


        function validate() {
            if ($('#ddlVibhaag').val() == '0') {
                alert('Please select Vibhaag');
                $('#ddlVibhaag').focus();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
