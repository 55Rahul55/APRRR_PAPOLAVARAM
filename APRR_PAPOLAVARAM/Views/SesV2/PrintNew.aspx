<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintNew.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.PrintNew" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
</head>
<body>
    <form id="form1" runat="server">
   <asp:ScriptManager ID="ScriptManager1" runat="server">
   </asp:ScriptManager>
      


       
        <div class="row" runat="server" style="margin-top:30px;">

             <asp:TextBox ID="txtsign" runat="server" Width="50%" class="form-control"></asp:TextBox>
             <asp:Button ID="btnprint" runat="server" Text="submit" style="margin-top:5px;" CssClass="btn btn-primary pull-right" OnClick="btnprint_Click"/>
    
        </div>












        <div>
           <iframe id="iframe1" runat="server"  height="600px" width="100%"></iframe>
        </div>




    </form>
</body>
</html>
