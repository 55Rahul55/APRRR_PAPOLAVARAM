<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="InEligiblePDFRptTest.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.InEligiblePDFRptTest" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <%--<link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />--%>
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        table tbody tr td input {
            width: auto !important;
        }

        .buttons {
            float: inherit;
        }

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }

        .modal {
            --bs-modal-width: 1000px !important;
        }

        .fade:not(.show) {
            opacity: initial !important;
        }


        .fade {
            background-color: rgba(0,0,0,0.5) !important;
        }

        .card-style1 {
            padding: 0px;
        }

        .dataTables_filter label {
            display: flex;
            margin-right: 10px;
            margin-top: 3px;
        }

        .dataTables_length {
            margin-top: 4px;
        }
        table.table.table-bordered{
            margin-bottom:0px !important
        }


         .dataTables_scrollHead table thead tr th:nth-child(4){
            min-width:86px !important;
        }
          .dataTables_scrollHead table thead tr th:nth-child(6){
            min-width:54px !important;
        }
           .dataTables_scrollHead table thead tr th:nth-child(7){
            min-width:252px !important;
        }
              .dataTables_scrollHead table thead tr th:nth-child(8){
            min-width:51px !important;
        }
              .dataTables_scrollHead table thead tr th:nth-child(9){
            min-width:40px !important;
        }



        .dataTables_scrollHead table thead tr th:nth-child(10){
            min-width:250px !important;
        }
           .dataTables_scrollBody table tbody tr td:nth-child(7){ 
            min-width:150px !important;
        }
         .dataTables_scrollBody table tbody tr td:nth-child(10){
            min-width:250px !important;
        }
          @media (min-width: 1200px) {        
            
             .logo-info-bar-wrap {
                height: 114px !important;
            }
        }
         nav > div > ul > li {
    
    line-height: 1.7rem !important;

  
}
.menu-wrap{
    background-color:#f1f0f0 !important;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">InEligibility PDF Report</h5>
                </div> 
                <div style="margin-left:87% !important;margin-top:5px !important">
                   <asp:Button ID="btnexcel" runat="server" CssClass="btn btn-success"  Text="Export to Excel" /><%--OnClick="btnexcel_Click"--%>
                </div>                
                <div id="divNoRecords" runat="server" visible="false">
                    <asp:Label ID="lblEmptyData" runat="server"></asp:Label>
                </div>
                <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                    <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                    <table id="tbl" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                        <thead>                                            
                                            <tr>
                                                <th>S.No</th>
                                                <th>HABITATION NAME</th>
                                                <th>PDF ID</th>                                                
                                                <th>HOUSEHOLD ID</th>
                                                <th>NAME</th>                                                
                                                <th>AADHAAR</th>
                                                <th>RATION CARD</th>
                                                <th>DATE OF BIRTH</th>
                                                <th>GENDER</th>
                                                <th>Cluster ID</th>
                                                <th>PS Remarks</th>
                                                <th>MRO Remarks</th>
                                            </tr>                                            
                                        </thead>
                                        <tbody>

                                        </tbody>
                                    </table>

                                </div>
            </div>
        </div>
        
    </section>    
    <script src="../../assets/assets/js/jquery-3.6.0.min.js"></script> 
    <style>
        .table.table-bordered * {
            font-size: 12px !important;
        }
    </style>
     <script type="text/javascript">
         $(document).ready(function () {
             debugger;
            $.ajax({                
                type: "POST",
                url: "InEligiblePDFRptTest.aspx/GetInEligiblePDFRpt",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {                   
                    var Result = response.d;
                    $('#tbl').DataTable({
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
                            { 'data': 'SNo', 'className': 'text-center' },
                            { 'data': 'HABITATION_NAME', 'className': 'text-center' },
                            { 'data': 'PDFID', 'className': 'text-center' },
                            { 'data': 'HOUSEHOLD_ID', 'className': 'text-left' },
                            { 'data': 'NAME', 'className': 'text-left' },
                            { 'data': 'AADHAR', 'className': 'text-left' },
                            { 'data': 'RATION_CARD', 'className': 'text-left' },
                            { 'data': 'DATEOFBIRTH', 'className': 'text-left' },
                            { 'data': 'GENDER', 'className': 'text-left' },
                            { 'data': 'ClusterID', 'className': 'text-left' },
                            { 'data': 'PS_Remarks', 'className': 'text-left' },
                            { 'data': 'MRO_Remarks', 'className': 'text-left' }
                        ],
                        pageLength:10
                    });
                },
                error: function (response) {                    
                    var Res = response;
                }
            });
        });                
     </script>  
</asp:Content>
