<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StaticMaster.aspx.cs" Inherits="NiyojakProdWeb.StaticMaster" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <fieldset>
        <legend>Search</legend>
        <div class="divNormal">
            <div class="dv10 divLeft pad10">Entity Type:</div>
            <div class="dv15 divLeft divTextLeft">
                <asp:DropDownList ID="ddlSearchEntityType" runat="server" ClientIDMode="Static" AppendDataBoundItems="true"></asp:DropDownList>
            </div>
            <div class="dv10 divLeft pad10">Code:</div>
            <div class="dv15 divLeft divTextLeft">
                <asp:TextBox runat="server" ID="txtSearchCode" ClientIDMode="Static" />
            </div>
        </div>
        <div class="divLeft">
            <asp:Button Text="Search" runat="server" ID="btnSearch" ClientIDMode="Static" OnClientClick="return validateSearch();" OnClick="btnSearch_Click" />
            <asp:Button Text="Add New" runat="server" ID="btnAdd" ClientIDMode="Static" OnClick="btnAdd_Click" />
        </div>
    </fieldset>
    <fieldset>
        <legend>View/Edit</legend>
        <div class="noPagingContainer">
            <asp:GridView runat="server" ID="grdStaticMaster" ClientIDMode="Static" DataKeyNames="StaticID" OnRowDataBound="grdStaticMaster_RowDataBound" SkinID="grdNoPaging">
                <Columns>
                    <asp:TemplateField ItemStyle-Width="1%">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkgSelectAll" runat="server" onchange="SelectAll();" ClientIDMode="Static" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkgSelect" runat="server" ClientIDMode="Predictable" Checked='<%# Convert.ToInt32(Eval("StaticID"))==0 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Entity Type" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:DropDownList ID="ddlgEntityType"  runat="server" ClientIDMode="Predictable" AppendDataBoundItems="true"></asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Code" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:TextBox ID="txtgCode" runat="server"  Enabled='<%#Convert.ToBoolean(Eval("IsActive")) %>' ClientIDMode="Predictable" Text='<%# Eval("Code")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Code For Display" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="txtgCodeForDisplay"  Enabled='<%#Convert.ToBoolean(Eval("IsActive")) %>' ClientIDMode="Predictable" Text='<%#Eval("CodeForDisplay") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Description" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:TextBox runat="server" ID="txtgDescription"  Enabled='<%#Convert.ToBoolean(Eval("IsActive")) %>' ClientIDMode="Predictable" Text='<%#Eval("Description") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Is Active" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkgIsActive" runat="server" ClientIDMode="Predictable" Checked='<%#Convert.ToBoolean(Eval("IsActive")) %>' Enabled='<%#Convert.ToInt32(Eval("StaticID"))>0 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <div class="divLeft">
            <asp:Button Text="Save" runat="server" ID="btnSave" ClientIDMode="Static" OnClientClick="return validateSave();" OnClick="btnSave_Click" />
            <asp:Button Text="Cancel" runat="server" ID="btnCancel" ClientIDMode="Static" OnClick="btnCancel_Click" />
        </div>
    </fieldset>
    <script>
        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));
            initDatepicker($('.datepicker'));
        }
        function SelectAll() {
            $('#grdStaticMaster tr').each(function () {
                var chkgSelect = $('#chkgSelect_' + $(this).closest('tr')[0].rowIndex);
                if (!chkgSelect.is(':disabled'))
                    chkgSelect.prop('checked', $('#chkgSelectAll').is(':checked'));
            });
        }
        function validateSearch() {
            if ($('#ddlSearchEntityType').val() == '0' && $('#txtSearchCode').val() == '') {
                alert('Please Select Atleast one search Criteria');
                return false;
            }
            if ($('#ddlSearchEntityType').val() == '0') {
                alert('Please Select Entity Type');
                return false;
            }
            return true;
        }
        function validateSave() {
            var noChecked = true;
            var grdStaticMaster = document.getElementById('grdStaticMaster');

            for (curRow = 1; curRow < grdStaticMaster.rows.length; curRow++) {
                var curRowNo = curRow - 1;

                var curddlgEntityType = $('#ddlgEntityType_' + curRowNo);
                var curtxtgCode = $('#txtgCode_' + curRowNo);
                var curtxtgCodeForDisplay = $('#txtgCodeForDisplay_' + curRowNo);
                var curtxtgDescription = $('#txtgDescription_' + curRowNo);

                for (cmpRow = 1; cmpRow < grdStaticMaster.rows.length; cmpRow++) {

                    var cmpRowNo = cmpRow - 1;

                    var chkgSelect = $('#chkgSelect_' + cmpRowNo);

                    if (chkgSelect.is(':checked')) {
                        noChecked = false;

                        var cmpddlgEntityType = $('#ddlgEntityType_' + cmpRowNo);
                        var cmptxtgCode = $('#txtgCode_' + cmpRowNo);
                        var cmptxtgCodeForDisplay = $('#txtgCodeForDisplay_' + cmpRowNo);
                        var cmptxtgDescription = $('#txtgDescription_' + cmpRowNo);

                        if (curRow == 1) {
                            if (cmpddlgEntityType.val() == "0") {
                                alert("Please Select Entity Type");
                                cmpddlgEntityType.focus();
                                return false;
                            }
                            if (cmptxtgCode.val().trim() == "") {
                                alert("Please Enter Code");
                                cmptxtgCode.focus();
                                return false;
                            }
                            if (cmptxtgCodeForDisplay.val().trim() == "") {
                                alert("Please Enter Code For Display");
                                cmptxtgCodeForDisplay.focus();
                                return false;
                            }
                            if (cmptxtgDescription.val().trim() == "") {
                                alert("Please Enter Description");
                                cmptxtgDescription.focus();
                                return false;
                            }
                        }
                        if (curRow == cmpRow)
                            continue;
                        else if ((cmpddlgEntityType.val() == curddlgEntityType.val())
                            && cmptxtgCode.val().trim() == curtxtgCode.val().trim()) {
                            alert("Records Overlapping ");
                            return false;
                        }
                    }
                }
                if (noChecked) {
                    alert('Please select records to save');
                    return false;
                }
            }
            return true;
        }
    </script>
</asp:Content>
