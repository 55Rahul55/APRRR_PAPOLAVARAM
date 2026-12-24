<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DataReceivedfromMobileApplication_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.DataReceivedfromMobileApplication_V3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
     <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/animate.min.css" />
    <link href="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/style.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/color.css" />
    <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />
    <style>
        /*header {
            height: 150px;
        }*/
        
        .contacts {
            text-align: center;
            color: #fff;
            margin: 10px 0px;
            background: #003f6f;
            margin-top: 50px !important;
        }
        
        .card table tr td:first-child,.card table tr td:last-child {
            text-align: center;
        }
        .card table thead{
            color: #fff;
            background: #003f6f;
        }
         body {
            min-height:100vh;
        }
    </style>  
    <style>
        /*only for before login css requiring body*/
.header-right-btns > ul > li:hover > a {
    color: #fff !important;
}
@media (min-width: 968px) {
    
    .header-right-btns.headertoggle {
        display: flex !important;
        gap: 40px;
    }

    .header-right-btns.headertoggle > ul.list-unstyled {
        background-color: #ff5e15;
        padding: 0px 10px;
        border-radius: 40px;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
        color: #fff;
        line-height: 30px;
        font-weight: 400;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
        min-width: 250px !important;
    }
}

@media (max-width: 768px) {
    .header-right-btns.headertoggle {
        display: flex !important;
    }
}
@media (max-width: 968px) {
    .header-right-btns.headertoggle {
        display: block;
        gap: 40px;
    }

    .header-right-btns.headertoggle ul.list-unstyled {
        background-color: #ff5e15;
        padding: 0px 5px;
        border-radius: 40px;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
        color: #fff;
        line-height: 30px;
        font-weight: 400;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
        min-width: 250px !important;
    }
}
    </style>
    <style>
        .table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }
        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }
    </style>
    <style>
        .para{word-break:break-all}
        .form-control {
            background-color: transparent;
            border: 1px solid #5a688f;
        }
        header .menu-wrap{background-image: linear-gradient(90deg , rgba(0 , 63 , 111) 36% ,rgba(75, 209, 80)) 100%);}
        
        .solutions-list > li > h4 {
            color: #fff;
        }
        @media (min-width: 768px) {
            .logo
                {
                    min-height:50px;
                }
            
            
        }
        @media (min-width: 769px) {
            .logo
                {
                    min-height:115px;
                }
        }
        @media(max-width:480px){
            .left-img{width:50% !important}
            .right-img{width:50% !important}
        }
        p {
            text-align:justify;
            text-justify:inter-word;
        }
         @media screen and (max-width:968px) {
            .menu-wrap{
               
                padding:23px !important;
                margin-top:0px !important;
            }
                nav .list-unstyled{
                    z-index:1111;
                }
        }
         .text-right{
         text-align:right;
         }
         .text-center{
         text-align:center
         }
    </style>
    <style>
        /*only for before login css requiring body*/
.header-right-btns > ul > li:hover > a {
    color: #fff !important;
}
@media (min-width: 968px) {
    
    .header-right-btns.headertoggle {
        display: flex !important;
        gap: 40px;
    }

    .header-right-btns.headertoggle > ul.list-unstyled {
        background-color: #ff5e15;
        padding: 0px 10px;
        border-radius: 40px;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
        color: #fff;
        line-height: 30px;
        font-weight: 400;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
        min-width: 250px !important;
    }
}

@media (max-width: 768px) {
    .header-right-btns.headertoggle {
        display: flex !important;
    }
}
@media (max-width: 968px) {
    .header-right-btns.headertoggle {
        display: block;
        gap: 40px;
    }

    .header-right-btns.headertoggle ul.list-unstyled {
        background-color: #ff5e15;
        padding: 0px 5px;
        border-radius: 40px;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
        color: #fff;
        line-height: 30px;
        font-weight: 400;
    }

    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
        min-width: 250px !important;
    }
}
/*table styles*/
.dataTable tbody tr td,
        .dataTable thead tr th {
            font-family: 'Poppins' !important;
            font-weight: 100 !important;
            font-size: 12px !important;
        }
