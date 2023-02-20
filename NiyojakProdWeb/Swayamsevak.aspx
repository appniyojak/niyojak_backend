<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Swayamsevak.aspx.cs" Inherits="NiyojakProdWeb.Swayamsevak" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:MultiView ID="mltView" runat="server" ActiveViewIndex="0">
        <asp:View ID="vwSearch" runat="server">
            <div class="divMain">
                <fieldset>
                    <legend>Search</legend>
                    <div class="dv100 divNormal">
                        <div class="dv40 divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="ltlName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Name %>" />
                                <span style="font-weight: 700;">/</span>
                                <asp:Label ID="ltlMobile" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,MobileNumber %>" />:
                            </div>
                            <asp:TextBox ID="txtSearchName" runat="server" ClientIDMode="Static" placeholder="Type Name or Mobile no. to Search" style="width:70%;"></asp:TextBox>
                        </div>
                    </div>
                    <asp:UpdatePanel ID="updPanel1" runat="server" ChildrenAsTriggers="true">
                        <Triggers>
                            <asp:PostBackTrigger ControlID="ddlBhaag" />
                            <asp:PostBackTrigger ControlID="ddlNagar" />
                            <asp:PostBackTrigger ControlID="ddlMandal" />
                            <asp:PostBackTrigger ControlID="btnSearch" />
                            <asp:PostBackTrigger ControlID="btnNew" />
                        </Triggers>
                        <ContentTemplate>
                            <div class="dv100 subTitle">
                                <asp:Label ID="ltlTitle" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,NiwasSthan %>"></asp:Label>
                            </div>
                            <div class="dv100 divNormal">
                                <div class="dv25 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="ltlBhaag" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Bhaag/Jilha %>" />:
                                    </div>
                                    <asp:DropDownList ID="ddlBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlBhaag_SelectedIndexChanged" AutoPostBack="true" style="width:65%;"></asp:DropDownList>
                                </div>
                                <div id="divNagar">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlNagar" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Nagar/Taluka %>" />:
                                        </div>
                                        <asp:DropDownList ID="ddlNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNagar_SelectedIndexChanged" AutoPostBack="true" style="width:60%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divVasti">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlVasti" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Vasti %>" />:
                                        </div>
                                        <asp:DropDownList ID="ddlVasti" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divMandal">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlMandal" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Mandal %>" />:
                                        </div>
                                        <asp:DropDownList ID="ddlMandal" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divGraam">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlGraam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Graam %>" />:
                                        </div>
                                        <asp:DropDownList ID="ddlGraam" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="divLeft pad5">
                                <asp:Button ID="btnSearch" runat="server" ClientIDMode="Static" CssClass="defaultBtn" Text="<%$ resources:LanguageResource,Search %>" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnNew" runat="server" ClientIDMode="Static" CssClass="addNewBtn" Text="<%$ resources:LanguageResource,AddSwayamsevak %>" OnClick="btnNew_Click" />
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
                <fieldset>
                    <legend>View / Edit</legend>
                    <asp:GridView ID="grdSwayamsevak" DataKeyNames="SwayamsevakID" OnRowCommand="grdSwayamsevak_RowCommand" ClientIDMode="Static" runat="server">
                        <Columns>
                            <%--<asp:TemplateField HeaderText="<%$ resources:LanguageResource,Delete %>">
                                    <ItemTemplate>
                                        <asp:LinkButton class="fa fa-trash" ID="lnkActive" runat="server" ClientIDMode="Predictable" CommandName="DeleteSwayamsevak"
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="<%$ resources:LanguageResource,Edit %>" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" class="fa fa-edit" runat="server" ClientIDMode="Predictable" CommandName="EditSwayamsevak" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SwayamsevakID" Visible="false" />
                            <asp:BoundField DataField="FullName" HeaderText="<%$ resources:LanguageResource,FullName %>" />
                            <asp:BoundField DataField="MobileNumber" HeaderText="<%$ resources:LanguageResource,MobileNumber %>" />
                            <asp:BoundField DataField="Email" HeaderText="<%$ resources:LanguageResource,EmailId %>" />
                        </Columns>
                    </asp:GridView>
                </fieldset>
            </div>
        </asp:View>
        <asp:View ID="vwNewEdit" runat="server">
            <div class="divMain">
                <div class="divAlternate dv100" style="clear: both;">
                    <div class="divLeft divTextLeft">
                        <i class="fa fa-arrow-left backBtn" aria-hidden="true"></i>
                        <asp:Button ID="btnBack" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Back %>" CssClass="backBtn" OnClick="btnBack_Click" />
                    </div>
                    <div class="divLeft dv100" style="margin-top: -5px">
                        <h3 id="formTitle" runat="server" clientidmode="static" class="modal-title" style="text-align: center"></h3>
                    </div>
                </div>
                <fieldset>
                    <legend>Basic Info</legend>                            
                    <asp:UpdatePanel ID="updPanel2" runat="server" ChildrenAsTriggers="true">
                        <Triggers>
                            <asp:PostBackTrigger ControlID="ddlNiwasBhaag" />
                            <asp:PostBackTrigger ControlID="ddlNiwasNagar" />
                            <asp:PostBackTrigger ControlID="ddlNiwasMandal" />
                            <asp:PostBackTrigger ControlID="ddlShakhaBhaag" />
                            <asp:PostBackTrigger ControlID="ddlShakhaNagar" />
                            <asp:PostBackTrigger ControlID="ddlShakhaMandal" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaFor" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaLevel" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaBhaag" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaNagar" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaVasti" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaGraam" />
                            <asp:PostBackTrigger ControlID="ddlDaayitvaMandal" />
                        </Triggers>
                        <ContentTemplate>
                            <div class="divNormal dv100">
                                <div class="dv50 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="ltlFullName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,FullName %>" /><span class="errorText">*</span>:
                                    </div>
                                    <asp:TextBox ID="txtFullName" runat="server" ClientIDMode="Static" style="width:85%;"></asp:TextBox>
                                </div>
                                <div class="dv20 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="ltlMobileNo" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,MobileNumber %>"></asp:Label><span class="errorText">*</span>:
                                    </div>
                                    <asp:TextBox ID="txtMobileNo" runat="server" ClientIDMode="Static" style="width: 60%;"></asp:TextBox>
                                </div>
                                <div class="dv30 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="ltlEmailId" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,EmailId %>"></asp:Label><span class="errorText">*</span>:
                                    </div>
                                    <asp:TextBox ID="txtEmailId" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="ltlNiwas" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,NiwasSthan %>"></asp:Label>
                                </div>
                                <div class="dv25 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="ltlNiwasBhaag" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Bhaag/Jilha %>" /><span class="errorText">*</span>:
                                    </div>
                                    <asp:DropDownList ID="ddlNiwasBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNiwasBhaag_SelectedIndexChanged" AutoPostBack="true" style="width:65%;"></asp:DropDownList>
                                </div>
                                <div id="divNiwasNagar">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlNiwasNagar" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Nagar/Taluka %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlNiwasNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNiwasNagar_SelectedIndexChanged" AutoPostBack="true" style="width:60%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divNiwasVasti">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlNiwasVasti" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Vasti %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlNiwasVasti" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNiwasVasti_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divNiwasMandal">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlNiwasMandal" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Mandal %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlNiwasMandal" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNiwasMandal_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divNiwasGraam">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlNiwasGraam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Graam %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlNiwasGraam" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlNiwasGraam_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="ltlShakha" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,LinkedShaakhaa %>"></asp:Label>
                                </div>
                                <div class="dv25 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="ltlShakhaBhaag" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Bhaag/Jilha %>" /><span class="errorText">*</span>:
                                    </div>
                                    <asp:DropDownList ID="ddlShakhaBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlShakhaBhaag_SelectedIndexChanged" AutoPostBack="true" style="width:65%;"></asp:DropDownList>
                                </div>
                                <div id="divShakhaNagar">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlShakhaNagar" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Nagar/Taluka %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlShakhaNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlShakhaNagar_SelectedIndexChanged" AutoPostBack="true" style="width:60%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divShakhaVasti">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlShakhaVasti" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Vasti %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlShakhaVasti" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlShakhaVasti_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divShakhaMandal">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlShakhaMandal" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Mandal %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlShakhaMandal" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlShakhaMandal_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divShakhaGraam">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlShakhaGraam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Graam %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlShakhaGraam" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlShakhaGraam_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                                <div id="divShakhaName">
                                    <div class="dv30 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlShakhaName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,ShaakhaaName %>" /><span class="errorText">*</span>:
                                        </div>
                                        <asp:DropDownList ID="ddlShakhaName" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 divLeft divTextLeft pad5">
                                    <asp:CheckBox ID="chkCanUseApp" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,CanUseApp %>" />
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 subTitle">
                                    <asp:Label ID="ltlDaayitva" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Daayitva %>"></asp:Label>
                                </div>
                                <div class="divNormal dv100">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlDaayitvaFor" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,DaayitvaFor %>" />:
                                        </div>
                                        <asp:DropDownList ID="ddlDaayitvaFor" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaFor_SelectedIndexChanged" AutoPostBack="true" style="width:65%;"></asp:DropDownList>
                                    </div>
                                    <div id="divGatividhi">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlGatividhi" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Gatividhi %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlGatividhi" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divAayaam">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlAayaam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Aayaam %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlAayaam" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaLevel">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaLevel" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Geo-Levels %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaLevel" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaLevel_SelectedIndexChanged" AutoPostBack="true" style="width:70%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaBhaag">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaBhaag" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Bhaag/Jilha %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaBhaag" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaBhaag_SelectedIndexChanged" AutoPostBack="true" style="width:65%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaNagar">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaNagar" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Nagar/Taluka %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaNagar" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaNagar_SelectedIndexChanged" AutoPostBack="true" style="width:60%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaVasti">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaVasti" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Vasti %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaVasti" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaVasti_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaMandal">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaMandal" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Mandal %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaMandal" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaMandal_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaGraam">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaGraam" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Graam %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaGraam" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlDaayitvaGraam_SelectedIndexChanged" AutoPostBack="true" style="width:75%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaLevelName">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaLevelName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,LevelName %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaLevelName" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:65%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divDaayitvaName">
                                        <div class="dv30 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDaayitvaName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,DaayitvaName %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlDaayitvaName" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:65%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divSanghaSanstha">
                                        <div class="dv50 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlSanghaSanstha" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,SanghaPreritSanstha %>" />:
                                            </div>
                                            <asp:DropDownList ID="ddlSanghaSanstha" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" style="width:75%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="divOtherSocialOrg" runat="server">
                                        <div class="dv50 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlOtherSocialOrg" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,OtherSocialOrgName  %>"></asp:Label>:
                                            </div>
                                            <asp:TextBox ID="txtOtherSocialOrg" runat="server" ClientIDMode="Static" style="width:65%;"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="divNormal dv100">
                                    <div id="divDesignation" runat="server">
                                        <div class="dv30 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlDesignation" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Designation  %>"></asp:Label>:
                                            </div>
                                            <asp:TextBox ID="txtDesignation" runat="server" ClientIDMode="Static" style="width:70%;"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div id="divRemarks" runat="server">
                                        <div class="dv25 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlRemarks" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Remarks  %>"></asp:Label>:
                                            </div>
                                            <asp:TextBox ID="txtRemarks" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div id="divOrgArea" runat="server">
                                        <div class="dv50 divLeft divTextLeft pad5">
                                            <div class="divLeft pad5">
                                                <asp:Label ID="ltlOrgArea" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AreaOfOperations  %>"></asp:Label>:
                                            </div>
                                            <asp:CheckBoxList ID="chklstOrgArea" runat="server" RepeatColumns="4" RepeatLayout="Flow">
                                            </asp:CheckBoxList>
                                        </div>
                                    </div>
                                </div>
                                <div class="divNormal dv100">
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlStartYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,StartYear %>"></asp:Label>:
                                        </div>
                                        <asp:TextBox ID="txtStartYear" runat="server" ClientIDMode="Static" style="width:70%;"></asp:TextBox>
                                    </div>
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:Label ID="ltlEndYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,EndYear %>"></asp:Label>:
                                        </div>
                                        <asp:TextBox ID="txtEndYear" runat="server" ClientIDMode="Static" style="width:75%;"></asp:TextBox>
                                    </div>
                                    <div class="dv25 divLeft divTextLeft pad5">
                                        <div class="divLeft pad5">
                                            <asp:CheckBox ID="chkIsCurrent" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsCurrent %>" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <div class="dv100 divTextLeft pad5">
                                    <asp:Button ID="btnOtherInfo" runat="server" ClientIDMode="Static" CssClass="navBtn" Text="<%$ resources:LanguageResource,EditOtherInfo %>" OnClick="btnOtherInfo_Click" />
                                </div>
                                <div class="dv100 divTextLeft pad5">
                                    <asp:Button ID="btnSanghShikshan" runat="server" ClientIDMode="Static" CssClass="navBtn" Text="<%$ resources:LanguageResource,EditSanghShikshan %>" OnClick="btnSanghShikshan_Click" />
                                </div>
                                <div class="dv100 divTextLeft pad5">
                                    <asp:Button ID="btnGhoshVishay" runat="server" ClientIDMode="Static" CssClass="navBtn" Text="<%$ resources:LanguageResource,EditGhoshVishay %>" OnClick="btnGhoshVishay_Click" />
                                </div>
                                <div class="dv100 divTextLeft pad5">
                                    <asp:Button ID="btnOccupation" runat="server" ClientIDMode="Static" CssClass="navBtn" Text="<%$ resources:LanguageResource,EditOccupation %>" OnClick="btnOccupation_Click" />
                                </div>
                            </div>
                            <div class="divNormal dv100">
                                <asp:Button ID="btnSave" runat="server" ClientIDMode="Static" CssClass="defaultBtn" Text="<%$ resources:LanguageResource,Save %>" OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" ClientIDMode="Static" CssClass="cancelBtn" Text="<%$ resources:LanguageResource,Cancel %>" OnClick="btnCancel_Click" />
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </fieldset>
                
            </div>
        </asp:View>
    </asp:MultiView>

    <asp:HiddenField ID="hdnCurrentSwayamsevakID" runat="server" Value="0" />
    <asp:HiddenField ID="hdnSwayamsevakDaayitvaID" runat="server" Value="0" />
    <asp:HiddenField ID="hdnPageNo" runat="server" Value="0" />
    <asp:HiddenField ID="hdnGeoUnit" runat="server" />

    <script type="text/javascript">
        $(document).ready(function () {

            $.each($('select'), function (i, control) {

                var controlid = control.id;
                var divid = controlid.replace('ddl', 'div');

                if (control.length > 0) {
                    ShowDiv(divid);
                }
                else {
                    HideDiv(divid);
                }
            });
        });

        function ShowDiv(id) {
            $('#' + id).show();
        }

        function HideDiv(id) {
            $('#' + id).hide();
        }

    </script>
</asp:Content>
