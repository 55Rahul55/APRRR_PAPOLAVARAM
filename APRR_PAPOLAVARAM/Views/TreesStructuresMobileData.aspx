<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TreesStructuresMobileData.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.TreesStructuresMobileData" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
 <%--   <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />--%>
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
        /*.table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }

        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }*/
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
        /*.dataTable tbody tr td,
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
        }*/
    </style>
    <%--<style>
           .table tbody tr:first-child {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white !important;
           
        }
    </style>--%>
</head>
<body>
    <form id="form1" runat="server">
        <main>
            <script src="/APRR_PAPOLAVARAM/assets/js/header.js"></script>
            <div style="width: 100%">
                <div class="container" style="margin-bottom: 60px;">
                    <div class="col-md-12">
                        <div class="card" style="border: none !important;">
                            <div class="card-body mt-5" style="padding: 0px;">
                               <%-- <div class="row">
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Tree Structure API Call</label>
                                        <asp:DropDownList ID="ddlTreeStrapicall" runat="server"  CssClass="form-control">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Structures</asp:ListItem>
                                            <asp:ListItem Value="2">Horticulture Trees</asp:ListItem>
                                            <asp:ListItem Value="3">Forest Trees</asp:ListItem>
                                            <asp:ListItem Value="4">Borewells</asp:ListItem>
                                            <asp:ListItem Value="5">Electrical Assets</asp:ListItem>
                                            <asp:ListItem Value="6">Agriculture Crops</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>--%>
                                <%--Unique_Rowid,VillageID,VillageName,PN_ID,RSR_SurveyNo,RSR_SubDivision,Extent,NameOfPattadhar,Father_HusbandName,
                                    AadharNo,Mobile_Number,East,West,North,South,LandTypeID,ClasificationLand,LandType,Is_Structure,Structure_ID,St
ructure_Length,Structure_Breath,Remarks,CreatedBy,CreatedDate--%>
                                  <h2 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Data received from Mobile Application</h2>
                                <div class="row" id="divtblStructures">
                                    <h4 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Structures</h4>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6> --%>
                                        <table id="tblST"  cellspacing="0" class="table table-bordered dataTable table-striped " style="margin-bottom: 0px;">
                                            <thead>
                                                <tr>
                                                    <th>Row Id</th>
                                                    <th>Village Name </th>
                                                    <th>PN ID </th>
                                                    <th>RSR SurveyNo </th>
                                                    <th>RSR SubDivision </th>
                                                    <th>Extent </th>
                                                    <th>Name Of Pattadhar </th>
                                                    <th>Father HusbandName </th>
                                                    <th>AadharNo </th>
                                                    <th>Mobile Number </th>
                                                    <th>East </th>
                                                    <th>West </th>
                                                    <th>North </th>
                                                    <th>South </th>
                                                    <th>LandType ID </th>
                                                    <th>Clasification Land </th>
                                                    <th>LandType </th>
                                                    <th>Is Structure </th>
                                                    <th>Structure ID </th>
                                                    <th>Structure Length </th>
                                                    <th>Structure Breath </th>
                                                    <th>Remarks </th>
                                                    <th>CreatedBy </th>
                                                    <th>CreatedDate </th>
                                                </tr>
                                            </thead>
                                        </table>

                                    </div>
                                </div>

                                <%--Unique_Rowid,VillageName,	PN_ID,		RSR_SurveyNo,	RSR_SubDivision,	Extent,	NameOfPattadhar,	Father_HusbandName,	AadharNo,
