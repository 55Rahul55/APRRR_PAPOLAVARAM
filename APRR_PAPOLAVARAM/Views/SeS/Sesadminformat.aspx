<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Sesadminformat.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.Sesadminformat" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control {
            margin-bottom: 20px;
        }

        label {
            font-weight: 600;
            font-size: 14px;
        }

        .card-style1 {
            min-height: 500px;
        }

        .formmainheading1 {
            background: #ff6a00;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        /**/ /* ===== Scrollbar CSS ===== */
        /*/* Firefox */
        * {
            scrollbar-width: thin;
            scrollbar-color: green;
            scrollbar-color: #d5ac68 #f1db9d;
            scrollbar-width: thin;
            -ms-overflow-style: none;
        }

            /*/* Chrome, Edge, and Safari */
            ::-webkit-scrollbar {
                max-width: 100vw;
                overflow-x: scroll;
                overflow: scroll;
                position: relative;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }



            *::-webkit-scrollbar-track {
                background: #ffffff;
            }
            ::-webkit-scrollbar-thumb {
                background-color: #808080;
                border-radius: 10px;
                border: 6px solid #ffffff;
                overflow: scroll;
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

        #ContentPlaceHolder1_gridData th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        #ContentPlaceHolder1_gridData td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_gridData tr:first-child {
            display: none;
        }




          #ContentPlaceHolder1_gvdata1 th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        #ContentPlaceHolder1_gvdata1 td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_gvdata1 tr:first-child {
            display: none;
        }







        @media(max-width:480px) {
            .tabbed {
                min-width: 0px !important;
            }
        }
    </style>
    
    <style type="text/css">
        .auto-style1 {
            margin-top: 0px;
        }

        .auto-style2 {
            overflow: auto;
            margin-top: 0px;
        }
    </style>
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
       

        .aspNetDisabled {
            background: #829bb1 !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #829bb1 !important;
        }

      
      
        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                 
                <br />

                   <div class="row">
                    <div class="col-sm-3">
                        <label>Input Percentage<span style="color: red">*</span>:</label>
                       
                    </div>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtinput" runat="server" CssClass="form-control" />

                    </div>
                    <div class="col-sm-3">
                         <asp:Button ID="btnsubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnsubmit_Click" />
                    </div>
                   </div>

                  <div class="outer-wrapper">
                      <h5 class="formmainheading" style="text-align: center">Table 1</h5>

                      <asp:GridView ID="gvdata1" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" class="table table-bordered table-striped"
                        Width="100%" EmptyDataText="No Records Found" ShowFooter="true" >
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <tr>
                                        <th rowspan="2" colspan="1">S.No.</th>
                                        <th rowspan="2" colspan="1">Habitation </th>                                       
                                        <th rowspan="1" colspan="3">PDF </th>
                                        <th rowspan="1" colspan="3">PAF </th>
                                    </tr>
                                    <tr>
                                        <th>SC</th>
                                        <th>ST</th>
                                        <th>Others</th>
                                        <th>SC</th>
                                        <th>ST</th>
                                        <th>Others</th>
                                    </tr>
                                </HeaderTemplate>

                                <ItemTemplate>
                                    <td>
                                        <asp:Label ID="Label23" runat="server"  Text='<%# Eval("Sno")%>'></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label5" runat="server"  Text='<%# Eval("HABITATION_NAME")%>'></asp:Label>
                                    </td>
                                    <td>
                                         <asp:Label ID="Label6" runat="server"  MaxLength="50" Width="150"  Text='<%# Eval("PDF_SC")%>'></asp:Label>
                                    </td>
                                    <td>
                                         <asp:Label ID="Label7" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_St")%>'></asp:Label>
                                    </td>
                                    <td>
                                         <asp:Label ID="Label8" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("PDF_OTHERPDF")%>'></asp:Label>
                                    </td>
                                    <td>
                                         <asp:Label ID="Label10" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PAF_SC")%>'></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label11" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PAF_St")%>'></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label12" runat="server"  MaxLength="60" Width="150" Text='<%# Eval("PAF_OTHERPAF")%>'></asp:Label>
                                    </td>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <br /><br /><br /><br />
                <div class="outer-wrapper">

                    <h5 class="formmainheading" style="text-align: center">Draft Scheme Proforma</h5>
                    <div style="height:500px; overflow:scroll;" >
                    <asp:GridView ID="gridData" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" class="table table-bordered table-striped"
                        Width="100%" EmptyDataText="No Records Found" ShowFooter="true" OnPreRender="gridData_PreRender">

                        <Columns>
                            <asp:TemplateField>

                                <HeaderTemplate>
                                    <tr>

                                        <th rowspan="2">S.No.</th>
                                        <th rowspan="2">Habitation </th>
                                        <th rowspan="2">SES SL.NO </th>
                                        <th rowspan="2">Beneficiary Name </th>
                                        <th rowspan="2">Father's Name with Surname </th>
                                        <th rowspan="2">Family Members </th>
                                        <th rowspan="2">Relation </th>
                                        <th rowspan="2">Caste </th>
                                        <th rowspan="2">Ration card Number</th>
                                        <th colspan="2">Bank Account Details of PDFs/Majorsons/Major daughters </th>
                                        <th rowspan="2">Aadhar Number </th>
                                        <th rowspan="2">Land to land alloted to the PDFs in Ac.Cts</th>
                                        <th rowspan="2">One time sistance allowance @ Rs.36000/- per each PDF </th>
                                        <th rowspan="2">Transportation allowance Rs.50,000/- per each PDF</th>
                                        <th rowspan="2">Payment of cattle shed and petty shop Rs.25,000/- per PDF</th>
                                        <th rowspan="2">One-time amount to artisans and small traders Rs.25,000/- per each PDF</th>
                                        <th rowspan="2">One-time resettlement allowance rs.50,000/- per each PDF </th>
                                        <th rowspan="2">Choce of annuity Rs.500,000/- per each PDF </th>
                                        <th rowspan="2">Special provisions provided for SCc/STs Rs.50,000/- </th>
                                        <th rowspan="2">Fishing Rights involved</th>
                                        <th rowspan="2">Total R&R Benefits to be Sanctioned </th>
                                        <th rowspan="2">R&R Colont Location </th>
                                        <th rowspan="2">Option-1/2/3</th>
                                        <th rowspan="2">Remarks</th>

                                    </tr>
                                    <tr>
                                        <th>Name of the Bank</th>
                                        <th>Bank Account Number</th>

                                    </tr>
                                </HeaderTemplate>

                                <ItemTemplate>
                                   <%-- <%--  HABITATION_NAME	ROWID	Name	FATHER_NAME	RelationDesc	Caste	subcaste	Ration_Card	NameOfTheBank	
          BANK_ACCOUNT	AADHAR	IS_pdf_Paf	PDF_Allotment	PDF_Transport	cattle_payment	PDF_tradesrs	PDF_Resetellment	PDF_Annuity	SCST_allowance--%>--%>


                                    <td>
                                        <span>
                                            <%# Container.DataItemIndex+0 %>
                                        </span>

                                    </td>
                                   
                                    <td>

                                        <asp:Label ID="Label5" runat="server"  Text='<%# Eval("HABITATION_NAME")%>'></asp:Label>

                                    </td>
                                    <td>
                                         <asp:Label ID="Label6" runat="server"  MaxLength="50" Width="150"  Text='<%# Eval("ROWID")%>'></asp:Label>

                                    </td>

                                    <td>
                                         <asp:Label ID="Label7" runat="server" MaxLength="50"  Width="150" Text='<%# Eval("Name")%>'></asp:Label>
                                    </td>
                                    <td>
                                         <asp:Label ID="Label8" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("FATHER_NAME")%>'></asp:Label>
                                    </td>


                                    <td>
                                         <asp:Label ID="Label9" runat="server"  MaxLength="50"  Width="150" Text="Null"></asp:Label>
                                    </td>
                                    <td>
                                         <asp:Label ID="Label10" runat="server" MaxLength="50" Width="150" Text='<%# Eval("RelationDesc")%>'></asp:Label>
                                    </td>

                                    <td>

                                         <asp:Label ID="Label11" runat="server" MaxLength="50" Width="150" Text='<%# Eval("Caste")%>'></asp:Label>

                                    </td>
                                    <td>

                                        <asp:Label ID="Label12" runat="server"  MaxLength="60" Width="150" Text='<%# Eval("Ration_Card")%>'></asp:Label>
                                    </td>
                                     <td>
                                        <asp:Label ID="txtEast" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("NameOfTheBank")%>'></asp:Label>

                                    </td>
                                    <td>
                                        <asp:Label ID="txtWest" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("BANK_ACCOUNT")%>'></asp:Label>

                                    </td>
                                    <td>
                                         <asp:Label ID="Label13" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("AADHAR")%>'></asp:Label>
                                   </td>

                                    <td>
                                         <asp:Label ID="Label14" runat="server"  MaxLength="50" Width="150" Text="Null"></asp:Label>
                                    </td>

                                    <td>
                                        <asp:Label ID="Label15" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("PDF_Allowance")%>'></asp:Label>

                                    </td>
                                    <td>
                                         <asp:Label ID="Label16" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("PDF_Transport")%>'></asp:Label>

                                    </td>
                                    <td>
                                         <asp:Label ID="Label17" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("cattle_payment")%>'></asp:Label>
                                    </td>

                                    <td>
                                         <asp:Label ID="Label18" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("PDF_tradesrs")%>'></asp:Label>
                                    </td>

                                    <td>
                                        <asp:Label ID="Label19" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_Resetellment")%>'></asp:Label>


                                    </td>
                                    <td>
                                        <asp:Label ID="Label20" runat="server"  MaxLength="50" Width="150" Text='<%# Eval("PDF_Annuity")%>'></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label1" runat="server"  MaxLength="50"
                                            Width="150" Text='<%# Eval("SCST_allowance")%>'></asp:Label>

                                    </td>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" MaxLength="50"
                                            Width="150" Text="Null"></asp:Label>

                                    </td>
                                    <td>
                                        <asp:Label ID="Label3" runat="server"  MaxLength="50"
                                            Width="150" Text="Null"></asp:Label>

                                    </td>
                                     <td>
                                        <asp:Label ID="Label21" runat="server"  MaxLength="50"
                                            Width="150" Text="Null"></asp:Label>

                                    </td>
                                     <td>
                                        <asp:Label ID="Label22" runat="server" MaxLength="50"
                                            Width="150" Text="Null"></asp:Label>

                                    </td>
                                    

                                   
                                     <td>
                                        <asp:Label ID="Label4" runat="server"  MaxLength="50"
                                            Width="150" Text="Null"></asp:Label>

                                    </td>


                                </ItemTemplate>



                            </asp:TemplateField>

                        </Columns>
                     
         
                    </asp:GridView>
                        </div>
                </div>

            </div>
       </div>




    </section>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>


</asp:Content>