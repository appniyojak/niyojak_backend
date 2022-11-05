<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="GeoUnitNew.aspx.cs" Inherits="NiyojakProdWeb.GeoUnitNew" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView ID="mtlMainView" runat="server">
        <asp:View ID="SearchView" runat="server">
            <div class="divMain">
                <fieldset>
                    <legend>Search Geo Units New</legend>
                    <div class="divNormal dv100">
                        <div class="div10 divLeft pad10">Bhaag<span class="errorText">*</span>:</div>
                        <div class="divLeft dv15 divTextLeft">
                            <div class="form-group has-feedback">
                                <asp:DropDownList ID="ddlSearchBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="divLeft dv10 pad10">Shahar:</div>
                        <div class="divLeft dv15 divTextLeft">
                            <asp:DropDownList ID="ddlSearchShahar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                        </div>
                        <div class="div10 divLeft pad10">Nagar:</div>
                        <div class="divLeft dv15 divTextLeft">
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
                            <asp:Button runat="server" ID="btnSearch" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                            <asp:Button runat="server" ID="btnAddGeoUnit" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AddNew %>" OnClick="btnAddGeoUnit_Click" />
                        </div>
                    </div>
                </fieldset>
                <fieldset>
                    <legend>View/Edit:</legend>
                    <div class="crb" style="margin: 10px;">
                        <asp:GridView ID="grdGeoUnit" DataKeyNames="GeoUnitID" OnRowCommand="grdGeoUnit_RowCommand" ClientIDMode="Static" runat="server">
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
                                    <asp:DropDownList ID="ddlLevel" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                </div>
                                <div id="divBhaag">
                                    <div class="dv10 pad10 divLeft">Parent Bhaag<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlBhaag" onchange="SetbhaagVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnBhaag" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div id="divShahar">
                                    <div class="dv10 pad10 divLeft">Parent Shahar<span class="errorText">*</span>:</div>
                                    <div class="divTextLeft divLeft dv20">
                                        <asp:DropDownList ID="ddlShahar" onchange="SetShaharVal(this)" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                        <asp:HiddenField ID="hdnShahar" ClientIDMode="Static" runat="server" Value="0" />
                                    </div>
                                </div>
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
                                            <asp:CheckBox ID="chkGraminKshetra" onchange="GetParents();" runat="server" ClientIDMode="Static"></asp:CheckBox>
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

            if (LevelName == "Nagar" || LevelName == "Shahar") {
                if ($('#ddlBhaag').val() == '0') {
                    alert('Please select Parent Bhaag');
                    $('#ddlBhaag').focus();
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
            }
            else if (LevelName == "Shaakhaa") {
                if ($('#ddlBhaag').val() == '0') {
                    alert('Please select Parent Bhaag');
                    $('#ddlBhaag').focus();
                    return false;
                }
                if ($('#ddlShahar').val() == '0' && $('#ddlNagar').val() == '0') {
                    alert('Please select Parent Shahar Or Nagar');
                    $('#ddlShahar').focus();
                    return false;
                }
                if ($('#ddlGraam').val() == '0' && $('#ddlVasti').val() == '0') {
                    alert('Please select Parent Graam Or Vasti');
                    $('#ddlGraam').focus();
                    return false;
                }
            }
            return true;
        }
    </script>
</asp:Content>
