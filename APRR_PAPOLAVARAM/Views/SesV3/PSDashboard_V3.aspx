<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="PSDashboard_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PSDashboard_V3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
           <link href="../Styles/Datatables/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/buttons.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/font-awesome.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/fixedHeader.dataTables.min.css" rel="stylesheet" />
    <script src="../assets/assets/js/jquery-3.6.0.min.js"></script>

    <style type="text/css">
        a {
            text-decoration: none !important;
        }

        .viewempty {
            text-decoration: underline !important;
        }
        /*new button changes*/
        button.dt-button {
            background: transparent !important;
            border: none !important;
            /*padding: 10px !important;*/
            margin: 0px !important;
            line-height: 0px !important;
            height: 32px !important;
        }

            button.dt-button:not(:last-child) {
                border-right: 1px solid #918c8c !important;
            }

        div.dt-buttons {
            margin-left: 155px;
            border: 1px solid #918c8c;
            border-radius: 8px;
            background: transparent;
            /*padding: 0px 15px;*/
            line-height: 25px;
        }
        /*new  button changes*/
    </style>
    <style>
        .dt-button.buttons-columnVisibility {
            background: #0f63ad !important;
            color: #fff !important;
        }

        .dt-button.active {
            background: #ccc !important;
            color: #111 !important;
        }

        /*table.dataTable tbody tr {
            background-color: white;
        }*/

        .dataTable thead th {
            border-bottom: 1px solid #fff;
        }

        button.dt-button {
            color: #111 !important;
            /*background: #fff !important;*/
            /*border: 1px solid #fff !important;*/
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

        button.dt-button i.fa fa-text-o {
            color: black;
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

        button.dt-button i.fa-th {
            color: black;
        }

        /*nagu changes*/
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

        /*.table tbody tr {
        }*/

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
        /*.dataTable thead th {
            border-bottom: 1px solid #fff;
        }*/
        /*.dataTable thead th {
            border-bottom: 1px solid #fff;
        }

        table.dataTable tbody tr:nth-child(even) {
            background-color: #f5f5f5 !important;
        }*/
        /*table.dataTable tbody tr:nth-child(odd)
       {
          background-color:#f1f1f1 !important;
       }*/

        /*#tabledata thead tr th:nth-child(0) {
            width: 30px;
            min-width: 30px;
            max-width: 30px;
        }*/
        .table-bordered > :not(caption) > * > * {
            border-width: 1px 1px;
        }

        /*#tabledata thead tr th:nth-child(1) {
            width: 50px;
            min-width: 145px;
            max-width: 145px;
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
            min-width: 184px;
            max-width: 184px;
        }

        #tabledata thead tr th:nth-child(5) {
            width: 150px;
            min-width: 184px;
            max-width: 184px;
        }

        #tabledata thead tr th:nth-child(6) {
            width: 230px;
            min-width: 230px;
            max-width: 230px;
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

            */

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

        /*@media (min-width: 769px) {
            .logo {
                min-height: 90px !important;
            }
        }*/
        /*@media (min-width: 769px) {
            .logo {
                min-height: auto !important;
            }
        }*/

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
            min-width: 250px;
        }

            nav > div ul ul li {
                font-size: 14px;
            }

                nav > div ul ul li:hover a:before {
                    left: 1.5rem;
                }

                nav > div ul ul li a {
                    padding: 10px 20px;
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

        .dataTable tbody tr td,
        .dataTable thead tr th {
            font-family: 'Poppins' !important;
            font-weight: 100 !important;
            font-size: 12px !important;
        }

        .dataTable thead tr td {
            color: #111 !important;
        }

        tr.odd {
            background: #f5f5f5 !important;
        }
        /*tr.even {
            background: #f9f9f9 !important;
        }*/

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
                top: 10px !important;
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

        - @font-face {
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
            padding-top: 25px;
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
            width: 14.28%;
            padding: 5px;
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
            /*font-weight: 600;*/
            font-size: 30px;
            vertical-align: middle;
            color: #fff;
        }

        .card-text:last-child {
            margin-bottom: 0;
            color: #fff;
            font-size: 15px !important;
        }

        /*.bg-gradient-danger {
            background: -webkit-gradient(linear, left top, right top, from(#fd868b), to(#cb2e34)) !important;
            background: linear-gradient(to right, #fd868b, #cb2e34) !important;
        }*/

        .bg-gradient-info {
            background: -webkit-gradient(linear, left top, right top, from(#90caf9), color-stop(99%, #047edf)) !important;
            background: linear-gradient(to right, #90caf9, #047edf 99%) !important;
        }

        /*.bg-gradient-success {
            background: -webkit-gradient(linear, left top, right top, from(#9d67eb), to(#5b04db)) !important;
            background: linear-gradient(to right, #9d67eb, #5b04db) !important;
        }*/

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

        /*.fs-12 {
            font-size: 20px !important;
        }

        .fs-10 {
            font-size: 11px !important;
        }*/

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

        /*@media (min-width: 769px) {
            .logo {
                height: 90px !important;
                min-height: 90px !important;
                max-height: 90px !important;
            }
        }*/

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



        nav > div ul ul {
            min-width: 270px !important;
        }

        body {
            background-color: #fff !important;
        }

        /*.menu-wrap {
            display: none;
        }*/
        .menu-wrap nav {
            height: auto !important;
        }

        nav > div > ul > li {
            line-height: 1.875rem;
        }

        .paginate_button {
            color: #fff !important;
        }

        .paging_simple_numbers {
            background-color: #e0d4d4 !important;
            /*background-color: #003f6f !important;*/
            border-radius: 20px !important;
            padding: 2px !important;
        }

        .paginate_button.current {
            background-color: #fff !important;
        }

        .paginate_button {
            padding: 8px !important;
            line-height: 10px !important;
        }
        /*.paging_simple_numbers *,
       .paging_simple_numbers a {
        color: #fff !important;
       }*/


        .showhand {
            cursor: pointer;
        }

        .menu-wrap {
            background-color: #aba6a62b !important;
            margin-top: 0px;
            padding: 3px;
        }

        .header-right-btns {
            margin-top: 0px !important;
        }

        nav > div > ul > li {
            margin-right: 6px !important;
            background-color: #245076 !important;
            padding: 3px 14px !important;
            border-radius: 5px !important;
        }

        .headertoggle i {
            font-size: 14px !important;
            background-color: #fff;
            padding: 3px;
            color: #245076;
            margin-right: 10px;
            border-radius: 20px;
            height: 20px;
            width: 20px;
            text-align: center;
        }
    </style>
       <style>
            i.nicon {
                background: #fff;
                color: indigo;
                border-radius: 50%;
                height: 20px;
                width: 20px;
                font-size: 10px;
                text-align: center;
                padding-top: 4px;
            }

            .box1 {
                border: 1px solid #ddd;
                border-radius: 10px;
            }

            .cardheading {
                padding: 8px;
                border-top-right-radius: 6px;
                border-top-left-radius: 6px;
                text-align: center;
                margin: 0px;
                font-weight: 100 !important;
                text-transform: uppercase;
            }

            .dflex1 {
                display: flex;
                justify-content: space-around;
                text-align: center;
                color: #fff;
                padding: 5px;
                /*background-color: #255e91;
                background-color: #9a55ff;*/
                /*background-color: #6ec362;*/
                background-color: #f37079 !important;
            }

            .d-flex2 {
                display: flex;
                justify-content: space-around;
                align-items: center;
            }

            .p10 {
                /*padding: 2px;*/
                padding: 0px;
            }

            .d-flex2 table tbody tr td:first-child {
                width: 30%;
            }

            .d-flex2 table tbody tr td:last-child {
                width: 70%;
            }

            .d-flex2 table tbody tr:first-child td {
                font-weight: bold !important;
            }

            .d-flex2 table tbody tr td {
                text-align: center;
            }

            .d-flex2 div:first-child {
                border-bottom-left-radius: 6px;
                border-right: 1px solid #fff;
            }

            .d-flex2 div:last-child {
                border-bottom-right-radius: 6px;
            }

            .d-flex2 table tbody,
            .d-flex2 table tr,
            .d-flex2 table td {
                border-style: none !important;
            }

                .d-flex2 table tbody tr:first-child {
                    /*border-bottom: 1px dashed #fff !important;*/
                    border-bottom: 1px solid #fff !important;
                }

            /*  .d-flex2 table tbody tr:first-child td:last-child,
                    .d-flex2 table tbody tr:last-child td:last-child {
                        border-left: 1px dashed #fff !important;
                    }*/

            .fa-pencil {
                font-size: 13px;
                background: #fff;
                border-radius: 50%;
                padding: 2px;
                height: 17px;
                width: 17px;
                color: #a272df;
            }

            .d-flex2 table tbody tr:first-child td {
                font-size: 15px !important;
            }

            .d-flex2 table tbody tr:last-child td {
                font-size: 17px !important;
            }

            .bg-gradient-primary1 {
                /*background-color: #245076 !important;*/
                background-color: #183d5c !important;
                color: #fff !important;
            }
        </style>
    <%-- styles for this page only ends --%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="container">
        <%-- dashboard 4 boxes starts --%>
        <asp:HiddenField ID="hdnDistrict" runat="server" />
        <asp:HiddenField ID="hdnProject" runat="server" />

        <div class="row" style="margin: 0px; margin-top: 15px; display: none;">
            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-success card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0"><i class="fa fa-users mdi-24px float-right"></i>
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblTotalRequisitions"></asp:Label>
                        </h2>
                        <h6 class="card-text fs-10">Total Requisitions</h6>
                    </div>
                </div>
            </div>
            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-primary card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0">
                            <img src="../assets/images/stamp.png" style="width: 25px; position: absolute; right: 7px;" />
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblApproved"></asp:Label>

                        </h2>

                        <h6 class="card-text fs-10">Approved</h6>
                    </div>
                </div>
            </div>

            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-danger card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0"><i class="fa fa-clock-o mdi-24px float-right"></i>
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblPending"></asp:Label></h2>
                        <h6 class="card-text fs-10">Pending</h6>
                    </div>
                </div>
            </div>

            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-info card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0"><i class="fa fa-bell mdi-24px float-right"></i>
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblPN"></asp:Label></h2>
                        <h6 class="card-text fs-10">PN</h6>
                    </div>
                </div>
            </div>
            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-success card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0"><i class="fa fa-book mdi-24px float-right"></i>
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblDD"></asp:Label></h2>
                        <h6 class="card-text fs-10">DD</h6>
                    </div>
                </div>
            </div>

            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-primary card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0">
                            <i class="fa fa-trophy mdi-24px float-right"></i>
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblAward"></asp:Label></h2>
                        <h6 class="card-text fs-10">Award</h6>
                    </div>
                </div>
            </div>

            <div class="stretch-card grid-margin1">
                <div class="card bg-gradient-info card-img-holder text-white">
                    <div class="card-body">
                        <img src="../assets/images/circle.svg" class="card-img-absolute" alt="circle-image" />
                        <h4 class="font-weight-normal mb-0"><i class="fa fa-inr mdi-24px float-right"></i>
                        </h4>
                        <h2 class="mb-2 gvdigital1 fs-12" style="font-size: 15px !important;">
                            <asp:Label runat="server" ID="lblPayments"></asp:Label></h2>
                        <h6 class="card-text fs-10">Payments</h6>
                    </div>
                </div>
            </div>
        </div>
        <%-- dashboard 4 boxes ends new code start --%>
        <br />
        <div class="d-flex mb-3" style="border-radius: 6px; background-color: #245076; padding: 0px; border-radius: 6px;">
            <%--<h5 class="text-white text-center">Total Projects</h5>--%>
            <div class="m-0 text-white d-flex justify-content-around align-items-center" style="margin: 0 auto; width: 40%; border-left: 6px solid #5f26a9; border-radius: 7px;">
                <div style="padding: 8px;">
                    <i class="fa fa-bar-chart nicon"></i>&nbsp;Total No of Projects :
                    <div class="gvdigital1" style="font-size: 17px; float: right; margin-left: 20px;">
                        <asp:Label runat="server" ID="lblTotalNoProjects"></asp:Label>
                    </div>
                </div>

                <div style="padding: 8px;">
                    <i class="fa fa-map nicon"></i>&nbsp;Extent&nbsp;(Acres) :
                    <div class="gvdigital1" style="font-size: 17px; float: right; margin-left: 20px;">
                        <asp:Label runat="server" ID="lblExtentAcres"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
        <div class="row m-0 alert alert-primary p-0 bg-gradient-primary mb-3" style="border-radius: 6px; display: none;">
            <div class="col-md-4 d-flex2 justitfy-content-center align-items-center" style="background-color: #a051f1 !important; border-top-left-radius: 6px; border-bottom-left-radius: 6px;">
                <h5 class="text-white text-center">Total Projects</h5>
            </div>
            <div class="col-md-8 d-flex2">
                <table class="table  text-white m-0">
                    <tr>
                        <td>No of Projects
                        </td>
                        <td>Extent (Acres)
                        </td>
                    </tr>
                    <tr>
                        <td class="gvdigital1">3</td>
                        <td class="gvdigital1">2300</td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="row">
            <div class="col-md-4 mb-3">
                <div class="box1">
                    <div class="card">
                        <h6 class="c1 cardheading text-white bg-gradient-primary1">Requisitions</h6>
                        <div class="dflex1" style="background-color: #f57719 !important;">
                            <span>Approved <i class="fa fa-check-circle"></i></span>
                            <span>Pending  <i class="fa fa-pencil"></i></span>
                        </div>
                        <div class="d-flex2">
                            <%--<div class="bg-gradient-success text-white p10" style="width: 50%; background-color: #ff8932 !important;">--%>
                            <div class="text-white p10" style="width: 50%; background-color: #ff8932 !important;">
                                <table class="table  text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>

                                    <tr>
                                        <td>3
                                        </td>
                                        <td>405915
                                        </td>
                                    </tr>

                                    <tr>
                                        <td class="gvdigital1">
                                            <%-- <a href="/APRR_PAPOLAVARAM/Views/ColReqRpt.aspx">--%>
                                            <%--<strong class="showhand" id="requisitioncount" onclick="return RequisitionCount();">--%>
                                            <asp:LinkButton runat="server">
                                                <asp:Label runat="server" ID="lblRequisitionApprovedCount"></asp:Label>
                                            </asp:LinkButton>

                                            <%--</strong>--%>


                                          
                                        </td>

                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblRequisitionApprovedExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                            <%-- <div class="bg-gradient-danger text-white p10" style="width: 50%; background-color: #ff8932 !important;">--%>
                            <div class="text-white p10" style="width: 50%; background-color: #ff8932 !important;">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                     <tr>
                                        <td>1
                                        </td>
                                        <td>1.021
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="gvdigital1">
                                            <%--<asp:LinkButton runat="server" ID=""></asp:LinkButton>--%>
                                            <asp:Label runat="server" ID="lblRequisitionPendingCount"></asp:Label>

                                        </td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblRequisitionPendingExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--   <div class="col-md-4">
                <div class="box1">
                    <div class="card">
                        <h6 class="c1 cardheading text-white bg-gradient-primary1">SIA</h6>
                        <div class="dflex1">
                            <span>Approved <i class="fa fa-check-circle"></i></span>
                            <span>Pending  <i class="fa fa-pencil"></i></span>
                        </div>
                        <div class="d-flex2">
                            <div style="width: 50%;" class="bg-gradient-success text-white p10">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblSIAApprovedCount"></asp:Label></td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblSIAApprovedExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 50%;" class="bg-gradient-danger text-white p10">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblSIAPendingCount"></asp:Label></td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblSIAPendingExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>--%>
            <div class="col-md-4 mb-3">
                <div class="box1">
                    <div class="card">
                        <h6 class="c1 cardheading text-white bg-gradient-primary1">Preliminary Notifications</h6>
                        <div class="dflex1" style="background-color: #3aa555 !important;">
                            <span>Approved <i class="fa fa-check-circle"></i></span>
                            <span>Pending  <i class="fa fa-pencil"></i></span>
                        </div>
                        <div class="d-flex2">
                            <div style="width: 50%; background-color: #44c364;" class="text-white p10">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>3
                                        </td>
                                        <td>4.59
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="gvdigital1">
                                            <asp:LinkButton runat="server">
                                                <asp:Label runat="server" ID="lblPNApprovedCount"></asp:Label>
                                            </asp:LinkButton>
                                        </td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblPNApprovedExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                            <div style="width: 50%; background-color: #44c364;" class="text-white p10">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>1
                                        </td>
                                        <td>2.366
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblPNPendingCount"></asp:Label></td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblPNPendingExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-4 mb-3">
                <div class="box1">
                    <div class="card">
                        <h6 class="c1 cardheading text-white bg-gradient-primary1">Declarations</h6>
                        <div class="dflex1" style="background-color: #3f26bf !important;">
                            <span>Approved <i class="fa fa-check-circle"></i></span>
                            <span>Pending  <i class="fa fa-pencil"></i></span>
                        </div>
                        <div class="d-flex2">
                            <%--<div style="width: 50%;" class="bg-gradient-success text-white p10">--%>
                            <div style="width: 50%; background-color: #593ee1;" class="text-white p10">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                     <tr>
                                        <td>3
                                        </td>
                                        <td>4.59
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="gvdigital1">
                                            <asp:LinkButton runat="server">
                                                <asp:Label runat="server" ID="lblDDApprovedCount"></asp:Label>
                                            </asp:LinkButton>
                                        </td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblDDApprovedExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                            <%--<div style="width: 50%;" class="bg-gradient-danger text-white p10">--%>
                            <div style="width: 50%; background-color: #593ee1;" class="text-white p10">
                                <table class="table table-bordered text-white m-0">
                                    <tr>
                                        <td>No.
                                        </td>
                                        <td>Extent (Acres)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>2
                                        </td>
                                        <td>1.93
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblDDPendingCount"></asp:Label></td>
                                        <td class="gvdigital1">
                                            <asp:Label runat="server" ID="lblDDPendingExtent"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </div>
</asp:Content>
