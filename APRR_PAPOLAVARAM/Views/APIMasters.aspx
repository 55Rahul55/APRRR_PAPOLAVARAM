<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="APIMasters.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.APIMasters" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
    <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/animate.min.css" />
    <link href="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/style.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/color.css" />
    <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />
    <style>
        /*header {
            height: 150px;
        }*/

        .contacts {
            text-align: center;
            color: #fff;
            margin: 10px 0px;
            background: #003f6f;
            margin-top: 50px !important;
        }

        .card table tr td:first-child, .card table tr td:last-child {
            text-align: center;
        }

        .card table thead {
            color: #fff;
            background: #003f6f;
        }

        body {
            min-height: 100vh;
        }
    </style>
    <style>
        /*only for before login css requiring body*/
        .header-right-btns > ul > li:hover > a {
            color: #fff !important;
        }

        @media (min-width: 968px) {

            .header-right-btns.headertoggle {
                display: flex !important;
                gap: 40px;
            }

                .header-right-btns.headertoggle > ul.list-unstyled {
                    background-color: #ff5e15;
                    padding: 0px 10px;
                    border-radius: 40px;
                }

                .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
                    color: #fff;
                    line-height: 30px;
                    font-weight: 400;
                }

                .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
                    min-width: 250px !important;
                }
        }

        @media (max-width: 768px) {
            .header-right-btns.headertoggle {
                display: flex !important;
            }
        }

        @media (max-width: 968px) {
            .header-right-btns.headertoggle {
                display: block;
                gap: 40px;
            }

                .header-right-btns.headertoggle ul.list-unstyled {
                    background-color: #ff5e15;
                    padding: 0px 5px;
                    border-radius: 40px;
                }

                    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
                        color: #fff;
                        line-height: 30px;
                        font-weight: 400;
                    }

                    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
                        min-width: 250px !important;
                    }
        }
    </style>
    <style>
        /*.table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }

        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }*/
    </style>
    <style>
        .para {
            word-break: break-all;
        }

        .form-control {
            background-color: transparent;
            border: 1px solid #5a688f;
        }

        header .menu-wrap {
            background-image: linear-gradient(90deg, rgba(0, 63, 111) 36%,rgba(75, 209, 80)) 100%);
        }

        .solutions-list > li > h4 {
            color: #fff;
        }

        @media (min-width: 768px) {
            .logo {
                min-height: 50px;
            }
        }

        @media (min-width: 769px) {
            .logo {
                min-height: 115px;
            }
        }

        @media(max-width:480px) {
            .left-img {
                width: 50% !important;
            }

            .right-img {
                width: 50% !important;
            }
        }

        p {
            text-align: justify;
            text-justify: inter-word;
        }

        @media screen and (max-width:968px) {
            .menu-wrap {
                padding: 23px !important;
                margin-top: 0px !important;
            }

            nav .list-unstyled {
                z-index: 1111;
            }
        }

        .text-right {
            text-align: right;
        }

        .text-center {
            text-align: center;
        }
    </style>
    <style>
        /*only for before login css requiring body*/
        .header-right-btns > ul > li:hover > a {
            color: #fff !important;
        }

        @media (min-width: 968px) {

            .header-right-btns.headertoggle {
                display: flex !important;
                gap: 40px;
            }

                .header-right-btns.headertoggle > ul.list-unstyled {
                    background-color: #ff5e15;
                    padding: 0px 10px;
                    border-radius: 40px;
                }

                .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
                    color: #fff;
                    line-height: 30px;
                    font-weight: 400;
                }

                .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
                    min-width: 250px !important;
                }
        }

        @media (max-width: 768px) {
            .header-right-btns.headertoggle {
                display: flex !important;
            }
        }

        @media (max-width: 968px) {
            .header-right-btns.headertoggle {
                display: block;
                gap: 40px;
            }

                .header-right-btns.headertoggle ul.list-unstyled {
                    background-color: #ff5e15;
                    padding: 0px 5px;
                    border-radius: 40px;
                }

                    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children a {
                        color: #fff;
                        line-height: 30px;
                        font-weight: 400;
                    }

                    .header-right-btns.headertoggle ul.list-unstyled li.menu-item-has-children ul {
                        min-width: 250px !important;
                    }
        }
        /*table styles*/
        /*.dataTable tbody tr td,
        .dataTable thead tr th {
            font-family: 'Poppins' !important;
            font-weight: 100 !important;
            font-size: 12px !important;
        }

        .table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }

        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }*/
    </style>
    <%--<style>
           .table tbody tr:first-child {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white !important;
           
        }
    </style>--%>
