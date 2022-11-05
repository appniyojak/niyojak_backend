<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="GeoUnit.aspx.cs" Inherits="NiyojakProdWeb.GeoUnit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView ID="mtlMainView" runat="server">
        <asp:View ID="SearchView" runat="server">
            <div class="divMain">
                <fieldset>
                    <legend>Search Geo-Units
                    </legend>
                    <div class="divNormal dv100">
                        <div class="div10 divLeft">Bhaag/Jilha:</div>
                        <div class="divLeft dv10 ">
                            <div class="form-group has-feedback">
                                <asp:DropDownList ID="ddlSearchBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="div10 divLeft">Shahar:</div>
                        <div class="divLeft dv10">
                            <div class="form-group has-feedback">
                                <asp:DropDownList ID="ddlSearchShahar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="div10 divLeft">Nagar/Taaluka:</div>
                        <div class="divLeft dv10">
                            <div class="form-group has-feedback">
                                <asp:DropDownList ID="ddlSearchNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="div10 divLeft">Mandal:</div>
                        <div class="divLeft dv10">
                            <div class="form-group has-feedback">
                                <asp:DropDownList ID="ddlSearchMandal" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="divAlternate dv100" style="clear: both;">
                        <div class="divLeft dv50 divTextLeft">
                            <div class="form-group has-feedback">
                                <asp:RadioButtonList ID="rblLevel" RepeatColumns="6" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" Width="99%"></asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                    <div class="divAlternate dv100" style="clear: both;">
                        <div class="divLeft divTextLeft">
                            <asp:Button ID="btnSearch" runat="server" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                            <asp:Button runat="server" ID="btnAddGeoUnit" ClientIDMode="Static" OnClick="btnAddGeoUnit_Click" Text="<%$ resources:LanguageResource,AddNew %>" />
                        </div>
                    </div>
                </fieldset>
                <fieldset>
                    <legend>
                        <asp:Literal ID="Literal5" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,View/Edit %>" />
                        :</legend>
                    <div class="crb" style="margin: 10px;">
                        <asp:GridView ID="grdGeoUnit" DataKeyNames="GeoUnitID" OnRowCommand="grdGeoUnit_RowCommand" PageSize="1000" OnPageIndexChanging="grdGeoUnit_PageIndexChanging" ClientIDMode="Static" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Delete %>">
                                    <ItemTemplate>
                                        <asp:LinkButton class="fa fa-trash" ID="lnkActive" runat="server" ClientIDMode="Predictable" CommandName="DeleteGeoUnit"
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Edit %>" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkgItem" class="fa fa-edit" runat="server" ClientIDMode="Predictable" CommandName="EditGeoUnit" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="GeoUnitName" HeaderText="Geo Unit Name" />
                                <asp:BoundField DataField="ParentVibhaag" HeaderText="Vibhaag" />
                                <asp:BoundField DataField="ParentBhaag" HeaderText="Bhaag" />
                                <asp:BoundField DataField="ParentNagar" HeaderText="Nagar" />
                                <asp:BoundField DataField="ParentShahar" HeaderText="Shahar" />
                                <asp:BoundField DataField="ParentMandal" HeaderText="Mandal" />
                                <asp:BoundField DataField="ParentGraam" HeaderText="Graam" />
                                <asp:BoundField DataField="ParentVasti" HeaderText="Vasti" />
                                <asp:TemplateField HeaderText="Has Graamin Kshetra">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkgIsPravaasiGeoUnit" Enabled="false" runat="server" Checked='<%# Convert.ToBoolean(Eval("HasGraaminKshetra")) %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </fieldset>
            </div>
        </asp:View>
        <asp:View ID="EdtView" runat="server">
            <div class="divMain">
                <div class="crb" style="max-height: 500px; overflow: auto">
                    <div runat="server" clientidmode="static">
                        <div class="divAlternate dv100" style="clear: both;">
                            <div class="divLeft divTextLeft">
                                <asp:Button ID="btnBackMod2" runat="server" ClientIDMode="Static" Text="Back" OnClick="btnBackMod2_Click" />
                            </div>
                            <div class="divLeft dv94" style="margin-top: -5px">
                                <h3 id="GeoUnitHeader" runat="server" clientidmode="static" class="modal-title" style="text-align: center">New Geo-Unit</h3>
                            </div>
                        </div>
                        <fieldset>
                            <legend>Geo-Unit Details</legend>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft">Name<span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:TextBox ID="txtGeoUnitName" runat="server" ClientIDMode="Static" MaxLength="50" Width="95%" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="dv10 pad10 divLeft">Level<span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:DropDownList ID="ddlLevel" onchange="GetParents();" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                </div>
                                <div class="dv10 pad10 divLeft">Display Sequence<span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:TextBox ID="txtDisplaySequence" runat="server" ClientIDMode="Static" MaxLength="50" Width="95%" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div id="divBhaag">
                                    <div class="dv10 pad10 divLeft">Parent Bhaag<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlBhaag" onchange="SetbhaagVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnBhaag" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                                <div id="divShahar">
                                    <div class="dv10 pad10 divLeft">Parent Shahar<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlShahar" onchange="SetShaharVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnShahar" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div id="divNagar">
                                    <div class="dv10 pad10 divLeft">Parent Nagar<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlNagar" onchange="SetNagarVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnNagar" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                                <div id="divMandal">
                                    <div class="dv10 pad10 divLeft">Parent Mandal<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlMandal" onchange="SetMandalVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnMandal" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div id="divGraam">
                                    <div class="dv10 pad10 divLeft">Parent Graam<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlGraam" onchange="SetGraamVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnGraam" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                                <div id="divVasti">
                                    <div class="dv10 pad10 divLeft">Parent Vasti<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlVasti" onchange="SetVastiVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnVasti" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                                <div class="dv10 pad10 divLeft">Has Graamin Kshetra:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <div class="divNormal dv100">
                                        <div class="divTextLeft divLeft dv15">
                                            <asp:CheckBox ID="chkGraminKshetra" runat="server" ClientIDMode="Static"></asp:CheckBox>
                                        </div>
                                        <div class="dv50 divLeft">Is Active:<span class="errorText">*</span>:</div>
                                        <div class="divTextLeft divLeft dv30">
                                            <asp:CheckBox ID="chkpIsActive" runat="server" ClientIDMode="Static"></asp:CheckBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div id="dvDaayitvaButtons" runat="server" class="divLeft" clientidmode="static">
                                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Save %>" OnClientClick="return validateSave()" OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
                            </div>
                        </fieldset>
                    </div>
                </div>
            </div>
        </asp:View>
    </asp:MultiView>
    <asp:HiddenField ID="hdnCurrentGeoUnitID" ClientIDMode="Static" runat="server" Value="0" />
    <asp:HiddenField ID="hdnPageNo" runat="server" Value="0" />
    <script>
        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
            initDatepicker($('.datepicker'));
        }

        function GetParents() {
            var ddlLevel = $('#ddlLevel');
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlShahar = $('#ddlShahar');
            var ddlMandal = $('#ddlMandal');
            var ddlGraam = $('#ddlGraam');
            var ddlVasti = $('#ddlVasti');

            var LevelName = $("#ddlLevel option:selected").text();
            EnableDisableControls(LevelName);
            GetChild();

            //if (ddlLevel.val() != "0") {
            //    var LevelName = $("#ddlLevel option:selected").text();
            //    EnableDisableControls(LevelName);
            //    GetChild();
            //}
            //else {
            //    ddlBhaag.attr("disabled", "disabled");
            //    $('#divBhaag').hide();
            //    ddlNagar.attr("disabled", "disabled");
            //    $('#divNagar').hide();
            //    ddlShahar.attr("disabled", "disabled");
            //    $('#divShahar').hide();
            //    ddlMandal.attr("disabled", "disabled");
            //    $('#divMandal').hide();
            //    ddlGraam.attr("disabled", "disabled");
            //    $('#divGraam').hide();
            //    ddlVasti.attr("disabled", "disabled");
            //    $('#divVasti').hide();
            //}
        }

        function EnableDisableControls(LevelName) {

            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlShahar = $('#ddlShahar');
            var ddlMandal = $('#ddlMandal');
            var ddlGraam = $('#ddlGraam');
            var ddlVasti = $('#ddlVasti');

            ddlBhaag.attr("disabled", "disabled");
            ddlNagar.attr("disabled", "disabled");
            ddlShahar.attr("disabled", "disabled");
            ddlMandal.attr("disabled", "disabled");
            ddlGraam.attr("disabled", "disabled");
            ddlVasti.attr("disabled", "disabled");

            ddlBhaag.empty().append('<option selected="selected" value="0">Select</option>');
            ddlNagar.empty().append('<option selected="selected" value="0">Select</option>');
            ddlShahar.empty().append('<option selected="selected" value="0">Select</option>');
            ddlMandal.empty().append('<option selected="selected" value="0">Select</option>');
            ddlGraam.empty().append('<option selected="selected" value="0">Select</option>');
            ddlVasti.empty().append('<option selected="selected" value="0">Select</option>');

            if (LevelName == "Nagar") {
                ddlBhaag.removeAttr("disabled");
                $('#ddlBhaag').val('0').trigger('change');
                $('#hdnBhaag').val('0');

                ddlShahar.removeAttr("disabled");
                $('#ddlShahar').val('0').trigger('change');
                $('#hdnShahar').val('0');
            }
            else if (LevelName == "Shahar") {
                ddlBhaag.removeAttr("disabled");
                $('#ddlBhaag').val('0').trigger('change');
                $('#hdnBhaag').val('0');
            }
            else if (LevelName == "Mandal") {
                ddlBhaag.removeAttr("disabled");
                $('#ddlBhaag').val('0').trigger('change');
                $('#hdnBhaag').val('0');

                ddlNagar.removeAttr("disabled");
                $('#ddlNagar').val('0').trigger('change');
                $('#ddlNagar').val('0');

            }
            else if (LevelName == "Graam") {
                ddlBhaag.removeAttr("disabled");
                $('#ddlBhaag').val('0').trigger('change');
                $('#hdnBhaag').val('0');

                ddlNagar.removeAttr("disabled");
                $('#ddlNagar').val('0').trigger('change');
                $('#ddlNagar').val('0');

                ddlMandal.removeAttr("disabled");
                $('#ddlMandal').val('0').trigger('change');
                $('#hdnMandal').val('0');
            }
            else if (LevelName == "Vasti") {
                ddlBhaag.removeAttr("disabled");
                $('#ddlBhaag').val('0').trigger('change');
                $('#hdnBhaag').val('0');

                ddlShahar.removeAttr("disabled");
                $('#ddlShahar').val('0').trigger('change');
                $('#hdnShahar').val('0');

                ddlNagar.removeAttr("disabled");
                $('#ddlNagar').val('0').trigger('change');
                $('#ddlNagar').val('0');

                ddlMandal.removeAttr("disabled");
                $('#ddlMandal').val('0').trigger('change');
                $('#hdnMandal').val('0');

                ddlGraam.removeAttr("disabled");
                $('#ddlGraam').val('0').trigger('change');
                $('#hdnGraam').val('0');
            }
            else if (LevelName == "Shaakhaa") {

                ddlBhaag.removeAttr("disabled");
                $('#ddlBhaag').val('0').trigger('change');
                $('#hdnBhaag').val('0');

                ddlShahar.removeAttr("disabled");
                $('#ddlShahar').val('0').trigger('change');
                $('#hdnShahar').val('0');

                ddlNagar.removeAttr("disabled");
                $('#ddlNagar').val('0').trigger('change');
                $('#ddlNagar').val('0');

                ddlMandal.removeAttr("disabled");
                $('#ddlMandal').val('0').trigger('change');
                $('#hdnMandal').val('0');

                ddlGraam.removeAttr("disabled");
                $('#ddlGraam').val('0').trigger('change');
                $('#hdnGraam').val('0');

                ddlVasti.removeAttr("disabled");
                $('#ddlVasti').val('0').trigger('change');
                $('#hdnVasti').val('0');
            }
        }

        function GetChild() {
            var ddlLevel = $('#ddlLevel');
            

            $('#divBhaag').hide();
            $('#divNagar').hide();
            $('#divShahar').hide();
            $('#divMandal').hide();
            $('#divGraam').hide();
            $('#divVasti').hide();

            if (ddlLevel.val() != "0") {
                var LevelName = $("#ddlLevel option:selected").text();
                $('#divBhaag').show();
                Getbhaag();
                
                if (LevelName == "Nagar") {

                    if ($('#chkGraminKshetra').prop('checked')) {
                        $('#divShahar').show();
                        GetShahar();
                    }
                }
                else if (LevelName == "Shahar") {

                }
                else if (LevelName == "Mandal") {

                    $('#divNagar').show();
                    GetNagar();
                }
                else if (LevelName == "Graam") {

                    $('#divNagar').show();
                    GetNagar();

                    $('#divMandal').show();
                    GetMandal();
                }
                else if (LevelName == "Vasti") {
                    $('#divNagar').show();
                    GetNagar();

                    if ($('#chkGraminKshetra').prop('checked')) {
                        $('#divShahar').show();
                        GetShahar();

                        $('#divMandal').show();
                        GetMandal();

                        $('#divGraam').show();
                        GetGraam();
                    }
                }
                else if (LevelName == "Shaakhaa") {
                    $('#divNagar').show();
                    GetNagar();

                    if ($('#chkGraminKshetra').prop('checked')) {
                        $('#divShahar').show();
                        GetShahar();

                        $('#divMandal').show();
                        GetMandal();

                        $('#divGraam').show();
                        GetGraam();
                    }
                    $('#divVasti').show();
                    GetVasti();
                }
            }
        }

        function Getbhaag() {
            var ddlBhaag = $('#ddlBhaag');
            var hdnBhaag = $('#hdnBhaag');

            ddlBhaag.empty().append('<option selected="selected" value="0">Select</option>');

            $.ajax({
                type: "POST",
                async: false,
                url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                data: JSON.stringify({
                    LevelName: "Bhaag", BhaagID: "0", NagarID: "0", ShaharID: "0", MandalID: "0",
                    GraamID: "0", VastiID: "0"
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success:
                    function (result) {
                        var data = JSON.parse(result.d);
                        if (data.length > 0) {
                            ddlBhaag.removeAttr("disabled");
                            ddlBhaag.empty().append('<option selected="selected" value="0">select</option>');
                            for (var i = 0; i < data.length; i++) {
                                    
                                if (hdnBhaag.val() == data[i].GeoUnitID) {
                                    ddlBhaag.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                }
                                else {
                                    ddlBhaag.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                }
                            }
                        }
                        else {
                            ddlBhaag.empty().append('<option selected="selected" value="0">Select<option>');
                        }
                    },
                error: function (error) {
                    if (error.responseJSON.Message == 'Thread was being aborted.') {
                        alert("Your Session has been Expired! Please Login again.")
                        $(location).attr('href', 'Login');
                    }
                    else
                        alert("Getbhaag() "+error.responseJSON.Message);
                    return false;
                }
            });
        }

        function GetNagar() {
            var hdnBhaag = document.getElementById("hdnBhaag").value;
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var hdnNagar = $('#hdnNagar');
            var ddlShahar = $('#ddlShahar');

            if (ddlBhaag.val() == "0") {
                ddlNagar.empty().append('<option selected="selected" value="0">Select</option>');
            }
            else {
                ddlNagar.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Nagar", BhaagID: hdnBhaag, NagarID: "0", ShaharID: $('#chkGraminKshetra').prop('checked') ? ddlShahar.val() == null ? "0" : ddlShahar.val() : "0", MandalID: "0",
                        GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlNagar.removeAttr("disabled");
                                ddlNagar.empty().append('<option selected="selected" value="0">select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnNagar.val() == data[i].GeoUnitID) {
                                        ddlNagar.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlNagar.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                            }
                            else {
                                ddlNagar.empty().append('<option selected="selected" value="0">Select<option>');
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread was being aborted.') {
                            alert("Your Session has been Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert("GetNagar() "+error.responseJSON.Message);
                        return false;
                    }
                });
            }
        }

        function GetShahar() {
            var hdnBhaag = document.getElementById("hdnBhaag").value;
            var ddlVibhaag = $('#ddlVibhaag');
            var ddlBhaag = $('#ddlBhaag');
            var ddlShahar = $('#ddlShahar');
            var hdnShahar = $('#hdnShahar');

            if (ddlBhaag.val() == "0") {
                ddlShahar.empty().append('<option selected="selected" value="0">Select</option>');
            }
            else {
                ddlShahar.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Shahar", BhaagID: hdnBhaag, NagarID: "0", ShaharID: "0", MandalID: "0",
                        GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlShahar.removeAttr("disabled");
                                ddlShahar.empty().append('<option selected="selected" value="0">select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnShahar.val() == data[i].GeoUnitID) {
                                        ddlShahar.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlShahar.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                            }
                            else {
                                ddlShahar.empty().append('<option selected="selected" value="0">Select<option>');
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread was being aborted.') {
                            alert("Your Session has been Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert("GetShahar() "+error.responseJSON.Message);
                        return false;
                    }
                });
            }
        }

        function GetMandal() {
            var hdnBhaag = document.getElementById("hdnBhaag").value;
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlMandal = $('#ddlMandal');
            var hdnMandal = $('#hdnMandal');

            if (ddlBhaag.val() == "0" || ddlNagar.val() == "0") {
                ddlMandal.empty().append('<option selected="selected" value="0">Select</option>');
            }
            else {
                ddlMandal.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Mandal", BhaagID: hdnBhaag, NagarID: ddlNagar.val(), ShaharID: "0",
                        MandalID: "0", GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlMandal.removeAttr("disabled");
                                ddlMandal.empty().append('<option selected="selected" value="0">select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnMandal.val() == data[i].GeoUnitID) {
                                        ddlMandal.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlMandal.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                            }
                            else {
                                ddlMandal.empty().append('<option selected="selected" value="0">Select<option>');
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread was being aborted.') {
                            alert("Your Session has been Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert("GetMandal() "+error.responseJSON.Message);
                        return false;
                    }
                });
            }
        }

        function GetGraam() {
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlMandal = $('#ddlMandal');
            var ddlGraam = $('#ddlGraam');
            var hdnGraam = $('#hdnGraam');

            if (ddlBhaag.val() == "0" || ddlNagar.val() == "0" || ddlMandal.val() == "0") {
                ddlGraam.empty().append('<option selected="selected" value="0">Select</option>');
            }
            else {
                ddlGraam.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Graam", BhaagID: ddlBhaag.val(), NagarID: ddlNagar.val(), ShaharID: "0",
                        MandalID: ddlMandal.val(), GraamID: "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlGraam.removeAttr("disabled");
                                ddlGraam.empty().append('<option selected="selected" value="0">select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnGraam.val() == data[i].GeoUnitID) {
                                        ddlGraam.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlGraam.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                            }
                            else {
                                ddlGraam.empty().append('<option selected="selected" value="0">Select<option>');
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread was being aborted.') {
                            alert("Your Session has been Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert("GetGraam() "+error.responseJSON.Message);
                        return false;
                    }
                });
            }
        }

        function GetVasti() {
            var ddlBhaag = $('#ddlBhaag');
            var ddlNagar = $('#ddlNagar');
            var ddlShahar = $('#ddlShahar');
            var ddlMandal = $('#ddlMandal');
            var ddlGraam = $('#ddlGraam');
            var ddlVasti = $('#ddlVasti');
            var hdnVasti = $('#hdnVasti');

            if (ddlBhaag.val() == "0") {
                ddlVasti.empty().append('<option selected="selected" value="0">Select</option>');
            }
            else {
                ddlVasti.empty().append('<option selected="selected" value="0">Select</option>');

                $.ajax({
                    type: "POST",
                    async: false,
                    url: "./Webservices/CommonService.asmx/GetGeoUnitMasterDetails",
                    data: JSON.stringify({
                        LevelName: "Vasti", BhaagID: ddlBhaag.val(), NagarID: ddlNagar.val(),
                        ShaharID: $('#chkGraminKshetra').prop('checked') ? ddlShahar.val() : "0", MandalID: $('#chkGraminKshetra').prop('checked') ? ddlMandal.val() : "0",
                        GraamID: $('#chkGraminKshetra').prop('checked') ? ddlGraam.val() : "0", VastiID: "0"
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            if (data.length > 0) {
                                ddlVasti.removeAttr("disabled");
                                ddlVasti.empty().append('<option selected="selected" value="0">select</option>');
                                for (var i = 0; i < data.length; i++) {

                                    if (hdnVasti.val() == data[i].GeoUnitID) {
                                        ddlVasti.append($("<option selected=\"selected\"></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                    else {
                                        ddlVasti.append($("<option></option>").val(data[i].GeoUnitID).html(data[i].GeoUnitName));
                                    }
                                }
                            }
                            else {
                                ddlVasti.empty().append('<option selected="selected" value="0">Select<option>');
                            }
                        },
                    error: function (error) {
                        if (error.responseJSON.Message == 'Thread is aborted.') {
                            alert("Your Session has Expired! Please Login again.")
                            $(location).attr('href', 'Login');
                        }
                        else
                            alert("GetVasti() "+error.responseJSON.Message);
                        return false;
                    }
                });
            }
        }

        function SetbhaagVal(control) {
            var hdnBhaag = $('#hdnBhaag');
            var ddlBhaag = $('#ddlBhaag');
            hdnBhaag.val(ddlBhaag.val());
            GetChild();
        }

        function SetNagarVal(control) {
            var hdnNagar = $('#hdnNagar');
            var ddlNagar = $('#ddlNagar');
            hdnNagar.val(ddlNagar.val());
            GetChild();
        }

        function SetShaharVal(control) {
            var hdnShahar = $('#hdnShahar');
            var ddlShahar = $('#ddlShahar');
            hdnShahar.val(ddlShahar.val());
            GetChild();
        }

        function SetMandalVal(control) {
            var hdnMandal = $('#hdnMandal');
            var ddlMandal = $('#ddlMandal');
            hdnMandal.val(ddlMandal.val());
            GetChild();
        }

        function SetGraamVal(control) {
            var hdnGraam = $('#hdnGraam');
            var ddlGraam = $('#ddlGraam');
            hdnGraam.val(ddlGraam.val());
            GetChild();
        }

        function SetVastiVal(control) {
            var hdnVasti = $('#hdnVasti');
            var ddlVasti = $('#ddlVasti');
            hdnVasti.val(ddlVasti.val());
        }


        function validateSave() {
            if ($('#txtGeoUnitName').val().trim() == '') {
                alert('Please enter Geo-Unit Name');
                $('#txtGeoUnitName').focus();
                return false;
            }
            if ($('#ddlLevel').val() == '0') {
                alert('Please select Level');
                $('#ddlLevel').focus();
                return false;
            }
            var ddlLevel = $('#ddlLevel');
            var LevelName = $("#ddlLevel option:selected").text();

            if (LevelName == "Nagar") {
                if ($('#ddlBhaag').val() == '0') {
                    alert('Please select Parent Bhaag');
                    $('#ddlBhaag').focus();
                    return false;
                }
            }

            else if (LevelName == "Shahar") {
                if ($('#chkGraminKshetra').prop('checked')) {
                    if ($('#ddlBhaag').val() == '0') {
                        alert('Please select Parent Bhaag');
                        $('#ddlBhaag').focus();
                        return false;
                    }
                }
                else {
                    alert('Please set Has Graamin Kshetra for Shahar');
                    return false;
                }
            }

            else if (LevelName == "Mandal") {
                if ($('#chkGraminKshetra').prop('checked')) {
                    if ($('#ddlBhaag').val() == '0') {
                        alert('Please select Parent Bhaag');
                        $('#ddlBhaag').focus();
                        return false;
                    }
                    if ($('#ddlNagar').val() == '0') {
                        alert('Please select Parent Nagar');
                        $('#ddlNagar').focus();
                        return false;
                    }
                }
                else {
                    alert('Please set Has Graamin Kshetra for Mandal');
                    return false;
                }
            }
            else if (LevelName == "Graam") {
                if ($('#chkGraminKshetra').prop('checked')) {
                    if ($('#ddlBhaag').val() == '0') {
                        alert('Please select Parent Bhaag');
                        $('#ddlBhaag').focus();
                        return false;
                    }
                    if ($('#ddlNagar').val() == '0') {
                        alert('Please select Parent Nagar');
                        $('#ddlNagar').focus();
                        return false;
                    }
                    if ($('#ddlMandal').val() == '0') {
                        alert('Please select Parent Mandal');
                        $('#ddlMandal').focus();
                        return false;
                    }
                }
                else {
                    alert('Please set Has Graamin Kshetra for Graam');
                    return false;
                }
            }
            else if (LevelName == "Vasti") {
                if ($('#ddlBhaag').val() == '0') {
                    alert('Please select Parent Bhaag');
                    $('#ddlBhaag').focus();
                    return false;
                }
                if ($('#ddlNagar').val() == '0') {
                    alert('Please select Parent Nagar');
                    $('#ddlNagar').focus();
                    return false;
                }

                if ($('#chkGraminKshetra').prop('checked')) {
                    if ($('#ddlShahar').val() == '0') {
                        alert('Please select Parent Shahar');
                        $('#ddlShahar').focus();
                        return false;
                    }
                }
            }
            else if (LevelName == "Shaakhaa") {
                if ($('#ddlBhaag').val() == '0') {
                    alert('Please select Parent Bhaag');
                    $('#ddlBhaag').focus();
                    return false;
                }

                if ($('#chkGraminKshetra').prop('checked')) {
                    if ($('#ddlShahar').val() == '0' && $('#ddlNagar').val() == '0') {
                        alert('Please select Parent Shahar Or Nagar');
                        $('#ddlShahar').focus();
                        return false;
                    }
                    if ($('#ddlShahar').val() != '0') {
                        if ($('#ddlNagar').val() == '0') {
                            alert('Please select Parent Nagar');
                            $('#ddlNagar').focus();
                            return false;
                        }
                        if ($('#ddlVasti').val() == '0') {
                            alert('Please select Parent Vasti');
                            $('#ddlVasti').focus();
                            return false;
                        }
                    }
                    else if ($('#ddlNagar').val() != '0') {
                        if ($('#ddlMandal').val() == '0') {
                            alert('Please select Parent Mandal');
                            $('#ddlMandal').focus();
                            return false;
                        }
                        if ($('#ddlGraam').val() == '0') {
                            alert('Please select Parent Graam');
                            $('#ddlGraam').focus();
                            return false;
                        }
                    }
                }
                else {
                    if ($('#ddlNagar').val() == '0') {
                        alert('Please select Parent Nagar');
                        $('#ddlNagar').focus();
                        return false;
                    }
                    if ($('#ddlVasti').val() == '0') {
                        alert('Please select Parent Vasti');
                        $('#ddlVasti').focus();
                        return false;
                    }
                }
            }
            return true;
        }
    </script>
</asp:Content>
