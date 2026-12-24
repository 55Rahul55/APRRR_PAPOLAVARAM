 <%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SesAdminCaliculation.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.SesAdminCaliculation" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<%--    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>--%>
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

      
        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/
        tbody tr:nth-child(even) {
            background: #f1f1f1 !important;
        }

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <br />
                   <div runat="server" visible="false" class="row">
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
                  <div>
                      <h5 class="formmainheading" style="text-align: center">Table 1</h5>
                       <div style="height:500px; overflow:scroll;" >
                        <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                <asp:GridView ID="grdData1" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" OnPreRender="grdData1_PreRender" Font-Bold="True">

                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="S.No." Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId" runat="server" Text='<%# Eval("Sno") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Habitation" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblhabitation" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PDF-SC" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpdfsc" runat="server" Text='<%# Eval("PDF_SC") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PDF-ST" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpdfst" runat="server" Text='<%# Eval("PDF_St") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PDF-Others" HeaderStyle-Width="220px" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblpdfothers" runat="server" Text='<%# Eval("PDF_OTHERPDF") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF-SC" HeaderStyle-Width="250px" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblpafsc" runat="server" Text='<%# Eval("PAF_SC")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF-ST" HeaderStyle-Width="250px" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblpafst" runat="server" Text='<%# Eval("PAF_St") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PAF-Others" HeaderStyle-Width="200px" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblpafothers" runat="server" Text='<%# Eval("PAF_OTHERPAF") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="Ration Card">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <%--<asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkupdate" runat="server" CommandArgument='<%# Eval("HABITATION_NAME") %>' 
                                                    CommandName="Submitview" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>
                            </div>
                      </div>
               </div>
                <br /><br /><br /><br />
                <div >

                    <h5 class="formmainheading" style="text-align: center">Draft Scheme Proforma</h5>
                    <div style="height:500px; overflow:scroll;" >
                    
                        <div class="container-fluid">
                        <div class="row">
                           
                            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                <asp:GridView ID="grdData" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" OnPreRender="grdData_PreRender" Font-Bold="True"
                                 >

                                    <Columns>

                                        <asp:TemplateField HeaderText=" S.No " HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                <%--  HABITATION_NAME	ROWID	Name	FATHER_NAME	RelationDesc	
                                                    Caste	subcaste	Ration_Card	NameOfTheBank	
                                                     BANK_ACCOUNT	AADHAR	IS_pdf_Paf	PDF_Allotment	
                                                    PDF_Transport	cattle_payment	PDF_tradesrs	PDF_Resetellment	
                                                    PDF_Annuity	SCST_allowance--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="Habitation" Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblhabitation1" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText=" SES SL.NO " HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Beneficiary Name" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="iblbeneficiaryname" runat="server" Text='<%# Eval("Name") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Father's Name with Surname " HeaderStyle-Width="220px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfathername" runat="server" Text='<%# Eval("FATHER_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Family Members" HeaderStyle-Width="230px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfamilymember" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="260px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRelation" runat="server" Text='<%# Eval("RelationDesc")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Caste" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCaste" runat="server" Text='<%# Eval("Caste") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Ration card Number" HeaderStyle-Width="230px" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRationcardnumber" runat="server" Text='<%# Eval("Ration_Card") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bank Account Details of PDFs/Majorsons/Major daughters     Bank Account Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBankAccountName" runat="server" Text='<%# Eval("NameOfTheBank") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText=" Bank Account Details of PDFs/Majorsons/Major daughters    Bank Account Number" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBankAccountNumber" runat="server" Text='<%# Eval("BANK_ACCOUNT") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="Aadhar Number" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAadharNumber" runat="server" Text='<%# Eval("AADHAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="Land to land alloted to the PDFs in Ac.Cts" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbllallotedtothePDFs" runat="server" Text="Null"/>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="One time sistance allowance @ Rs.36000/- per each PDF" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOnetimesistanceallowance" runat="server" Text='<%# Eval("PDF_Allowance") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField HeaderText="Transportation allowance Rs.50,000/- per each PDF" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransportationallowance" runat="server" Text='<%# Eval("PDF_Transport") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Payment of cattle shed and petty shop Rs.25,000/- per PDF" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcattleshed" runat="server" Text='<%# Eval("cattle_payment")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="One-time amount to artisans and small traders Rs.25,000/- per each PDF" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsmalltraders" runat="server" Text='<%# Eval("PDF_tradesrs")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="One-time resettlement allowance rs.50,000/- per each PDF" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblresettlementallowance" runat="server" Text='<%# Eval("PDF_Resetellment")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Choce of annuity Rs.500,000/- per each PDF " HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblChoceofannuity" runat="server" Text='<%# Eval("PDF_Annuity")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Special provisions provided for SCc/STs Rs.50,000/-" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSpecialprovisions" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Fishing Rights involved" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFishingRights" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total R&R Benefits to be Sanctioned" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRRBenefits" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="R&R Colont Location" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRRColontLocation" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Option-1/2/3" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOption" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRemarks" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkAction" runat="server" CommandArgument='<%# Eval("HABITATION_NAME") %>' 
                                                    CommandName="Submitview" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                  </div>
                </div>
            </div>
       </div>




    </section>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>


</asp:Content>