</head>
<body>
    <form id="form1" runat="server">
        <main>

            <script src="/APRR_PAPOLAVARAM/assets/js/header.js"></script>
            <div style="width: 100%">
                <div class="container" style="margin-bottom: 60px;">
                    <div class="col-md-12">
                        <%--<h3 class="contacts">Publications of Notifications</h3>--%>
                        <div class="card" style="border: none !important;">


                            <div class="card-body mt-5" style="padding: 0px;">
                                <div class="row">

                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Master Name</label>
                                        <asp:DropDownList ID="ddlapiname" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlapiname_SelectedIndexChanged1">
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-md-4" id="divresult" runat="server" visible="false">
                                        <asp:Label Style="font-weight: bold" runat="server" ID="lblresult"></asp:Label>
                                        <asp:DropDownList ID="ddlresult" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlresult_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4" id="divsubcaste" runat="server" visible="false">
                                        <asp:Label Style="font-weight: bold" runat="server" ID="lblsubcaste">Sub-Caste</asp:Label>
                                        <asp:DropDownList ID="ddlsubcaste" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>

                                </div>
                                <!--login verification start-->
                                <div class="row" runat="server" id="divloginverification" visible="false">
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">UserName</label>
                                         <asp:TextBox runat="server" ID="txtloginid"  CssClass="form-control"></asp:TextBox>
                                    </div>

                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Password</label>
                                        <asp:TextBox runat="server" ID="txtpassword" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <button type="button" id="btngetlogindetails" class="btn btn-success" value="Fetch Login Details" style="margin-top: 27px;">Fetch Login Details</button>

                                    </div>
                                 
                                    <div class="row" id="divtblloginaccess">
                                    <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;text-align:center">Login Data</h6>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tblloginaccess" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>

                                                <tr>
                                                    <th>Is LoginAvailable </th>
                                                    <th>District ID </th>
                                                    <th>Mandal ID </th>
                                                    <th>Village ID </th>
                                                    <th>Village Name </th>
                                                    <th>Cluster ID </th>
                                                    <th>Cluster Name </th>
                                                </tr>

                                            </thead>
                                        </table>

                                    </div>
                                    </div>

                                </div>
                                <!--login verification end-->
                                <!--land acquisition benificiary start-->
                                <div class="row" runat="server" id="divlabenificiary" visible="false">
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Login ID</label>
                                        <asp:TextBox runat="server" ID="txtloginidlabenef" CssClass="form-control"></asp:TextBox>
                                    </div>

                                    <div class="col-md-4">
                                        <label style="font-weight: bold">District ID</label>
                                        <asp:TextBox runat="server" ID="txtdistrictlabenef" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Mandal ID</label>
                                        <asp:TextBox runat="server" ID="txtmandallabenef" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Village ID</label>
                                        <asp:TextBox runat="server" ID="txtvillagelabenef" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                      
                                         <button type="button" id="btngetlabenef" class="btn btn-success" value="Fetch Beneficiary Details" style="margin-top: 27px;">Fetch Beneficiary Details</button>
                                    </div>
                                 
                                       <%-- District ID Mandal ID Village ID Project ID Project Name Requisition ID PNID 
                                           PN Date RSR Survey No. RSR Total Extent RSR Sub-Division RSR Sub-Division Extent  Clasification Land  Khata No.         --%>
                                     <div class="row" id="divtbllabenef">
                                    <h6 style="background: #245076; color: #fff; padding: 5px 15px; border-radius: 20px; display: inline-block;text-align:center">LA Beneficiary Data</h6>
                                    <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">
                                        <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                                        <table id="tbllabenef" class="table table-bordered dataTable table-striped " cellspacing="0" style="margin-bottom: 0px;">
                                            <thead>

                                                <tr>
                                                    <th>District ID </th>
                                                    <th>Mandal ID </th>
                                                    <th>Village ID </th>
                                                    <th>Project ID </th>
                                                    <th>Project Name </th>
                                                    <th>Requisition ID </th>
                                                    <th>PNID</th>

                                                      <th>PN Date</th>
                                                    <th>RSR Survey No. </th>
                                                    <th>RSR Total Extent </th>
                                                    <th>RSR Sub-Division </th>
                                                    <th>RSR Sub-Division Extent </th>
                                                    <th>Clasification Land </th>
                                                    <th> Khata No.</th>
                                                </tr>

                                            </thead>
                                        </table>

                                    </div>
                                    </div>
                                  
                                </div>
                                <!--land acquisition benificiary end-->
                                <!--individual hhs family member list polavaram start-->
                                <div class="row" runat="server" id="divindividualhhsfamilymemberlistpolavaram" visible="false">
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Login ID</label>
                                        <asp:TextBox runat="server" ID="txtloginidhhslstpolavaram" CssClass="form-control"></asp:TextBox>
                                    </div>

                                    <div class="col-md-4">
                                        <label style="font-weight: bold">District ID</label>
                                        <asp:TextBox runat="server" ID="txtdistricthhslstpolavaram" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Mandal ID</label>
                                        <asp:TextBox runat="server" ID="txtmandalhhslstpolavaram" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Village ID</label>
                                        <asp:TextBox runat="server" ID="txtvillagehhslstpolavaram" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Flag</label>
                                        <asp:TextBox runat="server" ID="txtflaghhslstpolavaram" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label style="font-weight: bold">Cluster ID</label>
                                        <asp:TextBox runat="server" ID="txtclusteridhhslstpolavaram" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <asp:Button runat="server" ID="btngethhslstpolavaram" CssClass="btn btn-success" Text="Get HHS Individual Details" Style="margin-top: 27px"  />

                                    </div>
                                    <div class="row">
                                        <%--  DistrictID	MandalID	VillageID	MANDAL_NAME	SACHIVALAYAM_CODE	HABITATION_NAME	HHID	
                                        CITIZEN_NAME	GENDER	UID_NUM	DOB	Age	CASTE	SUB_CASTE	RCCARD	OCCUPATION	RELATION
                                        	EDUCATION_QUALIFICATION	PHONE_NUMBER	NAME_OF_BANK	NAME_OF_BANK_BRANCH	BANK_ACCOUNT	
                                        IFSC	FATHER_NAME	MOTHER_NAME	FAMILY_REMARKS	DOOR_NO	house_tax_assessment_no	SERVICENUMBER	
                                        house_condition	annual_income_family	house_file	petty_kirana_file	
                                        cattleshed_file	kitchen_file	toilets_file	trees_file	house_tax_assessment_nofile
                                        	electricity_consumer_nofile	anyotherassets_file	house_tax_assessment_nostatus2   	house_tax_assessment_nostatus3	
                                        house_tax_assessment_nostatus4	CreatedBy	CreatedDate	UpdatedBy	UpdatedDate	Is_active	Family_Member_ID	
                                        Death_Status	DateofDeath	DateofMarriage	Alternative_ContactNumber	id	persondesibilityfile
                                        HOSEHOLD_ID	FAMILY_DETAILS	aadharimage	passportfile	voteridfile	drivinglicencefile	marriagecirtificateimg		
                                        schooltcfile	pancardfile	other_study_cirtificate_file	ration_card_file	school_marklist	caste_certificate	
                                        divorce_certificate	StatusFlag	TreeFlag	ToiletFlag	KitchenFlag	KiranaShopFlag--%>

                                        <asp:GridView ID="grdhhslstpolavaram" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No Data Found" CssClass="table table-bordered " AutoGenerateColumns="false">
                                            <HeaderStyle BackColor="#2c587e" ForeColor="White" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Mandal" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmandalhhslstpolavaram" runat="server" Text='<%# Eval("MANDAL_NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="District ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhabitationhhslstpolavaram" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HouseHold ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhouseholdidhhslstpolavaram" runat="server" Text='<%# Eval("HHID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Citizen Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcitizennamehhslstpolavaram" runat="server" Text='<%# Eval("CITIZEN_NAME") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Gender" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblgenderhhslstpolavaram" runat="server" Text='<%# Eval("GENDER") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Aadhaar" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblaadhaarhhslstpolavaram" runat="server" Text='<%# Eval("UID_NUM") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date of Birth" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldobhhslstpolavaram" runat="server" Text='<%# Eval("DOB") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Age" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblagehhslstpolavaram" runat="server" Text='<%# Eval("Age") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Caste" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcastehhslstpolavaram" runat="server" Text='<%# Eval("CASTE") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sub Caste" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhouseholdidhhslstpolavaram" runat="server" Text='<%# Eval("SUB_CASTE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Ration Card No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrccardhhslstpolavaram" runat="server" Text='<%# Eval("RCCARD") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Occupation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbloccupationhhslstpolavaram" runat="server" Text='<%# Eval("OCCUPATION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Relation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrelationhhslstpolavaram" runat="server" Text='<%# Eval("RELATION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Education Qualification" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbleducationqualificationhhslstpolavaram" runat="server" Text='<%# Eval("EDUCATION_QUALIFICATION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Phone Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblphonenumberlhhslstpolavaram" runat="server" Text='<%# Eval("PHONE_NUMBER") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name Of The Bank" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnameofthebankhhslstpolavaram" runat="server" Text='<%# Eval("NAME_OF_BANK") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name Of Bank  Branch" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblnameofbankbranchhhslstpolavaram" runat="server" Text='<%# Eval("NAME_OF_BANK_BRANCH") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Bank Account Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblbankaccountnumberhhslstpolavaram" runat="server" Text='<%# Eval("BANK_ACCOUNT") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Ifsc Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblifsccodehhslstpolavaram" runat="server" Text='<%# Eval("IFSC") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Father Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfathernamehhslstpolavaram" runat="server" Text='<%# Eval("FATHER_NAME") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mother Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmothernamehhslstpolavaram" runat="server" Text='<%# Eval("MOTHER_NAME") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--FAMILY_REMARKS	DOOR_NO	house_tax_assessment_no	SERVICENUMBER	
                                        house_condition	annual_income_family	house_file	petty_kirana_file	
                                        cattleshed_file	kitchen_file	toilets_file	trees_file	house_tax_assessment_nofile
                                        	electricity_consumer_nofile	anyotherassets_file	house_tax_assessment_nostatus2   	house_tax_assessment_nostatus3	
                                        house_tax_assessment_nostatus4	CreatedBy	CreatedDate	UpdatedBy	UpdatedDate	Is_active	Family_Member_ID	
                                        Death_Status	DateofDeath	DateofMarriage	Alternative_ContactNumber	id	persondesibilityfile
                                        HOSEHOLD_ID	FAMILY_DETAILS	aadharimage	passportfile	voteridfile	drivinglicencefile	marriagecirtificateimg		
                                        schooltcfile	pancardfile	other_study_cirtificate_file	ration_card_file	school_marklist	caste_certificate	
                                        divorce_certificate	StatusFlag	TreeFlag	ToiletFlag	KitchenFlag	KiranaShopFlag--%>
                                                <asp:TemplateField HeaderText="Family Remarks" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfamilyremarkshhslstpolavaram" runat="server" Text='<%# Eval("FAMILY_REMARKS") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Door Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldoornumberhhslstpolavaram" runat="server" Text='<%# Eval("DOOR_NO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="House Tax Assessment Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhousetaxassessmentnohhslstpolavaram" runat="server" Text='<%# Eval("house_tax_assessment_no") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Service Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmothernamehhslstpolavaram" runat="server" Text='<%# Eval("SERVICENUMBER") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="House Condition" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhouseconditionhhslstpolavaram" runat="server" Text='<%# Eval("house_condition") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Annual Income Family" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblannualincomefamilyhhslstpolavaram" runat="server" Text='<%# Eval("annual_income_family") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="House" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhouseconditionhhslstpolavaram" runat="server" Text='<%# Eval("house_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Petty Kirana File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpettykiranafilehhslstpolavaram" runat="server" Text='<%# Eval("petty_kirana_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cattleshed File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcattleshedfilehhslstpolavaram" runat="server" Text='<%# Eval("cattleshed_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Kitchen File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblkitchenfilehhslstpolavaram" runat="server" Text='<%# Eval("kitchen_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Toilets File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltoiletsfilehhslstpolavaram" runat="server" Text='<%# Eval("toilets_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Trees File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltreesfilehhslstpolavaram" runat="server" Text='<%# Eval("trees_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="House Tax Assessment No File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhousetaxassessmentnofilehhslstpolavaram" runat="server" Text='<%# Eval("house_tax_assessment_nofile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Electricity Consumer No File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblelectricityconsumernofilehhslstpolavaram" runat="server" Text='<%# Eval("electricity_consumer_nofile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Any Other Assets File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblanyotherassetsfilehhslstpolavaram" runat="server" Text='<%# Eval("anyotherassets_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="House Tax Assessment No Status2" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhousetaxassessmentnostatus2hhslstpolavaram" runat="server" Text='<%# Eval("house_tax_assessment_nostatus2") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="House Tax Assessment No Status3" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhousetaxassessmentnostatus3hhslstpolavaram" runat="server" Text='<%# Eval("house_tax_assessment_nostatus3") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%-- house_tax_assessment_nostatus4	CreatedBy	CreatedDate	UpdatedBy	UpdatedDate	Is_active	Family_Member_ID	
                                        Death_Status	DateofDeath	DateofMarriage	Alternative_ContactNumber	id	persondesibilityfile
                                        HOSEHOLD_ID	FAMILY_DETAILS	aadharimage	passportfile	voteridfile	drivinglicencefile	marriagecirtificateimg		
                                        schooltcfile	pancardfile	other_study_cirtificate_file	ration_card_file	school_marklist	caste_certificate	
                                        divorce_certificate	StatusFlag	TreeFlag	ToiletFlag	KitchenFlag	KiranaShopFlag--%>
                                                <asp:TemplateField HeaderText="House Tax Assessment No Status4" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhousetaxassessmentnostatus4hhslstpolavaram" runat="server" Text='<%# Eval("house_tax_assessment_nostatus4") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Created By" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcreatedbyhhslstpolavaram" runat="server" Text='<%# Eval("CreatedBy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Created Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcreateddatehhslstpolavaram" runat="server" Text='<%# Eval("CreatedDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Updated By" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblupdatedbyhhslstpolavaram" runat="server" Text='<%# Eval("UpdatedBy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Updated Date" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblupdateddatehhslstpolavaram" runat="server" Text='<%# Eval("UpdatedDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Is Active" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblisactivehhslstpolavaram" runat="server" Text='<%# Eval("Is_active") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Family Member ID" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfamilymemberidhhslstpolavaram" runat="server" Text='<%# Eval("Family_Member_ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Death Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldeathstatushhslstpolavaram" runat="server" Text='<%# Eval("Death_Status") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date of Death" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldateofdeathhhslstpolavaram" runat="server" Text='<%# Eval("DateofDeath") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date of Marriage" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldateofmarriagehhslstpolavaram" runat="server" Text='<%# Eval("DateofMarriage") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Alternative Contact Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblalternativecontactNumberhhslstpolavaram" runat="server" Text='<%# Eval("Alternative_ContactNumber") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Id" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblidhhslstpolavaram" runat="server" Text='<%# Eval("id") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Person Desibility File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpersondesibilityfilehhslstpolavaram" runat="server" Text='<%# Eval("persondesibilityfile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Hosehold Id" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhoseholdidhhslstpolavaram" runat="server" Text='<%# Eval("HOSEHOLD_ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Family Details" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfamilydetailshhslstpolavaram" runat="server" Text='<%# Eval("FAMILY_DETAILS") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Aadhar Image" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblaadharimagehhslstpolavaram" runat="server" Text='<%# Eval("aadharimage") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Passport File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpassportfilehhslstpolavaram" runat="server" Text='<%# Eval("passportfile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%-- voteridfile	drivinglicencefile	marriagecirtificateimg		
                                        schooltcfile	pancardfile	other_study_cirtificate_file	ration_card_file	school_marklist	caste_certificate	
                                        divorce_certificate	StatusFlag	TreeFlag	ToiletFlag	KitchenFlag	KiranaShopFlag--%>
                                                <asp:TemplateField HeaderText="Voter Id  File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblvoteridfilehhslstpolavaram" runat="server" Text='<%# Eval("voteridfile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Driving Licence File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldrivinglicencefilehhslstpolavaram" runat="server" Text='<%# Eval("drivinglicencefile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Marriage Certificate Image" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmarriagecirtificateimghhslstpolavaram" runat="server" Text='<%# Eval("marriagecirtificateimg") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="School TC File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblschooltcfilehhslstpolavaram" runat="server" Text='<%# Eval("schooltcfile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pan Card File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpancardfilehhslstpolavaram" runat="server" Text='<%# Eval("pancardfile") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Other Study Certificate File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblotherstudycirtificatefilehhslstpolavaram" runat="server" Text='<%# Eval("other_study_cirtificate_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Ration Card File" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrationcardfilehhslstpolavaram" runat="server" Text='<%# Eval("ration_card_file") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="School Marklist" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblschoolmarklisthhslstpolavaram" runat="server" Text='<%# Eval("school_marklist") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Caste Certificate" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcastecertificatehhslstpolavaram" runat="server" Text='<%# Eval("caste_certificate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Divorce Certificate" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldivorcecertificatehhslstpolavaram" runat="server" Text='<%# Eval("divorce_certificate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Status Flag" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatusflaghhslstpolavaram" runat="server" Text='<%# Eval("StatusFlag") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Tree Flag" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltreeflaghhslstpolavaram" runat="server" Text='<%# Eval("TreeFlag") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Toilet Flag" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltoiletflaghhslstpolavaram" runat="server" Text='<%# Eval("ToiletFlag") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Kitchen Flag" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblkitchenflaghhslstpolavaram" runat="server" Text='<%# Eval("KitchenFlag") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Kirana Shop Flag" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblkiranashopflaghhslstpolavaram" runat="server" Text='<%# Eval("KiranaShopFlag") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <!--individual hhs family member list polavaram end-->
                            </div>
                        </div>


                    </div>
                </div>
            </div>


            <script src="/APRR_PAPOLAVARAM/assets/js/footer.js"></script>

        </main>
    </form>
    <%--<script src="../assets/js/jquery.min.js"></script>
    <script src="../assets/js/bootstrap.min.js"></script>--%>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.bundle.min.js"></script>

    <script src="/APRR_PAPOLAVARAM/assets/js/popper.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/wow.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/counterup.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/jquery.fancybox.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/perfect-scrollbar.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/slick.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/particles.min.js"></script>
    <%--<script src="/APRR_PAPOLAVARAM/assets/js/particle-int.js"></script>--%>
    <script src="/APRR_PAPOLAVARAM/assets/js/custom-scripts.js"></script>
    <%--<script src="/APRR_PAPOLAVARAM/assets/js/main.js"></script>--%>
    <style>
        @media (max-width: 768px) {
            .topbar {
                display: none !important;
            }

            nav {
                padding-left: 0px !important;
                height: 100%;
            }

            .menu-wrap {
                padding: 15px;
                background-color: #245076;
            }

                .menu-wrap nav {
                    height: 100% !important;
                    min-height: 100% !important;
                }

            .headertoggle {
                padding-right: 0px !important;
            }

            .feat-item {
                height: 100% !important;
            }

            .slick-dots > li button {
                background-color: var(--theme-color) !important;
            }
        }

        @media (max-width: 850px) {
            .feat-item {
                padding: 13rem 0 0rem !important;
            }
        }
    </style>
    <script type="text/javascript">
        var $affectedElements = $("*");
        $affectedElements.each(function () {
            var $this = $(this);
            $this.data("orig-size", $this.css("font-size"));
        });

        $("#btn-increase").click(function () {

            $("p, a, li, td, th, span, label").css("font-size", "15px");

            $("h1, h2, h3, h4, h5, h6").css("font-size", "17px");

        })

        $("#btn-decrease").click(function () {
            $("p, a, li, td, th, span, label").css("font-size", "12px");

            $("h1, h2, h3, h4, h5, h6").css("font-size", "15px");
        })

        $("#btn-orig").click(function () {
            $affectedElements.each(function () {
                var $this = $(this);
                $this.css("font-size", $this.data("orig-size"));
            });
        })

        function changeFontSize(direction) {
            $affectedElements.each(function () {
                var $this = $(this);
                $this.css("font-size", parseInt($this.css("font-size")) + direction);
            });
        }



        $(".color1").click(function () {
            $(".menu-wrap").css("background", "#e12454");
            $(".topbar").css("background", "#e12454");


        });
        $(".color2").click(function () {
            $(".menu-wrap").css("background", "#5cb75c");
            $(".topbar").css("background", "#5cb75c");
        });

        $(".color3").click(function () {
            $(".menu-wrap").css("background", "#33b2dc");
            $(".topbar").css("background", "#33b2dc");
        });
        $(".color4").click(function () {
            $(".menu-wrap").css("background", "#245076");
            $(".topbar").css("background", "#245076");
        });

        $(".nocolor").click(function () {
            $("body").css({ "-moz-filter": "grayscale(0%)", "-webkit-filter": "grayscale(0%)", "filter": "white", "filter": "grayscale(0%)" });

            $("body").css("background", "url(../images/bg-ts.jpg)");

        });

        $(".color1").click(function () {
            $("body").css({ "-moz-filter": "grayscale(0%)", "-webkit-filter": "grayscale(0%)", "filter": "white", "filter": "grayscale(0%)" });

            $("body").css("background", "url(../images/bg-ts.jpg)");

        });
    </script>
    <style>
        @media (max-width: 768px) {
            .topbar {
                display: none !important;
            }

            nav {
                padding-left: 0px !important;
                height: 100%;
            }

            .menu-wrap {
                padding: 15px;
                background-color: #245076;
            }

                .menu-wrap nav {
                    height: 100% !important;
                    min-height: 100% !important;
                }

            .headertoggle {
                padding-right: 0px !important;
            }

            .feat-item {
                height: 100% !important;
            }

            .slick-dots > li button {
                background-color: var(--theme-color) !important;
            }
        }

        @media (max-width: 850px) {
            .feat-item {
                padding: 13rem 0 0rem !important;
            }
        }
    </style>
    <script type="text/javascript">
        $('.menu-item-has-children a').click(function () {
            //alert('hi');
            $('.menu-item-has-children ul').toggleClass('submenuvisible');
        });
    </script>
    <style>
        @media (max-width: 768px) {
            .menu-item-has-children ul.list-unstyled.submenuvisible {
                display: block !important;
            }

            .menu-item-has-children ul {
                display: none !important;
            }
        }
    </style>


  
    <!--------------------------New Datatables Files----------------------------------------->

    <%-- <script src="../Styles/Datatables/jquery-3.5.1.js"></script>--%>
    <script src="../Styles/Datatables/jquery.dataTables.min.js"></script>
    <script src="../Styles/Datatables/dataTables.buttons.min.js"></script>
    <script src="../Styles/Datatables/jszip.min.js"></script>
    <%-- <script src="../Styles/Datatables/pdfmake.min.js"></script>--%>
    <script src="../Styles/Datatables/vfs_fonts.js"></script>
    <script src="../Styles/Datatables/buttons.html5.min.js"></script>
    <script src="../Styles/Datatables/buttons.colVis.min.js"></script>
    <script src="../Styles/Datatables/buttons.print.min.js"></script>
    <script src="../Styles/Datatables/dataTables.fixedHeader.min.js"></script>

    <script src="../Styles/Datatables/jquery.table2excel.min.js"></script>

    <%-- scripts for data tables only --%>
    <link href="../Styles/Datatables/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/buttons.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/font-awesome.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/fixedHeader.dataTables.min.css" rel="stylesheet" />

    <script src="CustomJS/AjaxFunctions.js"></script>
    <script src="CustomJS/APIMaster.js"></script>



</body>
</html>
