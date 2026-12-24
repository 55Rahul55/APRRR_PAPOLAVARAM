<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Organogram.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Organogram" %>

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

            <script src="/APRR_PAPOLAVARAM/assets/js/header.js"></script>
            <div style="width: 100%" class="m-50-0">
                <div class="container">
                    <div class="">
                        <div class="col-xl-12">
                            <h3 class="contacts">Organogram</h3>
                            <div class="card">
                                <div class="card-body" style="padding: 5px;">

                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px;">
                                        <div class="row">
                                            <div class="col-md-6" style="border-right: 1px solid #ccc">
                                                <img src="/APRR_PAPOLAVARAM/assets/images/ongram3.jpg" class="img-fluid leftimg" />
                                            </div>
                                            <div class="col-md-6">
                                                <img src="/APRR_PAPOLAVARAM/assets/images/ongram1.jpg" class="img-fluid" />
                                            </div>
                                        </div>


                                    </div>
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
    <script src="/APRR_PAPOLAVARAM/assets/js/particle-int.js"></script>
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
</body>
</html>
