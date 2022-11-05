<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserManager.aspx.cs" Inherits="NiyojakProdWeb.UserManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../../Javascript/CommonFunctions.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="divLeft">
        <niyojakProdControls:UserNavigator ID="ung" runat="server" EnableLnkbManager="false" SetLnkbManagerCSSClass="active" />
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
                <asp:GridView ID="grdManagers" runat="server" ClientIDMode="Static" SkinID="grdNoPaging" DataKeyNames="UserManagerID" OnRowDataBound="grdManagers_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkgSelectAll" runat="server" onchange="SelectAll();" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkgSelect" runat="server" ClientIDMode="Predictable" Checked='<%#Convert.ToInt32(Eval("UserManagerID"))==0 %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Manager %>" ItemStyle-Width="35%">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlManager" runat="server" ClientIDMode="Predictable" AppendDataBoundItems="true"></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,DateFrom %>" ItemStyle-Width="10%">
                            <ItemTemplate>
                                <asp:TextBox ID="txtFromDate" runat="server" ClientIDMode="Predictable" SkinID="datepicker" Text='<%#Eval("FromDate")==DBNull.Value?"":Convert.ToDateTime(Eval("FromDate")).ToShortDateString() %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,DateTo %>" ItemStyle-Width="10%">
                            <ItemTemplate>
                                <asp:TextBox ID="txtToDate" runat="server" ClientIDMode="Predictable" SkinID="datepicker" Text='<%#Eval("ToDate")==DBNull.Value?"":Convert.ToDateTime(Eval("ToDate")).ToShortDateString() %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Comment %>">
                            <ItemTemplate>
                                <asp:TextBox ID="txtComment" runat="server" ClientIDMode="Predictable" SkinID="MultiLine50" TextMode="MultiLine" Text='<%#Eval("Comment") %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="<%$ resources:LanguageResource,IsActive %>" ItemStyle-Width="10%">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkIsActive" runat="server" ClientIDMode="Predictable" Checked='<%#Convert.ToInt32(Eval("UserManagerID"))==0 || Convert.ToBoolean(Eval("IsActive")) %>' Enabled='<%#Convert.ToInt32(Eval("UserManagerID"))!=0 %>' />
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
            initDatepicker($('.datepicker'));
            initSelect2($(".select2"));            
        }

        function SelectAll() {
            $('#grdManagers tr').each(function () {
                $('#chkgSelect_' + $(this).closest('tr')[0].rowIndex).prop('checked', $('#chkgSelectAll').is(':checked'));
            });
        }

        function validateSave() {
            var dates = [];
            var maxDate;
            var noChecked = true;
            var checkedCnt = 0;
            var grdManagers = document.getElementById('grdManagers');
            for (curRow = 1; curRow < grdManagers.rows.length; curRow++) {
                var curRowNo = curRow - 1;
                var curtxtFromDate = $('#txtFromDate_' + curRowNo);
                var FromDate = curtxtFromDate.val().trim();
                var dd = parseInt(FromDate.substring(0, 2), 10);
                var mm = parseInt(FromDate.substring(3, 5), 10) - 1;
                var yyyy = parseInt(FromDate.substring(6, 10), 10);
                var curValidFrom = new Date(yyyy, mm, dd);
                if (checkedCnt == 0 && FromDate != '')
                    dates.push(curValidFrom);

                if ($('#chkgSelect_' + curRowNo).is(':checked')) {
                    noChecked = false;
                    checkedCnt++;
                    var ddlManager = $('#ddlManager_' + curRowNo);
                    if (ddlManager.val() == '0') {
                        alert('Please select Manager');
                        ddlManager.focus();
                        return false;
                    }
                    var curtxtToDate = $('#txtToDate_' + curRowNo);

                    if (curtxtFromDate.val().trim() == '' || !IsValidDate(curtxtFromDate.val().trim())) {
                        alert('Please enter Valid From Date (dd/MM/yyyy)');
                        curtxtFromDate.focus();
                        return false;
                    }

                    if (checkedCnt > 1) {
                        if ((curtxtToDate.val().trim() == '' || !IsValidDate(curtxtToDate.val().trim())) && (curValidFrom.getTime() != maxDate.getTime() || dates.filter(function (x) { return x.getTime() == maxDate.getTime() }).length > 1)) {
                            alert('Please enter Valid To Date (dd/MM/yyyy)');
                            curtxtToDate.focus();
                            return false;
                        }

                        var ToDate = curtxtToDate.val().trim();
                        var dd = parseInt(ToDate.substring(0, 2), 10);
                        var mm = parseInt(ToDate.substring(3, 5), 10) - 1;
                        var yyyy = parseInt(ToDate.substring(6, 10), 10);
                        var curValidTo = new Date(yyyy, mm, dd);

                        if (curValidFrom > curValidTo) {
                            alert('To date should be after From date');
                            curtxtToDate.focus();
                            return false;
                        }
                    }

                    if ($('#chkIsActive_' + curRowNo).is(':checked')) {
                        for (cmpRow = 1; cmpRow < grdManagers.rows.length; cmpRow++) {
                            var cmpRowNo = cmpRow - 1;
                            if (curRowNo != cmpRowNo && $('#chkIsActive_' + cmpRowNo).is(':checked')) {
                                var cmptxtFromDate = $('#txtFromDate_' + cmpRowNo);
                                var cmptxtToDate = $('#txtToDate_' + cmpRowNo);

                                var FromDate = cmptxtFromDate.val().trim();
                                var dd = parseInt(FromDate.substring(0, 2), 10);
                                var mm = parseInt(FromDate.substring(3, 5), 10) - 1;
                                var yyyy = parseInt(FromDate.substring(6, 10), 10);
                                var cmpValidFrom = new Date(yyyy, mm, dd);
                                if (checkedCnt == 1 && curRow < cmpRow && FromDate != '')
                                    dates.push(cmpValidFrom);

                                if (cmptxtToDate.val().trim() != '') {
                                    var ToDate = cmptxtToDate.val().trim();
                                    var dd = parseInt(ToDate.substring(0, 2), 10);
                                    var mm = parseInt(ToDate.substring(3, 5), 10) - 1;
                                    var yyyy = parseInt(ToDate.substring(6, 10), 10);
                                    var cmpValidTo = new Date(yyyy, mm, dd);

                                    if ((curValidFrom >= cmpValidFrom && curValidFrom <= cmpValidTo)
                                        || (curValidTo >= cmpValidFrom && curValidTo <= cmpValidTo)
                                        || (curValidFrom <= cmpValidFrom && curValidTo >= cmpValidTo)) {
                                        alert('Dates Overlapping');
                                        curtxtFromDate.focus();
                                        return false;
                                    }
                                }
                            }
                        }
                        if (checkedCnt == 1) {
                            maxDate = new Date(Math.max.apply(null, dates));
                            if ((curtxtToDate.val().trim() == '' || !IsValidDate(curtxtToDate.val().trim())) && (maxDate.getTime() != curValidFrom.getTime() || dates.filter(function (x) { return x.getTime() == maxDate.getTime() }).length > 1)) {
                                alert('Please enter Valid To Date (dd/MM/yyyy)');
                                curtxtToDate.focus();
                                return false;
                            }
                            var ToDate = curtxtToDate.val().trim();
                            var dd = parseInt(ToDate.substring(0, 2), 10);
                            var mm = parseInt(ToDate.substring(3, 5), 10) - 1;
                            var yyyy = parseInt(ToDate.substring(6, 10), 10);
                            var curValidTo = new Date(yyyy, mm, dd);

                            if (curValidFrom > curValidTo) {
                                alert('To date should be after From date');
                                curtxtToDate.focus();
                                return false;
                            }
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

    </script>
</asp:Content>