.table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }
        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }
    </style>
    
</head>
<body>
    <form id="form1" runat="server">
        <main>

            <script src="/APRR_PAPOLAVARAM/assets/js/header.js"></script>
        <div style="width:100%">
            <div class="container" style="margin-bottom: 60px;">
                <div class="col-md-12">
                    <%--<h3 class="contacts">Publications of Notifications</h3>--%>
                    <div class="card" style="border: none !important;">
                        

                        <div class="card-body mt-5" style="padding: 0px;">
                        <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;">Data Received From Mobile Application</h6>
                        <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll;padding-bottom: 0px;">
                            <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                            <table id="tblPre" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                <thead>

                                    <tr>
                                        <th>S.No</th>
                                        <th>HOUSEHOLD ID</th>
                                        <th>PANCHAYAT_DR_NO </th>
                                        <th>HOUSE_TAX_ASSESSMENT_NO</th>
                                        <th>ELECTRICITY_CONSUMER_NO</th>
                                        <th>HOUSE_CONDITION</th>
                                        <th>CATTLSEHED</th>                                      
                                        <th >CREATED_BY</th>
                                          <th >CREATED_DATE</th>
                                          <th >IS_PRETTY_KIRANA_SHOP_AVAILABLE</th>
                                          <th >IS_TOILET_AVAILABLE</th>
                                          <th >IS_KITCHEN_AVAILABLE</th>
                                              <th >IS_TREES_AVAILABLE</th>
                                              <th >Survey_Stage_Completed</th>
                                         
                                    </tr>


                                   <%-- <tr>
                                        <th rowspan="2">S.No</th>
                                        <th rowspan="2">PN ID</th>
                                        <th rowspan="2">Project Name</th>

                                        <th rowspan="2">Name of The District</th>
                                        <th rowspan="2">Name of The Mandal</th>
                                         <th rowspan="2">Name of The Village</th>
                                         <th rowspan="2">Date of PN</th>

                                      <th rowspan="2">Name of the Agency/ Department</th>
                                        <th rowspan="2">Estimated Cost Of Project (Crs)</th>
                                        <th colspan="2">Total Land Area Required (In Acres)</th>
                                        <th rowspan="2">Download<i class="fa fa-download"></i></th>
                                    </tr>
                                    <tr>
                                        <th>Agriculture (In Acres)</th>
                                        <th>Non Agriculture (In Sq.Yards)</th>
                                    </tr>--%>
                                </thead>
                            </table>

                        </div>



                             <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll;padding-bottom: 0px;">
                            <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                            <table id="tblPre1" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                <thead>

                                    <tr>
                                      
                                        <th>HouseHole_ID ID</th>
                                        <th>DocumentId </th>
                                        <th>Filepath</th>
                                        <th>CreatedBy</th>
                                        <th>CreatedDate</th>
                                           <th>ColumnName</th>
                                       
                                         
                                    </tr>


                                   <%-- <tr>
                                        <th rowspan="2">S.No</th>
                                        <th rowspan="2">PN ID</th>
                                        <th rowspan="2">Project Name</th>

                                        <th rowspan="2">Name of The District</th>
                                        <th rowspan="2">Name of The Mandal</th>
                                         <th rowspan="2">Name of The Village</th>
                                         <th rowspan="2">Date of PN</th>

                                      <th rowspan="2">Name of the Agency/ Department</th>
                                        <th rowspan="2">Estimated Cost Of Project (Crs)</th>
                                        <th colspan="2">Total Land Area Required (In Acres)</th>
                                        <th rowspan="2">Download<i class="fa fa-download"></i></th>
                                    </tr>
                                    <tr>
                                        <th>Agriculture (In Acres)</th>
                                        <th>Non Agriculture (In Sq.Yards)</th>
                                    </tr>--%>
                                </thead>
                            </table>

                        </div>
                    </div>
                    </div>


                </div>
            </div>
        </div>


             <script src="/APRR_PAPOLAVARAM/assets/js/footer.js"></script>

        </main>
    </form>
     <%--<script src="../assets/js/jquery.min.js"></script>
    <script src="../assets/js/bootstrap.min.js"></script>--%>
   <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.bundle.min.js"></script>
    
    <script src="/APRR_PAPOLAVARAM/assets/js/popper.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/wow.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/counterup.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/jquery.fancybox.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/perfect-scrollbar.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/slick.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/particles.min.js"></script>
    <%--<script src="/APRR_PAPOLAVARAM/assets/js/particle-int.js"></script>--%>
    <script src="/APRR_PAPOLAVARAM/assets/js/custom-scripts.js"></script>
    <%--<script src="/APRR_PAPOLAVARAM/assets/js/main.js"></script>--%>
    <style>
    @media (max-width: 768px) {    
    .topbar {
            display: none !important;
        }
        nav {
            padding-left: 0px !important;
            height: 100%;
            
        }
        .menu-wrap {
            padding: 15px;
            background-color: #245076;
            
        }
        .menu-wrap nav {
            height: 100% !important;
            min-height: 100% !important;
        }
        .headertoggle {
            padding-right: 0px !important;
        }
        .feat-item {
            height: 100% !important;
        }
        .slick-dots > li button {
            background-color: var(--theme-color) !important;
        }
    }
    @media (max-width: 850px) {
        .feat-item {
            padding: 13rem 0 0rem !important;
        }
    }
