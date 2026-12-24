<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Mro_List_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Mro_List_V3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>


    <%--<link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />--%>
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />
    <style>
        .outerCon {
            overflow: hidden;
        }

            .outerCon iframe {
                width: inherit;
                height: inherit;
                overflow-x: hidden;
                overflow-y: scroll;
            }

                .outerCon iframe::-webkit-scrollbar {
                    display: none;
                }

        .icon {
            display: none;
        }

        .modal-content {
            width: 1245px;
            position: relative;
            bottom: 320px;
        }

        .modal-boby {
            width: 1247px !important;
        }

        /*.aspNetDisabled {
            background: #a4c1ed !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #a4c1ed !important;
        }*/

        /*#ContentPlaceHolder1_hlDocumentView {
            color: blue !important;
        }*/

        .aspNetDisabled {
            background: #829bb1 !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #829bb1 !important;
        }

        #ContentPlaceHolder1_txtremarks {
            height: 355px;
            box-shadow: 0px 0px 10px #918c8c;
        }

        #ContentPlaceHolder1_pnlform {
            width: 100% !important;
        }


        .registrationform {
            margin-top: 10px !important;
            padding: 20px;
        }

        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/
        tbody tr:nth-child(even) {
            background: #f1f1f1 !important;
        }

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }

        #ContentPlaceHolder1_rblfamilytype tbody {
            display: flex;
            margin-top: 10px;
        }

            #ContentPlaceHolder1_rblfamilytype tbody tr {
                margin-left: 10px;
            }

                #ContentPlaceHolder1_rblfamilytype tbody tr:nth-child(2) {
                    background: none !important;
                }

        #ContentPlaceHolder1_grdreqreportPAF tbody tr td:nth-child(2) a,
        #ContentPlaceHolder1_grdReqReport tbody tr td:nth-child(2) a {
            text-decoration: underline !important;
        }
    </style>
    <style>
        .modal-backdrop {
            position: unset !important;
            top: 0;
            left: 0;
            z-index: 1050;
            width: 100vw;
            height: 100vh;
            background-color: #000;
        }



        .modal-dialog {
            top: 388px;
            right: 375px;
            width: 1245px;
        }

        .modal-body {
            overflow: auto !important;
            height: 500px !important;
            width: 1240px !important;
        }

        .modal-footer {
            padding: 2px 6px !important;
        }

        .modal-title {
            font-weight: 700 !important;
            color: #000 !important;
            font-family: inherit !important;
            margin-left: 42%;
            text-align: center !important;
        }



        @media only screen and (max-width:600px) {
            .modal-title {
                margin-left: 15% !important;
                font-size: 16px;
            }

            .modal-dialog {
                top: 178px !important;
            }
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
            width: 100%;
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

        .table th {
            background: #245076;
            color: #fff;
            text-align: center;
            font-size: 12px;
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>




    <section class="contact-box">
        <asp:UpdatePanel ID="up1" runat="server" class="container">
            <ContentTemplate>
                <asp:Panel ID="pnlgrid" runat="server">

                    <div class="container-fluid">

                        <div class="row">
                            <asp:GridView ID="grdstatus" runat="server" CssClass="table table-bordered " AutoGenerateColumns="false" OnRowCommand="grdstatus_RowCommand">
                                <HeaderStyle />
                                <Columns>
                                    <asp:TemplateField HeaderText="Total Requests" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnktotal" runat="server" CommandName="Total" Text='<%# Eval("Total_Requests") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Not Viewed" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkNotViewed" runat="server" CommandName="NotViewed" Text='<%# Eval("Not_Viewed") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Opened" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkopened" runat="server" CommandName="Opened" Text='<%# Eval("Opened") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Forwarded to JC" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkForwardedTOJC" runat="server" CommandName="ForwardedtoJC" Text='<%# Eval("Forwarded_TO_JC") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Returned from JC" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkretfromJC" runat="server" CommandName="ReturnedfromJC" Text='<%# Eval("Returned_from_JC") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approved" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkApproved" runat="server" CommandName="Approved" Text='<%# Eval("Approved_at_Collector") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Forwarded to LAO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkLAO" runat="server" CommandName="LAO" Text='<%# Eval("Forwarded_TO_LAO") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>

                        <div class="row" runat="server" id="divdashboard" visible="false" style="margin: 0px;">

                            <section style="margin-top: 20px; margin-bottom: 0px">
                                <div class="container">

                                    <div class="row">
                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">
                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">

                                                            <img src="../../assets/images/dashboardimg1.jpg" style="border-radius: 50%; border: 2px solid #fff">
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">No.of Individuals</p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblnoofaffectives" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox dashboardbox2 dashboardborder2">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">


                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">
                                                                Rejected by MRO 
                                                            </p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblmrorejected" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">
                                                            <img src="../../assets/images/dashboardimg2.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right">
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox dashboardborder3">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">
                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">
                                                            <img src="../../assets/images/dashboardimg3.jpg" style="border-radius: 50%; border: 2px solid #fff">
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">Approved [Fwd to MRO]</p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblpsapproved" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox dashboardbox2 dashboardborder4">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">


                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">Rejected [Rejected by R&R]</p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblrejectedbyps" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">
                                                            <img src="../../assets/images/dashboardimg4.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right">
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>



                                    </div>



                                </div>
                            </section>
                        </div>

                    </div>
                    <br />

                    <%--PSDashboard start--%>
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
                        <%--<div class="d-flex mb-3" style="border-radius: 6px; background-color: #245076; padding: 0px; border-radius: 6px;">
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
        </div>--%>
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


                            <div class="row">

                                <div class="col-sm-6 d-flex">


                                    <h5 class="formmainheading" style="text-align: center;">Habitation Name :<asp:Label ID="lblhabitationName" runat="server"></asp:Label>
                                        <asp:HiddenField ID="hdnhabitationid" runat="server" />
                                    </h5>




                                </div>
                                <div class="col-sm-6 pe-0">
                                    <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" Style="height: 40px" OnClick="btnback_Click" />
                                </div>
                            </div>







                            <div class="col-md-12 mb-3">
                                <div class="box1">
                                    <div class="card">
                                        <h6 class="c1 cardheading text-white bg-gradient-primary1">Dashboard</h6>
                                        <div class="dflex1" style="background-color: #f57719 !important;">
                                            <span>Total PDFs <i class="fa fa-check-circle"></i></span>
                                            <span>Total PAFs <i class="fa fa-check-circle"></i></span>

                                            <span>Approved PDFs <i class="fa fa-pencil"></i></span>
                                            <span>Rejected PDFs <i class="fa fa-pencil"></i></span>

                                            <span>Approved PAFs <i class="fa fa-pencil"></i></span>
                                            <span>Rejected PAFs <i class="fa fa-pencil"></i></span>
                                        </div>
                                        <div class="d-flex2">

                                            <div class="text-white p10" style="width: 35%; background-color: #ff8932 !important;">
                                                <table class="table  text-white m-0">
                                                    <tr>
                                                        <td class="gvdigital1">
                                                            <asp:LinkButton runat="server">
                                                                <asp:Label runat="server" ID="lbltotalpdfs"></asp:Label>
                                                            </asp:LinkButton>
                                                        </td>

                                                        <td class="gvdigital1">
                                                            <asp:Label runat="server" ID="lbltotalpafs"></asp:Label></td>
                                                    </tr>
                                                </table>
                                            </div>

                                            <div class="text-white p10" style="width: 35%; background-color: #ff8932 !important;">
                                                <table class="table table-bordered text-white m-0">
                                                    <tr>
                                                        <td class="gvdigital1">

                                                            <asp:Label runat="server" ID="lblApprovedPDFs"></asp:Label>

                                                        </td>
                                                        <td class="gvdigital1">
                                                            <asp:Label runat="server" ID="lblRejectedPDFs"></asp:Label></td>
                                                    </tr>
                                                </table>
                                            </div>


                                            <div class="text-white p10" style="width: 30%; background-color: #ff8932 !important;">
                                                <table class="table table-bordered text-white m-0">
                                                    <tr>
                                                        <td class="gvdigital1">

                                                            <asp:Label runat="server" ID="lblApprovedPAFs"></asp:Label>

                                                        </td>
                                                        <td class="gvdigital1">
                                                            <asp:Label runat="server" ID="lblRejectedPAFs"></asp:Label></td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>


                        </div>
                    </div>
                    <%--PSDashboard End--%>

                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-sm-4">
                                <h5 class="formmainheading" style="text-align: center">PDF / PAF Details</h5>
                            </div>
                            <div class="col-sm-4 d-flex">
                                <h5 class="formmainheading" style="text-align: center">
                                    <label>Choose Family Type <span style="color: red">*</span>:</label>

                                </h5>

                                &nbsp;&nbsp;
                                 <asp:RadioButtonList runat="server" ID="rblfamilytype" AutoPostBack="true" OnSelectedIndexChanged="rblfamilytype_SelectedIndexChanged">
                                     <asp:ListItem Value="0" Text="paf" style="font-weight: bold">PAF</asp:ListItem>
                                     <asp:ListItem Value="1" Text="pdf" style="font-weight: bold" Selected="True">PDF</asp:ListItem>
                                 </asp:RadioButtonList>

                            </div>
                            <div class="col-sm-4">
                                <label style="color: red">The Data which was presented in the Red colour is not attended or rejected by Tahsildar</label>
                            </div>
                        </div>
                        <%-- PDF Grid Starts--%>
                        <div class="row" runat="server" visible="false" id="divPDF">
                            <asp:HiddenField ID="hfuserid" runat="server" />
                            <asp:HiddenField ID="hfcreatedby" runat="server" />
                            <asp:HiddenField ID="hfname" runat="server" />
                            <asp:HiddenField ID="hfdesignation" runat="server" />
                            <asp:HiddenField ID="hfrole" runat="server" />
                            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                <asp:GridView ID="grdReqReport" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered"
                                    HorizontalAlign="Center" OnPreRender="grdReqReport_PreRender" Font-Bold="True" OnRowCommand="grdReqReport_RowCommand"
                                    OnRowDataBound="grdReqReport_RowDataBound" ShowFooter="false">

                                    <Columns>
                                        <%--PDFID--%>

                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IS PS CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_ps_flag" runat="server" Text='<%# Eval("IS_PS_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IS MRO CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_mro_flag" runat="server" Text='<%# Eval("IS_MRO_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RowID" Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="200px">
                                            <ItemTemplate>

                                                <%-- <asp:LinkButton ID="lblpdfid" runat="server" Text='<%# Eval("PDFID") %>' CommandArgument='<%# Eval("PDFID") %>'
                                                    CommandName="PdfView" Font-Underline="true"></asp:LinkButton>--%>
                                                <asp:Label ID="lblpdfid" runat="server" Text='<%# Eval("PDFID") %>' />
                                                <asp:HiddenField ID="hdnRROFlag" Value='<%# Eval("RROFlag") %>' runat="server" />
                                                  <asp:Label ID="lblRROStatus" runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sachivalayam" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSACHIVALAYAM_NAME" runat="server" Text='<%# Eval("SACHIVALAYAM_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="House Holds ID" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHOSEHOLD_ID" runat="server" Text='<%# Eval("HOSEHOLD_ID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" runat="server" Text='<%# Eval("Name") %>' />                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="DOB" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldob" runat="server" Text='<%# Eval("DATE_OF_BIRTH") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGENDER" runat="server" Text='<%# Eval("GENDER")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRelation" runat="server" Text='<%# Eval("RELATION") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="MRO status" HeaderStyle-Width="250px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmrostatus" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Aadhaar" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAADHAR" runat="server" Text='<%# Eval("AADHAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ration Card">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("Ration_Card") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmroconfirm" runat="server" Text='<%# Eval("MROFlag") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="RRO Status" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrroconfirm" runat="server" Text='<%# Eval("RROFlag") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="RRO Addressed Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrroAddressedDate" runat="server" Text='<%# Eval("RROAddressedDate") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <%--   <asp:TemplateField HeaderText="Family Tagging" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkupdate" runat="server" CommandArgument='<%# Eval("HOSEHOLD_ID") %>' 
                                                    CommandName="FamilyTag" CssClass="btn btn-primary" Text="Tag"></asp:LinkButton> IS_PS_CONFIRM IS_MRO_CONFIRM
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="PDF Updation" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkpdfpaf" runat="server" CommandArgument='<%# Eval("HOSEHOLD_ID") %>'
                                                    CommandName="pdfpafupdate" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    </Columns>
                                </asp:GridView>

                                <asp:Label ID="lblpdfnodata" runat="server" Text="NO DATA FOUND FOR PDF"></asp:Label>
                            </div>
                        </div>
                        <%-- PDF Grid Ends--%>
                    </div>
                    <%-- PAF Grid Starts--%>
                    <div runat="server" id="divPAF" visible="false" class="container">
                        <div class="">
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                            <asp:HiddenField ID="HiddenField2" runat="server" />
                            <asp:HiddenField ID="HiddenField3" runat="server" />
                            <asp:HiddenField ID="HiddenField4" runat="server" />
                            <asp:HiddenField ID="HiddenField5" runat="server" />
                            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                <asp:GridView ID="grdreqreportPAF" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered"
                                    HorizontalAlign="Center" Font-Bold="True" OnRowCommand="grdreqreportPAF_RowCommand" OnPreRender="grdreqreportPAF_PreRender"
                                    OnRowDataBound="grdreqreportPAF_RowDataBound">

                                    <Columns>


                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IS PS CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_ps_flag1" runat="server" Text='<%# Eval("IS_PS_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IS MRO CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_mro_flag1" runat="server" Text='<%# Eval("IS_MRO_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RowID" Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId1" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <%--   <asp:LinkButton ID="lblpdfid1" runat="server" Text='<%# Eval("PDFID") %>' CommandArgument='<%# Eval("PDFID") %>'
                                                    CommandName="PafView" Font-Underline="true"></asp:LinkButton>--%>
                                                <asp:Label ID="lblpdfid1" runat="server" Text='<%# Eval("PDFID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sachivalayam" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSACHIVALAYAM_NAME1" runat="server" Text='<%# Eval("SACHIVALAYAM_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="House Holds ID" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHOSEHOLD_ID1" runat="server" Text='<%# Eval("HOSEHOLD_ID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName1" runat="server" Text='<%# Eval("Name") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="DOB" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldob1" runat="server" Text='<%# Eval("DATE_OF_BIRTH") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGENDER1" runat="server" Text='<%# Eval("GENDER")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRelation1" runat="server" Text='<%# Eval("RELATION") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="MRO status" HeaderStyle-Width="250px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmrostatus1" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Aadhaar" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAADHAR1" runat="server" Text='<%# Eval("AADHAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ration Card">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card1" runat="server" Text='<%# Eval("Ration_Card") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmroconfirm1" runat="server" Text='<%# Eval("MROFlag") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF Updation" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkButton1" runat="server" CommandArgument='<%# Eval("HOSEHOLD_ID") %>'
                                                    CommandName="pdfpafupdate1" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    </Columns>
                                </asp:GridView>
                                <asp:Label ID="lblpafnodata" runat="server" Text="NO DATA FOUND FOR PAF"></asp:Label>

                            </div>
                        </div>
                    </div>
                    <%-- PAF Grid Ends--%>
                </asp:Panel>
                <div>
                    <asp:Panel ID="pnlform" runat="server" Visible="false">

                        <div class="container-fluid">
                            <div class="registrationform">
                                <div class="row">
                                    <div class="col-md-7">
                                        <div class="forms1" style="border: 2px solid #2c587e; border-radius: 5px; height: 100%">
                                            <%--<h1>Requiring Body Registration Details</h1>--%>
                                            <h6 class="text-center formmainheading" style="margin: 0px;">Project Details</h6>

                                            <div class="row nomar">
                                                <div class="col-md-3 f1bg">
                                                    <label class="formlabel">Name of the Project:</label>
                                                </div>
                                                <div class="col-md-3 f2bg">
                                                    <asp:Label ID="lblprojectName" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-md-3 f1bg">
                                                    <label class="formlabel">Name of the Agency/Department:</label>
                                                </div>
                                                <div class="col-md-3 f2bg">
                                                    <asp:Label ID="lblAgentname" runat="server" MaxLength="75"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row nomar">
                                                <div class="col-md-3 f1bg">
                                                    <label class="formlabel">Name of the Department:</label>
                                                </div>
                                                <div class="col-md-3 f2bg">
                                                    <asp:Label ID="lbldepttype" runat="server">
                                                    </asp:Label>
                                                </div>
                                                <div class="col-md-3 f1bg">
                                                    <label class="formlabel">Department Category:</label>
                                                </div>
                                                <div class="col-md-3 f2bg">
                                                    <asp:Label ID="lbldeptcatg" runat="server">
                                                    </asp:Label>
                                                </div>
                                            </div>
                                            <div class="row nomar">
                                                <div class="col-md-3 f1bg">
                                                    <label class="formlabel">Estimated Cost Of Project:</label>
                                                </div>
                                                <div class="col-md-3 f2bg">
                                                    <asp:Label ID="lblcost" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-md-3 f1bg">
                                                    <label class="formlabel">Submitted Date:</label>
                                                </div>
                                                <div class="col-md-3 f2bg">
                                                    <asp:Label ID="lbldate" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <br />
                                            <br />
                                            <div class="row">
                                                <div class="col-md-4"></div>
                                                <div class="col-md-3">
                                                    <h6>Combined Sketch</h6>
                                                </div>
                                                <div class="col-md-3">
                                                    <h6>DPR</h6>
                                                </div>

                                            </div>
                                            <div class="row" style="margin-bottom: 10px;">
                                                <div class="col-md-4">
                                                    <h6 style="text-align: right;">Agriculture 1(A)</h6>
                                                </div>
                                                <div class="col-md-3">
                                                    <asp:HyperLink ID="hlagricombined" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                </div>
                                                <div class="col-md-3">
                                                    <asp:HyperLink ID="hlagridpr" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <h6 style="text-align: right;">Non Agriculture 1(B)</h6>
                                                </div>
                                                <div class="col-md-3">
                                                    <asp:HyperLink ID="hlnonagricombined" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                </div>
                                                <div class="col-md-3">
                                                    <asp:HyperLink ID="hlnonagridpr" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <div class="col-md-4"></div>
                                                <div class="col-md-3">
                                                    <asp:HyperLink ID="hySIAExempted" Target="_blank" runat="server" CssClass="btn btn-primary hl" NavigateUrl="~/Views/LtrSIAExemption.aspx" Visible="false">SIA Exempted</asp:HyperLink>
                                                </div>
                                                <div class="col-md-3">
                                                    <asp:HyperLink ID="hySIANonExempted" Target="_blank" runat="server" CssClass="btn btn-primary hl" NavigateUrl="~/Views/LtrSIANonExemption.aspx" Visible="false">SIA Non Exempted</asp:HyperLink>
                                                </div>
                                            </div>


                                            <%--<h6 class="text-left formmainheading" style="margin: 0px;">Project Address & Contact Details</h6>--%>
                                            <br />
                                            <br />
                                            <div class="row" style="margin: 0px;">

                                                <div class="col-xs-12 col-sm-6">
                                                </div>

                                                <div class="col-xs-12 col-sm-6">
                                                </div>

                                                <div class="col-xs-12 ">
                                                    <h6 class="text-center" style="margin: 20px 0px; background: #e1e1e1;">Requisition Report : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:HyperLink ID="hlDocumentView" Target="_blank" runat="server" CssClass="btn btn-primary hl">View / Download</asp:HyperLink>
                                                    </h6>
                                                    <%-- <label class="formlabel">View/Download  :</label>
                                            <input id="btnview" type="button" value="Click Here" onclick="openModal();" />--%>
                                                    <%-- <asp:LinkButton ID="lnkview" runat="server" Text="Click Here"></asp:LinkButton>--%>
                                                </div>



                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-5">

                                        <div class="forms1" style="border: 2px solid #2c587e; border-radius: 3px; padding: 10px; height: 100%">
                                            <asp:LinkButton ID="lnkaddnotes" runat="server" CssClass="btn-bdr btn text-primary fw-bold m-r10" OnClick="lnkaddnotes_Click">Add Notes <i class="fa fa-plus-circle"></i></asp:LinkButton>

                                            <asp:LinkButton ID="lnkviewpdf" runat="server" CssClass="btn-bdr btn text-success fw-bold" OnClick="lnkviewpdf_Click">View Notes <i class="fa fa-book"></i></asp:LinkButton>
                                            <%--<h1>Requiring Body Registration Details</h1>--%>
                                            <%--  <a href="#" class="btn-bdr btn text-primary fw-bold m-r10">Add Notes <i class="fa fa-plus-circle"></i></a>
                                        <a href="#" class="btn-bdr btn text-success fw-bold">View Notes <i class="fa fa-book"></i></a>--%>


                                            <div class="col-xs-12 col-sm-12 outerCon" style="margin-top: 5px; height: 444px">

                                                <%--<label class="formlabel">Remarks <span style="color: red">*</span> :</label>--%>
                                                <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control"
                                                    AutoComplete="off" TextMode="MultiLine" MaxLength="550"></asp:TextBox>

                                                <iframe id="ipdf" runat="server" scrolling="no" width="100%" height="100%" class="" style="overflow: hidden" seamless="seamless"></iframe>



                                            </div>

                                            <div class="row">


                                                <%--<div class="col-md-10">
                                               <div class="float-end" style="margin-bottom: 10px;width: 34%;">
                                                <label class="formlabel" style="float: left !important; line-height: 33px; margin-right: 10px;">Forward to <span style="color: red">*</span> : </label>
                                               <asp:DropDownList ID="ddlforwardto" runat="server" CssClass="form-control">
                                                   <asp:ListItem Value="00">Select</asp:ListItem>
                                                   <asp:ListItem Value="1">JC</asp:ListItem>
                                                   <asp:ListItem Value="2">Spl.Collector</asp:ListItem>
                                                       <asp:ListItem Value="3">DRO</asp:ListItem>
                                               </asp:DropDownList>
                                                   </div>
                                           </div>--%>
                                                <asp:HiddenField ID="hdnstatus" runat="server" />
                                                <div class="col-md-12">
                                                    <div class="float-end" style="margin-bottom: 10px;">
                                                        <input id="btnforward" type="button" class="btn btn-success" value="Sign & Forward to JC" style="display: none" />

                                                        <input id="btnclarify" type="button" class="btn btn-success" value="Approve" style="display: none" />


                                                    </div>

                                                </div>
                                                <br />
                                                <asp:Button ID="btnaccept" runat="server" CssClass="btn btn-success" Text="Forward to JD"
                                                    OnClick="btnaccept_Click" Style="display: none"></asp:Button>
                                                <asp:Button ID="btnreject" runat="server" CssClass="btn btn-danger" Text="Clarification Required from Registration Body"
                                                    OnClick="btnreject_Click" Style="display: none"></asp:Button>
                                                <asp:Button ID="btnfowardLAO" runat="server" CssClass="btn btn-success" Text="Clarification Required from Registration Body"
                                                    OnClick="btnfowardLAO_Click" Style="display: none"></asp:Button>
                                                <asp:HiddenField ID="hdnregid" runat="server" />
                                                <asp:HiddenField ID="hdnfilepath" runat="server" />
                                                <asp:HiddenField ID="hdnflow" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <%-- </div>--%>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-4"></div>
                                    <div class="col-md-4"></div>
                                    <div class="col-md-4"></div>

                                </div>
                                <div class="row">
                                    <div class="col-md-4"></div>
                                    <div class="col-md-8 text-right">
                                        <div style="margin: auto; float: right">
                                            <h5 style="margin-top: 10px; float: left; margin-right: 10px">
                                                <asp:Label ID="lblstatus" runat="server" ForeColor="Green" Visible="false">Approved</asp:Label>

                                            </h5>
                                            <input id="btnlao" type="button" class="btn btn-success" value="Forward to LAO" style="display: none; float: left; margin-right: 10px" />
                                            &nbsp; 
                        <asp:LinkButton ID="lnkback" runat="server" CssClass="btn btn-danger" Text="Back" Style="float: left"
                            OnClick="lnkback_Click"></asp:LinkButton>

                                        </div>

                                    </div>




                                </div>
                            </div>
                    </asp:Panel>
                </div>



                <div class="modal fade" id="PopPaf1" tabindex="-1" role="dialog">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5>Details of PAF</h5>
                                <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="pop1">
                                    <span aria-hidden="true">X</span>
                                </button>
                            </div>
                            <div class="modal-body">



                                <asp:GridView ID="GridView1" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" Font-Bold="True">

                                    <Columns>


                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber3" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IS PS CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_ps_flag13" runat="server" Text='<%# Eval("IS_PS_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IS MRO CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_mro_flag13" runat="server" Text='<%# Eval("IS_MRO_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="RowID" Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId13" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="200px">
                                            <ItemTemplate>

                                                <asp:Label ID="lblpdfid13" runat="server" Text='<%# Eval("PDFID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sachivalayam" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSACHIVALAYAM_NAME13" runat="server" Text='<%# Eval("SACHIVALAYAM_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="House Holds ID" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHOSEHOLD_ID13" runat="server" Text='<%# Eval("HOSEHOLD_ID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName13" runat="server" Text='<%# Eval("Name") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="DOB" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldob13" runat="server" Text='<%# Eval("DATE_OF_BIRTH") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGENDER13" runat="server" Text='<%# Eval("GENDER")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRelation13" runat="server" Text='<%# Eval("RELATION") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="MRO status" HeaderStyle-Width="250px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmrostatus13" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Aadhaar" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAADHAR13" runat="server" Text='<%# Eval("AADHAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ration Card">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card13" runat="server" Text='<%# Eval("Ration_Card") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="PDF PAF Updation" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkpdfpaf3" runat="server" CommandArgument='<%# Eval("HOSEHOLD_ID") %>'
                                                    CommandName="pdfpafupdate13" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>




                            </div>


                        </div>
                    </div>
                    <script type="text/javascript">
                        function openModalVillageSociety() {
                            $('[id*=PopPaf1]').modal('show');
                        }
                    </script>
                </div>


                <div class="modal fade" id="PopPdf1" tabindex="-1" role="dialog">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5>Details of PDF</h5>
                                <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="pop2">
                                    <span aria-hidden="true">X</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <asp:GridView ID="GridView2" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" Font-Bold="True">

                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber4" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IS PS CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_ps_flag4" runat="server" Text='<%# Eval("IS_PS_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IS MRO CONFIRM" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_mro_flag134" runat="server" Text='<%# Eval("IS_MRO_CONFIRM") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RowID" Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId134" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpdfid134" runat="server" Text='<%# Eval("PDFID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sachivalayam" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSACHIVALAYAM_NAME134" runat="server" Text='<%# Eval("SACHIVALAYAM_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="House Holds ID" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHOSEHOLD_ID134" runat="server" Text='<%# Eval("HOSEHOLD_ID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName134" runat="server" Text='<%# Eval("Name") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="DOB" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldob134" runat="server" Text='<%# Eval("DATE_OF_BIRTH") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGENDER134" runat="server" Text='<%# Eval("GENDER")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRelation134" runat="server" Text='<%# Eval("RELATION") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="MRO status" HeaderStyle-Width="250px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmrostatus134" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhaar" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAADHAR134" runat="server" Text='<%# Eval("AADHAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Ration Card">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card134" runat="server" Text='<%# Eval("Ration_Card") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                    <script type="text/javascript">
                        function openModalVillageSociety2() {
                            $('[id*=PopPdf1]').modal('show');
                        }
                    </script>
                </div>
            </ContentTemplate>
            <Triggers>
                <%--  <asp:PostBackTrigger ControlID="grdReqReport" />--%>
                <asp:PostBackTrigger ControlID="grdstatus" />
                <asp:PostBackTrigger ControlID="GridView1" />
                <asp:PostBackTrigger ControlID="GridView2" />

                <%--<asp:PostBackTrigger ControlID="lnknotviewed" />--%>

                <asp:PostBackTrigger ControlID="btnaccept" />
                <asp:PostBackTrigger ControlID="lnkaddnotes" />
                <asp:PostBackTrigger ControlID="lnkback" />
                <asp:PostBackTrigger ControlID="lnkviewpdf" />
                <asp:PostBackTrigger ControlID="btnfowardLAO" />
            </Triggers>
        </asp:UpdatePanel>

        <!-- Modal content starts-->


        <!-- Modal content ends-->
    </section>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>

    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>

    <script>
        $(document).ready(function () {

            $("#ContentPlaceHolder1_ipdf").contents().find(".icon").hide();

        });
        var object = { status: false, ele: null };
        $(function () {
            $("#btnforward").click(function () {
                if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
                    Message('Error', 'Please Enter Remarks', 'error');
                    document.getElementById('<%= txtremarks.ClientID %>').focus();
                    return false;
                }
               <%--  if (document.getElementById('<%= ddlforwardto.ClientID %>').value == "00") {
                     Message('Error', 'Please Select Forward to', 'error');
            document.getElementById('<%= ddlforwardto.ClientID %>').focus();
            return false;
                 }--%>
                Swal.fire({
                    title: 'Are you sure?',
                    text: 'Do you want Forward to JC',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Yes'

                }).then((result) => {
                    if (result.isConfirmed) {
                        object.status = true;

                        $("[id*=btnaccept]").click();

                    }
                })

            });
            $("#btnclarify").click(function () {
                if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
                    Message('Error', 'Please Enter Remarks', 'error');
                    document.getElementById('<%= txtremarks.ClientID %>').focus();
                    return false;
                }
                Swal.fire({
                    title: 'Are you sure?',
                    text: 'Do you want to Approve',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Yes'

                }).then((result) => {
                    if (result.isConfirmed) {
                        object.status = true;

                        $("[id*=btnreject]").click();

                    }
                })

            });
            $("#btnlao").click(function () {
                if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
                    Message('Error', 'Please Enter Remarks', 'error');
                    document.getElementById('<%= txtremarks.ClientID %>').focus();
                    return false;
                }
                Swal.fire({
                    title: 'Are you sure?',
                    text: 'Do you want Forward to LAO',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Yes'

                }).then((result) => {
                    if (result.isConfirmed) {
                        object.status = true;

                        $("[id*=btnfowardLAO]").click();

                    }
                })

            });
        });

        function hidebutton(status) {
            if (status == "show") {
                $("#btnforward").css("display", "block");

            }
            else {

                $("#btnforward").css("display", "none");
            }
        }

        function hidereturnbutton(status) {
            if (status == "show") {
                $("#btnclarify").css("display", "block");

            }
            else {

                $("#btnclarify").css("display", "none");
                if (document.getElementById('<%= hdnstatus.ClientID %>').value === '16') {
                    $("#btnlao").css("display", "block");
                    $("#btnlao").prop("disabled", true);
                }


            }
        }

        function hidelaobutton(status) {
            $("#btnlao").css("display", "block");
            if (status == "show") {

                $("#btnlao").prop("disabled", false);


            }
            else {

                $("#btnlao").prop("disabled", true);
            }
        }

        function hidelaobuttonforwardclick(status) {
            $("#btnlao").css("display", "block");
            Message('Error', 'Request Forward failed due to Non Completion of SIA Process', 'error');
        }

        // dataTvke functionaliyty
        //$('#ContentPlaceHolder1_rblfamilytype').click(function () {
        //   // alert('Clicked radio button');

        //});

        $(function () {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                //alert('prm not nulll');
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        CreateDataTable();
                    }
                })
            }

            CreateDataTable();

            function CreateDataTable() {
                // alert('creating datatable');

                //$('#ContentPlaceHolder1_grdReqReport').DataTable();

                var htmlRow = $("#ContentPlaceHolder1_grdReqReport").find('tr')[1];
                var text = $(htmlRow).text();
                var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
                if (!IsNoRecords) {
                    $("#ContentPlaceHolder1_grdReqReport").dataTable();
                }

                $('#ContentPlaceHolder1_grdReqReportPAF').DataTable();
            }

        });

    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_GSWSMaterDataGrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_GSWSMaterDataGrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    pageLength: 100,
                    autowidth: true,
                    dom: 'Blfrtip',
                    responsive: true,

                    buttons: [
                        {
                            extend: 'excel',
                            filename: 'GSWS_Master_Data_' + $('#ContentPlaceHolder1_ddlSachivalayam').val() + "_" + $('#ContentPlaceHolder1_ddlCluster').val()
                        }
                    ]


                });
            }

        });

    </script>
</asp:Content>
