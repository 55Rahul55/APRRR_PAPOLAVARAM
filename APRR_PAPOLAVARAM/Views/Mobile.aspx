<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Mobile.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Mobile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link href="/APRRPACK/Styles/bootstrap.min.css" rel="stylesheet" />
    <style>
        .container{
            justify-content:center;
            align-items:center;
            display:flex;
            height:100vh;
           
        }
        .row{
            border:1px solid #000;
            box-sizing:border-box;
            padding:10px;
            background-color:#f0f0f0;
        }
        #lblmobile{
            font-size:18px;
            font-weight:bold;
            text-align:center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" >
            <div class="row" >
           
                <asp:Label runat="server" ID="lblmobile" Text=" This site can be best viewed in desktop only "></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
