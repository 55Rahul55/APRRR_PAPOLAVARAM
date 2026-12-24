<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="InEligiblePDFReport.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.InEligiblePDFReport" %>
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
                   <asp:Button ID="btnexcel" runat="server" CssClass="btn btn-success"  Text="Export to Excel" OnClick="btnexcel_Click"/><%--OnClick="btnexcel_Click"--%>
                </div>
                <div id="divgrid" runat="server" class="" style="overflow: auto; width: 100%">
                    <asp:GridView ID="gvIneligiblePdfRpt" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered tbldatatable" HorizontalAlign="Center" Visible="true">
                        <%-- OnPreRender="gvColonydetails_PreRender" --%>
                        <Columns>                            
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--/@ColonyID nvarchar(50), @colonyName nvarchar(2000),  @estimatedbenefcount int--%>


                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHabitationName" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                                                
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PDF ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPDFID" Text='<%# Eval("PDFID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <%--<asp:TemplateField HeaderText="SACHIVALAYAM CODE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSACHIVALAYAM_CODE" Text='<%# Eval("SACHIVALAYAM_CODE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHOUSEHOLD_ID" Text='<%# Eval("HOUSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAME" Text='<%# Eval("NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="AADHAAR" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAADHAR" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RATION CARD" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRATION_CARD" Text='<%# Eval("RATION_CARD") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF BIRTH" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDOB" Text='<%# Eval("DATEOFBIRTH") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>
                            <%--  By RRR--%>
                            <asp:TemplateField HeaderText="GENDER" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblGENDER" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Cluster ID" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblClusterID" Text='<%# Eval("ClusterID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PS Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPS_Remarks" Text='<%# Eval("PS_Remarks") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="MRO Remarks" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMRO_Remarks" Text='<%# Eval("MRO_Remarks") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>                           
                        </Columns>

                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <FooterStyle BackColor="#006699" ForeColor="White" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>
                <div id="divNoRecords" runat="server" visible="false">
                    <asp:Label ID="lblEmptyData" runat="server"></asp:Label>
                </div>
                <%--<div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                    <h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>
                                    <table id="tblPre1" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                        <thead>
                                            //SNo	HABITATION_NAME	PDFID	SACHIVALAYAM_CODE	HOUSEHOLD_ID	NAME	AADHAR	RATION_CARD	DATEOFBIRTH	GENDER ClusterID	PS_Remarks	MRO_Remarks            
                                            <tr>
                                                <th>S.No</th>
                                                <th>HABITATION NAME</th>
                                                <th>PDF ID</th>
                                                <th>SACHIVALAYAM CODE</th>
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

                                </div>--%>
            </div>
        </div>
        
    </section>    
    <script src="../../assets/assets/js/jquery-3.6.0.min.js"></script>
<%--    
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>--%>

    <%--<script type="text/javascript">
        $(document).ready(function () {
            var htmlRow = $("#ContentPlaceHolder1_gvPDFEligibilityReport").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_gvPDFEligibilityReport").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    scrollX: true
                });
            }
        });
    </script>--%>   
    <style>
        .table.table-bordered * {
            font-size: 12px !important;
        }
    </style>
   <%-- <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $.ajax({                
                type: "POST",
                url: "InEligiblePDFReport.aspx/GetInEligiblePDFRpt",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {                   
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
                            //SNo	HABITATION_NAME	PDFID	SACHIVALAYAM_CODE	HOUSEHOLD_ID	NAME	AADHAR	RATION_CARD	DATEOFBIRTH	GENDER ClusterID	PS_Remarks	MRO_Remarks            
                            { 'data': 'SNo', 'className': 'text-center' },
                            { 'data': 'HABITATION_NAME', 'className': 'text-center' },
                            { 'data': 'PDFID', 'className': 'text-center' },
                            { 'data': 'SACHIVALAYAM_CODE', 'className': 'text-left' },
                            { 'data': 'HOUSEHOLD_ID', 'className': 'text-left' },
                            { 'data': 'NAME', 'className': 'text-left' },
                            { 'data': 'AADHAR', 'className': 'text-left' },
                            { 'data': 'RATION_CARD', 'className': 'text-left' },
                            { 'data': 'DATEOFBIRTH', 'className': 'text-left' },
                            { 'data': 'GENDER', 'className': 'text-left' },
                            { 'data': 'ClusterID', 'className': 'text-left' },
                            { 'data': 'PS_Remarks', 'className': 'text-left' },
                            { 'data': 'MRO_Remarks', 'className': 'text-left' }
                        ]
                    });
                },

                error: function (response) {
                    var Res = response;

                }


            });
        });
        
        
    </script>  --%>
    
</asp:Content>
