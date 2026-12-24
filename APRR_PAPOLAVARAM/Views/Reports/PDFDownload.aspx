<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="PDFDownload.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Reports.PDFDownload" %>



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
          .card-style1 {
 padding: 0px !important;
}
          table.table.table-bordered{
              margin-bottom:0px;
          }
          .fade:not(.show){
              opacity : 1;
              background:#00000040 !important
          }
         .modal#exampleModal .modal-dialog{
             min-width:650px;
         }
         .modal-body h5{
             margin-left:16px;
         }
    </style>


    

    </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <!-- Modal -->
    
      
    <section class="contact-box" style="background: #fff;">
      
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white;margin-bottom:0px;">Habitation  Wise SES Details                                  
                    </h5>
                </div>
                
                <asp:HiddenField ID="hdnusrid" runat="server" />
                  <asp:HiddenField ID="hdnmandalid" runat="server" />
                  <asp:HiddenField ID="hdndisid" runat="server" />
                <div class=" " runat="server" id="div2" style="overflow: auto;">
                    <asp:GridView ID="RROdatagrid" runat="server" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" ShowFooter="true"
                        class="table table-bordered mt-0 " OnRowDataBound="RROdatagrid_RowDataBound"
                        OnRowCommand="RROdatagrid_RowCommand">
                        <%----%>
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblsnofooter" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Habitation Id" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right" visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblSecID" runat="server" Text='<%# Eval("HABITATION_ID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblsecidfooter" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                          
                            <asp:TemplateField HeaderText="Habitation Name" FooterStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblhabitationname" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                    <asp:HiddenField runat="server" ID="hdnhabitionid" Value='<%# Eval("HABITATION_ID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblhabitnamefooter" Text="Total" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total PDFs" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lbltotalhous" runat="server" Text='<%# Eval("PDFsGeneratedByPS") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalhouscnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PDFs approved by Tahsildar" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPSSub" runat="server" Text='<%# Eval("PDFsApprovedByTahsildar") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPSSubcnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Approved" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblRROTotal" runat="server" Text='<%# Eval("PDFsApprovedByRRO") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblRROTotalcnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Ineligible" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblineligible" runat="server" Text='<%# Eval("PDFsIneligibleByRRO") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblineligiblecnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Pending" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblcomplete" runat="server" Text='<%# Eval("PDFsPendingByRRO") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalcompletecnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                           
                            
                        </Columns>
                        <EmptyDataTemplate>
                            <div>NO RECORDS FOUND</div>
                        </EmptyDataTemplate>
                        <FooterStyle BackColor="#074a86" ForeColor="black" HorizontalAlign="right" VerticalAlign="Middle" />
                        <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="black" />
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
 
        <script src="../../assets/bootstrap/jquery.min.js"></script>
        <script src="../../assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
</asp:Content>