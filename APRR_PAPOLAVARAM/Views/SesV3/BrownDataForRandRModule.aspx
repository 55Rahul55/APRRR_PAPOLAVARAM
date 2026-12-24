<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="BrownDataForRandRModule.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.BrownDataForRandRModule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="/APRRPACK/assets/assets/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" />
    <script src="/APRRPACK/assets/assets/libs/sweetalert2/sweetalert2.min.js"></script>
    <style>
        .content-box {
            padding: 35px 0px 60px 0px;
        }

        .card-style1 {
            background: #fff;
            box-shadow: 0px 9px 19px #a39f9f;
        }

        .formmainheading1 {
            background: #ff6a00;
            color: #fff;
            padding: 5px;
            text-align: center;
            margin: 10px 0px;
        }

        /*  .highlight-panel{
            background-color :#e0f7fa;
            border :1px solid #b2ebf2;
            padding:10px;
            border-radius:5px;
        }*/
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>

    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <div class="content-box">
                <div class="container-fluid ">
                    <div class="card-style1" style="padding: 3%;">

                        <br />

                        <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-warning pull-right" OnClick="btnBack_Click" />
                        <br />
                        <br />
                        <asp:HiddenField ID="hdnrowid" runat="server" />
                        <asp:HiddenField ID="hdnaadhano" runat="server" />
                        <asp:HiddenField ID="hdnhabitation" runat="server" />
                        <asp:HiddenField ID="hdnuserid" runat="server" />
                        <div class="row px-1 mt-3">


                            <div class="col-sm-3" runat="server">
                                <label runat="server">Distict</label>
                                <asp:DropDownList ID="ddlDistict" runat="server" CssClass="form-control" Enabled="false">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label runat="server">Mandal</label>
                                <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" Enabled="false">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblHabitation" runat="server">Habitation Name</label>
                                <asp:TextBox ID="txtHabitation" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>

                            </div>

                        </div>


                        <div class=" ">
                            <h5 class="formmainheading" style="width: max-content; text-align: center; font-size: large; margin: 10px 0px;">Basic Details</h5>
                        </div>
                        <div class="row px-1 mt-3">
                            <div class="col-sm-3" runat="server">
                                <label id="lblpdfno" runat="server">No. of PDF's<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtpdfno" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75" onkeypress="return onlyNum(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-3" runat="server">
                                <label id="lblsesno" runat="server">S.E.S No.<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtsesno" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75"></asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblBenificiary" runat="server">Benificiary Name <span style="color: red">*</span></label>
                                <asp:TextBox ID="txtBenificiaryName" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="200" onkeypress="return validateAlphabetsforName(event);"></asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblAadharcard" runat="server">Aadhar No.<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtAadharNo" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="12" onkeypress="return onlyNum(event);">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblFatherName" runat="server">Father's name with surname<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtFatherName" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75" onkeypress="return validateAlphabetsforName(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-3" runat="server">
                                <label id="lblHusband" runat="server">Husband Name with Surname</label>
                                <asp:TextBox ID="txtHusbendName" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75" onkeypress="return validateAlphabetsforName(event);"></asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblWifeName" runat="server">Wife Name with mother's surname</label>
                                <asp:TextBox ID="txtWifeName" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75" onkeypress="return validateAlphabetsforName(event);"></asp:TextBox>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblGender" runat="server">Gender<span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                    <asp:ListItem Text="Others" Value="Others"></asp:ListItem>
                                </asp:DropDownList>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblLiveDead" runat="server">Alive (or) Died(If died, Date of Death)<span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlLiveDead" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLiveDead_SelectedIndexChanged">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Alive" Value="Alive"></asp:ListItem>
                                    <asp:ListItem Text="Dead" Value="Dead"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" id="divDateofdeath" runat="server" visible="false">
                                <label id="lblDateofdeath" runat="server">Date of Death <span style="color: red">*</span> </label>
                                <asp:TextBox ID="txtDateofdeath" runat="server" CssClass="form-control" Style="width: 100%;"
                                    AutoComplete="off" onkeypress="return false;">
                                </asp:TextBox>
                            </div>



                            <div class="col-sm-3" runat="server">
                                <label id="lblRelation" runat="server">Relation <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlRelation" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblPeriodofResidance" runat="server">Period of Residence of PDF in the village<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtPeriodofResidance" AutoComplete="off" runat="server" CssClass="form-control" onkeypress="return onlyNum(event);" MaxLength="3"></asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblAgeasperSE" runat="server">Age as per SES data <span style="color: red">*</span></label>
                                <asp:TextBox ID="txtAgeasperSES" AutoComplete="off" runat="server" CssClass="form-control" onkeypress="return onlyNum(event);" MaxLength="3"></asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblSchoolRecords" runat="server">Details of School Records (Marks list / TC) for computation of 18yrs age for Major sons and Major daughters</label>
                                <asp:TextBox ID="txtSchoolRecords" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>

                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblDOB" runat="server">DOB as per SSC/TC </label>
                                <asp:TextBox ID="txtDOB" AutoComplete="off" runat="server" CssClass="form-control" Style="width: 100%;" onkeypress="return false;">
                                </asp:TextBox>
                            </div>



                            <div class="col-sm-3" runat="server">
                                <label runat="server" id="lblAgeasPerPN">Age as per PN under LA Act for Major sons & Major daughters<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtAgeasPerPN" AutoComplete="off" runat="server" CssClass="form-control" onkeypress="return onlyNum(event);" MaxLength="3"></asp:TextBox>

                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblMarried" runat="server">Married / Unmarried <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlMarried" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMarried_SelectedIndexChanged">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Married" Value="Married"></asp:ListItem>
                                    <asp:ListItem Text="Unmarried" Value="Unmarried"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" id="divdateofMarriage" runat="server" visible="false">
                                <label id="lbldateofMarriage" runat="server">Date of Marriage </label>
                                <asp:TextBox ID="txtdateofMarriage" AutoComplete="off" runat="server" CssClass="form-control" Style="width: 100%;" onkeypress="return false;">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label id="lblCaste" runat="server">Caste<span style="color: red">*</span>:</label>

                                <asp:DropDownList ID="ddlCaste" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlcaste_SelectedIndexChanged">
                                </asp:DropDownList>

                            </div>
                            <div class="col-sm-3">
                                <label id="lblSubCaste" runat="server">Sub Caste<span style="color: red">*</span>:</label>

                                <asp:DropDownList ID="ddlSubCaste" runat="server" CssClass="form-control">
                                </asp:DropDownList>

                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblPresentResidence" runat="server">Present Residence <span style="color: red">*</span></label>
                                <asp:TextBox ID="txtPresentResidence" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblTatchedHouse" runat="server">Tatched House / Tiled House <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlTatchedHouse" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Tatched House" Value="TatchedHouse"></asp:ListItem>
                                    <asp:ListItem Text="Tiled House" Value="TiledHouse"></asp:ListItem>
                                    <asp:ListItem Text="Sheets" Value="Sheets"></asp:ListItem>
                                    <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblDoorno" runat="server">Door No. / House Tax Assesment No.</label>
                                <asp:TextBox ID="txtDoorNo" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="50">
                                </asp:TextBox>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblKiranashop" runat="server">Whether Petty Kirana/Pan Shop Existing in the House premises as per SES data and on physical verification <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlKiranaShop" runat="server" CssClass="form-control" >
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                </asp:DropDownList>
                            </div>




                            <div class="col-sm-3" runat="server">
                                <label id="lblCattleowned" runat="server">
                                    Cattle Owned with details<br />
                                    పశువులు ఉన్నవ లేదా వివరం <span style="color: red">*</span>
                                </label>
                                <asp:DropDownList ID="ddlCattleOwned" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCattleOwned_SelectedIndexChanged">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server" id="divCattleshedexisting" visible="false">
                                <label id="lblCattleshedexisting" runat="server">Whether Cattleshed existing in the house premises as per SES data & on Physical verification <span style="color: red">*</span> </label>
                                <asp:TextBox ID="txtCattleshedexisting" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblAnnualIncomeFamily" runat="server">Annual Income of the Head of the Family</label>
                                <asp:TextBox ID="txtAnnualIncomeFamily" AutoComplete="off" runat="server" CssClass="form-control" onkeypress="return onlyNum(event);">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblMMfarmer" runat="server">Whether the PDF including Major son Major daughter comes under category of Small farmer/Marginal farmar/Big farmer/Land less	<span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlMMfarmer" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Small Farmer" Value="SmallFarmer"></asp:ListItem>
                                    <asp:ListItem Text="Marginal Farmer" Value="MarginalFarmer"></asp:ListItem>
                                    <asp:ListItem Text="Big Farmer" Value="BigFarmer"></asp:ListItem>
                                    <asp:ListItem Text="Private Employee" Value="PrivateEmployee"></asp:ListItem>
                                    <asp:ListItem Text="Landless Poor" Value="LandlessPoor"></asp:ListItem>
                                    <asp:ListItem Text="Landless Agriculture Labour" Value="LandlessAgricultureLabour"></asp:ListItem>
                                    <asp:ListItem Text="Government Employee" Value="GovernmentEmployee"></asp:ListItem>
                                    <asp:ListItem Text="Outsourcing Employee" Value="OutsourcingEmployee"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblMemberinRegistered" runat="server">Whether Member in Registered Co.Op Fishing Society in the village <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlMemberinRegistered" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblBPLAPL" runat="server">BPL / APL <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlBPLAPL" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="BPL" Value="BPL"></asp:ListItem>
                                    <asp:ListItem Text="APL" Value="APL"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblRationCard" runat="server">Ration Card No	<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtRationCardNo" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="15" onkeypress="return AlphanumaricWithoutspace(event);">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblRationCardOrNot" runat="server">Whether the Name is included in the Ration card or Not<span style="color: red">*</span> </label>
                                <asp:DropDownList ID="ddlRationCardOrNot" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblnameoftheRationcard" runat="server">If the name is recorded in others Ration card, No. of Ration card with Relation<span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlRationcard" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRationcard_SelectedIndexChanged">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server" id="divothersRationcard" visible="false">
                                <label id="lblOthersRarioncard" runat="server">If the name is recorded in others Ration card, No. of Ration card with Relation	<span style="color: red">*</span></label>
                                <asp:TextBox ID="txtothersRationcard" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="50">
                                </asp:TextBox>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblVoterid" runat="server">Voter ID No. /  S.No. in the Voter's list	</label>
                                <asp:TextBox ID="txtVoterId" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="15" onkeypress="return AlphanumaricWithoutspace();">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblVoterlistname" runat="server">Voters list part / Name of the Constituency /Name of the Grama Panchayth/  Village / Year</label>
                                <asp:TextBox ID="txtVoterListname" AutoComplete="off" runat="server" CssClass="form-control">
                                </asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblOccupation" runat="server">
                                    Occupation <span style="color: red">*</span>
                                </label>
                                <asp:DropDownList ID="ddlOccupation" runat="server" CssClass="form-control" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblPhisically" runat="server">Is Physically Handicapped <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlPhysicallyHandicapped" runat="server" CssClass="form-control" >
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblwidow" runat="server">Is WIDOW <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlWidow" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblDivorced" runat="server">Is Divorced <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlDivorced" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                </asp:DropDownList>
                            </div>


                            <div class="col-sm-3" runat="server">
                                <label id="lblEligible" runat="server">Eligible (or) In-eligible for R&R Monetary benefits (If In-eligible Reasons Therefore)<span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlEligible" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlEligible_SelectedIndexChanged">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Eligible" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="In-eligible" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Wife" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Husband" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Minor" Value="5"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                        </div>
                    
                        <div class=" ">
                            <h5 class="formmainheading" style="width: max-content; text-align: center; font-size: large; margin: 10px 0px;">Bank Account Details of PDFs / Major sons / Major Daughters</h5>
                        </div>
                        <asp:Panel ID="pnlbnkdetails" runat="server">
                            <div class="row px-1 mt-3">


                                <div class="col-sm-3" runat="server">
                                    <label id="lblNameofthebank" runat="server">Name of the Bank <span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlNameoftheBank" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblBranchname" runat="server">Branch Name <span style="color: red">*</span> 	</label>
                                    <asp:TextBox ID="txtBranchName" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="75" onkeypress="return Alphanumaric(event);">
                                    </asp:TextBox>
                                </div>

                                <div class="col-sm-3" runat="server">
                                    <label id="lblIFSCCODE" runat="server">IFSC Code  <span style="color: red">*</span> 	</label>
                                    <asp:TextBox ID="txtIFSCCode" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="11" onkeypress="return AlphanumaricWithoutspace(event);">
                                    </asp:TextBox>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblAccountno" runat="server">Account No.<span style="color: red">*</span></label>
                                    <asp:TextBox ID="txtAccountNo" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="20" onkeypress="return onlyNum(event);">
                                    </asp:TextBox>
                                </div>

                                <div class="col-sm-3" runat="server">
                                    <label id="lblBankinoperation" runat="server">Whether the Bank account is in Operation and in force<span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlBankAccount" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                            </div>
                        </asp:Panel>
                        <div class="col-sm-9" runat="server">
                            <label id="lblBankramarks" runat="server">Panchayat Secretary Remarks <span style="color: red">*</span></label>
                            <asp:TextBox ID="txtBankRemarks" TextMode="MultiLine" AutoComplete="off" runat="server" CssClass="form-control" MaxLength="250">
                            </asp:TextBox>
                        </div>



                        <div class=" ">
                            <h5 class="formmainheading" style="width: max-content; text-align: center; font-size: large; margin: 10px 0px;">As per Second Schedule of Act 30/2013 (New LA & R&R Act-2013) Choice of Annuity (Rs.5.00 Lakhs) (or) Employment</h5>
                        </div>
                        <asp:Panel ID="pnlsecsch" runat="server">
                            <div class="row px-1 mt-3">

                                <div class="col-sm-3" runat="server">
                                    <label id="lblProvision" runat="server">Provision of Housing units in case of Displacement <span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlProvision" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="IAY/NTR Housing Unit Will Be Provided" Value="IAY/NTR"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblLandforland" runat="server">Land for Land <span style="color: red">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlLandforLand" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlLandforLand_SelectedIndexChanged">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Land for Land Identified" Value="Yes"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-sm-3" runat="server" id="divlandforland" visible="false">
                                    <label id="lblLandSurveyNo" runat="server">Land Survey No. <span style="color: red">*</span></label>
                                    <asp:TextBox ID="txtLandSurveyNo" AutoComplete="off" runat="server" CssClass="form-control">
                                    </asp:TextBox>
                                </div>

                                <div class="col-sm-3" runat="server" id="divLandExtend" visible="false">
                                    <label id="lblLandExtend" runat="server">Land Extent <span style="color: red">*</span></label>
                                    <asp:TextBox ID="txtLandExtent" AutoComplete="off" runat="server" CssClass="form-control" onkeypress="return onlyNumWithdot(event);">
                                    </asp:TextBox>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblDevelopped" runat="server">Offer for Developed land <span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlDevelopped" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblAnnuity" runat="server">Choice Of Annuity(Rs.5.00 Lakhs) Or Employeement <span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlAnnuity" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="500000" Value="500000"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>



                                <div class="col-sm-3" runat="server">
                                    <label id="lblSubstance" runat="server">Subsistance Grant for PDF's for a period of One year (Rs.36000) <span style="color: red">*</span>	</label>
                                    <asp:DropDownList ID="ddlSubsistance" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="36000" Value="36000"></asp:ListItem>
                                        <%-- <asp:ListItem Text="86000" Value="86000"></asp:ListItem>--%>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>

                                </div>
                              <%--  <a href="AbstractofhabitationsocialstatusLatest_V3.aspx">AbstractofhabitationsocialstatusLatest_V3.aspx</a>--%>
                                <div class="col-sm-3" runat="server" id="divddlAmountSCSTScheduled">
                                    <label id="lblAmountSCSTScheduled" runat="server">Addl. Amount to SC's, ST's (Rs.50000) Scheduled Area <span style="color: red">*</span>	</label>
                                    <asp:DropDownList ID="ddlAmountSCSTScheduled" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="50000" Value="50000"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>

                                </div>

                                <div class="col-sm-3" runat="server" id="divddlInAndOut">
                                    <label id="lblInAndOut" runat="server">SC/ST Colony Location <span style="color: red">*</span></label>

                                    <asp:DropDownList ID="ddlInAndOut" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlInAndOut_SelectedIndexChanged">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="In-Side The Distict" Value="IN"></asp:ListItem>
                                        <asp:ListItem Text="Out-Side The Distict" Value="OUT"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server" id="divOnlyForSCST">
                                    <label id="lblOnlyForSCST" runat="server">SC/ST - Outside Distict Addl.Amount To Sc's, St's(25%)<span style="color: red">*</span></label>
                                    <asp:TextBox ID="txtOnlyForSCST" runat="server" CssClass="form-control" ReadOnly="true" AutoComplete="off">
                                    </asp:TextBox>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblTranpotation" runat="server">Transportation cost for PDF's (Rs. 50000)<span style="color: red">*</span>	</label>
                                    <asp:DropDownList ID="ddlTransportation" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="50000" Value="50000"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblCattleShed" runat="server">Cattle Shed/Petty Shops cost (Rs.25000)<span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlCattleShed" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="50000" Value="50000"></asp:ListItem>
                                        <asp:ListItem Text="25000" Value="25000"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>



                                <div class="col-sm-3" runat="server">
                                    <label id="lblOnetimegrant" runat="server">One-time grant to artisan Small traders and certain others (25000)<span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlOnetimegrant" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>

                                        <asp:ListItem Text="25000" Value="25000"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="col-sm-3" runat="server">
                                    <label id="lblFishing" runat="server">Fishing Rights will be allowed as per guidelines of Govt.<span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlFishingRights" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblResettlement" runat="server">One-time Resettlement allowance <span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlResettlement" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CalculateBenefits">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="50000" Value="50000"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblStamp" runat="server">Stamp Duty and registration fee (Applicable for Non ST's only)<span style="color: red">*</span></label>

                                    <asp:DropDownList ID="ddlStamp" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>




                                <div class="col-sm-3" runat="server">
                                    <label id="lblBenefits" runat="server">Total R&R benefits to be sanctioned	<span style="color: red">*</span></label>
                                    <asp:TextBox ID="txtBenifits" runat="server" CssClass="form-control" ReadOnly="true" AutoComplete="off">
                                    </asp:TextBox>
                                    <asp:HiddenField ID="hdnTotalBenifits" runat="server" />
                                </div>


                                <div class="col-sm-3" runat="server">
                                    <label id="lblprovisionforHousing" runat="server">Provision For Housing<span style="color: red">*</span></label>
                                    <asp:DropDownList ID="ddlProvisionFor" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlProvisionFor_SelectedIndexChanged">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="One Time Settlement" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Govt.Construction" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Self Construction" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="N/A" Value="NA"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>


                                <div class="col-sm-3" runat="server" id="divColonyname" visible="false">
                                    <label id="lblColonyname" runat="server">Colony Name <span style="color: red">*</span> </label>
                                    <asp:TextBox ID="txtColonyname" runat="server" CssClass="form-control" MaxLength="150" AutoComplete="off">
                                    </asp:TextBox>
                                </div>

                                <div class="col-sm-3" runat="server" id="divplotnbr" visible="false">
                                    <label id="lblPlotno" runat="server">Plot Number <span style="color: red">*</span> </label>
                                    <asp:TextBox ID="txtPlotnbr" runat="server" CssClass="form-control" MaxLength="150" AutoComplete="off">
                                    </asp:TextBox>
                                </div>

                                <div class="col-sm-3" runat="server" id="divamountreceive" visible="false">
                                    <label id="lblamountreceive" runat="server">Amount Received<span style="color: red">*</span> </label>
                                    <asp:TextBox ID="txtamountreceive" runat="server" CssClass="form-control" onkeypress="return onlyNum(event);" AutoComplete="off">
                                    </asp:TextBox>
                                </div>



                            </div>
                        </asp:Panel>
                        <div class="col-sm-9" runat="server">
                            <label id="lblReamrks" runat="server">R&R Officer Remarks	<span style="color: red">*</span></label>
                            <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" AutoComplete="off" CssClass="form-control" MaxLength="250">
                            </asp:TextBox>
                        </div>

<%--                            <div class=" ">
                            <h5 class="formmainheading" style="width: max-content; text-align: center; font-size: large; margin: 10px 0px;">Documents</h5>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-3">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Aadhaar Card<span style="color: red">*</span>:</label>
                                    </div>
                                    <asp:HyperLink ID="hlaadhaar" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                                </div>
                                <asp:FileUpload ID="fileaadhaar" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfileaadhaar" runat="server" />

                            </div>

                            <div class="col-sm-3">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Front Ration Card:</label>
                                    </div>
                                    <asp:HyperLink ID="hlfrontrationcardfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filefrontration" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilefrontration" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Back Ration Card:</label>
                                    </div>
                                    <asp:HyperLink ID="hlbackrationcardfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filebackration" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilebackration" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>House:</label>
                                    </div>
                                    <asp:HyperLink ID="hlhousefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>

                                <asp:FileUpload ID="filehouse" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilehouse" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divpettykiranashop" runat="server" visible="false">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Petty Shop/Kirana Shop :</label>
                                    </div>
                                    <asp:HyperLink ID="hlpettykiranashop" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filepettykiranashop" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilepettykiranashop" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divcattleshed" runat="server" visible="false">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Cattle Shed :</label>
                                    </div>
                                    <asp:HyperLink ID="hlcattleshedfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filecattleshed" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilecattleshed" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Electricity Consumer :</label>
                                    </div>
                                    <asp:HyperLink ID="hlelectricityfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="fileelectricityconsumer" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfileelectricityconsumer" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divtoilet" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Toilets :</label>
                                    </div>
                                    <asp:HyperLink ID="hltoiletfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filetoilets" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfiletoilets" runat="server" />
                            </div>



                            <div class="col-sm-3" id="divkitchen" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Kitchen :</label>
                                    </div>
                                    <asp:HyperLink ID="hlkitchenfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filekitchen" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilekitchen" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divotherassets" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Other Assets :</label>
                                    </div>
                                    <asp:HyperLink ID="hlotherassetsfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="fileotheassets" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfileotheassets" runat="server" />
                            </div>

                            <div class="col-sm-3">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>House Tax Assessment No. :</label>
                                    </div>
                                    <asp:HyperLink ID="hlhousetaxassessmentnumber1file" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filehousetaxassessmentnumber1" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilehousetaxassessmentnumber1" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divdisability" runat="server" visible="false">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Persons With Disability :</label>
                                    </div>
                                    <asp:HyperLink ID="hlpersonwithdisabilityfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filepersonwithdisability" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilepersonwithdisability" runat="server" />
                            </div>



                            <div class="col-sm-3" id="divvoter" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Voter Id :</label>
                                    </div>
                                    <asp:HyperLink ID="hlvoteridfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filevoterid" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilevoterid" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divdriving" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Driving Licence :</label>
                                    </div>
                                    <asp:HyperLink ID="hldrivinglicencefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filedrivinglicence" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfiledrivinglicence" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divschooltc" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>School TC :</label>
                                    </div>
                                    <asp:HyperLink ID="hlschooltcfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="fileschooltc" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfileschooltc" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divmarkslist" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Marks List :</label>
                                    </div>
                                    <asp:HyperLink ID="hlmarkslistfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filemarkslist" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilemarkslist" runat="server" />
                            </div>



                            <div class="col-sm-3" id="divpan" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Pan Card :</label>
                                    </div>
                                    <asp:HyperLink ID="hlpancardfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filepancard" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilepancard" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divpassport" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Passport :</label>
                                    </div>
                                    <asp:HyperLink ID="hlpassportfile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filepassport" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilepassport" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divother" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Other Study Certificate :</label>
                                    </div>
                                    <asp:HyperLink ID="hlotherstudycertificatefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="fileotherstudycertificate" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfileotherstudycertificate" runat="server" />
                            </div>
                            <div class="col-sm-3" id="divmarriagecertificate" runat="server" visible="false">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Marriage Certificate :</label>
                                    </div>
                                    <asp:HyperLink ID="hlmarriagecertificatefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filemarriagecertificate" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilemarriagecertificate" runat="server" />
                            </div>
                            <div class="col-sm-3" id="divcastecertificate" runat="server" visible="false">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Caste Certificate :</label>
                                    </div>
                                    <asp:HyperLink ID="hlcastecerificatefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filecastecerificate" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilecastecerificate" runat="server" />
                            </div>

                            <div class="col-sm-3" id="divbankcertificate" runat="server">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Bank Certificate :</label>
                                    </div>
                                    <asp:HyperLink ID="hlbankcerificatefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filebankcerificate" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfilebankcerificate" runat="server" />
                            </div>
                            <div class="col-sm-3" id="divdeathcertificate" runat="server" visible="false">
                                <div class="d-flex justify-content-between">
                                    <div>
                                        <label>Death Certificate :</label>
                                    </div>
                                    <asp:HyperLink ID="hldeathcerificatefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>

                                </div>
                                <asp:FileUpload ID="filedeathcerificate" CssClass="form-control" runat="server" />
                                <asp:HiddenField ID="hdnfiledeathcerificate" runat="server" />
                            </div>

                        </div>--%>


                        <div class="btns " style="padding: 12px 17px; text-align: right">
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-info" OnClientClick="return Savevalidations();" OnClick="btnSave_Click" />
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClientClick="return SubmitMessages();"  UseSubmitBehavior="false" OnClick="btnSubmit_Click" />

                        </div>

                    </div>
                </div>
            </div>



        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlLandforLand" />
            <asp:AsyncPostBackTrigger ControlID="ddlCattleOwned" />
            <asp:AsyncPostBackTrigger ControlID="btnBack" />

            <asp:AsyncPostBackTrigger ControlID="ddlCaste" />
            <asp:AsyncPostBackTrigger ControlID="ddlOccupation" />

            <asp:AsyncPostBackTrigger ControlID="ddlMarried" />
            <asp:AsyncPostBackTrigger ControlID="ddlRationcard" />
            <asp:AsyncPostBackTrigger ControlID="ddlNameoftheBank" />
            <asp:AsyncPostBackTrigger ControlID="ddlRelation" />

            <asp:AsyncPostBackTrigger ControlID="ddlProvisionFor" />
            <asp:AsyncPostBackTrigger ControlID="ddlAnnuity" />
            <asp:AsyncPostBackTrigger ControlID="ddlSubsistance" />
            <asp:AsyncPostBackTrigger ControlID="ddlTransportation" />

            <asp:PostBackTrigger ControlID="btnSave" />
            <asp:PostBackTrigger ControlID="btnSubmit" />

        </Triggers>
    </asp:UpdatePanel>

    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />

    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/assets/Jquery.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/css/Datepicker.js"></script>



    <script type="text/javascript">
        function SubmitMessages() {
            // event.preventDefault();

            if (!validations()) {
                return false;
            }

            Swal.fire({
                title: "Are you sure you want to submit the details?",
                icon: "question",
                showCancelButton: true,
                confirmButtonText: "Ok",
                cancelButtonText: "Cancel",
                customClass: {
                    popup: 'swal2-smaller-font'
                }
            }).then((result) => {
                if (result.isConfirmed) {

                    __doPostBack('<%= btnSubmit.UniqueID %>', '');
                } else {
                    Swal.fire('Info', 'Submission Cancelled!', 'info');
                }
            });

            return false;
        }
    </script>


    <style>
        .swal2-smaller-font {
            font-size: 12px !important;
        }
    </style>






    <script type="text/javascript">

        var jq = jQuery.noConflict();


        function DateofBirth() {

            var DateofBirthcadre = jq('#ContentPlaceHolder1_txtDOB').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy',
                endDate: new Date(),
                todayHighlight: true,
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var disabled = date > today;

                    if (disabled) {
                        return {
                            enabled: false,
                            classes: 'disabled-future-date',
                            tooltip: 'Future dates are not selectable'
                        };
                    }
                    return true;
                }
            }).on('changeDate', function (selected) {

            });

            jq('#ContentPlaceHolder1_txtDOB').prop('readonly', true);
        }

        jq(document).ready(function () {

            DateofBirth();


            if (typeof (Sys) !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    DateofBirth();
                });
            }
        });
    </script>




    <script type="text/javascript">

        var jq = jQuery.noConflict();


        function MarriageDate() {

            var MarriageDatecadre = jq('#ContentPlaceHolder1_txtdateofMarriage').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy',
                endDate: new Date(),
                todayHighlight: true,
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var disabled = date > today;

                    if (disabled) {
                        return {
                            enabled: false,
                            classes: 'disabled-future-date',
                            tooltip: 'Future dates are not selectable'
                        };
                    }
                    return true;
                }
            }).on('changeDate', function (selected) {

            });

            jq('#ContentPlaceHolder1_txtdateofMarriage').prop('readonly', true);
        }

        jq(document).ready(function () {

            MarriageDate();


            if (typeof (Sys) !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    MarriageDate();
                });
            }
        });
    </script>



    <script type="text/javascript">

        var jq = jQuery.noConflict();


        function Dateofdead() {

            var Dateofdeadcadre = jq('#ContentPlaceHolder1_txtDateofdeath').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy',
                endDate: new Date(),
                todayHighlight: true,
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var disabled = date > today;

                    if (disabled) {
                        return {
                            enabled: false,
                            classes: 'disabled-future-date',
                            tooltip: 'Future dates are not selectable'
                        };
                    }
                    return true;
                }
            }).on('changeDate', function (selected) {

            });

            jq('#ContentPlaceHolder1_txtDateofdeath').prop('readonly', true);
        }

        jq(document).ready(function () {

            Dateofdead();


            if (typeof (Sys) !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    Dateofdead();
                });
            }
        });
    </script>



    <script type="text/javascript">

        function validateAlphabets(event) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Za-z ]/;
            if (!filter.test(ch)) {
                event.preventDefault();
            }
        }

        function validateAlphabetsforName(event) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Z a-z. ]/;
            if (!filter.test(ch)) {
                event.preventDefault();
            }
        }

        function Alphanumaric(event) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Za-z0-9 ]/;
            if (!filter.test(ch)) {
                event.preventDefault();
            }
        }

        function AlphanumaricWithoutspace(event) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Za-z0-9]/;
            if (!filter.test(ch)) {
                event.preventDefault();
            }
        }


        function onlyNum(event) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[0-9]/;
            if (!filter.test(ch)) {
                event.preventDefault();
            }

        }

        function onlyNumWithdot(event) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[0-9.]/;
            if (!filter.test(ch)) {
                event.preventDefault();
            }

        }

    </script>


    <script>     

        function validateVerhoeff(aadharNumber) {
            const d = [
                [0, 1, 2, 3, 4, 5, 6, 7, 8, 9],
                [1, 2, 3, 4, 0, 6, 7, 8, 9, 5],
                [2, 3, 4, 0, 1, 7, 8, 9, 5, 6],
                [3, 4, 0, 1, 2, 8, 9, 5, 6, 7],
                [4, 0, 1, 2, 3, 9, 5, 6, 7, 8],
                [5, 9, 8, 7, 6, 0, 4, 3, 2, 1],
                [6, 5, 9, 8, 7, 1, 0, 4, 3, 2],
                [7, 6, 5, 9, 8, 2, 1, 0, 4, 3],
                [8, 7, 6, 5, 9, 3, 2, 1, 0, 4],
                [9, 8, 7, 6, 5, 4, 3, 2, 1, 0]
            ];

            const p = [
                [0, 1, 2, 3, 4, 5, 6, 7, 8, 9],
                [1, 5, 7, 6, 2, 8, 3, 0, 9, 4],
                [5, 8, 0, 3, 7, 9, 6, 1, 4, 2],
                [8, 9, 1, 6, 0, 4, 3, 5, 2, 7],
                [9, 4, 5, 3, 1, 2, 6, 8, 7, 0],
                [4, 2, 8, 6, 5, 7, 3, 9, 0, 1],
                [2, 7, 9, 3, 8, 0, 6, 4, 1, 5],
                [7, 0, 4, 6, 9, 1, 3, 2, 5, 8]
            ];


            var c = 0;
            var invertedArray = aadharNumber.split('').map(Number).reverse();
            invertedArray.forEach((val, i) => {
                c = d[c][p[(i % 8)][val]];

            })

            return (c === 0);
        }

    </script>


    <script>
        function Savevalidations() {
            var pdfno = $('#ContentPlaceHolder1_txtpdfno').val();

            if (!pdfno) {
                Message('Error', 'Please Enter Number of PDFs', 'error');
                return false;
            }

            var sesno = $('#ContentPlaceHolder1_txtsesno').val();
            if (!sesno) {
                Message('Error', 'Please Enter S.E.S Number', 'error');
                return false;
            }

            var Beneficiary = $('#ContentPlaceHolder1_txtBenificiaryName').val();
            if (!Beneficiary) {
                Message('Error', 'Please enter Beneficiary Name.', 'error');
                return false;
            }

            var aadhar = $('#ContentPlaceHolder1_txtAadharNo').val();
            if (!aadhar) {
                Message('Error', 'Please enter Aadhar Number.', 'error');
                return false;
            }
            if (aadhar.length != 12) {
                Message('Error', 'Please enter valid Aadhar Number.', 'error');
                return false;
            }

            var aadd = $('#ContentPlaceHolder1_txtAadharNo').val();

            if (aadd[0] == aadd[1] && aadd[2] == aadd[3] && aadd[0] == aadd[3] && aadd[4] == aadd[5] && aadd[6] == aadd[7] &&
                aadd[4] == aadd[7] && aadd[8] == aadd[9] && aadd[10] == aadd[11] && aadd[8] == aadd[11]) {

                Message('Error', 'please enter valid Aadhar Number as per UIDAI', 'error');

                return false;
            }

            var cc = validateVerhoeff(aadd);

            if (!cc) {
                Message('Error', 'Please Enter Valid Aadhaar Number (UID)', 'error');
                return false;
            }



            return true;
        }

    </script>


    <script type="text/javascript">

        function validations() {

            var pdfno = $('#ContentPlaceHolder1_txtpdfno').val();

            if (pdfno == "" || pdfno == null || pdfno == undefined) {
                Message('Error', 'Please Enter PDF Number ', 'error');
                return false;
            }

            var sesno = $('#ContentPlaceHolder1_txtsesno').val();

            if (sesno == "" || sesno == null || sesno == undefined) {
                Message('Error', 'Please Enter S.E.S Number  ', 'error');
                return false;
            }

            var Beneficiary = $('#ContentPlaceHolder1_txtBenificiaryName').val();

            if (Beneficiary == "" || Beneficiary == null || Beneficiary == undefined) {
                Message('Error', 'Please enter Beneficiary Name. ', 'error');
                return false;
            }


            var aadhar = $('#ContentPlaceHolder1_txtAadharNo').val();

            if (aadhar == "" || aadhar == null || aadhar == undefined) {
                Message('Error', 'Please enter  Aadhar Number.', 'error');
                return false;
            }
            if (aadhar.length != 12) {
                Message('Error', 'Please enter  valid Aadhar Number.', 'error');
                return false;
            }

            var aadd = $('#ContentPlaceHolder1_txtAadharNo').val();

            if (aadd[0] == aadd[1] && aadd[2] == aadd[3] && aadd[0] == aadd[3] && aadd[4] == aadd[5] && aadd[6] == aadd[7] &&
                aadd[4] == aadd[7] && aadd[8] == aadd[9] && aadd[10] == aadd[11] && aadd[8] == aadd[11]) {

                Message('Error', 'please enter valid Aadhar Number as per UIDAI', 'error');

                return false;
            }

            var cc = validateVerhoeff(aadd);

            if (!cc) {
                Message('Error', 'Please Enter Valid Aadhaar Number (UID)', 'error');
                return false;
            }

            var Father = $('#ContentPlaceHolder1_txtFatherName').val();

            if (Father == "" || Father == null || Father == undefined) {
                Message('Error', 'Please enter Father Name. ', 'error');
                return false;
            }
            var Gender = $('#ContentPlaceHolder1_ddlGender').val();

            if (Gender == "" || Gender == null || Gender == undefined || Gender == "0") {
                Message('Error', 'Please select Gender. ', 'error');
                return false;
            }

            var LiveDead = $('#ContentPlaceHolder1_ddlLiveDead').val();

            if (LiveDead == "" || LiveDead == "0" || LiveDead == null || LiveDead == undefined) {
                Message('Error', 'Please select Live/Dead status', 'error');
                return false;
            }

            var liveDeadVal = $('#ContentPlaceHolder1_ddlLiveDead').val();

            var txtDateofdeath = $('#ContentPlaceHolder1_txtDateofdeath').val();

            if (liveDeadVal === "Dead") {
                if (txtDateofdeath == "" || txtDateofdeath == null || txtDateofdeath == undefined) {
                    Message('Error', 'Please enter Date of Death.', 'error');
                    return false;
                }
            }
            var Relation = $('#ContentPlaceHolder1_ddlRelation').val();

            if (Relation == "" || Relation == "0" || Relation == null || Relation == undefined) {
                Message('Error', 'Please select Relation.', 'error');
                return false;
            }

            var PeriodofResidance = $('#ContentPlaceHolder1_txtPeriodofResidance').val();

            if (PeriodofResidance == "" || PeriodofResidance == null | PeriodofResidance == undefined) {
                Message('Error', 'Please enter Period of Residance.', 'error');
                return false;
            }

            var AgeasperSES = $('#ContentPlaceHolder1_txtAgeasperSES').val();

            if (AgeasperSES == "" || AgeasperSES == null || AgeasperSES == undefined) {
                Message('Error', 'Please Enter Age as per SES.', 'error');
                return false;
            }

            var AgeasPerPN = $('#ContentPlaceHolder1_txtAgeasPerPN').val();

            if (AgeasPerPN == "" || AgeasPerPN == null || AgeasPerPN == undefined) {
                Message('Error', 'Please Enter Age as Per PN.', 'error');
                return false;
            }

            var Marital = $('#ContentPlaceHolder1_ddlMarried').val();

            // var DateMarital = $('#ContentPlaceHolder1_txtdateofMarriage').val();

            if (Marital == "" || Marital == "0" || Marital == null || Marital == undefined) {
                Message('Error', 'Please select Marital Status', 'error');
                return false;
            }

            //if (Marital === "Married") {

            //    if (DateMarital == "" || DateMarital == null || DateMarital == undefined) {
            //        Message('Error', 'Please enter Date of Marriage', 'error');
            //        return false;
            //    }

            //}

            var Caste = $('#ContentPlaceHolder1_ddlCaste').val();

            if (Caste == "" || Caste == "0" || Caste == null || Caste == undefined) {
                Message('Error', 'Please select Caste', 'error');
                return false;
            }

            var subcaste = $('#ContentPlaceHolder1_ddlSubCaste').val();

            if (subcaste == "" || subcaste == "0" || subcaste == null || subcaste == undefined) {
                Message('Error', 'Please select Sub Caste', 'error');
                return false;
            }

            var Presentresidance = $('#ContentPlaceHolder1_txtPresentResidence').val();

            if (Presentresidance == "" || Presentresidance == null || Presentresidance == undefined) {
                Message('Error', 'Please Enter Present Residence', 'error');
                return false;
            }

            var tachedhouse = $('#ContentPlaceHolder1_ddlTatchedHouse').val();

            if (tachedhouse == "" || tachedhouse == "0" || tachedhouse == null || tachedhouse == undefined) {
                Message('Error', 'Please select Tatched House', 'error');
                return false;
            }

            var kiranashop = $('#ContentPlaceHolder1_ddlKiranaShop').val();

            if (kiranashop == "0" || kiranashop == "" || kiranashop == null || kiranashop == undefined) {
                Message('Error', 'Please select Kirana Shop', 'error');
                return false;
            }

            var CattleOwned = $('#ContentPlaceHolder1_ddlCattleOwned').val();

            if (CattleOwned == "0" || CattleOwned == "" || CattleOwned == null || CattleOwned == undefined) {
                Message('Error', 'Please select Cattle Owned', 'error');
                return false;
            }

            var existing = $('#ContentPlaceHolder1_txtCattleshedexisting').val();

            if (CattleOwned === "Yes") {

                if (existing == "0" || existing == "" || existing == null || existing == undefined) {
                    Message('Error', 'Please Enter the Cattleshed existing', 'error');
                    return false;
                }
            }


            var mmfarmer = $('#ContentPlaceHolder1_ddlMMfarmer').val();

            if (mmfarmer == "0" || mmfarmer == "" || mmfarmer == null || mmfarmer == undefined) {
                Message('Error', 'Please select Major or Minor farmer', 'error');
                return false;
            }

            var MemberinRegistered = $('#ContentPlaceHolder1_ddlMemberinRegistered').val();

            if (MemberinRegistered == "0" || MemberinRegistered == "" || MemberinRegistered == null || MemberinRegistered == undefined) {
                Message('Error', 'Please select Member in Registered', 'error');
                return false;
            }

            var bpl = $('#ContentPlaceHolder1_ddlBPLAPL').val();

            if (bpl == "0" || bpl == "" || bpl == null || bpl == undefined) {
                Message('Error', 'Please select BPL/APL', 'error');
                return false;
            }


            var rationCardNo = $('#ContentPlaceHolder1_txtRationCardNo').val();

            if (rationCardNo == "" || rationCardNo == null || rationCardNo == undefined) {
                Message('Error', 'Please enter a valid Ration Card Number', 'error');
                return false;
            }

            var RationCardOrNot = $('#ContentPlaceHolder1_ddlRationCardOrNot').val();

            if (RationCardOrNot == "" || RationCardOrNot == "0" || RationCardOrNot == null || RationCardOrNot == undefined) {
                Message('Error', 'Please select Ration Card availability', 'error');
                return false;
            }

            var Ration = $('#ContentPlaceHolder1_ddlRationcard').val();

            if (Ration == "" || Ration == "0" || Ration == null || Ration == undefined) {
                Message('Error', 'Please select If the name is recorded in others Ration card', 'error');
                return false;
            }


            var txtothersRationcard = $('#ContentPlaceHolder1_txtothersRationcard').val();
            var RationCardOrNott = $('#ContentPlaceHolder1_ddlRationcard').val();

            if (RationCardOrNott === "Yes") {

                if (txtothersRationcard == "" || txtothersRationcard == null || txtothersRationcard == undefined) {
                    Message('Error', 'Please  enter Others Ration card availability', 'error');
                    return false;
                }
            }


            var ddlOccupation = $('#ContentPlaceHolder1_ddlOccupation').val();

            if (ddlOccupation == "0" || ddlOccupation == "" || ddlOccupation == null || ddlOccupation == undefined) {
                Message('Error', 'Please select Occupation', 'error');
                return false;
            }

            var PhysicallyHandicapped = $('#ContentPlaceHolder1_ddlPhysicallyHandicapped').val();

            if (PhysicallyHandicapped == "0" || PhysicallyHandicapped == "" || PhysicallyHandicapped == null || PhysicallyHandicapped == undefined) {
                Message('Error', 'Please select Physically Handicapped ', 'error');
                return false;
            }

            var Widow = $('#ContentPlaceHolder1_ddlWidow').val();

            if (Widow == "0" || Widow == "" || Widow == null || Widow == undefined) {
                Message('Error', 'Please select Widow ', 'error');
                return false;
            }

            var Divorced = $('#ContentPlaceHolder1_ddlDivorced').val();

            if (Divorced == "0" || Divorced == "" || Divorced == null || Divorced == undefined) {
                Message('Error', 'Please select Divorced ', 'error');
                return false;
            }


            var Eligible = $('#ContentPlaceHolder1_ddlEligible').val();

            if (Eligible == "0" || Eligible == "" || Eligible == null || Eligible == undefined) {
                Message('Error', 'Please select Eligible ', 'error');
                return false;
            }


          
            if (Eligible == "1") {

                var NameoftheBank = $('#ContentPlaceHolder1_ddlNameoftheBank').val();

                if (NameoftheBank == "0" || NameoftheBank == "" || NameoftheBank == null || NameoftheBank == undefined) {
                    Message('Error', 'Please enter Bank Name.', 'error');
                    return false;
                }

                var BranchName = $('#ContentPlaceHolder1_txtBranchName').val();

                if (BranchName == "" || BranchName == null || BranchName == undefined) {
                    Message('Error', 'Please enter Branch Name', 'error');
                    return false;
                }


                var ifsc = $('#ContentPlaceHolder1_txtIFSCCode').val();

                if (ifsc == "" || ifsc == null || ifsc == undefined) {
                    Message('Error', 'Please enter a valid IFSC Code', 'error');
                    return false;
                }


                var accountNo = $('#ContentPlaceHolder1_txtAccountNo').val();

                if (accountNo == "" || accountNo == null || accountNo == undefined) {
                    Message('Error', 'Please enter a valid Account Number', 'error')
                    return false;
                }

                var BankAccount = $('#ContentPlaceHolder1_ddlBankAccount').val();

                if (BankAccount == "0" || BankAccount == "" || BankAccount == null || BankAccount == undefined) {
                    Message('Error', 'Please select Bank Account ', 'error');
                    return false;
                }

                var BankRemarks = $('#ContentPlaceHolder1_txtBankRemarks').val();

                if (BankRemarks == "" || BankRemarks == null || BankRemarks == undefined) {
                    Message('Error', 'Please Enter Panchayat Secretary Remarks ', 'error');
                    return false;
                }

                var Provision = $('#ContentPlaceHolder1_ddlProvision').val();

                if (Provision == "0" || Provision == "" || Provision == null || Provision == undefined) {
                    Message('Error', 'Please select Provision ', 'error');
                    return false;
                }

                var land = $('#ContentPlaceHolder1_ddlLandforLand').val();
                var LandSurveyNo = $('#ContentPlaceHolder1_txtLandSurveyNo').val();
                var LandExtent = $('#ContentPlaceHolder1_txtLandExtent').val();


                if (land == "0" || land == "" || land == null || land == undefined) {
                    Message('Error', 'Please select Land for Land ', 'error');
                    return false;
                }

                if (land === "Yes") {
                    if (LandSurveyNo == "" || LandSurveyNo == null || LandSurveyNo == undefined) {
                        Message('Error', 'Please enter Land Survey Number ', 'error');
                        return false;
                    }
                }

                if (land === "Yes") {
                    if (LandExtent == "" || LandExtent == null || LandExtent == undefined) {
                        Message('Error', 'Please enter Land Extent ', 'error');
                        return false;
                    }
                }

                var Developped = $('#ContentPlaceHolder1_ddlDevelopped').val();

                if (Developped == "0" || Developped == "" || Developped == null || Developped == undefined) {
                    Message('Error', 'Please select Developed land ', 'error');
                    return false;
                }

                var Annuity = $('#ContentPlaceHolder1_ddlAnnuity').val();

                if (Annuity == "0" || Annuity == "" || Annuity == null || Annuity == undefined) {
                    Message('Error', 'Please select Annuity ', 'error');
                    return false;
                }

                var Subsistance = $('#ContentPlaceHolder1_ddlSubsistance').val();

                if (Subsistance == "0" || Subsistance == "" || Subsistance == null || Subsistance == undefined) {
                    Message('Error', 'Please select Subsistance ', 'error');
                    return false;
                }

                var CasteSCST = $('#ContentPlaceHolder1_ddlCaste').val();

                var AmountSCSTScheduled = $('#ContentPlaceHolder1_ddlAmountSCSTScheduled').val();

                var ddlInAndOut = $('#ContentPlaceHolder1_ddlInAndOut').val();

                if (CasteSCST == "9" || CasteSCST == "10") {

                    if (AmountSCSTScheduled == "0" || AmountSCSTScheduled == "" || AmountSCSTScheduled == null || AmountSCSTScheduled == undefined) {

                        Message('Error', 'Please select Addl. Amount to SCs STs (Rs.50000) Scheduled Area ', 'error');
                        return false;
                    }

                    if (ddlInAndOut == "0" || ddlInAndOut == "" || ddlInAndOut == null || ddlInAndOut == undefined) {

                        Message('Error', 'SC/ST - Outside Distict Addl.Amount To Scs Sts(25%) ', 'error');
                        return false;
                    }
                }

                var Transportation = $('#ContentPlaceHolder1_ddlTransportation').val();

                if (Transportation == "0" || Transportation == "" || Transportation == null || Transportation == undefined) {
                    Message('Error', 'Please select Transportation ', 'error');
                    return false;
                }

                var CattleShed = $('#ContentPlaceHolder1_ddlCattleShed').val();

                if (CattleShed == "0" || CattleShed == "" || CattleShed == null || CattleShed == undefined) {
                    Message('Error', 'Please select CattleShed ', 'error');
                    return false;
                }

                var Onetimegrant = $('#ContentPlaceHolder1_ddlOnetimegrant').val();

                if (Onetimegrant == "0" || Onetimegrant == "" || Onetimegrant == null || Onetimegrant == undefined) {
                    Message('Error', 'Please select One Time grant ', 'error');
                    return false;
                }

                var Fishing = $('#ContentPlaceHolder1_ddlFishingRights').val();

                if (Fishing == "0" || Fishing == "" || Fishing == null || Fishing == undefined) {
                    Message('Error', 'Please select Fishing Rights ', 'error');
                    return false;
                }
                var Resettlement = $('#ContentPlaceHolder1_ddlResettlement').val();

                if (Resettlement == "0" || Resettlement == "" || Resettlement == null || Resettlement == undefined) {
                    Message('Error', 'Please select Resettlement ', 'error');
                    return false;
                }

                var Stamp = $('#ContentPlaceHolder1_ddlStamp').val();

                if (Stamp == "0" || Stamp == "" || Stamp == null || Stamp == undefined) {
                    Message('Error', 'Please select Stamp', 'error');
                    return false;
                }

                var ProvisionForHousing = $('#ContentPlaceHolder1_ddlProvisionFor').val();

                var Colonyname = $('#ContentPlaceHolder1_txtColonyname').val();

                var Plotnbr = $('#ContentPlaceHolder1_txtPlotnbr').val();

                var amountreceive = $('#ContentPlaceHolder1_txtamountreceive').val();

                if (ProvisionForHousing == "0" || ProvisionForHousing == "" || ProvisionForHousing == null || ProvisionForHousing == undefined) {

                    Message('Error', 'Please select Provision For Housing ', 'error');
                    return false;
                }


                if (ProvisionForHousing == "2") {

                    if (Colonyname == "" || Colonyname == null || Colonyname == undefined) {
                        Message('Error', 'Please Enter Colony name ', 'error');
                        return false;
                    }

                    if (Plotnbr == "" || Plotnbr == null || Plotnbr == undefined) {
                        Message('Error', 'Please Enter Plot Number ', 'error');
                        return false;
                    }
                }

                if (ProvisionForHousing == "3") {

                    if (Colonyname == "" || Colonyname == null || Colonyname == undefined) {
                        Message('Error', 'Please Enter Colony name ', 'error');
                        return false;
                    }

                    if (Plotnbr == "" || Plotnbr == null || Plotnbr == undefined) {
                        Message('Error', 'Please Enter Plot Number ', 'error');
                        return false;
                    }

                    if (amountreceive == "" || amountreceive == null || amountreceive == undefined) {
                        Message('Error', 'Please Enter Amount Receive ', 'error');
                        return false;
                    }
                }

                if (ProvisionForHousing == "1") {

                    if (amountreceive == "" || amountreceive == null || amountreceive == undefined) {
                        Message('Error', 'Please Enter Amount Received ', 'error');
                        return false;
                    }

                }

                var Remarks = $('#ContentPlaceHolder1_txtRemarks').val();

                if (Remarks == "" || Remarks == null || Remarks == undefined) {
                    Message('Error', 'Please Enter R&R Officer Remarks', 'error');
                    return false;
                }

            }
            else {


                var BankRemarks = $('#ContentPlaceHolder1_txtBankRemarks').val();

                if (BankRemarks == "" || BankRemarks == null || BankRemarks == undefined) {
                    Message('Error', 'Please Enter Panchayat Secretary Remarks ', 'error');
                    return false;
                }

                var Remarks = $('#ContentPlaceHolder1_txtRemarks').val();

                if (Remarks == "" || Remarks == null || Remarks == undefined) {
                    Message('Error', 'Please Enter R&R Officer Remarks', 'error');
                    return false;
                }

            }
            //var Upload_FilePath = $('#ContentPlaceHolder1_fileaadhaar').val();
          
            //var hlaadhar = document.getElementById('ContentPlaceHolder1_hlaadhaar');
            //var exists = hlaadhar ? hlaadhar.getAttribute('href') : "";

            //if ((!exists || exists.trim() === "" || exists === "#") && (!Upload_FilePath || Upload_FilePath == "" || Upload_FilePath == null || Upload_FilePath == undefined)) {
            //    Message('Error', 'Please upload the Aadhar File.', 'error');
            //    return false;
            //}

        

            return true;

        }


    </script>


</asp:Content>
