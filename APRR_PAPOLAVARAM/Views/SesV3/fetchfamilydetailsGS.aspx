<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="fetchfamilydetailsGS.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.fetchfamilydetailsGS" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txtaadhar" runat="server"></asp:TextBox>
            <asp:Button ID="btnget" runat="server" OnClick="btnget_Click" Text="Get details" />
        </div>
        <br />
        <asp:GridView ID="grddetails" runat="server" ShowHeaderWhenEmpty="true"  EmptyDataText="No data Found"></asp:GridView>
    </form>
     <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
  <script src="../assets/bootstrap.min.js"></script>
</body>
</html>
