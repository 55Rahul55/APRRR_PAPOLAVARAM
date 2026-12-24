<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
    <link rel="icon" href="/APRRPACK/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="/APRRPACK/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/animate.min.css" />

    <%-- <link rel="stylesheet" href="../assets/css/bootstrap.min.css" />--%>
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
    </style>
    <style>
        /*only for before login css requiring body*/
        .header-right-btns > ul > li:hover > a {
            color: #fff !important;
        }

        @media (min-width: 968px) {

            .header-right-btns.headertoggle {
                display: flex !important;
                gap: 10px;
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
        .footerlinks1{
            padding-left:0px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <main>

            <script src="/APRRPACK/assets/js/header.js"></script>

            <section style="margin-top: 31px;">
                <div class="container" style="box-shadow: 0 1px 6px 0 rgb(32 33 36 / 28%);">                
                    <div class="container" style="padding-bottom: 6px;">
                        <div class="serv-wrap text-center w-100" style="padding: 10px 0px 0px 10px;">
                            <div class="row res-caro2 doughnutgraphs">
                                <div class="col-md-2 col-sm-2 col-lg-2">
                                    <div class="w-100  blue-layer opc7 position-relative" style="padding: 0px;">
                                        <%--<div class="d-md-flex justify-content-center align-items-center gap2 m-0 p-1 text-white" style="background: #ff5e1f;">--%>
                                        <div>
                                        <h6 class="mb-4 text-black">Status of LA & RR</h6>
                                            <div class="form-group">
                                                <asp:DropDownList ID="ddlprojects" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                </asp:DropDownList>
                                                <asp:HiddenField runat="server" ID="hdnproject" />
                                            </div>
                                            <div class="form-group">
                                                <asp:DropDownList ID="ddldistricts" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                </asp:DropDownList>
                                                <asp:HiddenField runat="server" ID="hdndistrict" />
                                                <%-- <select class="form-control">
                                                                        <option>Select District</option>
                                                                        <option>All</option>
                                                                        <option>Some District</option>
                                                                    </select>--%>
                                            </div>
                                        </div>
                                        </div>

                                </div>
                                
                                <div class="col-md-5 col-sm-5 col-lg-5">
                                    <div class="sec-title-inner d-inline-block">
                                        <h6 class="mb-2">Land of Aquisition</h6>
                                        <div class="row">
                                            <div class="col-md-6"> 
                                                <div  id="divlandacqphy">
                                                     <canvas id="landOfAquisitionPhysical" style="width: 300px;height: 250px;"></canvas>
                                                </div>
                                               
                                                <div class="text-center mt-2">
                                                    <p>Physical: <span id="lbltotallandacqphysical"></span>(Acs)</p>
                                                </div>
                                            </div>
                                            <div class="col-md-6" >
                                                <div id="divlandacqfin">
                                                      <canvas id="landOfAquisitionFinancial" style="width: 300px;height: 250px;"></canvas>
                                                </div>
                                              
                                                <div class="text-center mt-2">
                                                    <p>Financial: <span id="lbltotallandacqfinancial"></span>(Crs)</p>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-5 col-sm-5 col-lg-5">
                                    <div class="sec-title-inner d-inline-block">
                                        <h6 class="mb-2">R&R</h6>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <div  id="divrrphy">
                                                    <canvas id="rrPhysical"  style="width: 300px;height: 250px;"></canvas>
                                                </div>
                                                
                                                <div class="text-center mt-2">
                                                    <p>PDF's: <span id="lblrrphysical"></span></p>
                                                </div>
                                            </div>
                                            <div class="col-md-6" >
                                                <div  id="divrrfin">
                                                    <canvas id="rrFinancial"  style="width: 300px;height: 250px;"></canvas>
                                                </div>
                                                
                                                <div class="text-center mt-2">
                                                    <p>Financial: <span id="lblrrfinancial"></span>(Crs)</p>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="facts-wrap thm-layer opc1 text-center position-relative overflow-hidden brd-rd5 w-100" style="margin-top: 0px; display: none;">
                            <div class="parallax-bg zoom-anim back-blend-multiply patern-bg thm-bg" style="background-image: url(../assets/images/pattern-bg1.png);"></div>
                            <div class="row">
                                <div class="col-md-3 col-sm-6 col-lg-3">
                                    <div class="fact-box w-100">
                                        <h2 class="mb-0"><span class="counter">18</span><sup>+</sup></h2>
                                        <h4 class="mb-0">Experience</h4>
                                    </div>
                                </div>
                                <div class="col-md-3 col-sm-6 col-lg-3">
                                    <div class="fact-box w-100">
                                        <h2 class="mb-0"><span class="counter">502</span><sup>+</sup></h2>
                                        <h4 class="mb-0">Complete Projects</h4>
                                    </div>
                                </div>
                                <div class="col-md-3 col-sm-6 col-lg-3">
                                    <div class="fact-box w-100">
                                        <h2 class="mb-0"><span class="counter">120</span><sup>+</sup></h2>
                                        <h4 class="mb-0">Works Employed</h4>
                                    </div>
                                </div>
                                <div class="col-md-3 col-sm-6 col-lg-3">
                                    <div class="fact-box w-100">
                                        <h2 class="mb-0"><span class="counter">12</span><sup>+</sup></h2>
                                        <h4 class="mb-0">Running Projects</h4>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
            <section >
                <div class="w-100 position-relative" style="padding: 30px 0px">
                    <div class="container">
                        <div class="blog-wrap w-100">
                            <div class="row notification-caro">
                                <div class="col-md-4 col-sm-4 col-lg-4">
                                    <div class="notifications-box w-100 text-center">
                                        <h4>Preliminary Notifications (PN)</h4>
                                        <div class="box">
                                            <div class="scroll1">
                                            <%--<marquee direction="up" onmouseover="this.stop();" onmouseleave="this.start();" loop="infinate">--%>
                                                <ul class="notlist">
                                                    <asp:Repeater ID="repnotification" runat="server">
                                                        <ItemTemplate>
                                                                <li>
                                                                      <a href="/APRRPACK/Views/Documents.aspx?<%#Eval("PNID") %>" target="_blank"><%#Eval("SNo") %>. <%#Eval("Project_Name") %> - <%#Eval("VillageName") %></a>
                                             
                                                               
                                                                 </li>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                              
                                                </ul>
                                            <%--</marquee>--%>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-4 col-lg-4">
                                    <div class="notifications-box w-100 text-center">
                                        <h4> Decelerations (DD)</h4>
                                        <div class="box">
                                            <div class="scroll2">
                                        <%--<marquee direction="up" onmouseover="this.stop();" onmouseleave="this.start();" loop="infinate" behavior="scroll">--%>
                                            <ul class="notlist">
                                                <asp:Repeater ID="Repdd" runat="server">
                                                    <ItemTemplate>
                                                            <li>
                                                                  <a href="/APRRPACK/Views/Documents.aspx?<%#Eval("DDID") %>" target="_blank"><%#Eval("SNo") %>. <%#Eval("Project_Name") %> - <%#Eval("VillageName") %></a>
                                                             </li>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                              
                                            </ul>
                                        <%--</marquee>--%>
                                        </div>
                                            </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-4 col-lg-4">
                                    <div class="notifications-box w-100 text-center">
                                        <h4>R&R Scheme</h4>
                                    <div class="box"><!-- Div that will hold the UL -->
                                        <div class="" style="display: flex;justify-content: center;align-items: center;">
                                            <p class="fw-bold  mt-5 text-danger">NO Data Avilable</p>
                                        </div>
                                   </div><!-- End Box -->
                                   </div>
                                </div>
                            </div>
                        </div>
                    </div>
               </div>
            </section>
            <section class="mt-2 mb-2" id="aboutsection" style="padding:20px 0px">
                <div class="w-100 position-relative" id="menuskip1">
                    <div class="container">
                        <div class="row">
                            <div class="col-md-7">
                            <div class="feat-wrap position-relative w-100">
                        <div class="feat-caro">
                            <!--<div class="feat-item">
                                <div style="margin-top: -173px">
                                    <img src="../assets/images/resources/slide.jpg" style="max-width: 100%" class="img-fluid" />
                                </div>
                            </div>-->
                            <div class="feat-item">
                                <div class="feat-img position-absolute img-fluid" style="background-image: url(../assets/images/resources/slider-4.jpg);"></div>
                                <div class="container">
                                    <div class="feat-cap">
                                        <%--<h2 class="mb-0">Resettlement.</h2>--%>
                                    </div>
                                </div>
                            </div>
                            <!--4-->
                            <div class="feat-item">
                                <div class="feat-img position-absolute img-fluid" style="background-image: url(../assets/images/resources/slider-5.jpeg);"></div>
                                <div class="container">
                                    <div class="feat-cap">
                                        <%--<h2 class="mb-0">Information <strong class="d-block thm-clr">Technology.</strong></h2>--%>
                                    </div>
                                </div>
                            </div>
                            <!--5-->
                            <!--1-->
                            <div class="feat-item">
                                <div class="feat-img position-absolute img-fluid" style="background-image: url(../assets/images/resources/slider-1.jpeg);"></div>
                                <div class="container">
                                    <div class="feat-cap">
                                        <%--<h2 class="mb-0">MIS for Efficient<strong class="d-block thm-clr">Government.</strong></h2>--%>
                                    </div>
                                </div>
                            </div>
                            <!--1-->
                            <div class="feat-item">
                                <div class="feat-img position-absolute img-fluid" style="background-image: url(../assets/images/resources/slider-2.jpeg);"></div>
                                <div class="container">
                                    <div class="feat-cap">
                                        <%--<h2 class="mb-0">Capacity Development & <strong class="d-block thm-clr">Livelihood Promotion.</strong></h2>--%>
                                    </div>
                                </div>
                            </div>
                            <!--2-->
                            <div class="feat-item">
                                <div class="feat-img position-absolute img-fluid" style="background-image: url(../assets/images/resources/slider-3.jpeg);"></div>
                                <div class="container">
                                    <div class="feat-cap">
                                        <%--<h2 class="mb-0">Rural <strong class="d-block thm-clr">Development.</strong></h2>--%>
                                    </div>
                                </div>
                            </div>
                            <!--3-->


                        </div>
                    </div>
                        </div>
                            <div class="col-md-5">
                            <div class="sec-title title-with-shape w-100" style="margin-bottom: 0px;">
                                <div class=" d-inline-block">
                                    <div>
                                        <span class="thm-clr d-block" style="margin-bottom: 0px;float: left;line-height: 37px;margin-right: 20px;"></span>
                                        <h3 class="mb-0">e-LARRM</h3>
                                        <div style="clear: both"></div>
                                    </div>
                                    <h6 class="m-0"><b style="color: #555 !important; font-weight: 600;">Land Acquisition and R&R Management</b></h6>

                                </div>
                               
                                <div class="para">
                                    <p style="text-indent: 60px; color: #111;">
                                        Government of Andhra Pradesh is planning to implement a user-friendly online ICT solution with the name “e LARRM" which will address the entire workflow of 
Land Acquisition (LA) and other related R&R implementation and management. This solution will host the details of each LA case including requisition, conduct 
of SIA and step by step of LA R&R process. The entire process of LA R&R shall be digitalized, processed online, Monitored and Managed by using Block Chain 
technology. For increasing the transparency and accountability in all its public dealing and considering that, as the host organization i.e., Commissionerate, 
R&R activities are directly linked to public welfare, the Commissioner, R&R desired to implement a user-friendly online ICT Solution that will address the entire 
workflow of Land Acquisition and other R&R related activities. The developed web portal will host the details of each acquisition case including notification of 
SIA and tracking the implementation process along with setting the audit trail etc.
                                    </p>
                                    <!--<p>
                                        <i class="fa fa-arrows"></i>To plan the resettlement and rehabilitation of Project Affected Families and Displaced Families including
                        special needs of Tribals and vulnerable sections
                                    </p>
                                    <p><i class="fa fa-arrows"></i>To provide better standard of living to PAFs/PDFs</p>
                                    <p><i class="fa fa-arrows"></i>To facilitate harmonious relationship between the requiring body and PAFs through mutual co-operation</p>-->
                                </div>
                            </div>
                        </div>
                        </div>
                    </div>
                </div>
            </section>
            <section style="margin-top: 20px; margin-bottom: 0px; display: none;">
                <div class="container">

                    <div class="row">
                        <div class="col-xs-12 col-sm-3">
                            <div class="dashboardbox">
                                <div class="innerbox">
                                    <div class="row" style="margin-bottom: 5px">
                                        <div class="col-xs-6 col-sm-6 left-img" style="padding: 3px">
                                            <img src="../assets/images/dashboardimg1.jpg" style="border-radius: 50%; border: 2px solid #fff">
                                        </div>

                                        <div class="col-xs-6 col-sm-6 right-img" style="padding: 5px">
                                            <p class="dashboardname">No.of Applications</p>
                                            <p class="dashboardvalue">53,478</p>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-xs-12 col-sm-3">
                            <div class="dashboardbox dashboardbox2 dashboardborder2">
                                <div class="innerbox">
                                    <div class="row" style="margin-bottom: 5px">


                                        <div class="col-xs-6 col-sm-6 left-img" style="padding: 5px">
                                            <p class="dashboardname">
                                                Resettlement
                                                <br>
                                                Applications
                                            </p>
                                            <p class="dashboardvalue">32,456</p>
                                        </div>

                                        <div class="col-xs-6 col-sm-6 right-img" style="padding: 3px">
                                            <img src="../assets/images/dashboardimg2.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right">
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-xs-12 col-sm-3">
                            <div class="dashboardbox dashboardborder3">
                                <div class="innerbox">
                                    <div class="row" style="margin-bottom: 5px">
                                        <div class="col-xs-6 col-sm-6 left-img " style="padding: 3px">
                                            <img src="../assets/images/dashboardimg3.jpg" style="border-radius: 50%; border: 2px solid #fff">
                                        </div>

                                        <div class="col-xs-6 col-sm-6 right-img" style="padding: 5px">
                                            <p class="dashboardname">No.of Approved Applications</p>
                                            <p class="dashboardvalue">45,340</p>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-xs-12 col-sm-3">
                            <div class="dashboardbox dashboardbox2 dashboardborder4">
                                <div class="innerbox">
                                    <div class="row" style="margin-bottom: 5px">


                                        <div class="col-xs-6 col-sm-6 left-img" style="padding: 5px">
                                            <p class="dashboardname">No.of Rejected Applications</p>
                                            <p class="dashboardvalue">8,200</p>
                                        </div>

                                        <div class="col-xs-6 col-sm-6 right-img" style="padding: 3px">
                                            <img src="../assets/images/dashboardimg4.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right">
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>



                </div>
            </section>
            <section style="display: none;">
                <div class="w-100 pt-100  position-relative" style="padding-top: 20px">
                    <div class="container">
                        <div class="about-wrap w-100" id="welcome-home">
                            <div class="row justify-content-center">
                                <div class="col-md-12 col-sm-12 col-lg-12">
                                    <div class="about-content-wrap w-100">
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12 col-lg-6">
                                                <div class="sec-title title-with-shape w-100">
                                                    <div class=" d-inline-block">
                                                        <span class="thm-clr d-block" style="margin-bottom: 10px">WELCOME TO </span>
                                                        <h3 class="mb-0">e-LARRM</h3>
                                                        <h6 class="m-0"><b style="color: #555 !important; font-weight: 600;">Land Acquisition and R&R Management</b></h6>
                                                    </div>
                                                    <br />
                                                    <br />
                                                    <div class="para">
                                                        <p>
                                                            Government of Andhra Pradesh is planning to implement a user-friendly online ICT solution with the name “e LARRM" which will address the entire workflow of 
Land Acquisition (LA) and other related R&R implementation and management. This solution will host the details of each LA case including requisition, conduct 
of SIA and step by step of LA R&R process. The entire process of LA R&R shall be digitalized, processed online, Monitored and Managed by using Block Chain 
technology. For increasing the transparency and accountability in all its public dealing and considering that, as the host organization i.e., Commissionerate, 
R&R activities are directly linked to public welfare, the Commissioner, R&R desired to implement a user-friendly online ICT Solution that will address the entire 
workflow of Land Acquisition and other R&R related activities. The developed web portal will host the details of each acquisition case including notification of 
SIA and tracking the implementation process along with setting the audit trail etc.
                                                        </p>
                                                        <!--<p>
                                                            <i class="fa fa-arrows"></i>To plan the resettlement and rehabilitation of Project Affected Families and Displaced Families including
                                            special needs of Tribals and vulnerable sections
                                                        </p>
                                                        <p><i class="fa fa-arrows"></i>To provide better standard of living to PAFs/PDFs</p>
                                                        <p><i class="fa fa-arrows"></i>To facilitate harmonious relationship between the requiring body and PAFs through mutual co-operation</p>-->
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-12 col-sm-12 col-lg-6">
                                                <img src="../assets/images/resources/about-img.png" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
            <section>
                <div class="w-100 position-relative" style="padding: 30px 0px">
                    <div class="container">
                        <div class="sec-title w-100">
                            <div class="sec-title-inner d-inline-block">
                                <%--<span class="d-block ">OUR BLOG</span>--%>
                                <h3 class="mb-0 thm-clr">Notifications</h3>
                            </div>
                        </div>

                        <div class="blog-wrap w-100">
                            <div class="row post-caro">

                                <%--<div class="col-md-6 col-sm-6 col-lg-4">
                                    <div class="post-box w-100 text-center">
                                        <div class="post-img overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/webportal.jpg" alt="Post Image 1" />
                                            </a>
                                        </div>
                                        <div class="post-info w-100">
                                            <h3 class="mb-0"><a href="#" title="">R & R New Web Portal Launched.</a></h3>
                                        </div>
                                    </div>
                                </div>--%>

                                <div class="col-md-6 col-sm-6 col-lg-4">
                                    <div class="post-box w-100 text-center">
                                        <div class="post-img overflow-hidden w-100">
                                            <a href="#" title="">
                                                <%--<img class="img-fluid w-100" src="../assets/images/resources/post-img1-22.jpg" alt="Post Image 2" />--%>
                                                <img class="img-fluid w-100" src="../assets/images/resources/RRimg20.jpg" alt="Post Image 2" />
                                            </a>
                                        </div>
                                        <div class="post-info w-100">
                                            <h3 class="mb-0"><a href="#" title="">SIA Notification.</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 col-sm-6 col-lg-4">
                                    <div class="post-box w-100 text-center">
                                        <div class="post-img overflow-hidden w-100">
                                          <%--  <a href="#" title="">--%>
                                                 <a href="/APRRPACK/Views/Notifications.aspx" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/post-img1-33.jpg" alt="Post Image 3" />
                                            </a>
                                        </div>
                                        <div class="post-info w-100">
                                            <h3 class="mb-0"><a href="/APRRPACK/Views/Notifications.aspx" title="">Preliminary Notifications (PN).</a></h3>
                                            
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6 col-sm-6 col-lg-4">
                                    <div class="post-box w-100 text-center">
                                        <div class="post-img overflow-hidden w-100">
                                            <a href="/APRRPACK/Views/Declaration.aspx" title="">
                                                <img class="img-fluid w-100" src="../assets/images/dd.jpg" alt="Post Image 3" />
                                            </a>
                                        </div>
                                        <div class="post-info w-100">
                                            <h3 class="mb-0"><a href="/APRRPACK/Views/Declaration.aspx" title="">Decelerations (DD).</a></h3>
                                        </div>
                                    </div>
                                </div>
                            <div class="col-md-6 col-sm-6 col-lg-4">
                                    <div class="post-box w-100 text-center">
                                        <div class="post-img overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/hscheme.jpg" alt="Post Image 2" />
                                            </a>
                                        </div>
                                        <div class="post-info w-100">
                                            <h3 class="mb-0"><a href="#" title="">R&R Scheme.</a></h3>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                       <%-- <div class="view-all w-100 text-center">
                            <a class="thm-btn thm-bg" href="#" title="">View All News<i class="fa fa-long-arrow-right"></i></a>
                        </div>--%>
                    </div>
                </div>
            </section>
            <section>
                <div class="w-100 pb-100 position-relative" style="padding: 30px 0px 40px 0px">
                    <div class="container">
                        <div class="sec-title w-100">
                            <div class="sec-title-inner d-inline-block">
                                <%--<span class="d-block ">OUR WORKS</span>--%>
                                <h3 class="mb-0 thm-clr">Our Latest Projects</h3>
                            </div>
                        </div>
                        <div class="proj-wrap w-100">
                            <div class="row justify-content-center">
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-11.jpg" alt="Project Image 1">
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">AVR HNSS Phase-11</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-22.jpg" alt="Project Image 2" />
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Boddepalli Rajgopal Rao Project(Vamsadhara)</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-33.jpg" alt="Project Image 3">
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Bhupathipalem Reservoir Project</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-44.jpg" alt="Project Image 4" />
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Chinneru</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-55.jpg" alt="Project Image 4" />
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Dr.K.L.Rao Sagar(pulichintala) Project</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-66.jpg" alt="Project Image 4" />
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Galeru Nagari Sujala Sravanthi Phase-1</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-77.jpg" alt="Project Image 4" />
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Galeru Nagari Sujala Sravanthi Phase-11</a></h3>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 col-sm-6 col-lg-3">
                                    <div class="proj-box position-relative w-100">
                                        <div class="proj-thumb overflow-hidden w-100">
                                            <a href="#" title="">
                                                <img class="img-fluid w-100" src="../assets/images/resources/proj-img1-88.jpg" alt="Project Image 4" />
                                            </a>
                                        </div>
                                        <div class="proj-info position-absolute">
                                            <i class="fa fa-th-list"></i>
                                            <h3 class="mb-0"><a href="#" title="">Janjhavathi Project</a></h3>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="view-all mt-20 w-100 text-center">
                            <a class="thm-btn thm-bg" href="#" title="">View All Portfolio<i class="fa fa-long-arrow-right"></i></a>
                        </div>
                    </div>
                </div>
            </section>
            <%--<section>
                <div class="w-100 blue-layer opc8 position-relative">
                    <div class="fixed-bg" style="background-image: url(../assets/images/parallax22.jpg); padding: 25px; background-attachment: fixed"></div>
                    <div class="particles-js" id="prtcl2"></div>
                    <div class="container">

                        <div class="solutions-wrap w-100">
                            <div class="row align-items-center">
                                <div class="col-md-6 col-sm-12 col-lg-6">
                                    <img class="img-fluid w-100" src="../assets/images/resources/other.png" alt="Solutions Image" />
                                </div>
                                <div class="col-md-6 col-sm-12 col-lg-6">
                                    <div class="solutions-content-wrap w-100">
                                        <h2 class="mb-0" style="color: #fff">CONVERGENCE IN R&R</h2>
                                        <ul class="solutions-list mb-0 list-unstyled w-100">
                                            <li>
                                                <i class="">+</i>
                                                <h4 class="mb-0">Gram Panchayat</h4>
                                            </li>
                                            <li>
                                                <i class="">+</i>
                                                <h4 class="mb-0">Employment Generation & Marketing Mission</h4>
                                            </li>
                                            <li>
                                                <i class="">+</i>
                                                <h4 class="mb-0">Rural Development & SERP</h4>
                                            </li>
                                            <li>
                                                <i class="">+</i>
                                                <h4 class="mb-0">Women Health & Child Development</h4>
                                            </li>
                                            <li>
                                                <i class="">+</i>
                                                <h4 class="mb-0">Information Technology</h4>
                                            </li>
                                            <li>
                                                <i class="">+</i>
                                                <h4 class="mb-0">Capacity Development & Livelihood Promotion</h4>
                                            </li>
                                        </ul>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>--%>            
            <section class="clientsMarquee">
                   
                <div class="container">
                     <h3 class="mb-0 thm-clr">Importent Links</h3>
                    <marquee  onmouseover="this.stop();" onmouseleave="this.start();" direction="left" scrollamount="10" loop="infinite" behavior="scroll">
                        <ul class="clientimgs">
                            <li>
                                <a href="http://www.ap.gov.in" target="_blank">
                                    <img src="../assets/images/2.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://www.spandana.ap.gov.in" target="_blank">
                                    <img src="../assets/images/3.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://eoffice.ap.gov.in" target="_blank">
                                    <img src="../assets/images/4.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://larr.dolr.gov.in" target="_blank">
                                    <img src="../assets/images/5.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://ppa.gov.in" target="_blank">
                                    <img src="../assets/images/1.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://polavaramrr.ap.gov.in" target="_blank">
                                    <img src="../assets/images/6.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://goir.ap.gov.in" target="_blank">
                                    <img src="../assets/images/aplogo1.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://cdma.ap.gov.in" target="_blank">
                                    <img src="../assets/images/MAUD.png" />
                                </a>
                            </li>
                            <li>
                                <a href="http://sac.ap.gov.in" target="_blank">
                                    <img src="../assets/images/swachhbharat.png" />
                                </a>
                            </li>
                           

                        </ul>
                    </marquee>
                </div>
            </section>
            <script src="/APRRPACK/assets/js/footer.js"></script>
            <div class="hitCounter">
                <div style="display: flex;justify-content: center; align-items: center; gap: 15px;background: #003f6f;padding: 5px;border-radius: 20px;padding-right: 10px;"> <i class="fa fa-eye" style="float: left;background-color: #fff !important;padding: 5px;border-radius: 20px;color:#ff5e15;"></i>
                        <p style="margin: 0px; color: #fff;">Visitors Count: <b style="margin-left: 10px;font-family: cursive;font-size: 20px;"><asp:Label style=" color:White;" ID="lblVisitorsCount" runat="server" ></asp:Label></b></p>
                </div>
           </div>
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
    <script type="text/javascript">
        $('.menu-item-has-children a').click(function () {
            //alert('hi');
            $('.menu-item-has-children ul').toggleClass('submenuvisible');
        });
    </script>
    <style type="text/css">
        @media (max-width: 768px) {
            .menu-item-has-children ul.list-unstyled.submenuvisible {
                display: block !important;
            }

            .menu-item-has-children ul {
                display: none !important;
            }
        }

        .blue-layer:before {
            background-color: transparent !important;
        }

        .sec-title-inner {
            width: 100% !important;
            max-width: 100% !important;
            position: relative;
        }

        .res-caro2 .text-center p {
            text-align: center !important;
            font-weight: 500 !important;
            font-size: 15px !important;
            color: #111 !important;
        }

        .m-0 .form-control,
        .m-0 * {
            margin: 0px !important;
        }

        .gap2 {
            column-gap: 20px;
            margin-bottom: 5px !important;
        }

        .doughnutgraphs .sec-title-inner {
            border-radius: 5px;
            background-color: #fff;
        }
        @media (min-width: 1200px) {
            

            .gap2 .form-group {
                width: 340px !important;
                min-width: 340px !important;
                max-width: 340px !important;
            }

            .gap2 select {
                background-color: #fff !important;
            }
            .sec-title-inner h6 {
                position: absolute;
                left: 38%;
                background-color: #ff5e15;
                color: #fff;
                padding: 5px 10px;
                border-radius: 20px;
                min-width: 140px;
                font-size: 16px;
                font-weight: 400;
            }
        }
    </style>
    <%--<script src="https://cdn.jsdelivr.net/npm/chart.js@3.0.0/dist/chart.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chartjs-plugin-data-labels@2.0.0"></script>--%>
   
     <script src="../assets/js/chartsJS.js"></script>
     
    <script>
        function chart(acq1, bal1, acq2, bal2, acq3, bal3, acq4, bal4, flag) {

           
            //chart1
            var xValues1 = ["Acquired", "Balance"];
            var yValues1 = [acq1, bal1];
            var barColors1 = [
              "#834dcb",
              "#f57719"
              //"#2b5797",
              //"#e8c3b9",
              //"#1e7145"
              //"#834dcb",
              //         "#f57719"
            ];

   window.chart1 = new Chart("landOfAquisitionPhysical", {
                type: "doughnut",
                data: {
                    labels: xValues1,
                    datasets: [{
                        backgroundColor: barColors1,
                        data: yValues1
                    }]
                },
                options: {
                    title: {
                        display: true,
                        //  text: "World Wide Wine Production 2018"
                    }
                }
            });

    


            //chart 2
     var xValues2 = ["Incurred", "Balance"];
            var yValues2 = [acq2, bal2];
            var barColors2 = [
              "#2c9145",
              "#bb0ab1"
              //"#2b5797",
              //"#e8c3b9",
              //"#1e7145"
              ////"#2c9145",
              ////        "#bb0ab1"
            ];

            window.chart2 = new Chart("landOfAquisitionFinancial", {
                type: "doughnut",
                data: {
                    labels: xValues2,
                    datasets: [{
                        backgroundColor: barColors2,
                        data: yValues2
                    }]
                },
                options: {
                    title: {
                        display: true,
                        //  text: "World Wide Wine Production 2018"
                    }
                }
            });

           


            //chart 3
            var xValues3 = ["Completed", "Balance"];
            var yValues3 = [acq3, bal3];
            var barColors3 = [
              "#331d9f",
              "#c10048"
              //"#2b5797",
              //"#e8c3b9",
              //"#1e7145"
              ////"#331d9f",
              ////        "#c10048"
            ];

            window.chart3 = new Chart("rrPhysical", {
                type: "doughnut",
              
                data: {
                    labels: xValues3,
                    datasets: [{
                        backgroundColor: barColors3,
                        data: yValues3
                    }]
                },
                options: {
                    title: {
                        display: true,
                        //  text: "World Wide Wine Production 2018"
                    }
                }
            });

            //chart 4
            var xValues4 = ["Incurred", "Balance"];
            var yValues4 = [acq4, bal4,];
            var barColors4 = [
              "#2e86de",
              "#fc5a8d"
              //"#2b5797",
              //"#e8c3b9",
              //"#1e7145"
              //"#2e86de",
              // "#fc5a8d"
            ];

            window.chart4 =  new Chart("rrFinancial", {
                type: "doughnut",
                data: {
                    labels: xValues4,
                    datasets: [{
                        backgroundColor: barColors4,
                        data: yValues4
                    }]
                },
                options: {
                    title: {
                        display: true,
                        //  text: "World Wide Wine Production 2018"
                    }
                }
      });


       
        }

    </script>

    <script>
      

        

        $(function () {
            //lbltotallandacqphysical lbltotallandacqfinancial lblrrphysical lblrrfinancial
            debugger;
            
            $.ajax({
                type: "POST",
                url: "Home.aspx/GetProjects",
                dataType: "json",
                //data: post_data,
                contentType: "application/json",
                success: function (res) {
                    $("#ddlprojects").empty();
                    $("#ddlprojects").append($("<option value='-1'>select project</option>"));
                    $("#ddlprojects").append($("<option value='0'>ALL</option>"));
                    $("#ddldistricts").append($("<option value='-1'>select District</option>"));
                    //$("#ddldistricts").append($("<option value='0'>ALL</option>"));

                    //  $("#hdnproject").val(did);

                    $.each(res.d, function () {

                        //row.find("[id*=ContentPlaceHolder1_grd1_ddlVolunteer]").empty();
                        $("#ddlprojects").append($("<option></option>").val(this['Value']).html(this['Text']));
                    })
                }
            });

          
            var post_data = JSON.stringify({ "ProjectID": "0", "DistrictID": "0" });
            $.ajax({
                type: "POST",
                url: "Home.aspx/GetProjectData",
                dataType: "json",
                data: post_data,
                contentType: "application/json",
                success: function (res) {
                    debugger;
                    var Result = res.d;


                    var totallandacqphysical = Result[0]['Total_Extent_1'];
                    var totallandacqfinancial = Result[0]['Total_Cost_2'];
                    var rrphysical = Result[0]['Total_Extent_3'];
                    var rrfinancial = Result[0]['Total_Extent_4'];

                    $('#lbltotallandacqphysical').text(totallandacqphysical);
                    $('#lbltotallandacqfinancial').text(totallandacqfinancial);
                    $('#lblrrphysical').text(rrphysical);
                    $('#lblrrfinancial').text(rrfinancial);

                    var acq1 = Result[0]['Acquired_Extent_1'];
                    var bal1 = Result[0]['Balance_Extent_1'];
                    var acq2 = Result[0]['Acquired_Cost_2'];
                    var bal2 = Result[0]['Balance_Cost_2'];
                    var acq3 = Result[0]['Acquired_Extent_3'];
                    var bal3 = Result[0]['Balance_Extent_3'];
                    var acq4 = Result[0]['Acquired_Extent_4'];
                    var bal4 = Result[0]['Balance_Extent_4'];

                   
               
                    chart(acq1, bal1, acq2, bal2, acq3, bal3, acq4, bal4,'L');
          
                }
            });



        });


        $("#ddlprojects").on("change", function () {
     
            var ProjectID = $(this).val();
            var post_data = JSON.stringify({ "ProjectID": $("#ddlprojects option:selected").val() });

            if (ProjectID == -1) {
                $("#ddldistricts").empty();
                $("#ddldistricts").append($("<option value='-1'>select District</option>"));
            }
            else if (ProjectID == 0) {
                $("#ddldistricts").empty();
                $("#ddldistricts").append($("<option value='-1'>select District</option>"));
                $("#ddldistricts").append($("<option value='0'>ALL</option>"));


                var post_data = JSON.stringify({ "ProjectID": $("#ddlprojects option:selected").val(), "DistrictID": "0" });
                $.ajax({
                    type: "POST",
                    url: "Home.aspx/GetProjectData",
                    dataType: "json",
                    data: post_data,
                    contentType: "application/json",
                    success: function (res) {

                        var Result = res.d;


                        var totallandacqphysical = Result[0]['Total_Extent_1'];
                        var totallandacqfinancial = Result[0]['Total_Cost_2'];
                        var rrphysical = Result[0]['Total_Extent_3'];
                        var rrfinancial = Result[0]['Total_Extent_4'];

                        $('#lbltotallandacqphysical').text(totallandacqphysical);
                        $('#lbltotallandacqfinancial').text(totallandacqfinancial);
                        $('#lblrrphysical').text(rrphysical);
                        $('#lblrrfinancial').text(rrfinancial);

                        var acq1 = Result[0]['Acquired_Extent_1'];
                        var bal1 = Result[0]['Balance_Extent_1'];
                        var acq2 = Result[0]['Acquired_Cost_2'];
                        var bal2 = Result[0]['Balance_Cost_2'];
                        var acq3 = Result[0]['Acquired_Extent_3'];
                        var bal3 = Result[0]['Balance_Extent_3'];
                        var acq4 = Result[0]['Acquired_Extent_4'];
                        var bal4 = Result[0]['Balance_Extent_4'];



                        chart(acq1, bal1, acq2, bal2, acq3, bal3, acq4, bal4,'C');

                    }
                });
            }
            else {

                $.ajax({
                    type: "POST",
                    url: "Home.aspx/GetDistricts",
                    dataType: "json",
                    data: post_data,
                    contentType: "application/json",
                    success: function (res) {
                        $("#ddldistricts").empty();
                        $("#ddldistricts").append($("<option value='0'>ALL</option>"));

                        $("#hdnproject").val(ProjectID);

                        $.each(res.d, function () {

                            //row.find("[id*=ContentPlaceHolder1_grd1_ddlVolunteer]").empty();
                            $("#ddldistricts").append($("<option></option>").val(this['Value']).html(this['Text']));
                        })
                    }
                });



                var post_data = JSON.stringify({ "ProjectID": $("#ddlprojects option:selected").val(), "DistrictID": "0" });
                $.ajax({
                    type: "POST",
                    url: "Home.aspx/GetProjectData",
                    dataType: "json",
                    data: post_data,
                    contentType: "application/json",
                    success: function (res) {

                        var Result = res.d;


                        var totallandacqphysical = Result[0]['Total_Extent_1'];
                        var totallandacqfinancial = Result[0]['Total_Cost_2'];
                        var rrphysical = Result[0]['Total_Extent_3'];
                        var rrfinancial = Result[0]['Total_Extent_4'];

                        $('#lbltotallandacqphysical').text(totallandacqphysical);
                        $('#lbltotallandacqfinancial').text(totallandacqfinancial);
                        $('#lblrrphysical').text(rrphysical);
                        $('#lblrrfinancial').text(rrfinancial);

                        var acq1 = Result[0]['Acquired_Extent_1'];
                        var bal1 = Result[0]['Balance_Extent_1'];
                        var acq2 = Result[0]['Acquired_Cost_2'];
                        var bal2 = Result[0]['Balance_Cost_2'];
                        var acq3 = Result[0]['Acquired_Extent_3'];
                        var bal3 = Result[0]['Balance_Extent_3'];
                        var acq4 = Result[0]['Acquired_Extent_4'];
                        var bal4 = Result[0]['Balance_Extent_4'];



                        chart(acq1, bal1, acq2, bal2, acq3, bal3, acq4, bal4, 'C');

                    }
                });

            }

        });

        $("#ddldistricts").on("change", function () {
           
            debugger;
            var DistrictID = $(this).val();
            var post_data = JSON.stringify({ "ProjectID": $("#ddlprojects option:selected").val(), "DistrictID": $("#ddldistricts option:selected").val() });


            $.ajax({
                type: "POST",
                url: "Home.aspx/GetProjectData",
                dataType: "json",
                data: post_data,
                contentType: "application/json",
                success: function (res) {
                    debugger;
                    var Result = res.d;

                    var totallandacqphysical = Result[0]['Total_Extent_1'];
                    var totallandacqfinancial = Result[0]['Total_Cost_2'];
                    var rrphysical = Result[0]['Total_Extent_3'];
                    var rrfinancial = Result[0]['Total_Extent_4'];

                    $('#lbltotallandacqphysical').text(totallandacqphysical);
                    $('#lbltotallandacqfinancial').text(totallandacqfinancial);
                    $('#lblrrphysical').text(rrphysical);
                    $('#lblrrfinancial').text(rrfinancial);

                    var acq1 = Result[0]['Acquired_Extent_1'];
                    var bal1 = Result[0]['Balance_Extent_1'];
                    var acq2 = Result[0]['Acquired_Cost_2'];
                    var bal2 = Result[0]['Balance_Cost_2'];
                    var acq3 = Result[0]['Acquired_Extent_3'];
                    var bal3 = Result[0]['Balance_Extent_3'];
                    var acq4 = Result[0]['Acquired_Extent_4'];
                    var bal4 = Result[0]['Balance_Extent_4'];

               
                    chart(acq1, bal1, acq2, bal2, acq3, bal3, acq4, bal4, 'C');

            
                }
            });



        });
    </script>

  <%--  <script>
        var ctx = document.getElementById("landOfAquisitionPhysical").getContext('2d');
        var myChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: ["Aquired", "Balanced"],
                datasets: [{
                    backgroundColor: [
                       //"#2ebdca",
                       //"#284566"
                       "#834dcb",
                       "#f57719"
                    ],
                    data: [65, 35]
                }]
            }
        });
    </script>
    <script>
        var ctx = document.getElementById("landOfAquisitionFinancial").getContext('2d');
        var myChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: ["Aquired", "Balanced"],
                datasets: [{
                    backgroundColor: [
                      "#2c9145",
                      "#bb0ab1"
                    ],
                    data: [65, 35]
                }]
            }
        });
    </script>
    <script>
        var ctx = document.getElementById("rrPhysical").getContext('2d');
        var myChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: ["Aquired", "Balanced"],
                datasets: [{
                    backgroundColor: [
                      "#331d9f",
                      "#c10048"
                    ],
                    data: [65, 35]
                }]
            }
        });
    </script>
    <script>
        var ctx = document.getElementById("rrFinancial").getContext('2d');
        var myChart = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: ["Aquired", "Balanced"],
                datasets: [{
                    backgroundColor: [
                      "#2e86de",
                      "#fc5a8d"
                    ],
                    data: [65, 35]
                }]
            }
        });
    </script>--%>
    <style>
        @media (min-width: 1200px) {
            #menuskip1 .feat-caro,
            #menuskip1 .feat-wrap,
            #menuskip1 .slick-slide {
                height: 400px !important;
            }
            .para p {
                font-size: 13px;
            }
        }
        @media (min-width: 920px) { 
            .doughnutgraphs .col-lg-2 {
                width: 22% !important;
            }
            .doughnutgraphs .col-lg-5 {
                width: 38% !important;
            }
        }
        .slick-initialized .slick-slide {
            margin-right: 5px;
        }
        .feat-caro > button.slick-arrow i {
            color: #ff5e15
        }
        .title-with-shape:before {
            dispaly: none !important;
        }
    </style>
    <script type="text/javascript">
        (function () {

            function scroller(speed) {

                var scroll = $('div.scroll1');// Sets the div with a class of scroll as a variable

                var height = scroll.height(); // Gets the height of the scroll div

                var topAdj = -height - 30; /* '-height' turns the height of the UL into a negative #, 
               * '- 50' subtracts an extra 50 pixels from the height of 
        			 * the div so that it moves the trail of the UL higher to 
							 * the top of the div before the animation ends
							 */

                var isPaused = false; // Flag to keep track of animation pause state

                scroll.animate({
                    'top': [topAdj, 'linear']
                }, speed, function () {
                    scroll.css('top', 80); //resets the top position of the UL for the next cycle
                    if (!isPaused) {
                        scroller(speed); // Recalls the animation cycle to begin.
                    }
                });

                // Pause and resume animation on mouseenter and mouseleave events
                scroll.on('mouseenter', function () {
                    isPaused = true;
                    scroll.stop();
                }).on('mouseleave', function () {
                    isPaused = false;
                    var remainingTime = speed * (1 - (scroll.position().top - topAdj) / (-height));
                    scroller(remainingTime);
                });
            }

            scroller(60000);

        })();
    </script>
    <script type="text/javascript">
        (function () {

            function scroller(speed) {

                var scroll = $('div.scroll2');// Sets the div with a class of scroll as a variable

                var height = scroll.height(); // Gets the height of the scroll div

                var topAdj = -height - 30; /* '-height' turns the height of the UL into a negative #, 
               * '- 50' subtracts an extra 50 pixels from the height of 
        			 * the div so that it moves the trail of the UL higher to 
							 * the top of the div before the animation ends
							 */

                var isPaused = false; // Flag to keep track of animation pause state

                scroll.animate({
                    'top': [topAdj, 'linear']
                }, speed, function () {
                    scroll.css('top', 80); //resets the top position of the UL for the next cycle
                    if (!isPaused) {
                        scroller(speed); // Recalls the animation cycle to begin.
                    }
                });

                // Pause and resume animation on mouseenter and mouseleave events
                scroll.on('mouseenter', function () {
                    isPaused = true;
                    scroll.stop();
                }).on('mouseleave', function () {
                    isPaused = false;
                    var remainingTime = speed * (1 - (scroll.position().top - topAdj) / (-height));
                    scroller(remainingTime);
                });
            }

            scroller(60000);

        })();
    </script>
    <script type="text/javascript">
        (function () {

            function scroller(speed) {

                var scroll = $('div.scroll3');// Sets the div with a class of scroll as a variable

                var height = scroll.height(); // Gets the height of the scroll div

                var topAdj = -height - 30; /* '-height' turns the height of the UL into a negative #, 
               * '- 50' subtracts an extra 50 pixels from the height of 
        			 * the div so that it moves the trail of the UL higher to 
							 * the top of the div before the animation ends
							 */

                var isPaused = false; // Flag to keep track of animation pause state

                scroll.animate({
                    'top': [topAdj, 'linear']
                }, speed, function () {
                    scroll.css('top', 80); //resets the top position of the UL for the next cycle
                    if (!isPaused) {
                        scroller(speed); // Recalls the animation cycle to begin.
                    }
                });

                // Pause and resume animation on mouseenter and mouseleave events
                scroll.on('mouseenter', function () {
                    isPaused = true;
                    scroll.stop();
                }).on('mouseleave', function () {
                    isPaused = false;
                    var remainingTime = speed * (1 - (scroll.position().top - topAdj) / (-height));
                    scroller(remainingTime);
                });
            }

            scroller(60000);

        })();
    </script>
</body>
</html>
