<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Test1.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.Test1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <style>
        .form-control {
            margin-bottom: 20px;
        }

        label {
            font-weight: 600;
            font-size: 14px;
        }
        .card-style1 {
            min-height: 414px;
        }
       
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

        #ContentPlaceHolder1_grddata th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        #ContentPlaceHolder1_grddata td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_grddata tr:first-child {
            display: none;
        }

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
    </style>
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br /><br />
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

     <div class="row">
                    <div class="col-sm-3">
                        <label>Input Percentage<span style="color: red">*</span>:</label>
                       
                    </div>

                       
                    <div class="col-sm-3">
                      
                        <asp:TextBox ID="txtinput" runat="server" CssClass="form-control" />

                    </div>

                    <div class="col-sm-3">
                         <asp:Button ID="btnsubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnsubmit_Click"
                            Style="margin-top: 20px" />
                    </div>
         </div>
    



    <br />
    <br />

    <div>

      <%--  <a href="customJS/dffg.txt" class="btn btn-light form-control" style="margin:25px;" target="_blank">Menu</a>--%>
    </div>
    <div class="container-fluid">
                        <div class="row">
                            
                            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                <asp:GridView ID="grddata" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="False" class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" OnPreRender="grdReqReport_PreRender" Font-Bold="True">

                                    <Columns>

                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />

                                            </ItemTemplate>

                                            <HeaderStyle HorizontalAlign="Center" Width="100px"></HeaderStyle>

                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Habitation" Visible="false" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowId" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="200px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SES SL.NO" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSACHIVALAYAM_NAME" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="250px"></HeaderStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Beneficiary Name" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHOSEHOLD_ID" runat="server" Text='<%# Eval("Name") %>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="250px"></HeaderStyle>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Fathers Name With Surname" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" runat="server" Text='<%# Eval("FATHER_NAME") %>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="200px"></HeaderStyle>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Family Members" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldob" runat="server" Text="Null" />
                                            </ItemTemplate>

                                            <HeaderStyle Width="220px"></HeaderStyle>

                                            <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGENDER" runat="server" Text='<%# Eval("RelationDesc")%>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="250px"></HeaderStyle>

                                            <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Caste" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRelation" runat="server" Text='<%# Eval("Caste") %>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="250px"></HeaderStyle>

                                            <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ration Card Number" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAADHAR" runat="server" Text='<%# Eval("Ration_Card") %>' />
                                            </ItemTemplate>

                                            <HeaderStyle Width="200px"></HeaderStyle>

                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Bank Account Details of PDFs/Major sons/Major Daughter" ControlStyle-CssClass="Grop 2">
                                            <ItemTemplate>
                                                <table>
                                                    <tr>
                                                        <th>Name of the Bank
                                                            <td>
                                                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("NameOfTheBank") %>' /></td>
                                                        </th>
                                                        <th>Bank Account Number
                                                            <td>
                                                                <asp:Label ID="Label2" runat="server" Text='<%# Eval("BANK_ACCOUNT") %>' /></td>
                                                        </th>
                                                    </tr>
                                                </table>
                                             </ItemTemplate>

                                     <ControlStyle CssClass="Grop 2"></ControlStyle>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="Adhar Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("AADHAR") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Land to Land alloted to the PDFs in Ac.cts">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="One time sistance allowance @ Rs.36,000/-per each PDF">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("PDF_Allowance") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transportation allowance Rs.50,000/- per each PDF">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("PDF_Transport") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Payment of cattle shed and petty shop Rs.25,000/- per PDF">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("cattle_payment") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="One-time amount to artisans and small traders Rs.25,000/- per each PDF">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("PDF_tradesrs") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="One-time resettlement allowance rs.50,000/- per each PDF">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("PDF_Resetellment") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Choce of annuity Rs.500,000/- per each PDF ">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("PDF_Annuity") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Special provisions provided for SCc/STs Rs.50,000/-">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text='<%# Eval("SCST_allowance") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fishing Rights involved">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text="Null"/>
                                            </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total R&R Benefits to be Sanctioned">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="R&R Colont Location">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Option-1/2/3">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text="Null"/>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRation_Card" runat="server" Text="Null" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:BoundField />


                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
   
   
   <%-- <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <h5 class="formmainheading">House Level Details </h5>

                <%-- <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>



                <div class="row">
                    <div class="col-sm-3">
                        <label>Aadhar Card<span style="color: red">*</span>:</label>
                      <asp:FileUpload ID="fileaaddhar" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Front Ration Card<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filefrontration" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Back Ration Card<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filebackration" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>House<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filehouse" CssClass="form-control" runat="server" />
                    </div>
                   

           
                    <div class="col-sm-3">
                        <label>PettyShop/Kirana Shop<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filepettyshop" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Cattle Shed<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filecattleshed" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Electricity Consumer<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="fileelectricityconsumer" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Toilets<span style="color: red">*</span>:</label>
                      <asp:FileUpload ID="filetoilets" CssClass="form-control" runat="server" />
                    </div>
                 

               
                    <div class="col-sm-3">
                        <label>Kitchen<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filekitchen" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Trees<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filetrees" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Other Assets<span style="color: red">*</span>:</label>
                      <asp:FileUpload ID="fileotheassets" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-1<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filehousetax1" CssClass="form-control" runat="server" />
                    </div>
                  

                
             
                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-2<span style="color: red">*</span>:</label>
                        <asp:FileUpload ID="FileUpload2" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-3<span style="color: red">*</span>:</label>
                        <asp:FileUpload ID="FileUpload3" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-4<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="FileUpload4" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Persons With Disability<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filepersondisability" CssClass="form-control" runat="server" />
                    </div>
                  

                
                    <div class="col-sm-3">
                        <label>Voter Id<span style="color: red">*</span>:</label>
                        <asp:FileUpload ID="filevoterid" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Driving Licence<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filedrivinglicence" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>School Tc<span style="color: red">*</span>:</label>
                        <asp:FileUpload ID="fileschooltc" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Marks List<span style="color: red">*</span>:</label>
                      <asp:FileUpload ID="filemarkslist" CssClass="form-control" runat="server" />
                    </div>
                 

               
                    <div class="col-sm-3">
                        <label>Pan Card<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filepancard" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Passport<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filepassport" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>Other Study Certificate<span style="color: red">*</span>:</label>
                       <asp:FileUpload ID="filestudycertificate" CssClass="form-control" runat="server" />
                    </div>

                      <div class="col-sm-3">

                        <asp:Button ID="buttonsave" runat="server" Text="Save" CssClass="btn btn-success"
                            Style="margin-top: 20px" />
                    </div>

                     </div>
                  
                </div>

            
            </div>
        </section>--%>
  
      <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
    


</asp:Content>
