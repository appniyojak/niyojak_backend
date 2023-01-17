<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SwayamsevakSanghShikshan.aspx.cs" Inherits="NiyojakProdWeb.SwayamsevakSanghShikshan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
            <legend>Sangh Shikshan</legend>
            <asp:UpdatePanel ID="updPanel3" runat="server">
                <ContentTemplate>
                    <div class="divNormal dv100">
                        <div class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblPraathamikYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PraathamikVargaYear %>" />:
                            </div>
                            <asp:TextBox ID="txtPraathamikYear" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblPrathamYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,PrathamVarshaYear %>"></asp:Label>:
                            </div>
                            <asp:TextBox ID="txtPrathamYear" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblDwitiyaYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,DwitiyaVarshaYear %>" />:
                            </div>
                            <asp:TextBox ID="txtDwitiyaYear" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblTritiyaYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,TrutiyaVarshaYear %>"></asp:Label>:
                            </div>
                            <asp:TextBox ID="txtTrutiyaYear" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div id="divWorkedAsShikshak" class="dv100 divLeft divTextLeft pad5">
                            <asp:CheckBox ID="chkWorkedAsShikshak" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,WorkedAsShikshak %>" />
                        </div>
                        <div id="divShaaririkVishay">
                            <div class="dv100 subTitle">
                                <asp:Label ID="lblShaaririkVishay" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,ShaaririkVshay %>"></asp:Label>
                            </div>
                            <div class="dv50 divLeft divTextLeft pad5">
                                <div class="divLeft pad5">
                                    <asp:Label ID="lblMuShaaVishay" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,MukhyaShaaririkVishay  %>"></asp:Label>:
                                </div>
                                <asp:RadioButtonList ID="rdlstMuShaaVishay" runat="server" RepeatLayout="Flow">
                                </asp:RadioButtonList>
                            </div>
                            <div class="dv50 divLeft divTextLeft pad5">
                                <div class="divLeft pad5">
                                    <asp:Label ID="lblAShaaVishay" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,AnyaShaaririkVishay  %>"></asp:Label>:
                                </div>
                                <asp:CheckBoxList ID="chklstAShaaVishay" runat="server" RepeatLayout="Flow">
                                </asp:CheckBoxList>
                            </div>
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

    <script type="text/javascript">
        $(document).ready(function () {
            $('#divWorkedAsShikshak').hide();
            $('#divShaaririkVishay').hide();

            $('#txtDwitiyaYear').on('change', function (e) {
                var txtDwitiyaYear = e.target;

                if (txtDwitiyaYear.value != '') {
                    $('#divWorkedAsShikshak').show();
                    $('#divShaaririkVishay').show();
                }
                else {
                    $('#divWorkedAsShikshak').hide();
                    $('#divShaaririkVishay').hide();
                }
            });

        });

    </script>
</asp:Content>
