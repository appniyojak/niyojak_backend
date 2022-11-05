<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserPage.aspx.cs" Inherits="NiyojakProdWeb.UserPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="divLeft">
        <niyojakProdControls:UserNavigator ID="ung" runat="server" ClientIDMode="Static" EnableLnkbPage="false" SetLnkbPageCSSClass="active" />
    </div>
    <div class="divMain crb">
        <fieldset>
            <legend><asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" /></legend>
            <div class="divNormal dv100">
                <div class="dv10 divLeft pad10"><asp:Literal ID="Literal3" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Module %>" />:</div>
                <div class="dv15 divLeft divTextLeft">
                    <asp:DropDownList ID="ddlModule" runat="server" ClientIDMode="Static" AppendDataBoundItems="true"></asp:DropDownList>
                </div>
                <div class="divLeft">
                    <asp:Button ID="btnSearch" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnBack" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Back %>" PostBackUrl="~/SearchUser" />
                </div>
            </div>
        </fieldset>
        <fieldset>
            <legend><asp:Literal ID="Literal2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Add/Edit %>" /></legend>
            <div class="divLeft pad10">
                <%-- <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="Save" OnClientClick="return validateSave();" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="Cancel" OnClick="btnCancel_Click" />--%>
            </div>
            <div class="noPagingContainer" style="max-height: 250px">
                <asp:GridView ID="grdPages" runat="server" ClientIDMode="Static" SkinID="grdNoPaging" DataKeyNames="UserPageID">
                    <Columns>
                        <%--<asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkgSelectAll" runat="server" onclick="SelectAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkgSelect" runat="server" ClientIDMode="Predictable" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:BoundField DataField="ModuleName" HeaderText="<%$ resources:LanguageResource,Module %>" />
                        <asp:BoundField DataField="PageNameWithURL" HeaderText="<%$ resources:LanguageResource,Page %>" />
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,ViewEnabled %>">
                           <%-- <HeaderTemplate>
                                <asp:CheckBox ID="chkViewAll" runat="server" Text="View Enabled" onclick="SelectAll(this);" EnableTheming="false" />
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkView" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("ViewEnabled")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  HeaderText="<%$ resources:LanguageResource,AddEnabled %>">
                            <%--<HeaderTemplate>
                                <asp:CheckBox ID="chkAddAll" runat="server" Text="Add Enabled" onclick="SelectAll(this);" EnableTheming="false" />
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkAdd" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("AddEnabled")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,EditEnabled %>">
                            <%--<HeaderTemplate>
                                <asp:CheckBox ID="chkEditAll" runat="server" Text="Edit Enabled" onclick="SelectAll(this);" EnableTheming="false" />
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkEdit" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("EditEnabled")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,PrintEnabled %>">
                           <%-- <HeaderTemplate>
                                <asp:CheckBox ID="chkPrintAll" runat="server" Text="Print Enabled" onclick="SelectAll(this);" EnableTheming="false" />
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkPrint" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("PrintEnabled")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,ExportEnabled %>">
                           <%-- <HeaderTemplate >
                                <asp:CheckBox ID="chkExportAll" runat="server" Text="Export Enabled" onclick="SelectAll(this);" EnableTheming="false" />
                            </HeaderTemplate>--%>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkExport" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("ExportEnabled")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="<%$ resources:LanguageResource,IsBookmarked %>">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkIsBookmarked" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("IsBookmarked")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,IsActive %>">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkIsActive" runat="server" ClientIDMode="Predictable" Enabled="false" Checked='<%#Convert.ToBoolean(Eval("IsActive")) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </fieldset>
    </div>

    <asp:HiddenField ID="hdnIsActiveUser" runat="server" ClientIDMode="Static" Value="0" />
    <asp:HiddenField ID="hdnUserID" runat="server" ClientIDMode="Static" Value="0" />

    <script>

        function pageLoad() {
            initSelect2($(".select2"));
        }

        function SelectAll(sender) {
            $('#grdPages tr').each(function () {
                $('#' + sender.id.replace('All', '') + '_' + $(this).closest('tr')[0].rowIndex).prop('checked', $(sender).is(':checked'));
            });
        }

        function validateSave() {
            var noChecked = true;
            $('#grdPages tr').each(function () {
                if ($('#chkgSelect_' + $(this).closest('tr')[0].rowIndex).is(':checked')) {
                    noChecked = false;
                    return false;
                }
            });
            if (noChecked)
                alert('Please select records to save');
            return !noChecked;
        }

    </script>
</asp:Content>
