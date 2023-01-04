<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="404.aspx.cs" Inherits="NiyojakProdWeb._404" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Page not Found</title>
</head>
<body>
     <form id="form1" runat="server">
        <div class="errorText" style="font-size:large;font-weight:bold">We are extremely Sorry !!! <br />Requested Resource Not Found!!!</div>
        <asp:ImageButton ImageUrl="~/Images/PageNotFound.jpg" PostBackUrl="~/Login" ToolTip="Page not Found !!!" ID="imgPageNotFound" ClientIDMode="Static" runat="server" />
    </form>
</body>
</html>
