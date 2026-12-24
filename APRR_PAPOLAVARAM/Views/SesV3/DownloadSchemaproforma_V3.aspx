<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DownloadSchemaproforma_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.DownloadSchemaproforma_V3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <script src="../../assets/assets/js/jquery-3.6.0.min.js"></script>
    <link href="../../assets/css/latest-style.css" rel="stylesheet" />
        <script src="../../assets/bootstrap/jquery.min.js"></script>
    <style type="text/css">
        .align
        {
            font-weight:bold;
            padding-top:10px;
            padding-bottom:10px;
        }
        .auto-style1 {
            width: 406px;
        }
        /*@media print {
            table#gvhabitationSS {
                display: none !important;
            }
        }*/
        table#gvhabitationSS tbody:first-child {
            display: none !important;
        }
        table#gvhabitationSS tbody:last-child tr:nth-child(odd) {
            display: none !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div runat="server" id="divprint">
    <div class="row" runat="server"  >
          <div > <%--class="formmainheading1" background-color: #074a86 !important;--%>
                  <h3  style="text-align: center;color:black">Abstract of Habitations Social Status</h3>
                </div>

                    <asp:GridView ID="gvhabitationSS" runat="server" class="table table-bordered" style="width:100%"  OnRowDataBound="gvhabitationSS_RowDataBound"
                        AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"    >

                      <%--  <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>   AlternatingRowStyle-CssClass="gvAltRow"--%>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <thead style="color: black; font-weight: bold; ">

                                        <tr >
                                            
                                            <th rowspan="2"">S.No</th>
                                            <th  rowspan="2">Habitation Name</th>
                                          

                                            <th    colspan="3">PDF</th>
                                            <th   colspan="3">PAF</th>
                                        </tr>
                                        <tr>

                                            <th >SC</th>
                                            <th  >ST</th>
                                            <th  >Others</th>

                                            <th  >SC</th>
                                            <th  >ST</th>
                                            <th  >Others</th>
                                        </tr>
                                    </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                  
                                    <tr  >
                                         <%--<td  >
                                        <asp:Label ID="Label1" runat="server"   ></asp:Label>
                                    </td>--%>
                                    
                                    <td  >
                                        <asp:Label ID="lblsno" runat="server"    Text='<%#Eval("Sno")%>'></asp:Label>
                                    </td>
                                    <td  >
                                        <asp:Label ID="lblhabitationname" runat="server"  Text='<%#Eval("HABITATION_NAME")%>'></asp:Label>
                                    </td>
                                  
                                    <td  style="text-align:right;">
                                        <asp:Label ID="lblpdfsc" runat="server" CssClass="text-center"  Text='<%#Eval("PDF_SC")%>'></asp:Label>
                                    </td>
                                    <td  style="text-align:right;">
                                        <asp:Label ID="lblpdfst" runat="server" Text='<%#Eval("PDF_St")%>'></asp:Label>
                                    </td>
                                    <td  style="text-align:right;">
                                        <asp:Label ID="lblpdfothers" runat="server" Text='<%#Eval("PDF_OTHERPDF")%>'></asp:Label>
                                    </td>

                                    <td  style="text-align:right;">
                                        <asp:Label ID="lblpafsc" runat="server"  Text='<%#Eval("PAF_SC")%>'></asp:Label>
                                    </td>
                                    <td  style="text-align:right;">
                                        <asp:Label ID="lblpafst" runat="server" Text='<%#Eval("PAF_St")%>'></asp:Label>
                                    </td>
                                    <td style="text-align:right;">
                                        <asp:Label ID="lblpafothers" runat="server"  Text='<%#Eval("PAF_OTHERPAF")%>'></asp:Label>
                                    </td>
                                    </tr>


                                </ItemTemplate>

                                <FooterTemplate>

                                        <tr style="color: black; font-weight: bold; padding:2px;" > <%--background-color: #074a86 !important;--%>
                                              <th  rowspan="2" >
                                              
                                            </th>
                                            <th   class="text-center  ">
                                            TOTAL
                                            </th>
                                        
                                            <th style="text-align:right" >
                                                  <asp:Label ID="lbltotalpdfsc"  runat="server"></asp:Label>
                                            </th>
                                            <th style="text-align:right">
                                                  <asp:Label ID="lbltotalpdfst" runat="server"></asp:Label>
                                            </th>
                                            <th style="text-align:right" >
                                                  <asp:Label ID="lbltotalpdfothers" runat="server"></asp:Label>
                                            </th> 

                                            <th style="text-align:right" >
                                                  <asp:Label ID="lbltotalpafsc" runat="server"></asp:Label>
                                            </th>
                                            <th style="text-align:right" >
                                                  <asp:Label ID="lbltotalpafst" runat="server"></asp:Label>
                                            </th>
                                            <th style="text-align:right"  >
                                                  <asp:Label ID="lbltotalpafothers" runat="server"></asp:Label>
                                            </th>
                                          
                                        </tr>
                                  
                                </FooterTemplate>
                            </asp:TemplateField>
                        </Columns>

                      <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle> 
                    </asp:GridView>


                </div>
        <br /><br />
          <div class="formmainheading1">
                  <h3  style="text-align: center;color:black">RR Scheme Proforma</h3>
                </div>
             <div class="row" runat="server"  style="overflow: scroll; max-height: 4 00px; max-width: 100%">

                 <asp:GridView ID="grdschemeproforma" runat="server" class="table table-bordered" ShowHeaderWhenEmpty="true" ShowFooter="true"
                     EmptyDataText="No Records Found" AutoGenerateColumns="false" OnRowDataBound="grdschemeproforma_RowDataBound">
                     <HeaderStyle  ForeColor="black" CssClass="gvfixedheader" /> <%--BackColor="#074a86"  BackColor="#074a86" --%>
                     <FooterStyle ForeColor="black" CssClass="gvfixedfooter" />

                     <Columns>
                         <asp:TemplateField HeaderText="SNo." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                             <ItemTemplate>

                                 <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Habitation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                             <ItemTemplate>

                                 <asp:Label ID="lblhabitationname" runat="server" Text='<%#Eval("HABITATION_NAME")%>'></asp:Label>

                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotal" runat="server" Font-Bold="true" Text='TOTAL'></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Center" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="SES SL.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblrowid" runat="server" Text='<%#Eval("ROWID")%>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Benificiary Name" HeaderStyle-HorizontalAlign="Center">

                             <ItemTemplate>
                                 <asp:Label ID="lblname" runat="server" Text='<%#Eval("Name")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Father's Name with surname" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblfathername" runat="server" Text='<%#Eval("FATHER_NAME")%>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>

                         <asp:TemplateField HeaderText="Relation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblrelation" runat="server" Text='<%#Eval("RelationDesc")%>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Caste" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblcaste" runat="server" Text='<%#Eval("Caste")%>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="SubCaste" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblsubsubcaste" runat="server" Text='<%#Eval("subcaste")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Ration Card Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblrationcard" runat="server" Text='<%#Eval("Ration_Card")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Name of the Bank" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblbankname" runat="server" Text='<%#Eval("NameOfTheBank")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Account No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblbankaccount" runat="server" Text='<%#Eval("BANK_ACCOUNT")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Aadhaar No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblaadhaar" runat="server" Text='<%#Eval("AADHAR")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Is PDF or PAF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                             <ItemTemplate>

                                 <asp:Label ID="lblpdforpaf" runat="server" Text='<%#Eval("IS_pdf_Paf")%>'></asp:Label>
                             </ItemTemplate>

                         </asp:TemplateField>
                        
                         <asp:TemplateField HeaderText="One time assistance allowance @ Rs.36,000/- per each PDF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblpdfalloowance" runat="server" Text='<%#Eval("PDF_Allowance")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalpdfallowance" runat="server" Font-Bold="true"></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Transportation allowance Rs.50,000 per each PDF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblpdftransport" runat="server" Text='<%#Eval("PDF_Transport")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalpdftransport" runat="server" Font-Bold="true"></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Payment of Cattle shed and pettyshops Rs.25,000/- per each PDF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblcattlepayment" runat="server" Text='<%#Eval("cattle_payment")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalcattlepayment" runat="server" Font-Bold="true"></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="One-Time amount to artisans and small Traders Rs.25,000/- per each PDF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblpdfpdftraders" runat="server" Text='<%#Eval("PDF_tradesrs")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalpdftraders" runat="server" Font-Bold="true"></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="One-Time Resettlement allowance Rs.50,000/- per each PDF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblpdfresettlement" runat="server" Text='<%#Eval("PDF_Resetellment")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalpdfresettlement" runat="server" Font-Bold="true"></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Choice of Annuity Rs.5,00,000/- per each PDF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblpdfannuity" runat="server" Text='<%#Eval("PDF_Annuity")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalpdfannuity" runat="server" Font-Bold="true"></asp:Label>
                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Special provisions provided for SCs/STs Rs.50,000/-" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblscstallowance" runat="server" Text='<%#Eval("SCST_allowance")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lbltotalscstallowance" runat="server" Font-Bold="true"></asp:Label>

                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Total" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                             <ItemTemplate>

                                 <asp:Label ID="lblscstallowance" runat="server" Text='<%#Eval("TotalBenefts")%>'></asp:Label>
                             </ItemTemplate>
                             <FooterTemplate>
                                 <asp:Label ID="lblrightbottomtotal" runat="server" Font-Bold="true"></asp:Label>

                             </FooterTemplate>
                             <FooterStyle HorizontalAlign="Right" />
                         </asp:TemplateField>

                     </Columns>


                 </asp:GridView>


                </div>

    </div>

         <br< />
        <br />
         
         <div class="row" runat="server"  style="align-content:center;align-items:center;text-align:center;">
              
                     <asp:Button ID="btnprint" runat="server" Font-Size="Medium" Font-Bold="true" Text="Print" Height="35px" Width="100px" BackColor="Green" ForeColor="White" CssClass="align" 
                          OnClientClick="printDiv('divprint')"  />


              <asp:Button ID="Button1" runat="server" Font-Size="Medium" Font-Bold="true" Text="Back" Height="35px" Width="100px" BackColor="#0f63ad" ForeColor="White" CssClass="align" 
                         OnClick="Button1_Click"  />
                
                
            </div>

        <div class="row" runat="server"  style="align-content:center;align-items:center;text-align:center;">
              
                    
            </div>
    </form>
</body>
</html>
<script type="text/javascript">
        function printDiv(divName) {
            var printContents = document.getElementById(divName).innerHTML;
            var originalContents = document.body.innerHTML;

            document.body.innerHTML = printContents;

            window.print();

            document.body.innerHTML = originalContents;
        }
</script>