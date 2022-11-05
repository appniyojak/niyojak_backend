<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GeoLevels.aspx.cs" Inherits="NiyojakProdWeb.GeoLevel" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView ID="mtlMainView" runat="server">
        <asp:View ID="SearchView" runat="server">
            <div class="divMain">
                <fieldset>
                    <legend>
                        <asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" />
                        <asp:Literal ID="Literal2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Geo-Levels %>" /></legend>

                    <div class="divNormal dv100">
                        <div class="div10 divLeft pad10">
                            <asp:Literal ID="Literal3" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Geo-Levels %>" />
                            :</div>
                        <div class="divLeft dv30 divTextLeft">
                            <div class="form-group has-feedback">
                                <asp:TextBox ID="txtSearchGeoLevels" runat="server" ClientIDMode="Static" placeholder="Type Geo-Levels to Search" onchange="clearOnChange();" onblur="clearOnBlur();"></asp:TextBox>
                                <asp:HiddenField ID="hdnSearchGeoLevelsID" runat="server" ClientIDMode="Static" Value="0" />
                                <asp:HiddenField ID="hdnSearchLevelName" runat="server" ClientIDMode="Static" Value="" />
                                <i class="fa fa-search" style="font-size: 20px; position: absolute; top: 4px; left: 7px"></i>
                            </div>
                            <ajaxToolkit:AutoCompleteExtender runat="server" ID="aceGeoLevels" BehaviorID="AutoCompleteEx" TargetControlID="txtSearchGeoLevels" ClientIDMode="Predictable" ServicePath="~/Webservices/AutoComplete.asmx" ServiceMethod="GetGeoLevelsForAutoComplete"
                                MinimumPrefixLength="2" CompletionInterval="1" EnableCaching="true" CompletionSetCount="50" DelimiterCharacters=";,:" ShowOnlyCurrentWordInCompletionListItem="true"
                                CompletionListCssClass="autocomplete_completionListElement" UseContextKey="true" CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem"
                                OnClientItemSelected="onLevelSelected" OnClientItemOver="onLevelHover">
                                <Animations>
                                <OnShow>
                                    <Sequence>
                                        <%-- Make the completion list transparent and then show it --%>
                                        <OpacityAction Opacity="0" />
                                        <HideAction Visible="true" />
                            
                                        <%--Cache the original size of the completion list the first time
                                            the animation is played and then set it to zero --%>
                                        <ScriptAction Script="
                                            // Cache the size and setup the initial size
                                            var behavior = $find('AutoCompleteEx');
                                            if (!behavior._height) {
                                                var target = behavior.get_completionList();
                                                behavior._height = target.offsetHeight - 2;
                                                target.style.height = '0px';
                                            }" />
                            
                                        <%-- Expand from 0px to the appropriate size while fading in --%>
                                        <Parallel Duration=".4">
                                            <FadeIn />
                                            <Length PropertyKey="height" StartValue="0" EndValueScript="$find('AutoCompleteEx')._height" />
                                        </Parallel>
                                    </Sequence>
                                </OnShow>
                                <OnHide>
                                    <%-- Collapse down to 0px and fade out --%>
                                    <Parallel Duration=".4">
                                        <FadeOut />
                                        <Length PropertyKey="height" StartValueScript="$find('AutoCompleteEx')._height" EndValue="0" />
                                    </Parallel>
                                </OnHide>
                                </Animations>
                            </ajaxToolkit:AutoCompleteExtender>
                        </div>
                    </div>
                    <div class="divAlternate dv100" style="clear: both;">
                        <div class="divLeft divTextLeft">
                            <asp:Button ID="btnSearch" runat="server" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                            <asp:Button runat="server" ID="btnAddLevel" ClientIDMode="Static" OnClick="btnAddLevel_Click" Text="<%$ resources:LanguageResource,AddNew %>" />
                        </div>
                    </div>
                </fieldset>
                <fieldset>
                    <legend>View/Edit :</legend>
                    <div class="crb" style="margin: 10px;">
                        <asp:GridView ID="grdLevel" DataKeyNames="LevelID" OnRowCommand="grdLevel_RowCommand" OnPageIndexChanging="grdLevel_PageIndexChanging" ClientIDMode="Static" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Delete %>">
                                    <ItemTemplate>
                                        <asp:LinkButton class="fa fa-trash" ID="lnkActive" runat="server" ClientIDMode="Predictable" CommandName="DeleteLevel"
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Edit %>" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkgLevel" class="fa fa-edit" runat="server" ClientIDMode="Predictable" CommandName="EditLevel" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="LevelName" HeaderText="<%$ resources:LanguageResource,LevelName %>" />
                                <asp:BoundField DataField="Hierarchy" HeaderText="<%$ resources:LanguageResource,Hierarchy %>" />
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,IsActive %>">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkgIsActive" Enabled="false" runat="server" Checked='<%# Convert.ToBoolean(Eval("IsActive")) %>' />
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
                <div class="crb" style="max-height: 350px; overflow: auto">
                    <div runat="server" clientidmode="static">
                        <div class="divAlternate dv100" style="clear: both;">
                            <div class="divLeft divTextLeft">
                                <asp:Button ID="btnBackMod2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Back %>" OnClick="btnBackMod2_Click" />
                            </div>
                            <div class="divLeft dv94" style="margin-top: -5px">
                                <h3 id="LevelHeader" runat="server" clientidmode="static" class="modal-title" style="text-align: center">New Geo-Levels</h3>
                            </div>
                        </div>
                        <fieldset>
                            <legend>Level Details:</legend>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft">
                                    <asp:Literal ID="Literal4" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,LevelName %>" /><span class="errorText">*</span>:
                                </div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:TextBox ID="txtLevelName" runat="server" ClientIDMode="Static" MaxLength="50" Width="95%" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft"><asp:Literal ID="Literal5" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Hierarchy %>" /><span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:TextBox ID="txtHierarchy" runat="server" ClientIDMode="Static" MaxLength="200" Width="95%" CssClass="form-control"></asp:TextBox>
                                    <ajaxToolkit:FilteredTextBoxExtender ID="fteHierarchy" runat="server" ClientIDMode="Static" TargetControlID="txtHierarchy" FilterType="Numbers"></ajaxToolkit:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft"><asp:Literal ID="Literal6" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsActive %>" />:<span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:CheckBox ID="chkpIsActive" runat="server" ClientIDMode="Static"></asp:CheckBox>
                                </div>
                            </div>
                            <div id="dvLevelButtons" runat="server" class="divLeft" clientidmode="static">
                                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Save %>" OnClientClick="return validateSave()" OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
                            </div>
                        </fieldset>
                    </div>

                </div>
            </div>
        </asp:View>
    </asp:MultiView>
    <asp:HiddenField ID="hdnCurrentLevelID" ClientIDMode="Static" runat="server" Value="0" />
    <asp:HiddenField ID="hdnPageNo" runat="server" Value="0" />
    <script>
        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
            initDatepicker($('.datepicker'));
        }
        function clearOnChange() {
            if ($('#txtSearchGeoLevels').val().trim() != $('#hdnSearchLevelName').val()) {
                $('#hdnSearchGeoLevelsID').val('0');
                $('#hdnSearchLevelName').val('');
            }
        }
        function clearOnBlur() {
            $('#txtSearchGeoLevels').val($('#hdnSearchLevelName').val());
        }

        function onLevelHover(source, eventArgs) {
            $('#txtSearchGeoLevels').val(eventArgs.get_text());
        }
        function onLevelSelected(source, eventArgs) {
            $('#hdnSearchGeoLevelsID').val(eventArgs.get_value());
            $('#hdnSearchLevelName').val(eventArgs.get_text());
        }

        function validateSave() {
            if ($('#txtLevelName').val().trim() == '') {
                alert('Please enter Level Name');
                $('#txtLevelName').focus();
                return false;
            }
            if ($('#txtHierarchy').val().trim() == '') {
                alert('Please enter Hierarchy');
                $('#txtHierarchy').focus();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
