<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_Requested_Doc_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_Requested_Doc_Report" %>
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
                  .card-style1 {
            padding:0px;
        }
         table tbody tr th{
               font-size:12px;
             font-weight:100;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Requested Document Report                                     
                    </h5>
                </div> 
                   <br />
                <asp:HiddenField ID="hdncreatedby" runat="server" /> 
                    
                    <div class=" " runat="server" id="divnew" style="overflow: auto;">
                        <asp:GridView runat="server" ID="requesteddocgrid" CssClass="ContentPlaceHolder1_requesteddocgrid"
                            ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                         ItemStyle-HorizontalAlign="Center">
                                         <ItemTemplate>
                                             <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                         </ItemTemplate>
                                       
                                     </asp:TemplateField>
                                <asp:TemplateField HeaderText="CLUSTER ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblClusterID" Text='<%# Eval("ClusterID")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HHSID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" 
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblhhsid" Text='<%# Eval("HHSID")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FAMILY MEMBER NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfamilymemberID" Text='<%# Eval("FamilyMemberName")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PENDING DOCUMENT NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPendingDocumentName" Text='<%# Eval("PendingDocumentName")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                  <asp:TemplateField HeaderText="REMARKS" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRemarks" Text='<%# Eval("Remarks")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="REQUESTED BY" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCreated_By" Text='<%# Eval("Created_By")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                  <asp:TemplateField HeaderText="REQUESTED DATE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCreated_Date" Text='<%# Eval("Created_Date")  %>' runat="server"></asp:Label>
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
            var htmlRow = $("#ContentPlaceHolder1_requesteddocgrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_requesteddocgrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                });
            }                     
        });

   </script>
</asp:Content>
