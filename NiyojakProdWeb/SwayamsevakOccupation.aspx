<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SwayamsevakOccupation.aspx.cs" Inherits="NiyojakProdWeb.SwayamsevakOccupation" %>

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
            <legend>Occupation</legend>
            <asp:UpdatePanel ID="updPanel1" runat="server" ChildrenAsTriggers="true">
                <Triggers>
                    <asp:PostBackTrigger ControlID="ddlCategory" />
                </Triggers>
                <ContentTemplate>
                    <div class="divNormal dv100">
                        <div class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblCategory" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Category %>" />:
                            </div>
                            <asp:DropDownList ID="ddlCategory" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" Style="width: 70%;"></asp:DropDownList>
                        </div>
                        <div id="divSchoolName" runat="server" class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblSchoolName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,SchoolName %>" />:
                            </div>
                            <asp:TextBox ID="txtSchoolName" runat="server" ClientIDMode="Static" Style="width: 80%;"></asp:TextBox>
                        </div>
                        <div id="divJrCollegeName" runat="server" class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblJrCollegeName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,CollegeName %>" />:
                            </div>
                            <asp:TextBox ID="txtJrCollegeName" runat="server" ClientIDMode="Static" Style="width: 80%;"></asp:TextBox>
                        </div>
                        <div id="divUniversity" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblUniversity" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,University %>" />:
                            </div>
                            <asp:DropDownList ID="ddlUniversity" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlUniversity_SelectedIndexChanged" Style="width: 70%;"></asp:DropDownList>
                        </div>
                        <div id="divSrCollege" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblSrCollege" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,CollegeName %>" />:
                            </div>
                            <asp:DropDownList ID="ddlSrCollege" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" Style="width: 70%;"></asp:DropDownList>
                        </div>
                        <div id="divStandard" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblStandard" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Standard %>" />:
                            </div>
                            <asp:DropDownList ID="ddlStandard" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" Style="width: 70%;"></asp:DropDownList>
                        </div>
                        <div id="divStream" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblStream" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Stream %>" />:
                            </div>
                            <asp:DropDownList ID="ddlStream" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" Style="width: 70%;"></asp:DropDownList>
                        </div>
                        <div id="divCourse" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblCourse" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,CourseName %>" />:
                            </div>
                            <asp:DropDownList ID="ddlCourse" runat="server" ClientIDMode="Static" AppendDataBoundItems="true" Style="width: 70%;"></asp:DropDownList>
                        </div>
                        <div id="divCourseName" runat="server" class="dv50 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblCourseName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,CourseName %>" />:
                            </div>
                            <asp:TextBox ID="txtCourseName" runat="server" ClientIDMode="Static" Style="width: 80%;"></asp:TextBox>
                        </div>
                        <div id="divExpCompYear" runat="server" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblExpCompYear" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,ExpCompYear %>" />:
                            </div>
                            <asp:TextBox ID="txtExpCompYear" runat="server" ClientIDMode="Static" Style="width: 35%;"></asp:TextBox>
                        </div>
                        <div id="divGovtDept" runat="server" class="dv40 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblGovtDept" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,GovernmentDept %>" />:
                            </div>
                            <asp:TextBox ID="txtGovtDept" runat="server" ClientIDMode="Static" Style="width: 60%;"></asp:TextBox>
                        </div>
                        <div id="divOrgName" runat="server" class="dv40 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblOrgName" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,OrganizationName %>" />:
                            </div>
                            <asp:TextBox ID="txtOrgName" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div id="divIndVert" runat="server" class="dv35 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblIndVert" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IndustryVertical %>" />:
                            </div>
                            <asp:TextBox ID="txtIndVert" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div id="divDesignation" runat="server" class="dv30 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblDesignation" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Designation %>" />:
                            </div>
                            <asp:TextBox ID="txtDesignation" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                        <div id="divOffLoc" runat="server" class="dv30 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblOffLoc" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,OfficeLocation %>" />:
                            </div>
                            <asp:TextBox ID="txtOffLoc" runat="server" ClientIDMode="Static" Style="width: 65%;"></asp:TextBox>
                        </div>
                        <div id="divWeeklyOff" runat="server" class="dv100 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblWeeklyOff" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,WeeklyOffCycle %>" />:
                            </div>
                            <div class="divLeft pad5">
                                <asp:CheckBox ID="chkRotating" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Rotating %>" />
                            </div>
                            <div id="divDays">
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkSun" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Sunday %>" />
                                </div>
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkMon" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Monday %>" />
                                </div>
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkTue" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Tuesday %>" />
                                </div>
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkWed" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Wednesday %>" />
                                </div>
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkThu" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Thursday %>" />
                                </div>
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkFri" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Friday %>" />
                                </div>
                                <div class="divLeft pad5">
                                    <asp:CheckBox ID="chkSat" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Saturday %>" />
                                </div>
                            </div>
                        </div>
                        <div id="divShiftDuty" runat="server" class="dv75 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:CheckBox ID="chkShiftDuty" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,IsShiftDuty %>" />
                            </div>
                            <div id="divWorkingHrs">
                                <div class="dv45 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblWorkingFrom" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,WorkingHrsFrom %>" />:
                                    </div>
                                    <asp:TextBox ID="txtWorkingFrom" runat="server" ClientIDMode="Static" Style="width: 60%;"></asp:TextBox>
                                </div>
                                <div class="dv40 divLeft divTextLeft pad5">
                                    <div class="divLeft pad5">
                                        <asp:Label ID="lblWorkingTo" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,WorkingHrsTo %>" />:
                                    </div>
                                    <asp:TextBox ID="txtWorkingTo" runat="server" ClientIDMode="Static" Style="width: 60%;"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div id="divRetired" runat="server">
                            <div class="dv45 divLeft divTextLeft pad5">
                                <div class="divLeft pad5">
                                    <asp:Label ID="lblRetdOrg" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,RetirementOrg %>" />:
                                </div>
                                <asp:TextBox ID="txtRetdOrg" runat="server" ClientIDMode="Static" Style="width: 60%;"></asp:TextBox>
                            </div>
                            <div class="dv45 divLeft divTextLeft pad5">
                                <div class="divLeft pad5">
                                    <asp:Label ID="lblRetdDesg" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,RetirementDesg %>" />:
                                </div>
                                <asp:TextBox ID="txtRetdDesg" runat="server" ClientIDMode="Static" Style="width: 60%;"></asp:TextBox>
                            </div>
                            <div class="dv45 divLeft divTextLeft pad5">
                                <div class="divLeft pad5">
                                    <asp:Label ID="lblRetdDept" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,RetirementDept %>" />:
                                </div>
                                <asp:TextBox ID="txtRetdDept" runat="server" ClientIDMode="Static" Style="width: 60%;"></asp:TextBox>
                            </div>
                        </div>
                        <div id="divEducation" runat="server" class="dv25 divLeft divTextLeft pad5">
                            <div class="divLeft pad5">
                                <asp:Label ID="lblEducation" runat="server" ClientIDMode="Static" Text="<%$ resources:LanguageResource,Education %>" />:
                            </div>
                            <asp:TextBox ID="txtEducation" runat="server" ClientIDMode="Static" Style="width: 70%;"></asp:TextBox>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </fieldset>
    </div>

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

            $('#chkRotating').on('change', function (e) {
                var chkRotating = e.target;

                if (chkRotating.checked == true) {
                    $('#divDays').hide();
                }
                else {
                    $('#divDays').show();
                }
            });

            $('#chkShiftDuty').on('change', function (e) {
                var chkShiftDuty = e.target;

                if (chkShiftDuty.checked == true) {
                    $('#divWorkingHrs').hide();
                }
                else {
                    $('#divWorkingHrs').show();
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
