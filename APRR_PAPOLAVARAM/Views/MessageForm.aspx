<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MessageForm.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.MessageForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <script language="javascript" type="text/javascript">        window.onback = history.forward();</script>
</head>
<body>
    <form id="form1" runat="server">
        <br /><br /><br /><br /><br /><br /><br />

    <div style="text-align:center; vertical-align:middle;">
        <div id="divChangePWD" runat="server">

            <h3 style="color:green; font-weight:bold">Password Changed Successfully</h3>


        </div>

        <div id="divProfile" runat="server">

            <h3 style="color:green; font-weight:bold">Profile Details Updated Successfully</h3>


        </div>

         <a href="Login.aspx" class="btn btn-link">Click here to Login</a>

    </div>
    </form>
</body>
</html>
