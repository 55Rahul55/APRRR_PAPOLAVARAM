<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintNew_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PrintNew_V3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
   </asp:ScriptManager>           
        <div class="row" runat="server" style="margin-top:30px;">

             <asp:TextBox ID="txtsign" runat="server" Width="50%" class="form-control"></asp:TextBox>
             <asp:Button ID="btnprint" runat="server" Text="submit" style="margin-top:5px;" CssClass="btn btn-primary pull-right" OnClick="btnprint_Click"/>
    
        </div>

    </form>
</body>
</html>
