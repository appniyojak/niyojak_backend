<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestMail.aspx.cs" Inherits="NiyojakProdWeb.TestMail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txtEmail" runat="server" ClientIDMode="Static" Width="100px"/>
            <asp:Button ID="btnSend" runat="server" Text="Send" OnClick="btnSend_Click" />
             <asp:Label ID="lblErr" runat="server" />
        </div>
        <div>
            <asp:Button ID="btnConnectDB" runat="server" Text="Connect" OnClick="btnConnectDB_Click" />

        </div>
    </form>
</body>
</html>
