<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NiyojakProdWeb.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/morris.js/0.5.1/morris.css" />
    <script src="//cdnjs.cloudflare.com/ajax/libs/raphael/2.1.0/raphael-min.js"></script>
    <script src="//cdnjs.cloudflare.com/ajax/libs/morris.js/0.5.1/morris.min.js"></script>

    <style type="text/css">
        th {
            margin: 0px auto;
            text-align: center;
            padding: 0px;
            border: none !important;
            background-color: white;
        }

        .table > tbody > tr {
            padding: 0px;
            border: none;
            height: 35px;
        }

            .table > tbody > tr > td {
                background-color: white;
            }

        LinkButton {
            padding: 0px;
            margin: 0px;
        }

        .table {
            margin-bottom: 0px;
            margin: 0px auto;
            border-collapse: separate;
            border-spacing: 10px;
            top: 50%;
        }

        h1 {
            color: #7c795d;
            font-family: 'Trocchi', serif;
            font-size: 35px;
            font-weight: normal;
            line-height: 48px;
            margin: 0;
        }

        #dtlstBookmarks {
            margin-top: 3%;
        }

        .table > tbody > tr > td:empty {
            background-color: lightgray;
            cursor: not-allowed;
        }

        /* td:hover {
            box-shadow: 1px 2px 10px 1.5px #286090 !important;
        }*/

        .table > tbody > tr > td, .table > tbody > tr > th, .table > tfoot > tr > td, .table > tfoot > tr > th, .table > thead > tr > td, .table > thead > tr > th {
            vertical-align: middle;
            padding: 0px !important;
        }

        svg {
            height: 200px;
        }

        text:not(:first-child) {
            /*text-anchor:inherit !important;*/
            font-size: 10px !important;
            font-weight: 700 !important;
        }

        .ContentHeader {
            font-size: 16pt;
            font-weight: bold;
            color: #314152;
            text-decoration: underline;
        }

        hr.new5 {
            border: 1px solid #314152;
            border-radius: 5px;
        }

        table.card {
            box-shadow: 0 4px 8px 0 rgba(0, 0, 0, 0.2), 0 6px 20px 0 rgba(0, 0, 0, 0.19);
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="background-color: #FFFFFF">
        <br />
       <%-- <table width="100%" border="0" cellspacing="0" cellpadding="0" style="margin-left: 10px">
            <tbody>
                <tr>
                    <td colspan="3" class="ContentHeader">Bills</td>
                </tr>
                <tr>
                    <td colspan="3">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td width="33.33%">
                        <table class="card" width="93%" border="0" cellspacing="0" cellpadding="0" style="border-top: solid 4px #e8eaec;">
                            <tbody>
                                <tr>
                                    <td colspan="3" bgcolor="#FFFFFF"></td>
                                </tr>
                                <tr>
                                    <td width="96%" height="50" bgcolor="#FFFFFF">
                                        <span style="font-size: 17px; color: #246eae; font-weight: bold;">Today's</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="80" bgcolor="#50b494" style="font-size: 34px; color: #fff; text-align: center;">
                                        <span runat="server" id="spnTodayBill"></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                    <td width="33.33%" align="left">
                        <table class="card" width="93%" border="0" cellspacing="0" cellpadding="0" style="border-top: solid 4px #e8eaec;">
                            <tbody>
                                <tr>
                                    <td colspan="3" bgcolor="#FFFFFF"></td>
                                </tr>
                                <tr>
                                    <td width="96%" height="50" bgcolor="#FFFFFF">
                                        <span style="font-size: 17px; color: #246eae; font-weight: bold;">MTD</span></td>
                                </tr>
                                <tr>
                                    <td height="80" bgcolor="#f1bb28" style="font-size: 34px; color: #fff; text-align: center;">
                                        <span runat="server" id="spnMTDBill"></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                    <td width="33.33%" align="left">
                        <table class="card" width="93%" border="0" cellspacing="0" cellpadding="0" style="border-top: solid 4px #e8eaec;">
                            <tbody>
                                <tr>
                                    <td colspan="3" bgcolor="#FFFFFF"></td>
                                </tr>
                                <tr>
                                    <td width="96%" height="50" bgcolor="#FFFFFF">
                                        <span style="font-size: 17px; color: #246eae; font-weight: bold;">YTD</span></td>

                                </tr>
                                <tr>
                                    <td height="80" bgcolor="#cddf4c" style="font-size: 34px; color: #fff; text-align: center;">
                                        <span runat="server" id="spnYTDBill"></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <hr class="new5">
                    </td>
                </tr>
                <tr>
                    <td colspan="3" class="ContentHeader">Receipts
                    </td>
                </tr>
                <tr>
                    <td colspan="3">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td width="33.33%">
                        <table class="card" width="93%" border="0" cellspacing="0" cellpadding="0" style="border-top: solid 4px #e8eaec;">
                            <tbody>
                                <tr>
                                    <td colspan="3" bgcolor="#FFFFFF"></td>
                                </tr>
                                <tr>
                                    <td width="96%" height="50" bgcolor="#FFFFFF">
                                        <span style="font-size: 17px; color: #246eae; font-weight: bold;">Today's</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="80" bgcolor="#ee1a33" style="font-size: 34px; color: #fff; text-align: center;">
                                        <span runat="server" id="spnTodaysReceipt"></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                    <td width="33.33%" align="left">
                        <table class="card" width="93%" border="0" cellspacing="0" cellpadding="0" style="border-top: solid 4px #e8eaec;">
                            <tbody>
                                <tr>
                                    <td colspan="3" bgcolor="#FFFFFF"></td>
                                </tr>
                                <tr>
                                    <td width="96%" height="50" bgcolor="#FFFFFF">
                                        <span style="font-size: 17px; color: #246eae; font-weight: bold;">MTD</span></td>
                                </tr>
                                <tr>
                                    <td height="80" bgcolor="#0073b7" style="font-size: 34px; color: #fff; text-align: center;">
                                        <span runat="server" id="spnMTDReceipt"></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                    <td width="33.33%" align="left">
                        <table class="card" width="93%" border="0" cellspacing="0" cellpadding="0" style="border-top: solid 4px #e8eaec;">
                            <tbody>
                                <tr>
                                    <td colspan="3" bgcolor="#FFFFFF"></td>
                                </tr>
                                <tr>
                                    <td width="96%" height="50" bgcolor="#FFFFFF"><span style="font-size: 17px; color: #246eae; font-weight: bold;">YTD</span></td>
                                </tr>
                                <tr>
                                    <td height="80" bgcolor="#a44599" style="font-size: 34px; color: #fff; text-align: center;">
                                        <span runat="server" id="spnYTDReceipt"></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </tbody>
        </table>--%>
    </div>

    <script>
        function pageLoad() {
            //initBookmark();
        }
    </script>
</asp:Content>
 