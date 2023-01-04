<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Roles.aspx.cs" Inherits="NiyojakProdWeb.Roles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView ID="mvMain" runat="server" ActiveViewIndex="0">

        <asp:View ID="vwSearch" runat="server">
            <div class="divMain">
                <fieldset>
                    <legend>
                        <asp:Literal ID="Literal7" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" />:
                    </legend>
                    <div class="dv100 divNormal">
                        <div class="dv10 divLeft pad10">
                            <asp:Literal ID="Literal6" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Roles %>" />:
                        </div>
                        <div class="dv15 divLeft divTextLeft">
                            <asp:DropDownList ID="ddlRoles" runat="server" ClientIDMode="Static" Width="99%" AppendDataBoundItems="true"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="divLeft">
                        <asp:Button ID="btnSearch" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                    </div>
                </fieldset>
                <div class="crb">
                    <fieldset>
                        <legend>
                            <asp:Literal ID="Literal8" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,View/Edit %>" />:
                        </legend>
                        <div class="divLeft" style="max-height: 280px; overflow: auto">
                            <asp:Button ID="btnAdd" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AddRole %>" OnClick="btnAdd_Click" />
                        </div>
                        <asp:GridView ID="grdRoles" runat="server" ClientIDMode="Static" SkinID="grdNoPaging" OnRowDataBound="grdRoles_RowDataBound" OnRowCommand="grdRoles_RowCommand">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbEdit" runat="server" ClientIDMode="Predictable" Text="<%$ resources:LanguageResource,Edit %>" CommandName="EditRole" CommandArgument='<%#Eval("RoleID") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="RoleName" HeaderText="<%$ resources:LanguageResource,Role %>" />
                                <asp:BoundField DataField="Description" HeaderText="<%$ resources:LanguageResource,Description %>" />
                                <asp:BoundField DataField="Pages" HeaderText="<%$ resources:LanguageResource,AssignedPages %>" ItemStyle-Width="60%" />
                            </Columns>
                        </asp:GridView>
                    </fieldset>
                </div>
            </div>
        </asp:View>

        <asp:View ID="vwAdd" runat="server">
            <div class="divMain">
                <div class="dv100" style="display: inline-flex">
                    <fieldset style="width: 45%">
                        <legend>
                            <asp:Literal ID="Literal1" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Role %>" />
                            <asp:Literal ID="Literal2" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Details %>" />
                        </legend>
                        <div class="divNormal">
                            <div class="dv30 divLeft crb pad10">
                                <asp:Literal ID="Literal3" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Role %>" /><span class="errorText">*</span>:
                            </div>
                            <div class="divLeft divTextLeft" style="width: 50%">
                                <asp:TextBox ID="txtRoleName" runat="server" ClientIDMode="Static"></asp:TextBox>
                            </div>
                            <div class="dv30 divLeft crb pad10">
                                <asp:Literal ID="Literal4" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Description %>" />:
                            </div>
                            <div class="divLeft divTextLeft" style="width: 50%">
                                <asp:TextBox ID="txtDesc" runat="server" ClientIDMode="Static" TextMode="MultiLine" SkinID="MultiLine50"></asp:TextBox>
                            </div>
                            <div class="divLeft dv30">
                                <asp:CheckBox ID="chkIsActive" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsActive %>" EnableTheming="false" />
                            </div>
                        </div>
                    </fieldset>
                    <fieldset style="width: 45%; margin: 0 auto">
                        <legend>
                            <asp:Literal ID="Literal5" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AssignedPages %>" />
                        </legend>
                        <asp:TreeView ID="trvPages" runat="server" ClientIDMode="Static" BackColor="#999999" BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" Style="overflow: auto; max-height: 385px;" ShowCheckBoxes="All"></asp:TreeView>
                    </fieldset>
                </div>
                <div class="divLeft divMain">
                    <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Save %>" OnClientClick="return validateSave();" OnClick="btnSave_Click" />
                    <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
                    <asp:Button ID="btnBack" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Back %>" OnClick="btnBack_Click" />
                </div>
            </div>
        </asp:View>

    </asp:MultiView>

    <asp:HiddenField ID="hdnOrganizationID" runat="server" ClientIDMode="Static" Value="0" />
    <asp:HiddenField ID="hdnRoleID" runat="server" ClientIDMode="Static" Value="0" />

    <style>
        .trvPages_2, .trvPages_8, .trvPages_5, .trvPages_7, #trvPages a:hover, #trvPages a:focus {
            color: white;
            text-decoration: none;
            cursor: default;
        }
    </style>

    <script>

        function pageLoad() {
            //initBookmark();
            initSelect2($(".select2"));

            //$("[id*=trvPages] a").on("click", function () {
            //    return false;
            //});
            $('.trvPages_2 a').on("click", function () {
                return false;
            });

            $("[id*=trvPages] input[type=checkbox]").on("click", function () {
                var table = $(this).closest("table");
                if (table.next().length > 0 && table.next()[0].tagName == "DIV") {
                    //Is Parent CheckBox
                    var childDiv = table.next();
                    var isChecked = $(this).is(":checked");
                    $("input[type=checkbox]", childDiv).each(function () {
                        $(this).prop("checked", isChecked);
                    });
                } else {
                    //Is Child CheckBox
                    var parentDIV = $(this).closest("DIV");
                    $("input[type=checkbox]", parentDIV.prev()).attr("checked", $("input[type=checkbox]", parentDIV).length == $("input[type=checkbox]:checked", parentDIV).length);
                }
            });
        }

        function validateSave() {
            var ret = true;
            var txtRoleName = $('#txtRoleName');
            if (txtRoleName.val().trim() == '') {
                alert('Please enter Role Name');
                txtRoleName.focus();
                return false;
            }

            var PraantID = $('#hdnOrganizationID');
            if ($('#chkIsActive').is(':checked')) {
                $.ajax({
                    type: "POST",
                    url: "./Webservices/CommonService.asmx/GetRole",
                    data: JSON.stringify({ roleID: null, isActive: true }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success:
                        function (result) {
                            var data = JSON.parse(result.d);
                            for (var i = 0; i < data.length; i++) {
                                if (txtRoleName.val().trim().toLowerCase() == data[i].RoleName.toLowerCase() && $('#hdnRoleID').val() != data[i].RoleID) {
                                    ret = false;
                                    alert('Role Name already exists');
                                    txtRoleName.focus();
                                    return false;
                                }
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
            return ret;
        }

    </script>
</asp:Content>
