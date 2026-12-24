<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Abstractofhabitationsocialstatus_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Abstractofhabitationsocialstatus_V3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />
    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/css/Datepicker.js"></script>
 <style>
        .fixed-table-header {
            background: #556ee6 !important;
            display: none;
        }

        .columns .columns-right button {
            padding: 6px 12px !important;
        }

        .table-striped tbody tr.odd,
        .table-striped tbody tr.even {
            background-color: transparent !important;
        }

        .fixed-table-container thead th .th-inner,
        .fixed-table-container tbody td .th-inner {
            padding: 8px;
            line-height: 24px;
            vertical-align: top;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            color: white !important;
            background-color: #50a5f1 !important;
        }


        .dataTable thead tr {
            background: #556ee6 !important;
            color: #fff !important;
        }

        .iheading {
            position: absolute;
            font-weight: bold;
            color: #0f63ad;
        }
        

        table#ContentPlaceHolder1_rdodate td input,
        table#ContentPlaceHolder1_rdodate td label {
            margin-right: 10px;
        }

        #ContentPlaceHolder1_lbldate {
            float: left;
            padding-right: 10px;
            font-weight: bold;
        }

        table#ContentPlaceHolder1_rdodate {
            float: left;
        }

        .backing input {
            margin-top: 2px;
        }
    </style>

    <style type="text/css">
        .fixed-table-container {
            height: auto !important;
        }

        .fixed-table-footer .dataTable {
            background: #0f63ad !important;
        }

        /*table.dataTable {
            margin-top: 0px !important;
        }*/


        table#table thead tr th:nth-child(2) div {
            /*width: 50px !important;*/
        }

        table#table thead tr th:nth-child(8) div {
            /*width: 200px !important;*/
        }

        table#table thead tr th:nth-child(3) div {
            /*width: 200px !important;*/
        }

        table#table thead tr th:nth-child(4) div {
            /*width: 200px !important;*/
            white-space: break-spaces !important;
        }

        table#table thead tr th:nth-child(5) div {
            /*width: 200px !important;*/
            white-space: break-spaces !important;
        }


        .gvRow td:first-child {
            display: none;
        }

        .gvAltRow td:first-child {
            display: none;
        }

        .gvHeader table thead th:first-child {
            display: none;
        }

        .gvfixedheader {
            position: relative;
            top: expression(this.parentNode.parentNode.parentNode.scrollTop-1);
        }

        .gvfixedfooter {
            position: relative;
            bottom: expression(getscrollbottom(this.parentNode.parentNode.parentNode));
        }

        .freezing {
            position: relative;
            top: expression(this.offsetParent.scrollTop);
            z-index: 10;
        }
    </style>
    <script>
        function getscrollbottom(obj) {

            return obj.scrollHeight - obj.scrollTop - obj.clientHeight;
        }
    </script>

    <style>
        .modal-dialog {
            max-width: 1000px;
            margin: 1.75rem auto;
            padding-top: 150px;
        }

        body {
            font-size: 14px;
        }

        .form-control {
            margin-bottom: 20px;
        }

        label {
            /*font-weight: 600;
            font-size: 14px;
            width: 100%;
            background-color: lightgray;
            border-radius: 15px;
            padding-left: 10px;*/
            font-weight: bold;
            font-style: italic;
            /*background-color: #efefef;*/
            border-radius: 5px;
            padding-left: 4px;
            padding-right: 10px;
        }

        .card-style1 {
            min-height: 414px;
            padding-top: 20px !important;
        }

        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        /**/ /* ===== Scrollbar CSS ===== */
        /* Firefox */
        * {
            scrollbar-width: thin;
            scrollbar-color: green;
            scrollbar-color: #d5ac68 #f1db9d;
            /*scrollbar-width: thin;*/
            -ms-overflow-style: none;
        }

            /* Chrome, Edge, and Safari */
            *::-webkit-scrollbar {
                max-width: 100vw;
                overflow-x: scroll;
                position: relative;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }


            *::-webkit-scrollbar-track {
                background: #ffffff;
            }

            *::-webkit-scrollbar-thumb {
                background-color: #808080;
                border-radius: 10px;
                border: 6px solid #ffffff;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }

        .outer-wrapper {
            overflow-x: auto;
        }


        tr#trAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trAG:hover td label {
                color: white !important;
            }

        tr#trNonAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trNonAG:hover td label {
                color: white !important;
            }

        #ContentPlaceHolder1_grdCattle th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        /*#ContentPlaceHolder1_grdCattle td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_grdCattle tr:first-child {
            display: none;
        }*/

        @media(max-width:480px) {
            .tabbed {
                min-width: 0px !important;
            }
        }
    </style>
    <style>
        .gvFooter {
            background-color: #2c587e !important;
            color: white;
        }

        .tabbed.round ul li.app1a,
        .tabbed.round ul li.app1a:before,
        .tabbed.round ul li.app1a:after {
            background: #ed9841 !important;
        }

        table tr th {
            border: 1px solid #fff !important;
            padding: 5px;
        }

        table tbody tr td {
            border: 1px solid grey;
            padding: 5px 0px;
        }

            table tbody tr td:nth-child(3) {
                text-align: left;
            }

            table tbody tr td:nth-child(2) {
                text-align: center;
            }

        tr.gvHeader {
            display: none;
        }
           .card-style1 {
 padding: 0px !important;
}
          table.table.table-bordered{
              margin-bottom:0px;
          }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
              <div class="container" style="text-align:center" >

            <br />

            <div class="card-style1" runat="server" id="divproformabutton" >
                <asp:Button ID="btngenerateschemeproforma" OnClick="btngenerateschemeproforma_Click" runat="server" Text="Generate Scheme Proforma" CssClass="btn btn-primary pull-Center"  />
            </div>
      <div class="card-style1" runat="server" id="divproforma" visible="false" >
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Abstract of Habitations Social Status</h5>
                </div>
             <br />
                 <div class="row" runat="server" id="divHabitations">

                    <asp:GridView ID="gvhabitationSS" runat="server" class="table table-bordered mt-0" Style="width: 100%" OnRowDataBound="gvhabitationSS_RowDataBound"
                        AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                        AlternatingRowStyle-CssClass="gvAltRow">

                        <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>

                                    <thead style="background-color: #074a86 !important; color: white; font-weight: bold;">

                                        <tr>

                                            <th rowspan="2">S.No</th>
                                            <th rowspan="2">Habitation Name</th>
                                             <th colspan="3">PDF</th>
                                            <th colspan="3">PAF</th>
                                        </tr>
                                        <tr>

                                            <th>SC</th>
                                            <th>ST</th>
                                            <th>Others</th>

                                            <th>SC</th>
                                            <th>ST</th>
                                            <th>Others</th>
                                        </tr>
                                    </thead>
                                </HeaderTemplate>
                                <ItemTemplate>

                                          <tr>
                                        <td>
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
                                        </td>

                                        <td>
                                            <asp:Label ID="lblsno" runat="server" Text='<%#Eval("Sno")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblhabitationname" runat="server" Text='<%#Eval("HABITATION_NAME")%>'></asp:Label>
                                        </td>
                                        <%-- <td   >
                                        <asp:Label ID="lblcaste" runat="server"  Text='<%#Eval("Caste")%>'></asp:Label>
                                    </td>--%>
                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpdfsc" runat="server" CssClass="text-center" Text='<%#Eval("PDF_SC")%>'></asp:Label>
                                        </td>
                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpdfst" runat="server" Text='<%#Eval("PDF_St")%>'></asp:Label>
                                        </td>
                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpdfothers" runat="server" Text='<%#Eval("PDF_OTHERPDF")%>'></asp:Label>
                                        </td>

                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpafsc" runat="server" Text='<%#Eval("PAF_SC")%>'></asp:Label>
                                        </td>
                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpafst" runat="server" Text='<%#Eval("PAF_St")%>'></asp:Label>
                                        </td>
                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpafothers" runat="server" Text='<%#Eval("PAF_OTHERPAF")%>'></asp:Label>
                                        </td>
                                    </tr>


                                </ItemTemplate>

                                <FooterTemplate>

                                    <tr style="background-color: #074a86 !important; color: white; font-weight: bold; border: 1px solid #fff !important; padding: 5px;">
                                        <th rowspan="2"></th>
                                        <th rowspan="2" class="text-center">TOTAL
                                        </th>
                                        <%--  <th   rowspan="2"  >
                                              
                                            </th>--%>

                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalpdfsc" runat="server"></asp:Label>
                                        </th>
                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalpdfst" runat="server"></asp:Label>
                                        </th>
                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalpdfothers" runat="server"></asp:Label>
                                        </th>

                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalpafsc" runat="server"></asp:Label>
                                        </th>
                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalpafst" runat="server"></asp:Label>
                                        </th>
                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalpafothers" runat="server"></asp:Label>
                                        </th>

                                    </tr>

                                </FooterTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                    </asp:GridView>
                          </div>

                <br />
                <br />
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">RR Scheme Proforma</h5>
                </div>

                <br />
                <div class="row" runat="server" id="divnew" style="overflow: scroll; max-height: 700px;">

                    <asp:GridView ID="grdschemeproforma" runat="server" class="table table-bordered" ShowHeaderWhenEmpty="true" ShowFooter="true"
                        EmptyDataText="No Records Found" AutoGenerateColumns="false" OnRowDataBound="grdschemeproforma_RowDataBound" OnRowCommand="grdschemeproforma_RowCommand">
                        <HeaderStyle BackColor="#074a86" ForeColor="White" CssClass="gvfixedheader" />
                        <FooterStyle BackColor="#074a86" ForeColor="White" CssClass="gvfixedfooter" />
                        <%--   <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>gvfixedheader gvfixedfooter--%>
                        <Columns>
                            <asp:TemplateField HeaderText="SNo." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">

                                <ItemTemplate>
                                    <%--  HABITATION_NAME	ROWID	Name	FATHER_NAME	RelationDesc	Caste	subcaste	Ration_Card	NameOfTheBank	BANK_ACCOUNT	AADHAR	IS_pdf_Paf	PDF_Allowance	PDF_Transport	cattle_payment	PDF_tradesrs	PDF_Resetellment	PDF_Annuity	SCST_allowance--%>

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
                                    <asp:LinkButton ID="lnkbtnrowid" runat="server" Text='<%#Eval("ROWID")%>' CommandName="ROWID" CommandArgument='<%#Eval("AADHAR")%>' style="color:blue;font:bold"></asp:LinkButton>
                                    <%--<asp:Label ID="lblrowid" runat="server" Text='<%#Eval("ROWID")%>'></asp:Label>--%>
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
                            <asp:TemplateField HeaderText="Family Members Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>

                                    <asp:Label ID="lblfamilymemberdetails" runat="server" Text='<%#Eval("FamilyMemberDetails")%>'></asp:Label>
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
                            <asp:TemplateField HeaderText="IFSC No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>

                                    <asp:Label ID="lblifsc" runat="server" Text='<%#Eval("IFSC")%>'></asp:Label>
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
                            <asp:TemplateField HeaderText="One-Time Resettlement allowance Rs.50,000/- per each PDF  / PAF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

                                <ItemTemplate>

                                    <asp:Label ID="lblpdfresettlement" runat="server" Text='<%#Eval("PDF_Resetellment")%>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalpdfresettlement" runat="server" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="Right" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Choice of Annuity Rs.5,00,000/- per each PDF / PAF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Right">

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

                                    <asp:Label ID="lblscstallowancetotalbenefits" runat="server" Text='<%#Eval("TotalBenefts")%>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblrightbottomtotal" runat="server" Font-Bold="true"></asp:Label>

                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="Right" />
                            </asp:TemplateField>

                        </Columns>
         </asp:GridView>
               </div>
                <br />
                <br />

                <div class="row" runat="server">
                    <div style="text-align: center">
                        <asp:Button ID="btnview" runat="server" Text="View/ Download" CssClass="btn btn-primary" OnClick="btnview_Click" />
                    </div>
                </div>


            </div>
        </div>
</section>
<style>
        .table.table-bordered * {
            font-size: 12px !important;
        }
    </style>
</asp:Content>
