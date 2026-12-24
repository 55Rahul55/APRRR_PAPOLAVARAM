<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AppendixDocuments.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.AppendixDocuments" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="icon" href="/APRR/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management (e-LARRM)</title>
    <style type="text/css">
        table, th, td {
            border: 0px solid black;
            border-collapse: collapse;
        }

        .gvheaderbg {
            background: #074a86;
            color: white;
            vertical-align: middle;
            text-align: center;
            line-height: 20px;
        }

        .table thead tr th {
        }

        th {
            background-color: white;
            font-weight: normal;
        }
        /*First table*/


        #tblAGs thead tr th {
            background: #074a86;
            /*background: black;*/
            color: white;
            vertical-align: middle;
            text-align: center;
            line-height: 20px;
            font-size: 13px;
        }

        #tblAGs tbody tr td {
            font-size: 12px;
        }


        #tblAGs tbody tr:nth-child(even) {
            background: #f1f1f1;
        }

        #tblAGs tbody tr:nth-child(odd) {
            background: #f8f9f2;
        }

        .table {
            margin-bottom: 0px;
        }

        /*.container-fluid
        {
            width:2000px !important;
        }
        *{
            font-size:40px;
        }*/
        .Increase {
            width: 50px;
        }
        /*second table*/
        #tblshow thead tr th {
            background: #074a86;
            color: white;
            text-align: center;
            vertical-align: middle;
            font-size: 12px;
        }

        * {
            font-family: Poppins !important;
        }

        #tblshow tbody tr td {
            font-size: 12px;
        }

        #tblshow tbody tr:nth-child(even) {
            background: #f1f1f1;
        }

        #tblshow tbody tr:nth-child(odd) {
            background: #f8f9f2;
        }

        #tbl3 thead tr th {
            color: white;
            vertical-align: middle;
            text-align: center;
            line-height: 20px;
        }

        #tbl3 tbody tr:nth-child(even) {
            background: #f1f1f1;
        }

        #tbl3 tbody tr:nth-child(odd) {
            background: #f8f9f2;
        }

        .auto-style10 {
            height: 2017px;
        }
       
        .gvHeader table thead th:first-child {
            display: none;
        }

        .gvHeader table thead th:first-child {
            display: none;
        }

        .gvRow td:first-child {
            display: none;
        }

        .gvAltRow td:first-child {
            display: none;
        }
    </style>
</head>
<body>
     <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div>
            <iframe id="iframe1" runat="server" aria-controls="nodownload" width="100%" height="700px"></iframe>
        </div>

    </form>
</body>
</html>