</style>
    <script type="text/javascript">
                        var $affectedElements = $("*");
                        $affectedElements.each(function () {
                            var $this = $(this);
                            $this.data("orig-size", $this.css("font-size"));
                        });
        
                        $("#btn-increase").click(function () {
        
                            $("p, a, li, td, th, span, label").css("font-size", "15px");
        
                            $("h1, h2, h3, h4, h5, h6").css("font-size", "17px");
        
                        })
        
                        $("#btn-decrease").click(function () {
                            $("p, a, li, td, th, span, label").css("font-size", "12px");
        
                            $("h1, h2, h3, h4, h5, h6").css("font-size", "15px");
                        })
        
                        $("#btn-orig").click(function () {
                            $affectedElements.each(function () {
                                var $this = $(this);
                                $this.css("font-size", $this.data("orig-size"));
                            });
                        })
        
                        function changeFontSize(direction) {
                            $affectedElements.each(function () {
                                var $this = $(this);
                                $this.css("font-size", parseInt($this.css("font-size")) + direction);
                            });
                        }
        
        
        
                        $(".color1").click(function () {
                            $(".menu-wrap").css("background", "#e12454");
                            $(".topbar").css("background", "#e12454");
                            
        
                        });
                        $(".color2").click(function () {
                            $(".menu-wrap").css("background", "#5cb75c");
                            $(".topbar").css("background", "#5cb75c");
                        });
        
                        $(".color3").click(function () {
                            $(".menu-wrap").css("background", "#33b2dc");
                            $(".topbar").css("background", "#33b2dc");
                        });
                        $(".color4").click(function () {
                            $(".menu-wrap").css("background", "#245076");
                            $(".topbar").css("background", "#245076");
                        });
        
                        $(".nocolor").click(function () {
                            $("body").css({ "-moz-filter": "grayscale(0%)", "-webkit-filter": "grayscale(0%)", "filter": "white", "filter": "grayscale(0%)" });
        
                            $("body").css("background", "url(../images/bg-ts.jpg)");
        
                        });

                        $(".color1").click(function () {
                            $("body").css({ "-moz-filter": "grayscale(0%)", "-webkit-filter": "grayscale(0%)", "filter": "white", "filter": "grayscale(0%)" });

                            $("body").css("background", "url(../images/bg-ts.jpg)");

                        });
                    </script>	
    <style>
    @media (max-width: 768px) {    
    .topbar {
            display: none !important;
        }
        nav {
            padding-left: 0px !important;
            height: 100%;
            
        }
        .menu-wrap {
            padding: 15px;
            background-color: #245076;
            
        }
        .menu-wrap nav {
            height: 100% !important;
            min-height: 100% !important;
        }
        .headertoggle {
            padding-right: 0px !important;
        }
        .feat-item {
            height: 100% !important;
        }
        .slick-dots > li button {
            background-color: var(--theme-color) !important;
        }
    }
    @media (max-width: 850px) {
        .feat-item {
            padding: 13rem 0 0rem !important;
        }
    }
