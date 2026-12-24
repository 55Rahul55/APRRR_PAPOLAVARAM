<%@ Page Title="" Language="C#" EnableViewState="true" ViewStateMode="Enabled" ViewStateEncryptionMode="Always" 
    MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" 
     CodeBehind="SesSurveyDetails.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.SesSurveyDetails" %>





<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
     <script src="../assets/css/Datepicker.js"></script>

     <script src="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <script src="../assets/css/Datepicker.js"></script>
     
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

        .formmainheading1 {
            background: #ff6a00;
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

        #ContentPlaceHolder1_gvAGData th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        #ContentPlaceHolder1_gvAGData td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_gvAGData tr:first-child {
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


    

    <script type="text/javascript">
        
            var date = new Date();
            var currentDate = date.getDate();
            $('[id*=txtdateofbirth]').datepicker({
                changeMonth: true,
                changeYear: true,
                endDate: "currentDate",
                maxDate: 0,
                format: "dd/mm/yyyy",
                autoclose: true
                //maxDate: new Date(currentYear, currentMonth, currentDate)

            });
        
    </script>

    


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">

        <div class="container-fluid">
            <div class="card-style1">
                <div class="formmainheading1">
                    <b>HHS ID : </b>
                    <label id="lblhhsid" runat="server">123456</label>
                    &nbsp; &nbsp; &nbsp; &nbsp;
                    <b>HHS Head Name : </b>XXXXXXXXXX  &nbsp; &nbsp; &nbsp; &nbsp;
                                               <b>Member Name : </b>XXXXXXXXXX   &nbsp; &nbsp; &nbsp; &nbsp;
                                               <b>Relation : </b>XXXXXXXXXXXXX  &nbsp; &nbsp; &nbsp; &nbsp;
                </div>

                <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>
                        <!-- Basic Details Start -->

                        <h5 class="formmainheading" style="text-align: center">Basic Details</h5>

                        <div class="row">

                            <div class="col-sm-3">
                                <label>Name of the Family Member <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtnameoffamilymember" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Father's Name with Surname <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtfathernamewithsurname" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Mother's Name with Surname  <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtmothernamewithsurname" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <%--<div class="col-sm-4">
                                <label>Revenue Village <span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlRevVillage" runat="server" CssClass="form-control">
                                    <asp:ListItem>Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>--%>

                            <div class="col-sm-3">
                                <label>Relation of Family Member with Head of Family<span style="color: red">*</span>:</label>

                                <asp:DropDownList ID="ddlreloffamilymemberwithheadoffamily" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Gender <span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlgender" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0" Text="select"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Male"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Female"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Others"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Aadhaar No. <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtaadhar" runat="server" CssClass="form-control" MaxLength="12" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Phone No. <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtphone" runat="server" CssClass="form-control" MaxLength="10" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Date Of Birth<span style="color: red">*</span>:</label>
                               
                                 <%-- <asp:TextBox ID="" runat="server" CssClass="form-control" Style="width: 74%;" 
                                   Autocomplete="off"  ></asp:TextBox>--%>
                                 <asp:TextBox ID="txtdateofbirth" runat="server" Style="width: 100%;" 
                                CssClass="form-control" AutoComplete="off" onkeypress="return false;"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Caste<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlcaste" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlcaste_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Sub Caste<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlsubcaste" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Married<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlmarried" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Marriage Certificate Available<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlmarriagecertificate" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Ration Card No.<span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtrationcardno" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Persons With Disability :</label>

                                <asp:DropDownList ID="ddlpersonwithdisability" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>

                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Bank Details Available :</label>

                                <asp:DropDownList ID="ddlbankdetails" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Name of Bank :</label>

                                <asp:DropDownList ID="ddlbank" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Name of Bank Branch :</label>

                                <asp:TextBox ID="txtbankbranch" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Bank Account Number :</label>

                                <asp:TextBox ID="txtbankaccountnumber" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>IFSC Code :</label>

                                <asp:TextBox ID="txtifsccode" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>


                            <div class="col-sm-3">
                                <label>Voter ID Available :</label>

                                <asp:DropDownList ID="ddlvoterid" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Driving Licence Available :</label>

                                <asp:DropDownList ID="ddldrivinglicence" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>School TC Available :</label>

                                <asp:DropDownList ID="ddlschooltc" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Other Study Certificate Available :</label>

                                <asp:DropDownList ID="ddlstudycertificate" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Marks List Available :</label>

                                <asp:DropDownList ID="ddlmarkslist" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>PAN Available :</label>

                                <asp:DropDownList ID="ddlpan" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Passport Number Available :</label>

                                <asp:DropDownList ID="ddlpassportnumber" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Education Qualification :</label>

                                <asp:DropDownList ID="ddleducationqualification" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Occupation :</label>

                                <asp:DropDownList ID="ddloccupation" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                        </div>

                        <!-- Basic Details End -->


                        <!-- House Level Details Start -->

                        <h5 class="formmainheading" style="text-align: center;">House Level Details </h5>

                        <div class="row">
                            <div class="col-sm-3">
                                <label>Panchayat Number :</label>
                                <asp:TextBox ID="txtpanchayat" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>House Tax Assessment Number :</label>
                                <asp:TextBox ID="txthousetax" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Electricity Consumer Number :</label>
                                <asp:TextBox ID="txtelectricity" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>House condition :</label>
                                <asp:DropDownList ID="ddlhousecondition" runat="server" CssClass="form-control">
                                    <asp:ListItem>select</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Petty Shop/ Kirana Shop :</label>
                                <asp:DropDownList ID="ddlpettykiranashop" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>


                            <div class="col-sm-3">
                                <label>Cattle Shed :</label>
                                <asp:DropDownList ID="ddlcattleshed" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Toilet :</label>
                                <asp:DropDownList ID="ddltoilet" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Kitchen :</label>
                                <asp:DropDownList ID="ddlkitchen" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Other Assets :</label>
                                <asp:DropDownList ID="ddlotherassests" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Trees :</label>
                                <asp:DropDownList ID="ddltrees" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Annual Income of Family :</label>
                                <asp:TextBox runat="server" ID="txtannualincomeoffamily" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click"
                                    CssClass="btn btn-success pull-right" Width="100%" Style="margin-top: 20px"
                                    />
                            </div>

                            <%-- <div class="col-sm-3"></div>  OnClientClick="return validatedata();"
                      <div class="col-sm-3"></div>--%>
                        </div>
                        <br />
                        <!-- House Level Details End -->

                        <!-- Document Details Start -->

                        <h5 class="formmainheading" style="text-align: center;">Document Details </h5>

                        <div class="row">
                            <div class="col-sm-3">
                                <label>Aadhaar Card<span style="color: red">*</span>:</label>
                                <asp:FileUpload ID="fileaadhaar" CssClass="form-control" runat="server" />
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



                            <div class="col-sm-3" id="divpettykiranashop" runat="server">
                                <label>Petty Shop/Kirana Shop :</label>
                                <asp:FileUpload ID="filepettykiranashop" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divcattleshed" runat="server">
                                <label>Cattle Shed :</label>
                                <asp:FileUpload ID="filecattleshed" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <label>Electricity Consumer :</label>
                                <asp:FileUpload ID="fileelectricityconsumer" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divtoilet" runat="server">
                                <label>Toilets :</label>
                                <asp:FileUpload ID="filetoilets" CssClass="form-control" runat="server" />
                            </div>



                            <div class="col-sm-3" id="divkitchen" runat="server">
                                <label>Kitchen :</label>
                                <asp:FileUpload ID="filekitchen" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divtrees" runat="server">
                                <label>Trees :</label>
                                <asp:FileUpload ID="filetrees" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divotherassets" runat="server">
                                <label>Other Assets :</label>
                                <asp:FileUpload ID="fileotheassets" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <label>House Tax Assessment Number-1 :</label>
                                <asp:FileUpload ID="filehousetaxassessmentnumber1" CssClass="form-control" runat="server" />
                            </div>




                            <div class="col-sm-3">
                                <label>House Tax Assessment Number-2 :</label>
                                <asp:FileUpload ID="filehousetaxassessmentnumber2" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <label>House Tax Assessment Number-3 :</label>
                                <asp:FileUpload ID="filehousetaxassessmentnumber3" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <label>House Tax Assessment Number-4 :</label>
                                <asp:FileUpload ID="filehousetaxassessmentnumber4" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divdisability" runat="server">
                                <label>Persons With Disability :</label>
                                <asp:FileUpload ID="filepersonwithdisability" CssClass="form-control" runat="server" />
                            </div>



                            <div class="col-sm-3" id="divvoter" runat="server">
                                <label>Voter Id :</label>
                                <asp:FileUpload ID="filevoterid" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divdriving" runat="server">
                                <label>Driving Licence :</label>
                                <asp:FileUpload ID="filedrivinglicence" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divschooltc" runat="server">
                                <label>School TC :</label>
                                <asp:FileUpload ID="fileschooltc" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divmarkslist" runat="server">
                                <label>Marks List :</label>
                                <asp:FileUpload ID="filemarkslist" CssClass="form-control" runat="server" />
                            </div>



                            <div class="col-sm-3" id="divpan" runat="server">
                                <label>Pan Card :</label>
                                <asp:FileUpload ID="filepancard" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divpassport" runat="server">
                                <label>Passport :</label>
                                <asp:FileUpload ID="filepassport" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divother" runat="server">
                                <label>Other Study Certificate :</label>
                                <asp:FileUpload ID="fileotherstudycertificate" CssClass="form-control" runat="server" />
                            </div>

                            <div class="col-sm-3">

                                <asp:Button ID="buttonsave" runat="server" Text="Save" CssClass="btn btn-success pull-right" Width="100%" Style="margin-top: 20px" />
                            </div>

                        </div>

                        <!-- Document Details End -->
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnSave" />
                        </Triggers>
                </asp:UpdatePanel>

            </div>



        </div>



    </section>

    <script type="text/javascript">
        //Person with disability
        $("#ContentPlaceHolder1_ddlpersonwithdisability").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divdisability').css("display", "block");
            }
            else {
                $('#ContentPlaceHolder1_divdisability').css("display", "none");
            }

        });

        //Voter ID
        $("#ContentPlaceHolder1_ddlvoterid").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divvoter').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divvoter').css("display", "none");
            }

        });

        //Driving Licence
        $("#ContentPlaceHolder1_ddldrivinglicence").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divdriving').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divdriving').css("display", "none");
            }

        });

        //School TC
        $("#ContentPlaceHolder1_ddlschooltc").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divschooltc').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divschooltc').css("display", "none");
            }

        });

        //Other Study Certificate
        $("#ContentPlaceHolder1_ddlstudycertificate").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divother').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divother').css("display", "none");
            }

        });

        //Marks List
        $("#ContentPlaceHolder1_ddlmarkslist").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divmarkslist').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divmarkslist').css("display", "none");
            }

        });

        //PAN Card
        $("#ContentPlaceHolder1_ddlpan").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpan').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpan').css("display", "none");
            }

        });

        //Passport
        $("#ContentPlaceHolder1_ddlpassportnumber").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpassport').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpassport').css("display", "none");
            }

        });

        //Petty/Kirana Shop
        $("#ContentPlaceHolder1_ddlpettykiranashop").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpettykiranashop').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpettykiranashop').css("display", "none");
            }

        });

        //Cattle Shed
        $("#ContentPlaceHolder1_ddlcattleshed").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divcattleshed').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divcattleshed').css("display", "none");
            }

        });

        //Toilets
        $("#ContentPlaceHolder1_ddltoilet").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divtoilet').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divtoilet').css("display", "none");
            }

        });

        //Kitchen
        $("#ContentPlaceHolder1_ddlkitchen").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divkitchen').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divkitchen').css("display", "none");
            }

        });

        //Other Assets
        $("#ContentPlaceHolder1_ddlotherassests").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divotherassets').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divotherassets').css("display", "none");
            }

        });

        //Trees
        $("#ContentPlaceHolder1_ddltrees").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divtrees').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divtrees').css("display", "none");
            }

        });


    </script>



    <script type="text/javascript">

        function validatedata() {

            if (document.getElementById('<%= txtnameoffamilymember.ClientID %>').value == "") {
                Message('Error', 'Please Enter Name of the Family Member ', 'error');
                document.getElementById('<%= txtnameoffamilymember.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtfathernamewithsurname.ClientID %>').value == "") {
                Message('Error', 'Please Enter Father Name with surname ', 'error');
                document.getElementById('<%= txtfathernamewithsurname.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtmothernamewithsurname.ClientID %>').value == "") {
                Message('Error', 'Please Enter Mother Name with surname ', 'error');
                document.getElementById('<%= txtmothernamewithsurname.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlreloffamilymemberwithheadoffamily.ClientID %>').value == "0") {
                Message('Error', 'Please Select Relation of the Family Member with Head of the Family', 'error');
                document.getElementById('<%= ddlreloffamilymemberwithheadoffamily.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlgender.ClientID %>').value == "0") {
                Message('Error', 'Please Select Gender', 'error');
                document.getElementById('<%= ddlgender.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtaadhar.ClientID %>').value == "") {
                Message('Error', 'Please Enter Aadhar Number ', 'error');
                document.getElementById('<%= txtaadhar.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtphone.ClientID %>').value == "") {
                Message('Error', 'Please Enter Phone Number', 'error');
                document.getElementById('<%= txtphone.ClientID %>').focus();
            return false;
        }
        var cMobile = document.getElementById('txtphone').value;
        if (document.getElementById('txtphone').value != "") {
            if (document.getElementById('txtphone').value.length < 10) {
                Message('Error', 'Phone Number contains atleast 10 digits', 'error');
                document.getElementById('txtphone').focus();
                return false;
            }
            if (!(cMobile.charAt(0) == "9" || cMobile.charAt(0) == "8" || cMobile.charAt(0) == "7" || cMobile.charAt(0) == "6")) {

                Message('Error', 'Phone Number Starts with 6 or 7 or 8 or 9 only', 'error');

                document.getElementById('txtphone').focus();
                return false;
            }
        }
        if (document.getElementById('<%= ddlcaste.ClientID %>').value == "0") {
                Message('Error', 'Please Select Caste', 'error');
                document.getElementById('<%= ddlcaste.ClientID %>').focus();
                return false;
        }
             if (document.getElementById('<%= ddlmarried.ClientID %>').value == "0") {
                Message('Error', 'Please Select Married/Not', 'error');
                document.getElementById('<%= ddlmarried.ClientID %>').focus();
                return false;
             }
             if (document.getElementById('<%= ddlmarriagecertificate.ClientID %>').value == "0") {
                Message('Error', 'Please Select Do you have Marriage Certificate', 'error');
                document.getElementById('<%= ddlmarriagecertificate.ClientID %>').focus();
                return false;
            }
        }

    </script>

     <script src="../assets/js/daterangepicker.js"></script>
    <script src="../assets/js/moment.min.js"></script>



    <script type="text/javascript">

    function validateAlphabets() {
        var ch = String.fromCharCode(event.keyCode);
        var filter = /[A-Za-z ]/;
        if (!filter.test(ch)) {
            event.returnValue = false;
        }
    }

    function validateAlphabetsforName() {
        var ch = String.fromCharCode(event.keyCode);
        var filter = /[A-Z a-z.]/;
        if (!filter.test(ch)) {
            event.returnValue = false;
        }
    }

    function AllowSpace(txt) {
        var txtbx = txt;
        var amount = document.getElementById('' + txtbx + '').value;
        var de1 = amount.charAt(0);
       // var sp = /[a-zA-Z 0-9\n\r.,()\/-]/;
        if (amount.charAt(0) == " ") {
            // alert('First Letter should not start with Space and Special Characters');
            document.getElementById('' + txtbx + '').value = null;
            return false;
        }
        var result = true;
        var inputs = document.getElementsByTagName('input');
        var select = document.getElementsByTagName('select');
        for (i = 0; i < inputs.length; i++) {
            if (inputs[i].type == 'text') {
                if (inputs[i].value != "") {
                    result = false;
                }
            }
        }
    }

    function onlyNum() {
        var ch = String.fromCharCode(event.keyCode);
        var filter = /[0-9 ]/;
        if (!filter.test(ch)) {
            event.returnValue = false;
        }

    }

    function Allowzero(txt) {
        var txtbx = txt;
        var amount = document.getElementById('' + txtbx + '').value;
        var de1 = amount.charAt(0);
        var sp = /[a-zA-Z 0-9\n\r.,()\/-]/;
        if (amount.charAt(0) == 0) {
            document.getElementById('' + txtbx + '').value = null;
            return false;
        }
        var result = true;
        var inputs = document.getElementsByTagName('input');
        var select = document.getElementsByTagName('select');
        for (i = 0; i < inputs.length; i++) {
            if (inputs[i].type == 'text') {
                if (inputs[i].value != "") {
                    result = false;
                }
            }
        }
    }

</script>
</asp:Content>



