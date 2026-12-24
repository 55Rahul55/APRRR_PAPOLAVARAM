<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TestDrag.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.TestDrag" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

   <%-- <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.13.1/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/2.3.2/css/buttons.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />--%>
    
     
    <link href="../NewFiles/TableStyles/Styles/Datatables/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../NewFiles/TableStyles/Styles/Datatables/buttons.dataTables.min.css" rel="stylesheet" />
    <link href="../NewFiles/TableStyles/Styles/Datatables/font-awesome.min.css" rel="stylesheet" />
    <link href="../NewFiles/TableStyles/Styles/Datatables/fixedHeader.dataTables.min.css" rel="stylesheet" />
    <script src="../assets/js/jquery-3.6.0.min.js"></script>
     <script  type="text/javascript">

         $(function () {
             $("#Setter,#Getter").sortable({
                 connectWith: ".sortable"
             }).selectable();
         });

       

        //var d;
        //function drag(objSource) {
        //    this.select = objSource;
        //}

        //function drag.prototype.drop(objDest) {  //drag.prototype.
        //    if (!this.dragStart) return;
        //    this.dest = objDest;

        //    var o = this.option.cloneNode(true);
        //    this.dest.appendChild(o);
        //    this.select.removeChild(this.option);
        //}

        //function drag.prototype.setIndex() { //drag.prototype.
        //    var i = this.select.selectedIndex;

        //    //i returns -1 if no option is "truly" selected
        //    window.status = "selectedIndex = " + i;
        //    if (i == -1) return;

        //    this.option = this.select.options[i];
        //    this.dragStart = true;
        //}

    </script>


   
          <%--    New  Styles  Start--%>



    <style>
        .dt-button.buttons-columnVisibility {
            background: #0f63ad !important;
            color: #fff !important;
        }

        .dt-button.active {
            background: #ccc !important;
            color: #111 !important;
        }

        .dataTable thead th {
            border-bottom: 1px solid #fff;
        }

        button.dt-button {
            color: #111 !important;
            padding: 0.3em !important;
            font-size: 1.5em !important;
            line-height: 0.6em !important;
            margin-right: 6px !important;
            margin-left: 0.123px !important;
            border-color: #ccc !important;
            cursor: pointer !important;
        }

        dt-button buttons columnVisibility {
            color: #111 !important;
            background: #fff !important;
        }

        /*div.dt-button-background {
            position: fixed;
        }*/

        button.dt-button i.fa-file-excel-o {
            color: green;
        }

        button.dt-button i.fa-file-pdf-o {
            color: red;
        }

        button.dt-button i.fa-file-text-o {
            color: blue;
        }

        button.dt-button i.fa-file-refresh-o {
            color: black;
        }

        button.dt-button i.fa-caret-square-o-down {
            color: firebrick;
        }

        #btnExcel {
            color: forestgreen;
            position: relative;
            top: 35px;
            z-index: 9999;
            left: 196px;
            padding: 4px 8px;
            border: 1px solid #ccc;
            /*background: #fff;*/
            font-size: 19px;
            line-height: 10px;
            margin-left: 5px;
        }



        .dt-button-collection {
            max-height: 250px;
            overflow: auto !important;
            position: absolute !important;
        }

        .dt-buttons {
            position: absolute !important;
        }

        table.dataTable thead th, table.dataTable thead td {
            border-bottom: 1px solid #fff;
        }
    </style>
    <%-- style for datatbale end only --%>
    <style type="text/css">
        .text-left {
            text-align: left;
        }

        .text-right {
            text-align: right;
        }

        .table-bordered > :not(caption) > * > * {
            border-width: 1px 1px;
        }

        #tabledata thead tr th:nth-child(1) {
            width: 50px;
            min-width: 50px;
            max-width: 50px;
        }

        #tabledata thead tr th:nth-child(2) {
            width: 100px;
            min-width: 106px;
            max-width: 100px;
        }

        #tabledata thead tr th:nth-child(3) {
            width: 120px;
            min-width: 154px;
            max-width: 120px;
        }

        #tabledata thead tr th:nth-child(4) {
            width: 100px;
            min-width: 139px;
            max-width: 100px;
        }

        #tabledata thead tr th:nth-child(5) {
            width: 150px;
            min-width: 184px;
            max-width: 160px;
        }

        #tabledata thead tr th:nth-child(6) {
            width: 150px;
            min-width: 305px;
            max-width: 160px;
        }

        #tabledata thead tr th:nth-child(7) {
            width: 150px;
            min-width: 187px;
            max-width: 160px;
        }

        #tabledata thead tr th:nth-child(8) {
            width: 150px;
            min-width: 210px;
            max-width: 160px;
        }

        #tabledata thead tr th:nth-child(9) {
            width: 150px;
            min-width: 193px;
            max-width: 193px;
        }



        .pdfHtml5 {
            color: red;
        }

        .fixed-table-footer {
            border-top: 0px solid #0f63ad !important;
        }
    </style>
    <style type="text/css">
        .caret {
            display: none;
        }



        button {
            height: 50px;
        }
    </style>
    <style type="text/css">
        .fa-file-pdf {
            color: red;
            cursor: pointer;
        }

        .fa-file-excel {
            color: green;
            cursor: pointer;
        }

        .fixed-table-header {
            background: #0f63ad !important;
            display: none !important;
        }

        /*body {
            font-size: 12px;
            background: rgb(248,248,251);
        }*/
    </style>
    <style type="text/css">
        .media p, .media h4 {
            color: #fff !important;
        }

        @font-face {
            font-family: 'digital-7';
            src: url('/HNDM/assets/fonts/digital-7.ttf');
        }

        .digifont {
            font-family: 'digital-7';
            font-size: 35px;
            font-weight: bold;
        }
    </style>
    <style>
        .fixed-table-header {
            background: #556ee6 !important;
        }

        .columns .columns-right button {
            padding: 6px 12px !important;
        }

        .table-striped tbody tr.odd,
        .table-striped tbody tr.even {
            background-color: transparent !important;
        }


        .dataTable thead tr {
            background: #003f6f !important;
            color: #fff !important;
        }

        .iheading {
            position: absolute;
            font-weight: bold;
            color: #0f63ad;
        }




        .backing input {
            margin-top: 2px;
        }
    </style>
    <style type="text/css">
        .fixed-table-container {
            height: auto !important;
        }

        .fixed-table-footer .dataTable {
            background: #0f63ad !important;
        }

        table.dataTable {
            margin-top: 0px !important;
        }


        .fixed-table-footer .table-striped > tbody > tr:nth-of-type(odd) {
            --bs-table-accent-bg: #50a5f1 !important;
            color: white;
        }

        .fs-16 {
            font-size: 16px !important;
            font-weight: 500 !important;
        }

        .logo h1 {
            margin: 0px !important;
        }

        .container {
            padding: 0px;
            width: 1200px !important;
        }

        .topbar span,
        .topbar b {
            font-size: 14px !important;
            line-height: 22px;
        }

        .header-left > ul > li > a {
            color: #fff !important;
        }

        .headertoggle > ul > li > a {
            color: #fff !important;
        }

        .topbar-info-list > li i {
            font-size: 14px;
        }

        @media (min-width: 769px) {
            .logo {
                min-height: 90px !important;
            }
        }

        .formmainheading {
            font-size: 20px !important;
            font-weight: 600 !important;
            margin-top: 0px;
        }

        /*.menu-item-has-children a {
            color: #FFF;
        }*/
        body {
            font-size: 14px !important;
        }

        nav > div ul ul {
            min-width: 23rem;
        }

            nav > div ul ul li {
                font-size: 14px;
            }

                nav > div ul ul li:hover a:before {
                    left: 1.5rem;
                }

                nav > div ul ul li a {
                    padding: 0.925rem 1.875em;
                    line-height: 22px;
                }

                    nav > div ul ul li a:before {
                        top: 6px;
                    }

        .table thead tr th {
            background-color: #003f6f !important;
            color: #fff !important;
        }

        .contact-box {
            padding: 24px 0px 60px 0px;
        }

        .search .form-control {
            margin-bottom: 0px !important;
        }

        .dataTable tbody tr td {
            font-family: inherit !important;
            font-weight: bold !important;
            font-size: 15px;
        }

        .card-style1 {
            padding: 10px;
        }

        .form-control {
            margin-bottom: 10px;
        }

        nav > div > ul > li.menu-item-has-children > a {
            padding-right: 2.15rem;
        }

        .export a,
        .fixed-table-toolbar .columns-label {
            font-size: 14px !important;
        }

        .keep-open ul li label {
            font-size: 14px !important;
        }

        .columns-right {
            margin: 0px 5px;
        }

        .fixed-table-container thead th .th-inner {
            line-height: 20px;
        }

        .fixed-table-container thead th {
            vertical-align: middle !important;
        }

        .table-striped > tbody > tr:nth-of-type(odd) {
            background-color: #fffffff2 !important;
        }
    </style>




    <style type="text/css">
        .form-control {
            margin-bottom: 0px !important;
        }

        .header-left .menu-item-has-children ul li a {
            font-size: 14px !important;
        }

            .header-left .menu-item-has-children ul li a:before {
                top: 16px !important;
                left: 10px !important;
            }

        .header-left .menu-item-has-children ul {
            margin-top: 6px;
        }

        .datagrid tbody {
            background-color: transparent !important;
        }

        .fixed-table-footer {
            border-top: 0px solid #0f63ad !important;
        }

        .header-left nav > div ul ul li a:before {
            content: "\f178";
            font-family: "FontAwesome";
            background-color: transparent;
            font-weight: 900;
            right: auto;
            left: 10px !important;
            top: 6px;
            position: absolute;
            opacity: 0;
        }

        .tblWaterSupplyCostEstimates {
            margin-top: -1px !important;
        }
    </style>
    <style type="text/css">
        .caret {
            display: none;
        }

        /*.glyphicon-collapse-down:before { 
            font-family: 'Glyphicons Halflings';
        }

        .glyphicon-refresh:before { 
            font-family: 'Glyphicons Halflings';
        }

        .glyphicon-list-alt:before { 
            font-family: 'Glyphicons Halflings';
        }

        .glyphicon-th:before { 
            font-family: 'Glyphicons Halflings';
        }

        .glyphicon-export:before {
            font-family: 'Glyphicons Halflings';
        }

        .fa fa-chevron-down:before {
            font-family: 'Glyphicons Halflings';
        }

        .fa fa-refresh:before {
            font-family: 'Glyphicons Halflings';
        }

        .fa fa-list-alt:before {
            font-family: 'Glyphicons Halflings';
        }

        .fa fa-th:before {
            font-family: 'Glyphicons Halflings';
        }

        .fa fa-export:before {
            font-family: 'Glyphicons Halflings';
        }*/





        button {
            height: 35px;
        }
    </style>
    <style type="text/css">
        .fa-file-pdf {
            color: red;
            cursor: pointer;
        }

        .fa-file-excel {
            color: green;
            cursor: pointer;
        }

        .fixed-table-header {
            background: #0f63ad !important;
            display: none !important;
        }

        /*body {
            font-size: 12px;
            background: rgb(248,248,251);
        }*/
    </style>

    <style type="text/css">
        .media p, .media h4 {
            color: #fff !important;
        }

        @font-face {
            font-family: 'digital-7';
            src: url('/HNDM/assets/fonts/digital-7.ttf');
        }

        .digifont {
            font-family: 'digital-7';
            font-size: 35px;
            font-weight: bold;
        }
    </style>
    <style>
        .fixed-table-header {
            background: #556ee6 !important;
        }

        .columns .columns-right button {
            padding: 6px 12px !important;
        }

        .table-striped tbody tr.odd,
        .table-striped tbody tr.even {
            background-color: transparent !important;
        }


        .dataTable thead tr {
            background: #003f6f !important;
            color: #fff !important;
        }

        .iheading {
            position: absolute;
            font-weight: bold;
            color: #0f63ad;
        }

        table#ContentPlaceHolder1_rdodate td input,
        table#ContentPlaceHolder1_rdodate td label {
            margin-right: 10px;
        }

        #ContentPlaceHolder1_lbldate {
            float: left;
            padding-right: 10px;
            font-weight: bold;
        }

        table#ContentPlaceHolder1_rdodate {
            float: left;
        }

        .backing input {
            margin-top: 2px;
        }
    </style>

    <style type="text/css">
        .fixed-table-container {
            height: auto !important;
        }

        .fixed-table-footer .dataTable {
            background: #0f63ad !important;
        }

        table.dataTable {
            margin-top: 0px !important;
        }


        .fixed-table-footer .table-striped > tbody > tr:nth-of-type(odd) {
            --bs-table-accent-bg: #50a5f1 !important;
            color: white;
        }
    </style>
    <style>
        .formlabel {
            color: #fff !important;
        }

        .bg-1 {
            background-color: #384b8f;
        }

        .mainbodysec {
            padding-bottom: 55px;
        }

        .d-grid {
            display: grid;
            /*grid-template-columns: 160px 300px 160px 300px;*/
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 25px;
        }
    </style>

    <style>
        .stretch-card {
            display: -webkit-box;
            display: -ms-flexbox;
            display: flex;
            -webkit-box-align: stretch;
            -ms-flex-align: stretch;
            align-items: stretch;
            -webkit-box-pack: stretch;
            -ms-flex-pack: stretch;
            justify-content: stretch;
        }

            .stretch-card > .card {
                width: 100%;
                min-width: 100%;
            }


        .grid-margin {
            margin-bottom: 1rem;
        }

        .card.card-img-holder {
            position: relative;
        }

        .stretch-card > .card {
            width: 100%;
            min-width: 100%;
            border-radius: 7px;
        }

        .card {
            border: 0;
            background: #fff;
        }

        .bg-gradient-primary {
            background: -webkit-gradient(linear, left top, right top, from(#da8cff), to(#9a55ff)) !important;
            background: linear-gradient(to right, #da8cff, #9a55ff) !important;
        }

        .text-white {
            color: #ffffff !important;
        }

        .card {
            position: relative;
            display: -webkit-box;
            display: -ms-flexbox;
            display: flex;
            -webkit-box-orient: vertical;
            -webkit-box-direction: normal;
            -ms-flex-direction: column;
            flex-direction: column;
            min-width: 0;
            word-wrap: break-word;
            background-color: #fff;
            background-clip: border-box;
            /*border: 1px solid rgba(0, 0, 0, 0.125);*/
            border-radius: 0.3125rem;
            padding: 0px !important;
        }

            .card .card-body {
                padding: 0.8rem 0.8rem;
            }

        .card-body {
            -webkit-box-flex: 1;
            -ms-flex: 1 1 auto;
            flex: 1 1 auto;
            min-height: 1px;
            padding: 1.25rem;
        }

        .card.card-img-holder .card-img-absolute {
            position: absolute;
            top: 0;
            right: 0;
            height: 100%;
        }

        .font-weight-normal {
            font-family: "ubuntu-regular", sans-serif;
        }

        .font-weight-normal {
            font-weight: 400 !important;
            color: #fff;
        }

            .font-weight-normal i {
                font-size: 24px;
            }

        .mb-3 {
            margin-bottom: 1rem !important;
        }

        .float-right {
            float: right !important;
        }

        .gvdigital1 {
            font-family: 'DSDIGI' !important;
            margin-top: 0px;
            letter-spacing: 2px;
            font-weight: 600;
            font-size: 30px;
            vertical-align: middle;
            color: #fff;
        }

        .card-text:last-child {
            margin-bottom: 0;
            color: #fff;
            font-size: 16px !important;
        }

        .bg-gradient-danger {
            background: -webkit-gradient(linear, left top, right top, from(#ffbf96), to(#fe7096)) !important;
            background: linear-gradient(to right, #ffbf96, #fe7096) !important;
        }

        .bg-gradient-info {
            background: -webkit-gradient(linear, left top, right top, from(#90caf9), color-stop(99%, #047edf)) !important;
            background: linear-gradient(to right, #90caf9, #047edf 99%) !important;
        }

        .bg-gradient-success {
            background: -webkit-gradient(linear, left top, right top, from(#84d9d2), to(#07cdae)) !important;
            background: linear-gradient(to right, #84d9d2, #07cdae) !important;
        }

        @font-face {
            font-family: 'DSDIGI';
            src: url('../assets/fonts/DSDIGI.eot');
            src: local('DSDIGI'), url('../assets/fonts/DSDIGI.woff') format('woff'), url('../assets/fonts/DSDIGI.ttf') format('truetype');
        }
        /* use this class to attach this font to any element i.e. <p class="fontsforweb_fontid_1091">Text with this font applied</p> */
        .fontsforweb_fontid_1091 {
            font-family: 'DSDIGI' !important;
        }


        .digital {
            font-family: 'DSDIGI' !important;
            margin-top: 0px;
            letter-spacing: 2px;
            font-weight: 600;
            font-size: 30px;
            vertical-align: middle;
            color: #E84600;
        }

        .grid-margin1 {
            margin-bottom: 10px;
        }

        .fs-12 {
            font-size: 20px !important;
        }

        .fs-10 {
            font-size: 11px !important;
        }

        /*.card-img-holder .mb-5 {
            padding-bottom: 38px !important;
        }*/


        .btn-process {
            font-size: 2rem;
            font-family: 'Montserrat', sans-serif;
            background-color: #256EFF;
            box-shadow: 0px 15px 27px 2px rgba(37,110,255,0.28);
            border: none;
            outline: none;
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 0.5rem;
            padding: 1rem 3rem;
            border-radius: 1rem;
            color: #fff;
            cursor: pointer;
        }

        .btn-ring {
            display: none;
        }

            .btn-ring:after {
                content: "";
                display: block;
                width: 25px;
                height: 25px;
                margin: 8px;
                border-radius: 50%;
                border: 3px solid #fff;
                border-color: #fff transparent #fff transparent;
                animation: ring 1.2s linear infinite;
            }

        @keyframes ring {
            0% {
                transform: rotate(0deg);
            }

            100% {
                transform: rotate(360deg);
            }
        }

        .fs-16 {
            font-size: 16px !important;
            font-weight: 500 !important;
        }

        .logo h1 {
            margin: 0px !important;
        }

        .container {
            padding: 0px;
            width: 1200px !important;
        }

        /*.topbar span {
            font-size: 15px !important;
            line-height: 20px;
        }*/

        .datagrid .page-list .dropdown-menu {
            min-height: 105px;
        }

        .datagrid .page-list {
            width: 200px;
        }

        .datagrid .bootstrap-table {
            padding: 10px;
            border: 0px;
        }

        .datagrid .pagination a {
            font-size: 13px;
        }
    </style>

    <%-- styles for this page only starts --%>
    <style>
        .fa {
            font-size: 18px;
        }

        .topbar-links li:first-child {
            font-size: 13px;
            line-height: 20px;
        }

        #lblUserName {
            font-size: 14px;
        }

        @media (min-width: 769px) {
            .logo {
                height: 90px !important;
                min-height: 90px !important;
                max-height: 90px !important;
            }
        }

        body {
            background: #e5e5e5;
        }

        .fixed-table-toolbar .columns label {
            padding: 3px 5px !important;
            font-size: 11px !important;
        }

        .export .dropdown-menu > li > a {
            padding: 3px 5px !important;
            font-size: 12px !important;
        }

        nav > div ul ul li a {
            padding: 1.625rem 1.875rem;
        }

        nav > div ul ul {
            min-width: 30rem !important;
        }
    </style>
    <%-- styles for this page only ends --%>

    <%--   End--%>
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 
    <br />
     <br />
     <br />
     <br />
     <br />
















<table width="100%">
        <tr>
            <td>
                <asp:ListBox ID="ListBox1" runat="server" Height="80%" Width="50%"
                    SelectionMode="Multiple">
             
                </asp:ListBox>
            </td>
            <td>
                <asp:Button ID="Button1" runat="server" Text=">>"
                    onclick="Button1_Click" /><br />
                <asp:Button ID="Button2" runat="server" Text="<<"
                    onclick="Button2_Click" />
            </td>
            <td>
                <asp:ListBox ID="ListBox2" runat="server" Height="80%" Width="50%"
                    SelectionMode="Multiple">
                 
               
                </asp:ListBox>
            </td>
        </tr>
    </table>

    <div class="row">
                                                    <div class="col-xl-12">
                                                        <div class="card">
                                                            <div class="card-body">
                                                                <div class="table-responsive">

                                                                    <table id="tabledata" class="table table-bordered table hover tbldtcls" style="width: 100%">
                                                                        <thead>
                                                                            <tr>
                                                                                <th rowspan="2">S.No</th>
                                                                                <th rowspan="2">Weaver ID</th>
                                                                                <th rowspan="2">Name of the Weaver</th>
                                                                                <th rowspan="2">Loom ID</th>
                                                                                <th rowspan="2">Production ID</th>
                                                                            </tr>
                                                                        </thead>
                                                                        <tbody>
                                                                        <tr>
                                                                            <td>1</td>
                                                                            <td>01280</td>
                                                                            <td>Manu</td>
                                                                            <td>1256</td>
                                                                            <td>120</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>1</td>
                                                                            <td>01280</td>
                                                                            <td>Manu</td>
                                                                            <td>1256</td>
                                                                            <td>120</td>
                                                                        </tr>
                                                                        </tbody>
 
                                                                    </table>

                                                                </div>
                                                        </div>
                                                    </div>
                                                </div>
                                               
                                            </div>





  <%--  <script type="text/javascript" src=" https://code.jquery.com/jquery-3.5.1.js"></script> 
<script type="text/javascript" src="https://cdn.datatables.net/1.13.1/js/jquery.dataTables.min.js"></script> 
<script type="text/javascript" src="https://cdn.datatables.net/buttons/2.3.2/js/dataTables.buttons.min.js"></script> 
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script> 
<script type="text/javascript" src=" https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script> 
<script type="text/javascript" src="https://cdn.datatables.net/buttons/2.3.2/js/buttons.html5.min.js"></script> --%>


    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('#tabledata').DataTable({

                dom: 'Bfrtip',
              
                buttons: [
                    {
                        extend: 'copyHtml5',
                        text: '<i class="fa fa-files-o"></i>',
                        titleAttr: 'Copy'
                    },
                    {
                        extend: 'excelHtml5',
                        text: '<i class="fa fa-file-excel-o"></i>',
                        titleAttr: 'Excel'
                    },
                    {
                        extend: 'csvHtml5',
                        text: '<i class="fa fa-file-text-o"></i>',
                        titleAttr: 'CSV'
                    },
                    {
                        extend: 'pdfHtml5',
                        text: '<i class="fa fa-file-pdf-o"></i>',
                        titleAttr: 'PDF'
                    }
                ]
            });
        });
    </script>

</asp:Content>