Mobile_Number,	East,	West,	North,	South,	LandTypeID,	ClasificationLand,	LandType,	Is_Horticulture_Tree,	Horticulture_Tree_ID,
Tree_Name,	Tree_Image,	Tree_Age,	Desription,	CreatedBy,	CreatedDate,	UpdatedBy,	UpdatedDate	,IsActive
--%>

                                <div class="row" id="divtblHorticulture">
                                    <h4 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Horticulture</h4>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tblHT"  class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>
                                                <tr>
                                                    <th>Row Id</th>
                                                    <th>Village Name </th>
                                                    <th>PN ID </th>
                                                     <th>RSR SurveyNo </th>
                                                    <th>RSR SubDivision </th>
                                                    <th>Extent </th>
                                                    <th>Name Of Pattadhar </th>
                                                    <th>Father HusbandName </th>
                                                    <th>AadharNo </th>
                                                    <th>Mobile Number </th>
                                                    <th>East </th>
                                                    <th>West </th>
                                                    <th>North </th>
                                                    <th>South </th>
                                                    <th>LandType ID </th>
                                                    <th>Clasification Land </th>
                                                    <th>LandType </th>
                                                    <th>Is Horticulture Tree </th>
                                                    <th>Horticulture Tree ID</th>
                                                    <th>Tree Name </th>
                                                    <th>Tree Image </th>
                                                    <th>Tree Age </th>
                                                    <th>Desription </th>
                                                    <th>CreatedBy </th>
                                                    <th>CreatedDate </th>
                                                </tr>

                                            </thead>
                                        </table>

                                    </div>
                                </div>

                                <div class="row" id="divtblForest">
                                    <h4 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Forest</h4>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tblFT" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>

                                                <%--Unique_Rowid,VillageID,VillageName,PN_ID,RSR_SurveyNo,RSR_SubDivision,Extent,NameOfPattadhar,Father_HusbandName,AadharNo,Mobile_Number,East,West,North,South,LandTypeID,ClasificationLand,LandType,
                                                    Is_Forest_Tree,Forest_Tree_ID,Tree_Name,Tree_Image,Tree_Age,Desription,CreatedBy,CreatedDate--%>

                                                <tr>
                                                    <th>Row Id</th>
                                                    <th>Village Name </th>
                                                    <th>PN ID </th>
                                                     <th>RSR SurveyNo </th>
                                                    <th>RSR SubDivision </th>
                                                    <th>Extent </th>
                                                    <th>Name Of Pattadhar </th>
                                                    <th>Father HusbandName </th>
                                                    <th>AadharNo </th>
                                                    <th>Mobile Number </th>
                                                    <th>East </th>
                                                    <th>West </th>
                                                    <th>North </th>
                                                    <th>South </th>
                                                    <th>LandType ID </th>
                                                    <th>Clasification Land </th>
                                                    <th>LandType </th>
                                                    <th>Is Forest Tree </th>
                                                    <th>Forest Tree ID </th>
                                                    <th>Tree Name </th>
                                                    <th>Tree Image </th>
                                                    <th>Village Name </th>
                                                    <th>Tree Age </th>
                                                    <th>Desription </th>
                                                    <th>CreatedBy </th>
                                                    <th>CreatedDate </th>
                                                </tr>

                                            </thead>
                                        </table>

                                    </div>
                                </div>


                                <div class="row" id="divtblBorewells">
                                    <h4 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Borewells</h4>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tblBW" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>

                                               <%-- Unique_Rowid,VillageID,VillageName,PN_ID,RSR_SurveyNo,RSR_SubDivision,Extent,NameOfPattadhar,Father_HusbandName,AadharNo,Mobile_Number,
                                                East,West,North,South,LandTypeID,ClasificationLand,LandType,Is_Bore_Well,Bore_Wells_ID,Bore_Wells_Name,Bore_Wells_Image,
                                                Bore_Wells_Age,Desription,CreatedBy,CreatedDate--%>

                                                <tr>
                                                    <th>Row Id</th>
                                                    <th>Village Name </th>
                                                    <th>PN ID </th>
                                                     <th>RSR SurveyNo </th>
                                                    <th>RSR SubDivision </th>
                                                    <th>Extent </th>
                                                    <th>Name Of Pattadhar </th>
                                                    <th>Father HusbandName </th>
                                                    <th>AadharNo </th>
                                                    <th>Mobile Number </th>
                                                    <th>East </th>
                                                    <th>West </th>
                                                    <th>North </th>
                                                    <th>South </th>
                                                    <th>LandType ID </th>
                                                    <th>Clasification Land </th>
                                                    <th>LandType </th>
                                                    <th>Is Bore Well </th>
                                                    <th>Bore Wells ID </th>
                                                    <th>Bore Wells Name </th>
                                                    <th>Bore Wells Image </th>
                                                    <th>Bore Wells Age </th>
                                                    <th>Desription </th>
                                                    <th>CreatedDate </th>
                                                    <th>CreatedBy </th>
                                                </tr>

                                            </thead>
                                        </table>

                                    </div>
                                </div>

                                <div class="row" id="divtblElectrical">
                                    <h4 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Electrical</h4>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tblEA" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>

                                                
