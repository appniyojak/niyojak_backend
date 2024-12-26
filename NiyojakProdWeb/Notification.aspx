<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Notification.aspx.cs" Inherits="NiyojakProdWeb.Notification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function ToggleCheckBoxes(selectAllCheckbox) {
            var grid = document.getElementById('<%= grdGeoUnit.ClientID %>');
            var checkboxes = grid.getElementsByTagName('input');
            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].type === 'checkbox' && checkboxes[i].id !== selectAllCheckbox.id) {
                    checkboxes[i].checked = selectAllCheckbox.checked;
                }
            }
        }
</script>
    <div class="divMain">
    </div>

    <div class="divNormal dv100">

        <div class="div10 divLeft" style="margin-left: 15px">Mahanagar:</div>
        <div class="divLeft" style="width: 15%; margin-left: 15px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlMahaNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" OnSelectedIndexChanged="ddlMahaNagar_SelectedIndexChanged" AutoPostBack="true" Width="99%"></asp:DropDownList>
            </div>
        </div>
        <div class="div10 divLeft" style="margin-left: 15px">Vibhag:</div>
        <div class="divLeft" style="width: 15%; margin-left: 15px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlvibhag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%" OnSelectedIndexChanged="ddlvibhag_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
            </div>
        </div>
        <div class="div10 divLeft" style="margin-left: 15px">Bhaag/Jilha:</div>
        <div class="divLeft" style="width: 15%; margin-left: 15px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlSearchBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%" OnSelectedIndexChanged="ddlSearchBhaag_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
            </div>
        </div>
        <div class="div10 divLeft" style="margin-left: 15px">Nagar/Taaluka:</div>
        <div class="divLeft" style="width: 15%; margin-left: 15px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlSearchNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%" OnSelectedIndexChanged="ddlSearchNagar_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
            </div>
        </div>

    </div>

    <div class="divNormal dv100">

        <div class="div10 divLeft" style="margin-left: 63px">Vasti:</div>
        <div class="divLeft" style="width: 15%; margin-left: 15px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlVasti" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%" OnSelectedIndexChanged="ddlVasti_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
            </div>
        </div>
        <div class="div10 divLeft" style="margin-left: 15px">Mandal:</div>
        <div class="divLeft" style="width: 15%; margin-left: 15px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlSearchMandal" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%" OnSelectedIndexChanged="ddlSearchMandal_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
            </div>
        </div>
        <div class="div10 divLeft" style="margin-left: 15px">Gram:</div>
        <div class="divLeft" style="width: 15%; margin-left: 58px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlgram" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%" OnSelectedIndexChanged="ddlgram_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
            </div>
        </div>
        <div class="div10 divLeft" style="margin-left: 15px">Shaakhaa:</div>
        <div class="divLeft" style="width: 15%; margin-left: 48px">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlShaakhaa" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" OnSelectedIndexChanged="ddlShaakhaa_SelectedIndexChanged" Width="99%"></asp:DropDownList>
            </div>
        </div>


    </div>
    <div class="divNormal dv100">
        <div class="divLeft" style="margin-left: 10px">Dayitva Prakar:</div>
        <div class="divLeft" style="width: 15%">
            <div class="form-group has-feedback">
                <asp:DropDownList ID="ddlDaayitvaFor" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" CssClass="select2" EnableTheming="false" Width="99%"></asp:DropDownList>
            </div>
        </div>
    </div>
    <div class="divNormal dv100">
        <div id="dvDaayitvaButtons" runat="server" class="divRight" clientidmode="static">
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
            <asp:Button ID="btnSend" runat="server" Text="Send" OnClick="btnSend_Click" />
        </div>
    </div>

    <fieldset>
        <legend>
            <asp:Literal ID="Literal5" runat="server" ClientIDMode="Static" Text="View" />
            :</legend>
        <div class="crb" style="margin: 10px;">
            
                
                    <asp:GridView ID="grdGeoUnit" DataKeyNames="SwayamsevakID" OnRowCommand="grdGeoUnit_RowCommand"  OnPageIndexChanging="grdGeoUnit_PageIndexChanging" ClientIDMode="Static" runat="server" AllowPaging="True"  AutoGenerateColumns="False"  >
                        <Columns>
                            <asp:TemplateField HeaderText="Select" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkHeaderSelectAll" runat="server" OnCheckedChanged="chkHeaderSelectAll_CheckedChanged" AutoPostBack="true" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkItemSelect" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="srno" HeaderText="Sr. No" />
                            <asp:TemplateField HeaderText="Swayamsevak Name">
                                <HeaderTemplate>
                                    <asp:TextBox ID="txtSwayamsevakName" runat="server" CssClass="filterTextBox" placeholder="Filter by Name" AutoPostBack="true" OnTextChanged="FilterGridView" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblFullName" runat="server" Text='<%# Eval("FullName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mobile Number">
                                <HeaderTemplate>
                                    <asp:TextBox ID="txtMobileNumber" runat="server" CssClass="filterTextBox" placeholder="Filter by Mobile" AutoPostBack="true" OnTextChanged="FilterGridView" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblMobileNumber" runat="server" Text='<%# Eval("MobileNumber") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Email">
                                <HeaderTemplate>
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="filterTextBox" placeholder="Filter by Email" AutoPostBack="true" OnTextChanged="FilterGridView" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("Email") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="LevelName" HeaderText="LevelName" />
                            <asp:BoundField DataField="GeoUnitName" HeaderText="GeoUnitName" />
                            <asp:BoundField DataField="DaayitvaName" HeaderText="DaayitvaName" />
                        </Columns>
                    </asp:GridView>
                 
         

        </div>
    </fieldset>
    <asp:HiddenField ID="hdnPageNo" runat="server" Value="1" />
    <%-- <div class="divAlternate dv100" style="clear: both;">
                        <div class="divLeft dv50 divTextLeft">
                            <div class="form-group has-feedback">
                                <asp:RadioButtonList ID="rblLevel" RepeatColumns="6" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" Width="99%"></asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
    --%>
</asp:Content>
