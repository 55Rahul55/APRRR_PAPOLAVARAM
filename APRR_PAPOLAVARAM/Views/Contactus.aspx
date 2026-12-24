<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Contactus.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Contactus" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="HandheldFriendly" content="true" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
   <link rel="icon" href="/APRRPACK/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="/APRRPACK/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/animate.min.css" />
    <link href="/APRRPACK/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/style.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/color.css" />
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
            margin-top: 50px;
        }
        /*.copyright {
            position: absolute !important;
            bottom: 0px;
        }*/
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
</head>
<body>
    <form id="form1" runat="server">
        <main>

            <script src="/APRRPACK/assets/js/header.js"></script>
        <div style="width:100%">
            <div class="container">
                <div class="col-md-12">
                    <h3 class="contacts">Contact Us</h3>
                    <div class="card" style="border: none;">
                        <div class="card-body" style="padding: 0px;">
                            <div class="table-responsive">
                             <table id="tblRequisition" class="table table-bordered table-striped " cellspacing="0" style="margin-bottom: 10px;">
                                    <thead>
                                        <tr>
                                            <th rowspan="2">S.No</th>
                                            <th rowspan="2">Designation</th>
                                            <th rowspan="2">Name of the Officer</th>
                                            <th colspan="2">Phone No.</th>

                                        </tr>

                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td>1</td>
                                            <td>Commissioner</td>
                                            <td>Dr. Sreedhar Cherukuri, I.A.S.</td>
                                            <td>08662956145</td>
                                        </tr>
                                        <tr>
                                            <td>2</td>
                                            <td>Joint Director -1</td>
                                            <td>Sri. M.Visweswaranaidu, Special Deputy Collector</td>
                                            <td>7993456140</td>
                                        </tr>
                                        <tr>
                                            <td>3</td>
                                            <td>Joint Director -2</td>
                                            <td>Smt. A.Lakshmi Kumari, Special Deputy Collector</td>
                                            <td>9676817863</td>
                                        </tr>
                                        <tr>
                                            <td>4</td>
                                            <td>Office Superintendent</td>
                                            <td>Smt. B.Suguna , Tahsildar</td>
                                            <td>8008227796</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                    <br />
                    <div class="card" style="">
                        <div class="card-body" style="padding: 0px;">
                            <div style="background-color: #003f6f; padding: 10px; margin-bottom: 5px;">
                                <h5 class="m-0" style="color: #FFF;">Office Address</h5>
                            </div>
                            <div class="row" style="padding: 0px 5px;">
                                <div class="col-xs-12 col-sm-7 col-md-7 col-lg-7">
                                    <address>
                                        <p style="padding-left: 30px;margin: 0px;position: relative;font-size: 20px;line-height: 30px;font-weight:600;color: #003f6f;"><i class="fa fa-home" style="position: absolute; left: 0px;top: 3px;color: #ff5e15;"></i> O/o The Commissioner R&R<br />
                                        Venkata NovusElite 1st Floor,<br />
                                        Opp Andhra Hospital, Gollapudi,<br />
                                        Vijayawada - 521225,<br />
                                        Andhra Pradesh</p>
                                    </address>
                                </div>
                                <div class="col-xs-12 col-sm-5 col-md-5 col-lg-5">
                                    <iframe src="https://www.google.com/maps/embed?pb=!1m14!1m8!1m3!1d15299.183248652698!2d80.5854054!3d16.5364029!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x0%3A0xb1d249016c1f1ac6!2sCommissioner%20R%26R!5e0!3m2!1sen!2sin!4v1675765214410!5m2!1sen!2sin" width="600" height="250" style="border:0;" allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>
                                </div>
                            </div>
                        </div>
                   </div>
                    <br />
                    <br />
                    <br />
                </div>
            </div>
        </div>

             <script src="/APRRPACK/assets/js/footer.js"></script>

        </main>
    </form>
     <%--<script src="../assets/js/jquery.min.js"></script>
    <script src="../assets/js/bootstrap.min.js"></script>--%>
   <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/bootstrap.bundle.min.js"></script>
    
    <script src="/APRRPACK/assets/js/popper.min.js"></script>
    <script src="/APRRPACK/assets/js/wow.min.js"></script>
    <script src="/APRRPACK/assets/js/counterup.min.js"></script>
    <script src="/APRRPACK/assets/js/jquery.fancybox.min.js"></script>
    <script src="/APRRPACK/assets/js/perfect-scrollbar.min.js"></script>
    <script src="/APRRPACK/assets/js/slick.min.js"></script>
    <script src="/APRRPACK/assets/js/particles.min.js"></script>
    <script src="/APRRPACK/assets/js/particle-int.js"></script>
    <script src="/APRRPACK/assets/js/custom-scripts.js"></script>
    <%--<script src="/APRRPACK/assets/js/main.js"></script>--%>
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
</body>    
</html>
