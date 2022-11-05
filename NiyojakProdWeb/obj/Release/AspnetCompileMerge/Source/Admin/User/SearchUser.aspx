<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SearchUser.aspx.cs" Inherits="NiyojakProdWeb.SearchUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="divMain">
        <fieldset>
            <legend>Search</legend>
            <div class="divNormal dv100" style="display: inline-flex">
                <div class="div10 divLeft">Search User:</div>
                <div class="text-center" style="width: 40%">
                    <div class="form-group has-feedback">
                        <asp:TextBox ID="txtSearchUsers" runat="server" ClientIDMode="Static" placeholder="Search Users by First Name/Last Name/Username" onchange="clearOnChange();" onblur="clearOnBlur();"></asp:TextBox>
                        <i class="fa fa-search" style="font-size: 20px; position: absolute; top: 4px; left: 7px"></i>
                    </div>
                    <ajaxToolkit:AutoCompleteExtender runat="server" BehaviorID="AutoCompleteEx" ID="aceUsers" TargetControlID="txtSearchUsers" ClientIDMode="Static" ServicePath="~/Webservices/AutoComplete.asmx" ServiceMethod="GetUsers"
                        MinimumPrefixLength="2" CompletionInterval="1" EnableCaching="true" CompletionSetCount="50" DelimiterCharacters=";,:" ShowOnlyCurrentWordInCompletionListItem="true"
                        CompletionListCssClass="autocomplete_completionListElement" CompletionListItemCssClass="autocomplete_listItem" CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem"
                        OnClientItemSelected="onGuestSelected" OnClientItemOver="onGuestHover">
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
                <div class="divLeft dv10 pad10">Is Locked:</div>
                <div class="divLeft dv15 divTextLeft">
                    <asp:DropDownList ID="ddlIsLocked" runat="server" ClientIDMode="Static">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="divLeft dv10 pad10">Is Active:</div>
                <div class="divLeft dv15 divTextLeft">
                    <asp:DropDownList ID="ddlIsActive" runat="server" ClientIDMode="Static">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="divLeft div10">
                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" OnClientClick="return validateSearch();" />
            </div>
        </fieldset>


        <fieldset>
            <legend>View/Edit :</legend>
            <div class="divLeft divTextLeft" style="margin: 10px;">
                <asp:Button runat="server" ID="btnAddUser" ClientIDMode="Static" OnClick="btnAddUser_Click" Text="Add User" />
                <asp:Button runat="server" ID="btnCancel" ClientIDMode="Static" Text="Cancel" OnClick="btnCancel_Click" />
            </div>
            <div class="crb" style="margin: 10px;">
                <asp:GridView ID="grdUser" ClientIDMode="Static" DataKeyNames="UserID" OnRowCommand="grdUser_RowCommand" OnPageIndexChanging="grdUser_PageIndexChanging" runat="server" OnRowDataBound="grdUser_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" ClientIDMode="Predictable" CommandName="EditUser" Text="Edit" Style="color: navy"></asp:LinkButton>
                            </ItemTemplate>

                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkResetPassword" runat="server" ClientIDMode="Predictable" CommandName="ResetPassword" Text="ResetPassword" Style="color: navy"
                                    OnClientClick="return confirm('Are You Sure You Want To Reset Password?');"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FullNameWithUserName" HeaderText="Name" />
                        <%--<asp:BoundField DataField="MobileNumber" HeaderText="Mobile" />--%>
                        <%--<asp:BoundField DataField="Email" HeaderText="Email" />--%>
                        <asp:TemplateField HeaderText="Is Locked">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkIsLocked" runat="server" ClientIDMode="Predictable" Enabled="false" />
                                <asp:HiddenField runat="server" ID="hdnIsLocked" Value='<%#Eval("IsLocked")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Is Active">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkIsAct" runat="server" ClientIDMode="Predictable" Enabled="false" />
                                <asp:HiddenField runat="server" ID="hdnIsAct" Value='<%#Eval("IsActive")%>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--                        <asp:CheckBoxField DataField="IsLocked" HeaderText="Is Locked" />
                        <asp:CheckBoxField DataField="IsActive" HeaderText="Is Active" />--%>
                    </Columns>
                </asp:GridView>
            </div>
        </fieldset>
    </div>

    <asp:HiddenField runat="server" ID="hdnPageNo" Value="-1" />
    <asp:HiddenField runat="server" ID="hdnUserID" ClientIDMode="Static" Value="0" />
    <asp:HiddenField runat="server" ID="hdnUserName" ClientIDMode="Static" Value="" />
    <asp:HiddenField runat="server" ID="hdnSelectedUserID" ClientIDMode="Static" Value="0" />

    <script>

        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
        }

        function onGuestHover(source, eventArgs) {
            $('#txtSearchUsers').val(eventArgs.get_text());
        }

        function onGuestSelected(source, eventArgs) {
            $('#hdnUserID').val(eventArgs.get_value());
            $('#hdnUserName').val(eventArgs.get_text());
        }

        function clearOnChange() {
            if ($('#txtSearchUsers').val().trim() != $('#hdnUserName').val()) {
                $('#hdnUserID').val('0');
                $('#hdnUserName').val('');
            }
        }

        function clearOnBlur() {
            $('#txtSearchUsers').val($('#hdnUserName').val());
        }

        function validateSearch() {
            if ($('#hdnUserID').val() == '0' && $('#ddlDepartment').val() == '0' && $('#ddlBranch').val() == '0' && $('#ddlManager').val() == '0' && $('#ddlIsLocked').val() == '-1' && $('#ddlIsActive').val() == "-1") {
                alert("Please atleast one search criteria");
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