</style>
    <script type="text/javascript">
        $('.menu-item-has-children a').click(function () {
            //alert('hi');
            $('.menu-item-has-children ul').toggleClass('submenuvisible');
        });
    </script>
    <style>
        @media (max-width: 768px) {
            .menu-item-has-children ul.list-unstyled.submenuvisible {
                display: block !important;
            }

            .menu-item-has-children ul {
                display: none !important;
            }
        }
    </style>

    <script type="text/javascript">
        $(function () {
            GetData();
            GetDocumentsData();
        });
        //PreliminaryNotifications
               function GetDocumentsData() {

            $.ajax({
                type: "POST",
                url: "DataReceivedfromMobileApplication.aspx/GetsurveydataDocumentsReceivedfromMobile",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    var Result = response.d;
                    var table = $('#tblPre1').DataTable({
                        autoWidth: true,
                        bLengthChange: true,
                        lengthMenu: [[25, -1], [25, "All"]],
                        bFilter: true,
                        bSort: true,
                        bInfo:false,
                        data: Result,
                        "oLanguage": {
                            "sEmptyTable": "No Pending Requests"
                        },
                        bPaginate: true,
                      
                      
                        columns: [
                            
                                        { 'data': 'HouseHole_ID', 'className': 'text-center' },
                                       { 'data': 'DocumentId', 'className': 'text-center' },
                                       { 'data': 'Filepath', 'className': 'text-left' },
                                       { 'data': 'CreatedBy', 'className': 'text-left' },
                                       { 'data': 'CreatedDate', 'className': 'text-left' },
                                       { 'data': 'ColumnName', 'className': 'text-left' }
                                    
                                         //{
                                         //    'data': 'SNO',
                                         //    'data': 'Status',
                                         //    targets: -1, // Start with the last
                                         //    render: function (data, type, row, meta) {
                                         //        var url = row.URL;
                                         //        if (type === 'display') {
                                                     
                                         //            data = '<a id="viewreq" class="viewempty" style="color:blue;text-decoration: underline !important;" href="/APRR_PAPOLAVARAM/Views/Documents.aspx?' + url + '" target="_blank"> <i class="fa fa-file-pdf-o fa-2x pink" style="color:red;"></i></a>';
                                                  
                                         //        }
                                         //        return data;
                                         //    }
                                         //}

                        ]




                    });

                    
                },

                error: function (response) {
                    var Res = response;

                }


            });

        }
        function GetData() {

            $.ajax({
                type: "POST",
                url: "DataReceivedfromMobileApplication.aspx/GetsurveydataReceivedfromMobile",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    var Result = response.d;
                    var table = $('#tblPre').DataTable({
                        autoWidth: true,
                        bLengthChange: true,
                        lengthMenu: [[25, -1], [25, "All"]],
                        bFilter: true,
                        bSort: true,
                        bInfo:false,
                        data: Result,
                        "oLanguage": {
                            "sEmptyTable": "No Pending Requests"
                        },
                        bPaginate: true,
                        
                        //           SNo,RegistrationID,ProjectID,Project_Name
                        //,PNID,Agent_Dept_Name,DepartmentName,CategoryName
                        //,EstimatedCostOfProject,Date,[Status],Area_Agri_Land,Area_NonAgri_Land 
                      
                        columns: [
                            <%-- HOUSEHOLD_ID                     
                                       PANCHAYAT_DR_NO                  
                                       HOUSE_TAX_ASSESSMENT_NO          
                                       ELECTRICITY_CONSUMER_NO          
                                       HOUSE_CONDITION                  
                                       CATTLSEHED                       
                                       CREATED_BY                       
                                       CREATED_DATE                     
                                       IS_PRETTY_KIRANA_SHOP_AVAILABLE  
                                       IS_TOILET_AVAILABLE              
                                       IS_KITCHEN_AVAILABLE             
                                       IS_TREES_AVAILABLE               
                                       Survey_Stage_Completed  --%>      
                                        { 'data': 'HOUSEHOLD_ID', 'className': 'text-center' },
                                       { 'data': 'PANCHAYAT_DR_NO', 'className': 'text-center' },
                                       { 'data': 'HOUSE_TAX_ASSESSMENT_NO', 'className': 'text-left' },
                                       { 'data': 'ELECTRICITY_CONSUMER_NO', 'className': 'text-left' },
                                       { 'data': 'HOUSE_CONDITION', 'className': 'text-left' },
                                       { 'data': 'CATTLSEHED', 'className': 'text-left' },
                                       { 'data': 'CREATED_BY', 'className': 'text-left' },
                                       { 'data': 'CREATED_DATE', 'className': 'text-right' },
                                        { 'data': 'IS_PRETTY_KIRANA_SHOP_AVAILABLE', 'className': 'text-left' },
                                        { 'data': 'IS_TOILET_AVAILABLE', 'className': 'text-right' },
                                       { 'data': 'IS_KITCHEN_AVAILABLE', 'className': 'text-right' },
                                        { 'data': 'IS_TREES_AVAILABLE', 'className': 'text-right' },
                                        { 'data': 'Survey_Stage_Completed', 'className': 'text-left' }
                                         //{
                                         //    'data': 'SNO',
                                         //    'data': 'Status',
                                         //    targets: -1, // Start with the last
                                         //    render: function (data, type, row, meta) {
                                         //        var url = row.URL;
                                         //        if (type === 'display') {
                                                     
                                         //            data = '<a id="viewreq" class="viewempty" style="color:blue;text-decoration: underline !important;" href="/APRR_PAPOLAVARAM/Views/Documents.aspx?' + url + '" target="_blank"> <i class="fa fa-file-pdf-o fa-2x pink" style="color:red;"></i></a>';
                                                  
                                         //        }
                                         //        return data;
                                         //    }
                                         //}

                        ]




                    });

                    
                },

                error: function (response) {
                    var Res = response;

                }


            });

        }
    </script>
     <!--------------------------New Datatables Files----------------------------------------->
  
   <%-- <script src="../Styles/Datatables/jquery-3.5.1.js"></script>--%>
    <script src="../Styles/Datatables/jquery.dataTables.min.js"></script>
    <script src="../Styles/Datatables/dataTables.buttons.min.js"></script>
    <script src="../Styles/Datatables/jszip.min.js"></script>
   <%-- <script src="../Styles/Datatables/pdfmake.min.js"></script>--%>
    <script src="../Styles/Datatables/vfs_fonts.js"></script>
    <script src="../Styles/Datatables/buttons.html5.min.js"></script>
    <script src="../Styles/Datatables/buttons.colVis.min.js"></script>
    <script src="../Styles/Datatables/buttons.print.min.js"></script>
    <script src="../Styles/Datatables/dataTables.fixedHeader.min.js"></script>
   
    <script src="../Styles/Datatables/jquery.table2excel.min.js"></script>

    <%-- scripts for data tables only --%>
    <link href="../Styles/Datatables/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/buttons.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/font-awesome.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/fixedHeader.dataTables.min.css" rel="stylesheet" />
    
</body>
</html>

