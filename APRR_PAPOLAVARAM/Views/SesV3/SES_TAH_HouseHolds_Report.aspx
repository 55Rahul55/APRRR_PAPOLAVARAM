<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_TAH_HouseHolds_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_TAH_HouseHolds_Report" %>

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
      
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Tahsildar HouseHold Report                                    
                    </h5>
                </div>
                <br />
                <asp:HiddenField ID="hdnusrid" runat="server" />

                <div class="row" runat="server" id="div2" style="overflow: scroll;">
                    
                 
                    <asp:GridView ID="gdvTahHHReport" runat="server" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" ShowFooter="true"
                        class="table table-bordered " OnRowDataBound="gdvTahHHReport_RowDataBound" OnPreRender="gdvTahHHReport_PreRender">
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
                            <asp:TemplateField HeaderText="Mandal" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblMandal" runat="server" Text='<%# Eval("MandalName") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblMandalfooter" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Habitation" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblHaibtationName" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblHaibtationNamefooter" Text="TOTAL" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS DIGITAL KEY REGISTER BY PANCHYAT SEC." HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblIsRegister" runat="server" Text='<%# Eval("Is_DigitalKey_Register_By_PS") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblIsRegisterfooter" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TOTAL NO OF HOUSE HOLDS" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblNoofHouseHolds" runat="server" Text='<%# Eval("Total_NoOf_HouseHolds") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblNoofHouseHoldsfooter" Text="Total" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TOTAL FAMILY MEMBERS" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lbltotalfamMembers" runat="server" Text='<%# Eval("Total_Family_Members") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalfamMembersfooter" Text="" runat="server" Style="font-weight: bold;">></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FAMILY DIGITALLY SIGENED BY PS AND SENT TO TAHSILDAR" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPsTransferedHHS" runat="server" Text='<%# Eval("PS_Transferd_Tah_Households") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPsTransferedHHSfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NO OF FAMILY MEMBERS CONFORMED BY PANCHAYAT SEC" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblTahAddressed" runat="server" Text='<%# Eval("PS_Addressed_Family_Members") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTahAddressedfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PENDING HOUSE HOLDS AT PANCHAYAT SEC" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPSPendingHHS" runat="server" Text='<%# Eval("Pending_HouseHolds_PS") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPSPendingHHSfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PENDING FAMILY MEMBERS AT PANCHAYAT SEC" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPSPendingMembers" runat="server" Text='<%# Eval("Pending_FamilyMember_PS") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPSPendingMembersfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="PERCENTAGES OF FAMILIES DIGITALLY SIGNED BY PS AND SENT TO TAHSILDAR" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPSPendinghouseHold" runat="server" Text='<%# Eval("PSPercentageHouseHold") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPSPendinghouseHoldfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="PERCENTAGE OF NO OF FAMILY MEMBERS CONFORMED BY PANCHAYATH" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPSPercentMembers" runat="server" Text='<%# Eval("PSPercentageFamilyMembers") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPSPercentMembersfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="TOTAL PDF'S GENERATED" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lbltotalpdfcnt" runat="server" Text='<%# Eval("TotalPdfCount") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="llblTotalpdfcountfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="NO OF PDF'S APPROVED BY TAHSILDAR" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblTahApproved" runat="server" Text='<%# Eval("TahApprovedPdfCount") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="llblTahApprovedfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NO OF PDF'S INELIGIBLE MADE BY TAHSILDAR" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblTahIneligible" runat="server" Text='<%# Eval("TahIneligiblePdfCount") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="llblTahIneligiblefooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PENDING PDF'S" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblpendingpdf" runat="server" Text='<%# Eval("PendingPDFs") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalpendingpdffooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="PDF RECEIVED FROM TAH" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblpdfreceivedfromtah" runat="server" Text='<%# Eval("PdfReceivedfromtah") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalpdfreceivedfromtahfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="RRO APPROVED" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblrroapproved" runat="server" Text='<%# Eval("RROApproved") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalrroapprovedfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="RRO MADE INELIGIBLE" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblrroineligible" runat="server" Text='<%# Eval("RROineligible") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalrroeligiblefooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RRO REJECTED" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblrrorejected" runat="server" Text='<%# Eval("RRORejected") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalrrorejectedfooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="PENDING PDF AT RRO" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblpendingpdfsarrro" runat="server" Text='<%# Eval("PendingPDFsarRRO") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalpendingpdfsarrrofooter" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkview" runat="server"
                                        CommandName="viewdet" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                        </Columns>
                        <EmptyDataTemplate>
                            <div>NO RECORDS FOUND</div>
                        </EmptyDataTemplate>


                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <FooterStyle BackColor="#074a86" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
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
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

   

     <script type="text/javascript">
         $(document).ready(function () {

             var htmlRow = $("#ContentPlaceHolder1_gdvTahHHReport").find('tr')[1];
             var text = $(htmlRow).text();
             var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
             if (!IsNoRecords) {
                //$("#ContentPlaceHolder1_gdvTahHHReport").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                 $("#ContentPlaceHolder1_gdvTahHHReport").dataTable({
                     pageLength: 100,                   
                     autowidth: true,
                     dom: 'Blfrtip',
                     scrollX:true,
                     responsive: true,
                     buttons: [
                         {
                             extend: 'excel',
                             filename: 'SES_TAH_HouseHolds_Report' + $('#ContentPlaceHolder1_gdvTahHHReport').val()
                         }
                     ],
                 


                 });                

                 //when scrollX is true, footer also move along with the table when we scroll
                 $('.dataTables_scrollBody').css({
                     'overflow': 'hidden',
                     'border': '0'
                 });
                 $('.dataTables_scrollFoot').css('overflow', 'auto');
                 $('.dataTables_scrollFoot').on('scroll', function () {
                     $('.dataTables_scrollBody').scrollLeft($(this).scrollLeft());

                 });

             }

         });

     </script>

</asp:Content>
