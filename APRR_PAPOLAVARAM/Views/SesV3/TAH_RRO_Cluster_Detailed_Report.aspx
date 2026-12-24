<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TAH_RRO_Cluster_Detailed_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.TAH_RRO_Cluster_Detailed_Report" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        th,td{
            border-right:1px solid #aaa;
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
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">TAH Cluster Details Report                                       
                    </h5>

                </div>
                <br />
              <div class="row">
                    <div class="col-md-2">
                            <asp:Label runat="server" Text="HABITATION ID : " style="font-weight:bold;"></asp:Label>
                    </div>
                    <div class="col-md-4">
                        <asp:DropDownList ID="ddlhabitationid" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlhabitationid_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                   <div class="col-md-2">
                            <asp:Label runat="server" Text="CLUSTER : " style="font-weight:bold;"></asp:Label>
                    </div>
                    <div class="col-md-4">
                        <asp:DropDownList ID="clusterddl" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="clusterddl_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <br />
                 <asp:HiddenField ID="hdnuserid" runat="server" /> 
                <asp:HiddenField ID="hdnclusterid" runat="server" /> 
                      <asp:HiddenField ID="hdnhabitationid" runat="server" /> 
                    <div class="" runat="server" id="divnew" style="overflow: auto;">
                        <asp:GridView runat="server" ID="Tahclustdetailsreportgrid" 
                            ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" class="table table-bordered " CssClass="ContentPlaceHolder1_Tahclustdetailsreportgrid table-bordered" OnRowDataBound="Tahclustdetailsreportgrid_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="HHSID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblhhsid" Text='<%# Eval("HHSID")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="NO.OF FAMILY MEMBERS" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblnooffamilymember" Text='<%# Eval("No of Family Members")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="NO.OF PDF'S" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblnoofpdfs" Text='<%# Eval("No of PDFs")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PDF DETAILS" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:GridView runat="server" ID="grdpdfdetails"
                                            ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered ">
                                            <Columns>
                                                <asp:TemplateField HeaderText="PDF ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpdfid" Text='<%# Eval("PDFID")  %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="PDF NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpdfname" Text='<%# Eval("PDFName")  %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="FAMILY MEMBER NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfamilymemname" Text='<%# Eval("FamilyMemberName")  %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="RELATION" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrelation" Text='<%# Eval("RelationDesc")  %>' runat="server"></asp:Label>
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
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
    <style>
        .buttons {
            float: inherit;
        }
    </style>
   <script type="text/javascript">
        $(document).ready(function () {
            var htmlRow = $("#ContentPlaceHolder1_Tahclustdetailsreportgrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_Tahclustdetailsreportgrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                });
            }                     
        });

   </script>
</asp:Content>