<%--Unique_Rowid,VillageID,VillageName,PN_ID,RSR_SurveyNo,RSR_SubDivision,Extent,NameOfPattadhar,Father_HusbandName,AadharNo,Mobile_Number,East,West,North,South,LandTypeID,
           ClasificationLand,LandType,Is_Electrial_Assets,Electrial_Assets_ID,Electrial_Assets_Name,Electrial_Assets_Image,Electrial_Assets_Age,Desription,CreatedBy,CreatedDate--%>


                                                <tr>
                                                    <th>Row Id</th>
                                                    <th>Village Name </th>
                                                    <th>PN ID </th>
                                                     <th>RSR SurveyNo </th>
                                                    <th>RSR SubDivision </th>
                                                    <th>Extent </th>
                                                    <th>Name Of Pattadhar </th>
                                                    <th>Father HusbandName </th>
                                                    <th>AadharNo </th>
                                                    <th>Mobile Number </th>
                                                    <th>East </th>
                                                    <th>West </th>
                                                    <th>North </th>
                                                    <th>South </th>
                                                    <th>LandType ID </th>
                                                    <th>Clasification Land </th>
                                                    <th>LandType </th>
                                                    <th>Is Electrial Assets </th>
                                                    <th>Electrial Assets ID </th>
                                                    <th>Electrial Assets Name </th>
                                                    <th>Electrial Assets Image </th>
                                                    <th>Electrial Assets Age </th>
                                                    <th>Desription </th>
                                                    <th>CreatedBy </th>
                                                    <th>CreatedDate </th>
                                                </tr>

                                            </thead>
                                        </table>

                                    </div>
                                </div>


                                <div class="row" id="divtblAgriculture">
                                    <h4 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block; text-align: center">Agriculture</h4>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tblAC" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>

                                               <%-- Unique_Rowid,VillageID,VillageName,PN_ID,RSR_SurveyNo,RSR_SubDivision,Extent,NameOfPattadhar,Father_HusbandName,AadharNo,Mobile_Number,East,West,North,South,
                                                    LandTypeID,ClasificationLand,LandType,Is_Agriculture_Crop,Agriculture_Crop_ID,Agriculture_Crop_Name,Agriculture_Crop_Image,
                                                    Agriculture_Crop_Age,Desription,CreatedBy,CreatedDate--%>


                                                <tr>
                                                    <th>Row Id</th>
                                                    <th>Village Name </th>
                                                    <th>PN ID </th>
                                                     <th>RSR SurveyNo </th>
                                                    <th>RSR SubDivision </th>
                                                    <th>Extent </th>
                                                    <th>Name Of Pattadhar </th>
                                                    <th>Father HusbandName </th>
                                                    <th>AadharNo </th>
                                                    <th>Mobile Number </th>
                                                    <th>East </th>
                                                    <th>West </th>
                                                    <th>North </th>
                                                    <th>South </th>
                                                    <th>LandType ID </th>
                                                    <th>Clasification Land </th>
                                                    <th>LandType </th>
                                                    <th>Is Agriculture Crop </th>
                                                    <th>Agriculture Crop ID </th>
                                                    <th>Agriculture Crop Name </th>
                                                    <th>Agriculture Crop Image </th>
                                                    <th>Agriculture Crop Age </th>
                                                    <th>Desription </th>
                                                    <th>CreatedBy </th>
                                                    <th>CreatedDate </th>
                                                </tr>
                                               
                                            </thead>
                                        </table>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </main>
    </form>
    <script src="../assets/assets/js/jquery-3.6.0.min.js"></script>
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

    <script src="CustomJS/AjaxFunctions.js"></script>
     <script src="CustomJS/TreesStructuresMobileData.js"></script>

</body>
</html>
