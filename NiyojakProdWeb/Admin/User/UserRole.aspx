<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserRole.aspx.cs" Inherits="NiyojakProdWeb.UserRole" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="divLeft">
        <niyojakProdControls:UserNavigator ID="ung" runat="server" ClientIDMode="Static" EnableLnkbRole="false" SetLnkbRoleCSSClass="active" />
    </div>
    <div class="divMain crb">
        <fieldset>
            <legend><asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Add/Edit %>" /></legend>
            <div class="divLeft pad10">
                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Save %>" OnClientClick="return validateSave();" OnClick="btnSave_Click" />
                <asp:Button ID="btnAdd" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Add %>" OnClick="btnAdd_Click" />
                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
                <asp:Button ID="btnBack" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Back %>" PostBackUrl="~/SearchUser" />
            </div>
            <div class="noPagingContainer">
                <asp:GridView ID="grdRoles" runat="server" ClientIDMode="Static" SkinID="grdNoPaging" DataKeyNames="UserRoleID" OnRowDataBound="grdRoles_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkgSelectAll" runat="server" onchange="SelectAll();" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkgSelect" runat="server" ClientIDMode="Predictable" Checked='<%#Convert.ToInt32(Eval("UserRoleID"))==0 %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Role %>" ItemStyle-Width="15%">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlRole" runat="server" ClientIDMode="Predictable" AppendDataBoundItems="true" onchange="getRolePages(this);"></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,AvailablePages %>" ItemStyle-Width="75%">
                            <ItemTemplate>
                                <asp:Label ID="lblPages" runat="server" ClientIDMode="Predictable" Text='<%#Eval("Pages") %>'></asp:Label>
                                <asp:HiddenField ID="hdnPages" runat="server" ClientIDMode="Predictable" Value='<%#Eval("Pages") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,IsActive %>">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkIsActive" runat="server" ClientIDMode="Predictable" Checked='<%#Convert.ToInt32(Eval("UserRoleID"))==0 || Convert.ToBoolean(Eval("IsActive")) %>' Enabled='<%#Convert.ToInt32(Eval("UserRoleID"))!=0 %>' />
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

        function SelectAll() {
            $('#grdRoles tr').each(function () {
                $('#chkgSelect_' + $(this).closest('tr')[0].rowIndex).prop('checked', $('#chkgSelectAll').is(':checked'));
            });
        }

        function validateSave() {
            var noChecked = true;
            var grdRoles = document.getElementById('grdRoles');
            for (curRow = 1; curRow < grdRoles.rows.length; curRow++) {
                var curRowNo = curRow - 1;

                if ($('#chkgSelect_' + curRowNo).is(':checked')) {
                    noChecked = false;
                    var curddlRole = $('#ddlRole_' + curRowNo);
                    if (curddlRole.val() == '0') {
                        alert('Please select Role');
                        curddlRole.focus();
                        return false;
                    }

                    for (cmpRow = 1; cmpRow < grdRoles.rows.length; cmpRow++) {
                        var cmpRowNo = cmpRow - 1;
                        var cmpddlRole = $('#ddlRole_' + cmpRowNo);
                        if (curRowNo != cmpRowNo && curddlRole.val() == cmpddlRole.val()) {
                            alert('Role already assigned\nActivate the same if Inactive');
                            curddlRole.focus();
                            return false;
                        }
                        if (curRowNo != cmpRowNo && ($('#chkIsActive_' + curRowNo).is(':checked') && $('#chkIsActive_' + cmpRowNo).is(':checked')) && ((curddlRole.find('option:selected').text() == "MyDataOnly" && cmpddlRole.find('option:selected').text() == "MyBranchDataOnly") || (curddlRole.find('option:selected').text() == "MyBranchDataOnly" && cmpddlRole.find('option:selected').text() == "MyDataOnly"))) {
                            alert('User Can be Active in either \n \"MyDataOnly\" or \"MyBranchDataOnly\" Role');
                            curddlRole.focus();
                            return false;
                        }
                    }
                }
            }
            if (noChecked) {
                alert('Please select records to save');
                return false;
            }
            return true;
        }

        function getRolePages(sender) {
            var lblPages = $('#' + sender.id.replace('ddlRole', 'lblPages'));
            var hdnPages = $('#' + sender.id.replace('ddlRole', 'hdnPages'));
            if ($(sender).val() == '0') {
                lblPages.text('');
                hdnPages.val('');
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "./Webservices/CommonService.asmx/GetRole",
                    data: JSON.stringify({ roleID: $(sender).val(), isActive: null }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success:
                         function (result) {
                             var data = JSON.parse(result.d);
                             if (data.length > 0) {
                                 lblPages.text(data[0].Pages);
                                 hdnPages.val(data[0].Pages);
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

    </script>
</asp:Content>
