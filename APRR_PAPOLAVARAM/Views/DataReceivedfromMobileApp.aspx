<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DataReceivedfromMobileApp.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.DataReceivedfromMobileApp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
    <link rel="icon" href="/APRR/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="/APRR/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRR/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRR/assets/css/animate.min.css" />
    <link href="/APRR/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="/APRR/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRR/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRR/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRR/assets/css/style.css" />
    <link rel="stylesheet" href="/APRR/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRR/assets/css/color.css" />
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

        .card table tr td:first-child, .card table tr td:last-child {
            text-align: center;
        }

        .card table thead {
            color: #fff;
            background: #003f6f;
        }

        body {
            min-height: 100vh;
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
        .para {
            word-break: break-all;
        }

        .form-control {
            background-color: transparent;
            border: 1px solid #5a688f;
        }

        header .menu-wrap {
            background-image: linear-gradient(90deg, rgba(0, 63, 111) 36%,rgba(75, 209, 80)) 100%);
        }

        .solutions-list > li > h4 {
            color: #fff;
        }

        @media (min-width: 768px) {
            .logo {
                min-height: 50px;
            }
        }

        @media (min-width: 769px) {
            .logo {
                min-height: 115px;
            }
        }

        @media(max-width:480px) {
            .left-img {
                width: 50% !important;
            }

            .right-img {
                width: 50% !important;
            }
        }

        p {
            text-align: justify;
            text-justify: inter-word;
        }

        @media screen and (max-width:968px) {
            .menu-wrap {
                padding: 23px !important;
                margin-top: 0px !important;
            }

            nav .list-unstyled {
                z-index: 1111;
            }
        }

        .text-right {
            text-align: right;
        }

        .text-center {
            text-align: center;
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

            <script src="/APRR/assets/js/header.js"></script>
            <div style="width: 100%">
           <%--     <div class="container" style="margin-bottom: 60px;">--%>
                <div   style="margin-bottom: 60px;">
                    <div class="col-md-12">
                        <%--<h3 class="contacts">Publications of Notifications</h3>--%>
                    <%--    <div class="card" style="border: none !important;">--%>

                             <div style="border: none !important;">
                     

                            <div class="card-body mt-5" style="padding: 0px;">
                                <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;">Data Received From Mobile Application</h6>
                                      
                                <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                    <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                    <table id="tblPre" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                        <thead>

                                            <tr>

                                                <th>Household ID</th>
                                                <th>Panchayat Door Number </th>
                                                <th>House Tax Assessment Number</th>
                                                <th>Electricity Consumer Number</th>
                                                <th>House Condition</th>
                                                <th>Is Cattle Shed Available</th>
                                                <th>Created by</th>
                                                <th>Created Date</th>
                                                <th>Is Pretty Kirana Shop Available</th>
                                                <th>Is Toilet Available</th>
                                                <th>Is Kitchen Available</th>
                                                <th>Is Trees Available</th>
                                                <th>Survey Stage Completed</th>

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
                                <br />

                                <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;">Documents</h6>
                                <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                    <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                    <table id="tblPre1" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                        <thead>

                                            <tr>

                                                <th>Household ID</th>
                                                <th>Document ID </th>
                                                <th>Family Member_ID </th>
                                                <th>Filepath</th>
                                                <th>Created by</th>
                                                <th>Created Date</th>
                                                <th>Column Name</th>
                                                 <th>Is Active</th>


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



                                <br />

                                <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;">Beneficiary Data</h6>
                                <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                    <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                    <table id="tblPre2" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                        <thead>

                                            <tr>
                                                <th>Household ID	                             </th>
                                                <th>Name	                                     </th>
                                                <th>Gender	                                     </th>
                                                <th>Caste ID	                                     </th>
                                                <th>Subcaste ID	                                 </th>
                                                <th>Aadhar	                                     </th>
                                                <th>Ration Card	                                 </th>
                                                <th>Occupation ID	                             </th>
                                                <th>Is Disabled Person	                         </th>
                                                <th>Relation ID	                                 </th>
                                                <th>Education Qualification ID	                 </th>
                                                <th>Phone Number	                             </th>
                                                <th>Is Bank Details Available	                 </th>
                                                <th>Name of Bank	                             </th>
                                                <th>Name of Bank Branch	                         </th>
                                                <th>BANK_ACCOUNT	                             </th>
                                                <th>IFSC	                                     </th>
                                                <th>FATHER_NAME	                                 </th>
                                                <th>MOTHER_NAME	                                 </th>
                                                <th>MARRIED_STATUS	                             </th>
                                                <th>IS_MARRIAGE_CERT_AVAILABLE	                 </th>
                                                <th>FAMILY_REMARKS	                             </th>
                                                <th>SKILLS_REQUIRED	                             </th>
                                                <th>SKILLS_KNOWN	                             </th>
                                                <th>TRIBAL_TYPE	                                 </th>
                                                <th>TRIBAL_OPTION	                             </th>
                                                <th>PREFERTO_MANDAL	                             </th>
                                                <th>PREFERTO_HABITATIONS	                     </th>
                                                <th>PREFERTO_COLONY	                             </th>
                                                <th>PANCHAYAT_REMARKS	                         </th>
                                                <th>PANCHAYAT_DR_NO	                             </th>
                                                <th>HOUSE_TAX_ASSESSMENT_NO	                     </th>
                                                <th>ELECTRICITY_CONSUMER_NO	                     </th>
                                                <th>HOUSE_CONDITION	                             </th>
                                                <th>CATTLSEHED	                                 </th>
                                                <th>ANNUAL_INCOME_FAMILY	                     </th>
                                                <th>BACK_RATION_CARD_FILE	                     </th>
                                                <th>IS_VOTERCARD_AVAILABLE	                     </th>
                                                <th>IS_DRIVING_LICENSE_AVAILABLE	             </th>
                                                <th>IS_SCHOOL_TC_AVAILABLE	                     </th>
                                                <th>IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE	     </th>
                                                <th>IS_MARKS_LIST_AVAILABLE	                     </th>
                                                <th>IS_PAN_AVAILABLE	                         </th>
                                                <th>IS_PASSPORT_AVAILABLE	                     </th>
                                                <th>IS_PRETTY_KIRANA_SHOP_AVAILABLE	             </th>
                                                <th>IS_TOILET_AVAILABLE	                         </th>
                                                <th>IS_KITCHEN_AVAILABLE	                     </th>
                                                <th>IS_TREES_AVAILABLE	                         </th>
                                                <th>ANY_OTHER_ASSETS	                         </th>
                                                <th>DATEOFBIRTH	                                 </th>
                                                <th>IS_Residing_inthesameDoornumber	             </th>
                                                <th>ResidinginsameDoornumbersince	             </th>
                                                <th>OtherResidingAddress	                     </th>
                                                <th>TYPES_OF_DISABILITY	                         </th>
                                                <th>SADAREM_NUMBER	                             </th>
                                                <th>VOTER_ID	                                 </th>
                                                <th>Driving License Number	                     </th>
                                                <th>Pan Number	                                 </th>
                                                <th>Passport Number	                             </th>
                                                <th>Is Having Trade or Business	                 </th>
                                                <th>Type of Business	                         </th>
                                                <th>Business Description	                     </th>
                                                <th>Is Owner or Tenant	                         </th>
                                                <th>Area of Businessroom	                     </th>
                                                <th>Death Status	                             </th>
                                                <th>Date of Death	                                 </th>
                                                <th>Date of Marriage	                         </th>
                                                <th>Alternate Contact Number	                 </th>
                                                <th>Created Date	                             </th>
                                                <th>Created by                                   </th>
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

                                <br />

                                <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;">Family Details Data</h6>
                                  <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                    <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                    <table id="tblPre3" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                        <thead>

                                            <tr>

                                                <th>Household ID</th>
                                                <th>SubFamilyHead_ID </th>
                                                <th>Relation_ID </th>
                                                <th>Relation_ID </th>
                                                <th>Relation_ID </th>
                                                <th>Created by</th>
                                                <th>Name</th>
                                                <th>Name</th>


                                            </tr>
                                        </thead>
                                    </table>

                                </div>

                            </div>
                        </div>


                    </div>
                </div>
            </div>


            <script src="/APRR/assets/js/footer.js"></script>

        </main>
    </form>
    <%--<script src="../assets/js/jquery.min.js"></script>
    <script src="../assets/js/bootstrap.min.js"></script>--%>
    <script src="/APRR/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR/assets/bootstrap/bootstrap.bundle.min.js"></script>

    <script src="/APRR/assets/js/popper.min.js"></script>
    <script src="/APRR/assets/js/wow.min.js"></script>
    <script src="/APRR/assets/js/counterup.min.js"></script>
    <script src="/APRR/assets/js/jquery.fancybox.min.js"></script>
    <script src="/APRR/assets/js/perfect-scrollbar.min.js"></script>
    <script src="/APRR/assets/js/slick.min.js"></script>
    <script src="/APRR/assets/js/particles.min.js"></script>
    <%--<script src="/APRR/assets/js/particle-int.js"></script>--%>
    <script src="/APRR/assets/js/custom-scripts.js"></script>
    <%--<script src="/APRR/assets/js/main.js"></script>--%>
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
            GetBeneficiaryData();
            GetFamilyRelationsData();
        });

        function GetDocumentsData() {
            debugger
            $.ajax({
                type: "POST",
                url: "DataReceivedfromMobileApp.aspx/GetsurveydataDocumentsReceivedfromMobile",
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
                        bInfo: false,
                        data: Result,
                        "oLanguage": {
                            "sEmptyTable": "No Records Found!"
                        },
                        bPaginate: true,


                        columns: [

                                        { 'data': 'HouseHole_ID', 'className': 'text-center' },
                                       { 'data': 'DocumentId', 'className': 'text-center' },
                                        { 'data': 'FamilyMember_ID', 'className': 'text-center' },
                                       { 'data': 'Filepath', 'className': 'text-left' },
                                       { 'data': 'CreatedBy', 'className': 'text-left' },
                                       { 'data': 'CreatedDate', 'className': 'text-left' },
                                       { 'data': 'ColumnName', 'className': 'text-left' },
                                       { 'data': 'Is_Active', 'className': 'text-left' }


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
                url: "DataReceivedfromMobileApp.aspx/GetsurveydataReceivedfromMobile",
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
                        bInfo: false,
                        data: Result,
                        "oLanguage": {
                            "sEmptyTable": "No Records Found!"
                        },
                        bPaginate: true,


                        columns: [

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

                                         //            data = '<a id="viewreq" class="viewempty" style="color:blue;text-decoration: underline !important;" href="/APRR/Views/Documents.aspx?' + url + '" target="_blank"> <i class="fa fa-file-pdf-o fa-2x pink" style="color:red;"></i></a>';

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
        function GetBeneficiaryData() {

            $.ajax({
                type: "POST",
                url: "DataReceivedfromMobileApp.aspx/GetsurveydataofBeneficiaryfromMobile",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    var Result = response.d;
                    var table = $('#tblPre2').DataTable({
                        autoWidth: true,
                        bLengthChange: true,
                        lengthMenu: [[25, -1], [25, "All"]],
                        bFilter: true,
                        bSort: true,
                        bInfo: false,
                        data: Result,
                        "oLanguage": {
                            "sEmptyTable": "No Records Found!"
                        },
                        bPaginate: true,


                        columns: [


                        { 'data': 'HOUSEHOLD_ID', 'className': 'text-center' },
                        { 'data': 'NAME', 'className': 'text-center' },
                        {'data':'GENDER','className':'text-center'},
{'data':'CASTEID','className':'text-center'},
{'data':'SUB_CASTEID','className':'text-center'},
{'data':'AADHAR','className':'text-center'},
{'data':'RATION_CARD','className':'text-center'},
{'data':'OCCUPATIONID','className':'text-center'},
{'data':'IS_DISABLED_PERSON','className':'text-center'},
{'data':'RELATIONID','className':'text-center'},
{'data':'EDUCATION_QUALIFICATIONID','className':'text-center'},
{'data':'PHONE_NUMBER','className':'text-center'},
{'data':'IS_BANK_DETAILS_AVAILABLE','className':'text-center'},
{'data':'NAME_OF_BANK','className':'text-center'},
{'data':'NAME_OF_BANK_BRANCH','className':'text-center'},
{'data':'BANK_ACCOUNT','className':'text-center'},
{'data':'IFSC','className':'text-center'},
{'data':'FATHER_NAME','className':'text-center'},
{'data':'MOTHER_NAME','className':'text-center'},
{'data':'MARRIED_STATUS','className':'text-center'},
{'data':'IS_MARRIAGE_CERT_AVAILABLE','className':'text-center'},
{'data':'FAMILY_REMARKS','className':'text-center'},
{'data':'SKILLS_REQUIRED','className':'text-center'},
{'data':'SKILLS_KNOWN','className':'text-center'},
{'data':'TRIBAL_TYPE','className':'text-center'},
{'data':'TRIBAL_OPTION','className':'text-center'},
{'data':'PREFERTO_MANDAL','className':'text-center'},
{'data':'PREFERTO_HABITATIONS','className':'text-center'},
{'data':'PREFERTO_COLONY','className':'text-center'},
{'data':'PANCHAYAT_REMARKS','className':'text-center'},
{'data':'PANCHAYAT_DR_NO','className':'text-center'},
{'data':'HOUSE_TAX_ASSESSMENT_NO','className':'text-center'},
{'data':'ELECTRICITY_CONSUMER_NO','className':'text-center'},
{'data':'HOUSE_CONDITION','className':'text-center'},
{'data':'CATTLSEHED','className':'text-center'},
{'data':'ANNUAL_INCOME_FAMILY','className':'text-center'},
{'data':'BACK_RATION_CARD_FILE','className':'text-center'},
{'data':'IS_VOTERCARD_AVAILABLE','className':'text-center'},
{'data':'IS_DRIVING_LICENSE_AVAILABLE','className':'text-center'},
{'data':'IS_SCHOOL_TC_AVAILABLE','className':'text-center'},
{'data':'IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE','className':'text-center'},
{'data':'IS_MARKS_LIST_AVAILABLE','className':'text-center'},
{'data':'IS_PAN_AVAILABLE','className':'text-center'},
{'data':'IS_PASSPORT_AVAILABLE','className':'text-center'},
{'data':'IS_PRETTY_KIRANA_SHOP_AVAILABLE','className':'text-center'},
{'data':'IS_TOILET_AVAILABLE','className':'text-center'},
{'data':'IS_KITCHEN_AVAILABLE','className':'text-center'},
{'data':'IS_TREES_AVAILABLE','className':'text-center'},
{'data':'ANY_OTHER_ASSETS','className':'text-center'},
{'data':'DATEOFBIRTH','className':'text-center'},
{'data':'IS_Residing_inthesameDoornumber','className':'text-center'},
{'data':'ResidinginsameDoornumbersince','className':'text-center'},
{'data':'OtherResidingAddress','className':'text-center'},
{'data':'TYPES_OF_DISABILITY','className':'text-center'},
{'data':'SADAREM_NUMBER','className':'text-center'},
{'data':'VOTER_ID','className':'text-center'},
{'data':'DRIVING_LICENSE_NUMBER','className':'text-center'},
{'data':'PAN_NUMBER','className':'text-center'},
{'data':'PASSPORT_NUMBER','className':'text-center'},
{'data':'IS_HAVING_TRADE_OR_BUSINESS','className':'text-center'},
{'data':'TYPE_OF_BUSINESS','className':'text-center'},
{'data':'BUSINESS_DESCRIPTION','className':'text-center'},
{'data':'IS_OWNER_OR_TENANT','className':'text-center'},
{'data':'AREA_OF_BUSINESSROOM','className':'text-center'},
{'data':'Death_Status','className':'text-center'},
{'data':'DateofDeath','className':'text-center'},
{'data':'DateofMarriage','className':'text-center'},
{'data':'Alternative_ContactNumber','className':'text-center'},
                        { 'data': 'CREATED_DATE', 'className': 'text-center' },
                        { 'data': 'CREATED_BY', 'className': 'text-center' }




                        ]




                    });


                },

                error: function (response) {
                    var Res = response;

                }


            });

        }
        function GetFamilyRelationsData() {

            $.ajax({
                type: "POST",
                url: "DataReceivedfromMobileApp.aspx/GetsurveydataofFamilyMembersReceivedfromMobile",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    var Result = response.d;
                    var table = $('#tblPre3').DataTable({
                        autoWidth: true,
                        bLengthChange: true,
                        lengthMenu: [[25, -1], [25, "All"]],
                        bFilter: true,
                        bSort: true,
                        bInfo: false,
                        data: Result,
                        "oLanguage": {
                            "sEmptyTable": "No Records Found!"
                        },
                        bPaginate: true,


                        columns: [

                                        { 'data': 'HouseHole_ID', 'className': 'text-center' },
                                       { 'data': 'SubFamilyHead_ID', 'className': 'text-center' },
                                        { 'data': 'Relation_ID', 'className': 'text-center' },
                                        { 'data': 'Relation_ID', 'className': 'text-center' },
                                        { 'data': 'Relation_ID', 'className': 'text-center' },
                                       { 'data': 'CreatedBy', 'className': 'text-left' },
                                       { 'data': 'Name', 'className': 'text-left' },
                                       { 'data': 'Name', 'className': 'text-left' }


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
