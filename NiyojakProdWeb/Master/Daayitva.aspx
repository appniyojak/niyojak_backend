<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Daayitva.aspx.cs" Inherits="NiyojakProdWeb.Daayitva" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView ID="mtlMainView" runat="server">
        <asp:View ID="SearchView" runat="server">
            <div class="divMain">
                <fieldset>
                    <legend>
                        <asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" />
                        <asp:Literal ID="Literal2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Daayitva %>" />
                    </legend>
                    <div class="divNormal dv100">
                        <div class="div10 divLeft pad10"> <asp:Literal ID="Literal3" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Daayitva %>" /> :</div>
                        <div class="divLeft dv30 divTextLeft">
                            <div class="form-group has-feedback">
                                <asp:TextBox ID="txtSearchDaayitvaName" runat="server" ClientIDMode="Static" placeholder="Type Item Name to Search"></asp:TextBox>
                            </div>
                        </div>
                        <div class="div10 divLeft pad10"> <asp:Literal ID="Literal4" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,DaayitvaFor %>" /> :</div>
                        <div class="divLeft dv30 divTextLeft">
                            <div class="form-group has-feedback">
                                <asp:DropDownList ID="ddlSearchDaayitvaFor" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="divAlternate dv100" style="clear: both;">
                        <div class="divLeft divTextLeft">
                            <asp:Button ID="btnSearch" runat="server" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                            <asp:Button runat="server" ID="btnAddDaayitva" ClientIDMode="Static" OnClick="btnAddDaayitva_Click" Text="<%$ resources:LanguageResource,AddNew %>" />
                        </div>
                    </div>
                </fieldset>
                <fieldset>
                    <legend><asp:Literal ID="Literal5" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,View/Edit %>" /> :</legend>
                    <div class="crb" style="margin: 10px;">
                        <asp:GridView ID="grdDaayitva" DataKeyNames="DaayitvaID" OnRowCommand="grdDaayitva_RowCommand" OnPageIndexChanging="grdDaayitva_PageIndexChanging" ClientIDMode="Static" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Delete %>">
                                    <ItemTemplate>
                                        <asp:LinkButton class="fa fa-trash" ID="lnkActive" runat="server" ClientIDMode="Predictable" CommandName="DeleteDaayitva"
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Edit %>" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkgItem" class="fa fa-edit" runat="server" ClientIDMode="Predictable" CommandName="EditDaayitva" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DaayitvaName" HeaderText="<%$ resources:LanguageResource,DaayitvaName %>" />
                                <asp:BoundField DataField="CodeForDisplay" HeaderText="<%$ resources:LanguageResource,DaayitvaFor %>" />
                                <asp:TemplateField HeaderText="<%$ resources:LanguageResource,DaayitvaFor %>">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkgIsPravaasiDaayitva" Enabled="false" runat="server" Checked='<%# Convert.ToBoolean(Eval("IsPravaasiDaayitva")) %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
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
                <div class="crb" style="max-height: 500px; overflow: auto">
                    <div runat="server" clientidmode="static">
                        <div class="divAlternate dv100" style="clear: both;">
                            <div class="divLeft divTextLeft">
                                <asp:Button ID="btnBackMod2" runat="server" ClientIDMode="Static" Text="Back" OnClick="btnBackMod2_Click" />
                            </div>
                            <div class="divLeft dv94" style="margin-top: -5px">
                                <h3 id="DaayitvaHeader" runat="server" clientidmode="static" class="modal-title" style="text-align: center">New Daayitva</h3>
                            </div>
                        </div>
                        <fieldset>
                            <legend> <asp:Literal ID="Literal10" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Daayitva %>" /> 
                        <asp:Literal ID="Literal11" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Details %>" /></legend>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft"> <asp:Literal ID="Literal6" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,DaayitvaName %>" /> <span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:TextBox ID="txtDaayitvaName" runat="server" ClientIDMode="Static" MaxLength="50" Width="95%" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft"> <asp:Literal ID="Literal7" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,DaayitvaFor %>" /> <span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:DropDownList ID="ddlDaayitvaFor" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft"> <asp:Literal ID="Literal8" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsPravaasiDaayitva %>" /> :</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:CheckBox ID="chkpIsPravaasiDaayitva" runat="server" ClientIDMode="Static"></asp:CheckBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv10 pad10 divLeft"> <asp:Literal ID="Literal9" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsActive %>" />:<span class="errorText">*</span>:</div>
                                <div class="divTextLeft divLeft dv20">
                                    <asp:CheckBox ID="chkpIsActive" runat="server" ClientIDMode="Static"></asp:CheckBox>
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
    <asp:HiddenField ID="hdnCurrentDaayitvaID" ClientIDMode="Static" runat="server" Value="0" />
    <asp:HiddenField ID="hdnPageNo" runat="server" Value="0" />
    <script>
        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
            initDatepicker($('.datepicker'));
        }

        function validateSave() {
            if ($('#txtDaayitvaName').val().trim() == '') {
                alert('Please enter Daayitva Name');
                $('#txtDaayitvaName').focus();
                return false;
            }
            if ($('#ddlDaayitvaFor').val() == '0') {
                alert('Please select Daayitva For');
                $('#ddlDaayitvaFor').focus();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
