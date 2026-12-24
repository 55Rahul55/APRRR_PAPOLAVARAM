<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master"   AutoEventWireup="true" CodeBehind="PDFEligibilityReport.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PDFEligibilityReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">PDF Eligibility Report</h5>
                </div> 
                <div style="margin-left:87% !important;margin-top:5px !important">
                   <asp:Button ID="btnexcel" runat="server" CssClass="btn btn-success" OnClick="btnexcel_Click" Text="Export to Excel" />
                </div>

                <div class=" " runat="server" id="divnew" style="overflow: auto">
                    <asp:GridView runat="server" ID="gvPDFEligibilityReport" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered"
                        HorizontalAlign="Center" ShowFooter="false">
                    <%--    	DistName		MandalName		VillageName	HABITATION_NAME	ClusterID
                        HHSID	NAME		PDFID	MRO_Status			MRO_Remarks		
                        Cast_Desc	Status	OptionType	AnnuityOptionDesc--%>
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="District Name" ItemStyle-HorizontalAlign="Left" >
                                <ItemTemplate>
                                    <asp:Label ID="lblDistrictName" runat="server" Text='<%# Eval("DistName") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                           
                            <asp:TemplateField HeaderText="Mandal Name" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="housecss">
                                <ItemTemplate>
                                    <asp:Label ID="lblMandalName" runat="server" Text='<%# Eval("MandalName") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Village Name" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblVillageName" runat="server" Text='<%# Eval("VillageName") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATIONNAME" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblHABITATIONNAME" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cluster ID" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblClusterID" runat="server" Text='<%# Eval("ClusterID")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HouseHold ID" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblHHSID" runat="server" Text='<%# Eval("HHSID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblName" runat="server" Text='<%# Eval("NAME") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PDF ID" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="MRO Status" Visible="false" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblMROStatus" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                              <asp:TemplateField HeaderText="MRO Remarks"  ItemStyle-HorizontalAlign="Left"  >
                                <ItemTemplate>
                                    <asp:Label ID="lblMRORemarks" Style="width:250px" runat="server" Text='<%# Eval("MRO_Remarks") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Cast"  ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblcaste" runat="server" Text='<%# Eval("Cast_Desc") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                             <asp:TemplateField HeaderText="Status"  ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblstatus" runat="server" Text='<%# Eval("Status") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Option Type"  ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lbloptiontype" runat="server" Text='<%# Eval("OptionType") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Annuity Option"  ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:Label ID="lblannuity" runat="server" Text='<%# Eval("AnnuityOptionDesc") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>
            </div>
        </div>

    </section>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
    <script type="text/javascript">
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

    </script>
    <%--<script type="text/javascript">
        $(document).ready(function () {

            $('.tbldatatable').dataTable({
                "oLanguage": {
                    "sEmptyTable": "No Records Found"
                },
                bPaginate: true,

            });
        });


    </script>--%>
    <style>
        .table.table-bordered * {
            font-size: 12px !important;
        }
    </style>

    <%--<script type="text/javascript">
        $('#btnDownload').click(function () {
            //alert('Export Button CLicked');
            var cuDate = new Date();
            //alert(cuDate.toLocaleTimeString());
            $('#ContentPlaceHolder1_gvPDFEligibilityReport').table2excel({
                name: "Table2Excel",
                filename: "PDFEligibility_Report_" + cuDate.toLocaleTimeString(),
                extn: "xlsx"
            });
            return false;
        });

        function Download() {
            alert('Export Button CLicked');
            return false;
        }
    </script>--%>
</asp:Content>
