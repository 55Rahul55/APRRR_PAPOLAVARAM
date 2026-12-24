<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="User_Registration.aspx.cs"
    Inherits="APRR_PAPOLAVARAM.Views.User_Registration" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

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
    <script src="../assets/js/ValidationJScript.js"></script>
    <%--<link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/bootstrap.min.css" />--%>
    <link href="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="../assets/assets/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" />
    <script src="../assets/assets/libs/spectrum-colorpicker2/sweetalert2.min.js"></script>
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/perfect-scrollbar.css" />
    <script src="../assets/assets/libs/spectrum-colorpicker2/SwalContent.js"></script>
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/style.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRR_PAPOLAVARAM/assets/css/color.css" />
    <script src="../assets/bootstrap/jquery.min.js"></script>

    <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />


    <style>
        .pull-right1 {
            position: relative;
            left: 96%;
            bottom: 15px;
            height: 0px;
            /* -webkit-transform:rotate(270deg);
        transform:rotate(270deg)*/
        }
    </style>


    <style>
        .form-label {
            font-weight: bold;
        }

        .form-control {
            margin-bottom: 20px;
        }

        .form-label {
            font-weight: 600;
            font-size: 14px;
        }

        #fileproject {
            margin-bottom: 5px !important;
        }

        #txtotp {
            margin-bottom: 0px !important;
        }       
    </style>

    <style>
        .formmainheading {
            font-size: 12px;
            padding: 6px 10px;
            border-radius: 40px;
            margin: 0px 12px;
            display: inline-block;
        }
    </style>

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
        
        .card table tr td:first-child,.card table tr td:last-child {
            text-align: center;
        }
        .card table thead{
            color: #fff;
            background: #003f6f;
        }
         body {
            min-height:100vh;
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
        .table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }
        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }
    </style>
    <style>
        .para{word-break:break-all}
        .form-control {
            background-color: transparent;
        }
        header .menu-wrap{background-image: linear-gradient(90deg , rgba(0 , 63 , 111) 36% ,rgba(75, 209, 80)) 100%);}
        
        .solutions-list > li > h4 {
            color: #fff;
        }
        @media (min-width: 768px) {
            .logo
                {
                    min-height:50px;
                }
            
            
        }
        @media (min-width: 769px) {
            .logo
                {
                    min-height:115px;
                }
        }
        @media(max-width:480px){
            .left-img{width:50% !important}
            .right-img{width:50% !important}
        }
        p {
            text-align:justify;
            text-justify:inter-word;
        }
         @media screen and (max-width:968px) {
            .menu-wrap{
               
                padding:23px !important;
                margin-top:0px !important;
            }
                nav .list-unstyled{
                    z-index:1111;
                }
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
</head>

<body>
    <form id="form1" runat="server">

        <div>

            <main>
                <script src="/APRR_PAPOLAVARAM/assets/js/header.js"></script>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:UpdatePanel ID="up1" runat="server" class="container">
                    <ContentTemplate>
                        <section <%--style="background: url('../assets/images/login_bg.jpg')"--%>>
                            <div class="">
                                <div class="d-flex justify-content-evenly registrationform">

                                    <div>

                                        <div class="mt-2">

                                            <h6 class="formmainheading">New Registration <i class="fa fa-user-plus"></i></h6>
                                            <div class="row" style="margin: 0;">

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Project Category <span style="color: red">*</span> :</label>   
                                                    <asp:DropDownList ID="ddlprojectc" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                        
                                                        <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Irrigation Projects"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="Non-Irrigation Projects"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                                <div class="col-xs-12 col-sm-4" runat="server" id="divsbuc" style="display: none;">
                                                    <label class="formlabel">Sub Category <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddlsubc" runat="server" CssClass="form-control" Style="font-size: 15px">

                                                        <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                                        <asp:ListItem Value="1" Text="State Infrastrecture Project"></asp:ListItem>
                                                        <asp:ListItem Value="2" Text="National Highways"></asp:ListItem>
                                                        <asp:ListItem Value="3" Text="Railways"></asp:ListItem>
                                                        <asp:ListItem Value="4" Text="Industries"></asp:ListItem>
                                                        <asp:ListItem Value="5" Text="Energy Projects"></asp:ListItem>
                                                        <asp:ListItem Value="6" Text="SEZ"></asp:ListItem>
                                                        <asp:ListItem Value="7" Text="Others"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Name of  the Agency / Department <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtAgentname" runat="server" CssClass="form-control" MaxLength="75"
                                                        Autocomplete="off" onkeypress="validateAlphabets()" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Name of the Project <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtprojectName" runat="server" CssClass="form-control" MaxLength="75"
                                                        Autocomplete="off" onkeypress="validateAlphabets()" onkeyup="return AllowSpace(this.id)">
                                                    </asp:TextBox>
                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Department Type <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddlDept" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                        <%-- OnSelectedIndexChanged="ddlDept_SelectedIndexChanged" AutoPostBack="true"
                                                          <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>--%>
                                                    </asp:DropDownList>

                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Department Category <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddlDeptCat" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                        <%-- <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <asp:TextBox ID="txtDeptCategory" runat="server" CssClass="form-control" MaxLength="25"
                                                        Autocomplete="off" onkeypress="validateAlphabetsforName()"
                                                        onkeyup="return AllowSpace(this.id)"
                                                        Style="display: none;"></asp:TextBox>
                                                    <asp:HiddenField ID="hdnDept" runat="server" />
                                                    <asp:HiddenField ID="hdnDeptCategory" runat="server" />
                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Name of the Authorized Person <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="25"
                                                        Autocomplete="off" onkeypress="validateAlphabetsforName()" onkeyup="return AllowSpace(this.id)">

                                                    </asp:TextBox>
                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Designation <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtDesig" runat="server" CssClass="form-control" MaxLength="25"
                                                        Autocomplete="off" onkeypress="validateAlphabets()" onkeyup="return AllowSpace(this.id)">
                                                    </asp:TextBox>
                                                </div>
                                            
                                            <%--<div class="row" style="margin: 0;">--%>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Email-ID <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtemail" runat="server" CssClass="form-control" MaxLength="50"
                                                        Autocomplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>



                                                <div class="col-xs-12 col-sm-4" style="position: relative;">
                                                    <label class="formlabel">Confirm Email-ID <span style="color: red">*</span>:</label>

                                                    <span style="position: absolute; right: 35px;bottom: 30px;"><i id="eclose" class="fa fa-close pull-right1" style="color: red; display: none;"></i>
                                                        <i id="eopen" class="fa fa-check pull-right1" style="color: green; display: none;"></i>
                                                    </span>

                                                    <asp:TextBox ID="txtConemail" runat="server" CssClass="form-control" MaxLength="50"
                                                        class="pull-right" Autocomplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>
                                                <%--<div class="col-xs-12 col-sm-4"></div>--%>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Mobile Number <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtmobile" runat="server" CssClass="form-control" MaxLength="10"
                                                        onkeypress="onlyNum()" AutoComplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>
                                                <div class="col-xs-12 col-sm-4" style="position: relative;">
                                                    <%--onkeypress="return onlyNum()" class="formlabel" pull-right1  onblur="return ConfirmNum();"--%>
                                                    <label class="formlabel">
                                                        Confirm Mobile Number <span style="color: red;">*</span>:  
                                                    </label>
                                                    <span style="position: absolute; right: 35px;bottom: 30px;"><i id="fclose" class="fa fa-close pull-right1" style="color: red; display: none;"></i>
                                                        <i id="fopen" class="fa fa-check pull-right1" style="color: green; display: none;"></i>

                                                    </span>
                                                    <asp:TextBox ID="txtconmobile" class="pull-right" runat="server" CssClass="form-control" MaxLength="10"
                                                        onkeypress="return onlyNum()"
                                                        AutoComplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                    <%-- <i class="fa fa-close" style="color:red;  padding-left:565px;" ></i>--%>
                                                </div>
                                            <%--</div>--%>
                                                </div>

                                            <h6 class="formmainheading">Address</h6>
                                            <div class="row" style="margin: 0;">
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">D.No / Street / Land mark <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtstreet" runat="server" CssClass="form-control" MaxLength="30"
                                                        Autocomplete="off" onkeypress="return Valtxtfirstchar_alphanumericots(event,this);" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">District <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                        <%--  OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" AutoPostBack="true"--%>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Mandal <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddlmandal" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                        <%--   OnSelectedIndexChanged="ddlmandal_SelectedIndexChanged" AutoPostBack="true"--%>
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="hdnDistrict" runat="server" />
                                                    <asp:HiddenField ID="hdnmandal" runat="server" />
                                                    <asp:HiddenField ID="hdnvillage" runat="server" />
                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Village / Town <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddlvillage" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                    </asp:DropDownList>

                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">State <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtstate" runat="server" CssClass="form-control" MaxLength="20"
                                                        onkeypress="validateAlphabets()" Text="Andhra pradesh" Enabled="false"
                                                        Autocomplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Pincode <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtpincode" runat="server" CssClass="form-control" MaxLength="6"
                                                        onkeypress="onlyNum()" AutoComplete="off" onkeyup="return Allowzero(this.id)"></asp:TextBox>
                                                </div>
                                            </div>

                                            <h6 class="formmainheading">Enter The Details Of Secretary To The Government</h6>
                                            <div class="row" style="margin: 0;">
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Name Of The Secretary<span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtsecname" runat="server" CssClass="form-control" MaxLength="30"
                                                        Autocomplete="off" onkeypress="return Valtxtfirstchar_alphanumericots(event,this);" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Designation <span style="color: red">*</span> :</label>
                                                     <asp:TextBox ID="txtsecdes" runat="server" CssClass="form-control" MaxLength="25"
                                                        Autocomplete="off" onkeypress="validateAlphabets()" onkeyup="return AllowSpace(this.id)">
                                                    </asp:TextBox>
                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Department <span style="color: red">*</span> :</label>
                                                    <asp:DropDownList ID="ddldepartment" runat="server" CssClass="form-control" Style="font-size: 15px">
                                                    </asp:DropDownList>

                                                </div>

                                                <div class="col-xs-12 col-sm-4">
                                                    <label class="formlabel">Email-ID <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtsecemail" runat="server" CssClass="form-control" MaxLength="50"
                                                        Autocomplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                    
                                                </div>
                                                <div class="col-xs-12 col-sm-4" style="position: relative;">
                                                   <label class="formlabel">Confirm Email-ID <span style="color: red">*</span>:</label>

                                                    <span style="position: absolute; right: 35px;bottom: 30px;"><i id="eeclose" class="fa fa-close pull-right1" style="color: red; display: none;"></i>
                                                        <i id="eeopen" class="fa fa-check pull-right1" style="color: green; display: none;"></i>
                                                    </span>  

                                                    <asp:TextBox ID="txtsecconemail" runat="server" CssClass="form-control" MaxLength="50"
                                                        class="pull-right" Autocomplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                   

                                                </div>
                                                <div class="col-xs-12 col-sm-4">
                                                     <label class="formlabel">Mobile Number <span style="color: red">*</span> :</label>
                                                    <asp:TextBox ID="txtsecmobile" runat="server" CssClass="form-control" MaxLength="10"
                                                        onkeypress="onlyNum()" AutoComplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                   
                                                </div>  
                                                <div class="col-xs-12 col-sm-4" style="position: relative;">
                                                    <label class="formlabel">
                                                        Confirm Mobile Number <span style="color: red;">*</span>:  
                                                    </label>
                                                    <span style="position: absolute; right: 35px;bottom: 30px;"><i id="ffclose" class="fa fa-close pull-right1" style="color: red; display: none;"></i>
                                                        <i id="ffopen" class="fa fa-check pull-right1" style="color: green; display: none;"></i>

                                                    </span>
                                                    <asp:TextBox ID="txtsecconmobile" class="pull-right" runat="server" CssClass="form-control" MaxLength="10"
                                                        onkeypress="return onlyNum()"
                                                        AutoComplete="off" onkeyup="return AllowSpace(this.id)"></asp:TextBox>
                                                   
                                                </div>
                                            </div>

                                        </div>
                                        <div class="row m-0">
                                        <div class="col-xs-12 col-sm-4">
                                            <label class="formlabel">Brief Note of the Project <span style="color: red">*</span> :</label>
                                            <asp:FileUpload ID="fileproject" CssClass="form-control" runat="server" />
                                        </div>

                                        <div class="col-sm-12 mt-4 mb-4">
                                            <asp:CheckBox ID="checknote" runat="server" Text="&nbsp;&nbsp; This is to certify that the information furnished 
                                                is true and correct to the best of my knowledge and belief." />
                                        </div>
                                        <div class="col-xs-4">
                                            <%-- Successfully--%>
                                            <asp:Label ID="lblmsg" CssClass="bolder" runat="server" ForeColor="green"></asp:Label>
                                        </div>
                                        
                                        <div class="col-xs-12 col-sm-4">
                                            <label class="formlabel">Enter OTP, Sent through SMS <span style="color: red">*</span> :</label>
                                            <asp:TextBox ID="txtotp" CssClass="form-control" runat="server" MaxLength="6"
                                                onkeypress="onlyNum()" AutoComplete="off" CssStyle="margin-bottom: 0px;" />
                                            <span id="lbldemo" style="color: red; font-weight: bold"></span>
                                            <label id="lblmax" style="color: red; font-weight: bold"></label>
                                        </div>
                                            
                                        <%--onkeyup="return Allowzero(this.id)"--%>
                                        <div class="col-xs-12 col-sm-4 mt-4">

                                            <%--   <asp:Button ID="btnotp" runat="server" class="btn btn-primary"
                                                      Text="Send OTP"  OnClientClick="return validatedata();" />--%>
                                            <input type="button" id="btnSend" class="btn btn-primary" value="Send OTP" onclick="SendOTP();" />
                                            <input type="button" id="btnResend" class="btn btn-primary" value="Re-Send OTP" />


                                            <%--  hidden="hidden" onclick="OnResend(this);" <br />
                                                    <asp:Label ID="lblotp" CssClass="bolder" runat="server" 
                                                        ForeColor="green"></asp:Label>--%>
                                        </div>
                                        <div class="col-xs-12 col-sm-4 mt-4">
                                                    <div class="float-end">
                                                        <asp:Button ID="btnsubmit" runat="server" CssClass="btn btn-primary" Text="Submit"
                                                             OnClick="btnsubmit_Click" OnClientClick="return validatedata();"></asp:Button>
                                                        

                                                        <asp:Button ID="btnclear" runat="server" CssClass="btn btn-danger" Text="Clear"
                                                            OnClick="btnclear_Click"></asp:Button>
                                                        <asp:HiddenField ID="hdnotp" runat="server" />
                                                        <%--<button class="btn btn-danger">Clear   OnClientClick="return Resend();" </button>--%>
                                                    </div>
                                            </div>
                                        </div>
                                        <div style="padding-bottom: 10px;">
                                            <div class="col-xs-12 col-sm-5">
                                                <asp:Label ID="lblRegID" CssClass="bolder" runat="server"
                                                    ForeColor="green"></asp:Label>
                                            </div>
                                            
                                        </div>

                                    </div>

                                </div>
                            </div>
                            <%-- </div>--%>
                            </div>

                        </section>
                    </ContentTemplate>
                    <Triggers>

                        <asp:PostBackTrigger ControlID="ddlDept" />
                        <asp:PostBackTrigger ControlID="ddlDistrict" />
                        <asp:PostBackTrigger ControlID="ddlmandal" />
                        <%--<asp:PostBackTrigger ControlID="btnotp" />--%>
                        <%--<asp:AsyncPostBackTrigger  ControlID="btnotp" eventname="click"/>--%>
                        <asp:PostBackTrigger ControlID="btnsubmit" />


                    </Triggers>
                </asp:UpdatePanel>
                <script src="/APRR_PAPOLAVARAM/assets/js/footer.js"></script>

                <%-- <script src="../assets/js/jquery.min.js"></script>
                <script src="../assets/assets/libs/jquery/jquery.min.js"></script>--%>
            </main>



        </div>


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
    <script src="/APRR_PAPOLAVARAM/assets/js/particle-int.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/js/custom-scripts.js"></script>
    <%--<script src="/APRR_PAPOLAVARAM/assets/js/main.js"></script>--%>
</body>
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

    <script>
        $(function () {


            $('#ddlprojectc').change(function () {
                var projectcategory = $('#ddlprojectc').val();
                // $('#txtDeptCategory').css("display", "none");
                if (projectcategory == "2") {

                    //$('#txtDeptCategory').css("display", "block");
                    $('#divsbuc').css("display", "block");
                }

                else {
                    //$('#txtDeptCategory').val("");
                    //$('#txtDeptCategory').css("display", "none");
                    $('#divsbuc').css("display", "none");
                  


                }


            });
        })
    </script>
<%-- Districts  Confirm Mobile & Email ddlDept--%>
<script type="text/javascript">
    $(function () {


        $('#ddlDept').change(function () {
            var DepartmentType = $('#ddlDept').val();
            // $('#txtDeptCategory').css("display", "none");
            if (DepartmentType == "4") {

                $('#txtDeptCategory').css("display", "block");
                $('#ddlDeptCat').css("display", "none");
            }

            else {
                $('#txtDeptCategory').val("");
                $('#txtDeptCategory').css("display", "none");
                $('#ddlDeptCat').css("display", "block");


            }


        });


        $("#ddlDept").on("change", function () {
            if ($(this).val() !== "0") {
                var DepartmentId = $(this).val();
                var post_data = JSON.stringify({ "DepartmentId": $("#ddlDept option:selected").val() });
                $.ajax({
                    type: "POST",
                    url: "User_Registration.aspx/GetDeptCategory",
                    dataType: "json",
                    data: post_data,
                    contentType: "application/json",
                    success: function (res) {
                        $("#ddlDeptCat").empty();
                        $("#ddlDeptCat").append($("<option value='0'>--Select--</option>"));
                        $("#hdnDept").val(DepartmentId);

                        $.each(res.d, function () {

                            //row.find("[id*=ContentPlaceHolder1_grd1_ddlVolunteer]").empty();
                            $("#ddlDeptCat").append($("<option></option>").val(this['Value']).html(this['Text']));
                        })
                    }
                });

            }
            else {

                $("#ddlDeptCat").empty();
                $("#ddlDeptCat").append($("<option value='0'>--Select--</option>"));
            }

        });


        $("#ddlDeptCat").on("change", function () {

            if ($(this).val() !== "0") {
                var vid = $(this).val();

                $("#hdnDeptCategory").val(vid);

            }
            else {

            }

        });

        $("#ddlDistrict").on("change", function () {

            if ($(this).val() !== "0") {
                var did = $(this).val();
                var post_data = JSON.stringify({ "did": $("#ddlDistrict option:selected").val() });
                $.ajax({
                    type: "POST",
                    url: "User_Registration.aspx/GetMandals",
                    dataType: "json",
                    data: post_data,
                    contentType: "application/json",
                    success: function (res) {
                        $("#ddlmandal").empty();
                        $("#ddlmandal").append($("<option value='0'>--Select--</option>"));

                        $("#hdnDistrict").val(did);

                        $.each(res.d, function () {

                            //row.find("[id*=ContentPlaceHolder1_grd1_ddlVolunteer]").empty();
                            $("#ddlmandal").append($("<option></option>").val(this['Value']).html(this['Text']));
                        })
                    }
                });

            }
            else {
                $("#ddlvillage").empty();
                $("#ddlvillage").append($("<option value='0'>--Select--</option>"));
                $("#ddlmandal").empty();
                $("#ddlmandal").append($("<option value='0'>--Select--</option>"));
            }

        });

        $("#ddlmandal").on("change", function () {

            if ($(this).val() !== "0") {
                var mid = $(this).val();
                var post_data = JSON.stringify({ "did": $("#ddlDistrict option:selected").val(), "mid": $("#ddlmandal option:selected").val() });
                console.log(post_data);
                $.ajax({
                    type: "POST",
                    url: "User_Registration.aspx/GetVillage",
                    dataType: "json",
                    data: post_data,
                    contentType: "application/json",
                    success: function (res) {
                        $("#ddlvillage").empty();
                        $("#ddlvillage").append($("<option value='0'>--Select--</option>"));
                        console.log(res.d);
                        $("#hdnmandal").val(mid);
                        $.each(res.d, function (data, value) {
                            //row.find("[id*=ContentPlaceHolder1_grd1_ddlVolunteer]").empty();
                            $("#ddlvillage").append($("<option></option>").val(this['Value']).html(this['Text']));
                        })
                    }
                });

            }
            else {
                $("#ddlvillage").empty();
                $("#ddlvillage").append($("<option value='0'>--Select--</option>"));
            }

        });

        $("#ddlvillage").on("change", function () {

            if ($(this).val() !== "0") {
                var vid = $(this).val();

                $("#hdnvillage").val(vid);

            }
            else {

            }

        });

        $("#txtconmobile").on('input', function () {
            var Mobile = $("#txtmobile").val();
            var Conmobile = $("#txtconmobile").val();
            $('#fclose').css("display", "block");
            if (Mobile == Conmobile) {
                $('#fopen').css("display", "block");
                $('#fclose').css("display", "none");
            }
            else {
                $('#fopen').css("display", "none");
                $('#fclose').css("display", "block");
            }

        });

        $("#txtConemail").on('input', function () {
            var email = $("#txtemail").val();
            var Conemail = $("#txtConemail").val();
            $('#eclose').css("display", "block");
            if (email == Conemail) {
                $('#eopen').css("display", "block");
                $('#eclose').css("display", "none");
            }
            else {
                $('#eopen').css("display", "none");
                $('#eclose').css("display", "block");
            }

        });


        $("#txtsecconmobile").on('input', function () {
            var secMobile = $("#txtsecmobile").val();
            var secConmobile = $("#txtsecconmobile").val();
            $('#ffclose').css("display", "block");
            if (secMobile == secConmobile) {
                $('#ffopen').css("display", "block");
                $('#ffclose').css("display", "none");
            }
            else {
                $('#ffopen').css("display", "none");
                $('#ffclose').css("display", "block");
            }

        });

        $("#txtsecconemail").on('input', function () {
            var secemail = $("#txtsecemail").val();
            var secConemail = $("#txtsecconemail").val();
            $('#eeclose').css("display", "block");
            if (secemail == secConemail) {
                $('#eeopen').css("display", "block");
                $('#eeclose').css("display", "none");
            }
            else {
                $('#eeopen').css("display", "none");
                $('#eeclose').css("display", "block");
            }

        });





    });
</script>
  

    <script>
        ddlprojectc
</script>


<%--  validations--%>
<script type="text/javascript">
    var btnsendotp = $("#btnSend");
    var btnResendotp = $("#btnResend");
    $(document).ready(function () {
        btnResendotp.hide();
    });


    function SetTimer() {

        var timeLeft = 60;
        var elem = document.getElementById('lbldemo');
        var timerId = setInterval(countdown, 1000);

        function countdown() {
            if (timeLeft == -1) {
                clearTimeout(timerId);
                $("#lbldemo").hide();
                // EnableResendOTPButton();
                //$("#btnResend").removeAttr("disabled", false);
            }
            else {
                elem.innerHTML = timeLeft + ' seconds remaining for Resend OTP';
                timeLeft--;

            }

        }

    }

    function ResendSetTimer() {
        var timeLeft = 60;
        var elem = document.getElementById('lbldemo');
        var timerId = setInterval(countdown, 1000);

        function countdown() {
            if (timeLeft == -1) {
                clearTimeout(timerId);
                $("#lbldemo").hide();

            }
            else {
                elem.innerHTML = timeLeft + ' seconds remaining for Resend OTP';
                timeLeft--;

            }

        }

    }

    //var global = 0;
    //function OnResend() {
    //    //  ResendSetTimer();
    //    SendOTP();
    //    var obj;  // = obj.id
    //    if (obj == "btnResend") {
    //        global++;
    //        if (global >= 2) {
    //            $("#lbldemo").show();
    //            $("#btnResend").attr("disabled", true);
    //            //$("#Resendlbldemo").hide();
    //            return false;
    //        }
    //    }

    //}


    $(function () {
        var count = 0;
        // setInterval(function () { output.html(count) }, 1);

        $("#btnResend").on('click', function OnResend() {
            // debugger;
            count += 1
            // var global;
            // OnResend(this);
            if (count < 3) {
                $("#lbldemo").show();
                SendOTP();
            }
            else {
                btnResendotp.attr('disabled', 'disabled');

                $("#lblmax").text("Maximum Attempts Reached.");

            }

            //global++;
            ////  ResendSetTimer();
            //do {
            //    // var  global = 0;
            //    // btnResendotp.attr('disabled', 'disabled');
            //    $("#lbldemo").show();
            //    SendOTP();
            //    // btnResendotp.attr('disabled','disabled');
            //}
            //while (global > 2) {
            //    btnResendotp.attr('disabled', 'disabled');

            //}



            // var obj = obj.id;
            //  if (obj == "btnResend") {


            // if (global >= 2) {
            // SendOTP();
            // $("#lbldemo").show();
            //  $("#btnResend").attr("disabled", true);
            //$("#Resendlbldemo").hide();
            //return false;
            // }
            //  else {
            // SendOTP();
            //  }

            // }
        });

    });


    function SendOTP() {

        var btnsendotp = $("#btnSend");
        var btnResendotp = $("#btnResend");



        if (document.getElementById('<%= txtAgentname.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Agency / Department', 'error');
            document.getElementById('<%= txtAgentname.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtprojectName.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Project', 'error');
            document.getElementById('<%= txtprojectName.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= ddlDept.ClientID %>').value == "0") {
            Message('Error', 'Please Select Department Type', 'error');
            document.getElementById('<%= ddlDept.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= ddlDept.ClientID %>').value == "4") {
            if (document.getElementById('<%= txtDeptCategory.ClientID %>').value == "") {
                Message('Error', 'Please Enter Department Category', 'error');
                document.getElementById('<%= txtDeptCategory.ClientID %>').focus();
                return false;
            }
        }
        else {
            if (document.getElementById('<%= ddlDeptCat.ClientID %>').value == "0") {
                Message('Error', 'Please Select Department Category', 'error');
                document.getElementById('<%= ddlDeptCat.ClientID %>').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtName.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Authorized Person', 'error');
            document.getElementById('<%= txtName.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtDesig.ClientID %>').value == "") {
            Message('Error', 'Please Enter Designation', 'error');
            document.getElementById('<%= txtDesig.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtemail.ClientID %>').value == "") {
            Message('Error', 'Please Enter E-mail ID', 'error');
            document.getElementById('<%= txtemail.ClientID %>').focus();
            return false;
        }
        var email = document.getElementById('<%= txtemail.ClientID %>');
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;

        if (email.value != "" && !filter.test(email.value)) {
            Message('Error', 'Please Enter Valid E-mail ID', 'error');
            document.getElementById('<%= txtemail.ClientID %>').value = "";
            email.focus();
            return false;
        }

        if (document.getElementById('<%= txtConemail.ClientID %>').value == "") {
            Message('Error', 'Please Enter confirm E-mail ID', 'error');
            document.getElementById('<%= txtConemail.ClientID %>').focus();
            return false;
        }
        var Confirmemail = document.getElementById('<%= txtConemail.ClientID %>');
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        if (Confirmemail.value != "" && !filter.test(email.value)) {
            Message('Error', 'Please Enter valid confirm E-mail ID', 'error');
            document.getElementById('<%= txtConemail.ClientID %>').value = "";
            email.focus();
            return false;
        }
        if (document.getElementById('<%= txtemail.ClientID %>').value != document.getElementById('<%= txtConemail.ClientID %>').value) {
            Message('Error', 'E-mail not matched', 'error');
            document.getElementById('<%= txtConemail.ClientID %>').value = "";
            document.getElementById('<%= txtconmobile.ClientID %>').focus();
            return false;
        }
        // debugger;
        if (document.getElementById('<%= txtmobile.ClientID %>').value == "") {
            Message('Error', 'Please Enter mobile number', 'error');
            document.getElementById('<%= txtmobile.ClientID %>').focus();
            return false;
        }
        var cMobile = document.getElementById('txtmobile').value;
        if (document.getElementById('txtmobile').value != "") {
            if (document.getElementById('txtmobile').value.length < 10) {
                Message('Error', 'Mobile Number contains atleast 10 digits', 'error');
                document.getElementById('txtmobile').focus();
                return false;
            }
            if (!(cMobile.charAt(0) == "9" || cMobile.charAt(0) == "8" || cMobile.charAt(0) == "7" || cMobile.charAt(0) == "6")) {

                Message('Error', 'Mobile Number Starts with 6 or 7 or 8 or 9 only', 'error');

                document.getElementById('txtmobile').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtstreet.ClientID %>').value == "") {
            Message('Error', 'Please Enter D.No/Street/Land mark', 'error');
            document.getElementById('<%= txtstreet.ClientID %>').focus();
            return false;
        }


        if (document.getElementById('<%= ddlDistrict.ClientID %>').value == "0") {
            Message('Error', 'Please Select District', 'error');
            document.getElementById('<%= ddlDistrict.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtconmobile.ClientID %>').value == "") {
            Message('Error', 'Please Enter confirm mobile number', 'error');
            document.getElementById('<%= txtconmobile.ClientID %>').focus();
            return false;
        }
        var cMobile = document.getElementById('txtconmobile').value;
        if (document.getElementById('txtconmobile').value != "") {
            if (document.getElementById('txtconmobile').value.length < 10) {
                Message('Error', 'Mobile Number contains atleast 10 digits', 'error');
                document.getElementById('txtconmobile').focus();
                return false;
            }
            if (!(cMobile.charAt(0) == "9" || cMobile.charAt(0) == "8" || cMobile.charAt(0) == "7" || cMobile.charAt(0) == "6")) {
                Message('Error', 'Mobile Number Starts with 6 or 7 or 8 or 9 only', 'error');
                document.getElementById('txtconmobile').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtmobile.ClientID %>').value != document.getElementById('<%= txtconmobile.ClientID %>').value) {
            Message('Error', 'mobile number not matched', 'error');
            document.getElementById('<%= txtconmobile.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= ddlmandal.ClientID %>').value == "0") {
            Message('Error', 'Please Select Mandal', 'error');
            document.getElementById('<%= ddlmandal.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= ddlvillage.ClientID %>').value == "0") {
            Message('Error', 'Please Select Village/Town', 'error');
            document.getElementById('<%= ddlvillage.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtstate.ClientID %>').value == "") {
            Message('Error', 'Please Enter State name', 'error');
            document.getElementById('<%= txtstate.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtpincode.ClientID %>').value == "") {
            Message('Error', 'Please Enter Pincode', 'error');
            document.getElementById('<%= txtpincode.ClientID %>').focus();
            return false;
        }

            <%-- FileUpload Validation--%>
        var x = document.getElementById('<%=fileproject.ClientID %>').value;
        if (x == '') {
            Message('Error', 'Please Upload Brief Note of the Project ', 'error');
            document.getElementById('<%=fileproject.ClientID %>').focus();
            return false;
        }
        var ar_name = x.split('.');

        if (ar_name != null) {
            if (ar_name.length == "2") {
                if (ar_name[ar_name.length - 1].toLowerCase() != "pdf") {
                    Message('Error', 'Please upload file only in pdf format', 'error');

                    document.getElementById('<%=fileproject.ClientID %>').value = "";
                    return false;
                }
            }
            else {
                Message('Error', 'Invalid File Name', 'error');
                document.getElementById('<%=fileproject.ClientID %>').value = "";
                document.getElementById('<%=fileproject.ClientID %>').focus();
                return false;
            }
        }

        var isChecked = $("#checknote").is(":checked");
        if (isChecked == false) {
            Message('Error', 'Please Check Confirmation', 'error');
            return false;
        }
        debugger;
        var post_data = JSON.stringify({ "email": document.getElementById('<%= txtemail.ClientID %>').value, "projectName": document.getElementById('<%= txtprojectName.ClientID %>').value, "mobile": document.getElementById('<%= txtmobile.ClientID %>').value });
        console.log(post_data);
        debugger;
        $.ajax({

            type: "POST",
            url: "User_Registration.aspx/SendOTP",
            dataType: "json",
            data: post_data,
            contentType: "application/json",
            success: function (res) {

                if (res.d == "Fail") {
                    Message('Error', 'Failed to Send OTP Please Try After Sometime', 'error');
                    return false;
                }
                else {
                    SetTimer();
                    $("#hdnotp").val(res.d);
                    $("#lblmsg").text("OTP is sent to your Mobile Number & Email ID");
                    btnsendotp.hide();
                    btnResendotp.show();

                }

            }
        });
    }

    //$("#btnsend").on('click', function () {
    //    $("#btnsend").hide();
    //    $("#btnResend").show();
    //});

    function validatedata() {
        
        var projectCategory = $("#ddlprojectc").val();
        if (projectCategory == "0" || projectCategory == undefined || projectCategory == null)
        {
            Message('Error', 'Please Select Project Category', 'error');
            $("#ddlprojectc").val("");
            return false;
        }
        var projectsubCategory = $("#ddlsubc").val();
        if (projectCategory == "2")
        {
            if (projectsubCategory == "0" || projectsubCategory == undefined || projectsubCategory == null)
            {
                Message('Error', 'Please Select Project Sub Category', 'error');
                $("#ddlsubc").val("");
                return false;
            }
        }
        

        if (document.getElementById('<%= txtAgentname.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Agency / Department', 'error');
            document.getElementById('<%= txtAgentname.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtprojectName.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Project', 'error');
            document.getElementById('<%= txtprojectName.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlDept.ClientID %>').value == "0") {
            Message('Error', 'Please Select Department Type', 'error');
            document.getElementById('<%= ddlDept.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlDept.ClientID %>').value == "4") {
            if (document.getElementById('<%= txtDeptCategory.ClientID %>').value == "") {
                Message('Error', 'Please Enter Department Category', 'error');
                document.getElementById('<%= txtDeptCategory.ClientID %>').focus();
                return false;
            }
        }
        else {
            if (document.getElementById('<%= ddlDeptCat.ClientID %>').value == "0") {
                Message('Error', 'Please Select Department Category', 'error');
                document.getElementById('<%= ddlDeptCat.ClientID %>').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtName.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Authorized Person', 'error');
            document.getElementById('<%= txtName.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtDesig.ClientID %>').value == "") {
            Message('Error', 'Please Enter Designation', 'error');
            document.getElementById('<%= txtDesig.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtemail.ClientID %>').value == "") {
            Message('Error', 'Please Enter E-mail ID', 'error');
            document.getElementById('<%= txtemail.ClientID %>').focus();
                return false;
            }
            var email = document.getElementById('<%= txtemail.ClientID %>');
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;

        if (email.value != "" && !filter.test(email.value)) {
            Message('Error', 'Please Enter Valid E-mail ID', 'error');
            document.getElementById('<%= txtemail.ClientID %>').value = "";
                email.focus();
                return false;
            }

            if (document.getElementById('<%= txtConemail.ClientID %>').value == "") {
            Message('Error', 'Please Enter confirm E-mail ID', 'error');
            document.getElementById('<%= txtConemail.ClientID %>').focus();
                return false;
            }
            var Confirmemail = document.getElementById('<%= txtConemail.ClientID %>');
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        if (Confirmemail.value != "" && !filter.test(email.value)) {
            Message('Error', 'Please Enter valid confirm E-mail ID', 'error');
            document.getElementById('<%= txtConemail.ClientID %>').value = "";
                email.focus();
                return false;
            }
            if (document.getElementById('<%= txtemail.ClientID %>').value != document.getElementById('<%= txtConemail.ClientID %>').value) {
            Message('Error', 'E-mail not matched', 'error');
            document.getElementById('<%= txtConemail.ClientID %>').value = "";
                document.getElementById('<%= txtconmobile.ClientID %>').focus();
            return false;
        }
        debugger;

        if (document.getElementById('<%= txtmobile.ClientID %>').value == "") {
            Message('Error', 'Please Enter mobile number', 'error');
            document.getElementById('<%= txtmobile.ClientID %>').focus();
            return false;
        }
        var cMobile = document.getElementById('txtmobile').value;
        if (document.getElementById('txtmobile').value != "") {
            if (document.getElementById('txtmobile').value.length < 10) {
                Message('Error', 'Mobile Number contains atleast 10 digits', 'error');
                document.getElementById('<%= txtmobile.ClientID %>').value = "";
                document.getElementById('txtmobile').focus();
                return false;
            }
            if (!(cMobile.charAt(0) == "9" || cMobile.charAt(0) == "8" || cMobile.charAt(0) == "7" || cMobile.charAt(0) == "6")) {

                Message('Error', 'Mobile Number Starts with 6 or 7 or 8 or 9 only', 'error');
                document.getElementById('<%= txtmobile.ClientID %>').value = "";
                document.getElementById('txtmobile').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtconmobile.ClientID %>').value == "") {
            Message('Error', 'Please Enter confirm mobile number', 'error');
            document.getElementById('<%= txtconmobile.ClientID %>').focus();
                return false;
            }
            var cMobile = document.getElementById('txtconmobile').value;
            if (document.getElementById('txtconmobile').value != "") {
                if (document.getElementById('txtconmobile').value.length < 10) {
                    Message('Error', 'Mobile Number contains atleast 10 digits', 'error');
                    document.getElementById('<%= txtconmobile.ClientID %>').value = "";
                document.getElementById('txtconmobile').focus();
                return false;
            }
            if (!(cMobile.charAt(0) == "9" || cMobile.charAt(0) == "8" || cMobile.charAt(0) == "7" || cMobile.charAt(0) == "6")) {
                Message('Error', 'Mobile Number Starts with 6 or 7 or 8 or 9 only', 'error');
                document.getElementById('<%= txtconmobile.ClientID %>').value = "";
                document.getElementById('txtconmobile').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtmobile.ClientID %>').value != document.getElementById('<%= txtconmobile.ClientID %>').value) {
            Message('Error', 'mobile number not matched', 'error');
            document.getElementById('<%= txtconmobile.ClientID %>').value = "";
                document.getElementById('<%= txtconmobile.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= txtstreet.ClientID %>').value == "") {
            Message('Error', 'Please Enter D.No/Street/Land mark', 'error');
            document.getElementById('<%= txtstreet.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlDistrict.ClientID %>').value == "0") {
            Message('Error', 'Please Select District', 'error');
            document.getElementById('<%= ddlDistrict.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%= ddlmandal.ClientID %>').value == "0") {
            Message('Error', 'Please Select Mandal', 'error');
            document.getElementById('<%= ddlmandal.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlvillage.ClientID %>').value == "0") {
            Message('Error', 'Please Select Village/Town', 'error');
            document.getElementById('<%= ddlvillage.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtstate.ClientID %>').value == "") {
            Message('Error', 'Please Enter State name', 'error');
            document.getElementById('<%= txtstate.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= txtpincode.ClientID %>').value == "") {
            Message('Error', 'Please Enter Pincode', 'error');
            document.getElementById('<%= txtpincode.ClientID %>').focus();
                return false;
            }

        if (document.getElementById('<%= txtsecname.ClientID %>').value == "") {
            Message('Error', 'Please Enter Name of the Secretary', 'error');
            document.getElementById('<%= txtsecname.ClientID %>').focus();
                return false;
        }

        if (document.getElementById('<%= txtsecdes.ClientID %>').value == "") {
            Message('Error', 'Please Enter Designation', 'error');
            document.getElementById('<%= txtsecdes.ClientID %>').focus();
                return false;
        }
        
        var GovtDepartment = $("#ddldepartment").val();
        if (GovtDepartment == "0" || GovtDepartment == undefined || GovtDepartment == null) {
            Message('Error', 'Please Select Department', 'error');
            $("#ddldepartment").val("");
            return false;
        }


        if (document.getElementById('<%= txtsecemail.ClientID %>').value == "") {
            Message('Error', 'Please Enter E-mail ID', 'error');
            document.getElementById('<%= txtsecemail.ClientID %>').focus();
                return false;
            }
            var secemail = document.getElementById('<%= txtsecemail.ClientID %>');
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;

        if (secemail.value != "" && !filter.test(secemail.value)) {
            Message('Error', 'Please Enter Valid E-mail ID', 'error');
            document.getElementById('<%= txtsecemail.ClientID %>').value = "";
                email.focus();
                return false;
            }

            if (document.getElementById('<%= txtsecconemail.ClientID %>').value == "") {
            Message('Error', 'Please Enter confirm E-mail ID', 'error');
            document.getElementById('<%= txtsecconemail.ClientID %>').focus();
                return false;
            }
            var secConfirmemail = document.getElementById('<%= txtsecconemail.ClientID %>');
        var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
        if (secConfirmemail.value != "" && !filter.test(secemail.value)) {
            Message('Error', 'Please Enter valid confirm E-mail ID', 'error');
            document.getElementById('<%= txtsecconemail.ClientID %>').value = "";
                email.focus();
                return false;
            }
            if (document.getElementById('<%= txtsecemail.ClientID %>').value != document.getElementById('<%= txtsecconemail.ClientID %>').value) {
            Message('Error', 'E-mail not matched', 'error');
            document.getElementById('<%= txtsecconemail.ClientID %>').value = "";
                document.getElementById('<%= txtsecconemail.ClientID %>').focus();
            return false;
        }

        
        if (document.getElementById('<%= txtsecmobile.ClientID %>').value == "") {
            Message('Error', 'Please Enter mobile number', 'error');
            document.getElementById('<%= txtsecmobile.ClientID %>').focus();
            return false;
        }
        var secMobile = document.getElementById('txtsecmobile').value;
        if (document.getElementById('txtsecmobile').value != "") {
            if (document.getElementById('txtsecmobile').value.length < 10) {
                Message('Error', 'Mobile Number contains atleast 10 digits', 'error');
                document.getElementById('<%= txtsecmobile.ClientID %>').value = "";
                document.getElementById('txtsecmobile').focus();
                return false;
            }
            if (!(secMobile.charAt(0) == "9" || secMobile.charAt(0) == "8" || secMobile.charAt(0) == "7" || secMobile.charAt(0) == "6")) {

                Message('Error', 'Mobile Number Starts with 6 or 7 or 8 or 9 only', 'error');
                document.getElementById('<%= txtsecmobile.ClientID %>').value = "";
                document.getElementById('txtsecmobile').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtsecconmobile.ClientID %>').value == "") {
            Message('Error', 'Please Enter confirm mobile number', 'error');
            document.getElementById('<%= txtsecconmobile.ClientID %>').focus();
                return false;
            }
        var secMobile = document.getElementById('txtsecconmobile').value;
        if (document.getElementById('txtsecconmobile').value != "") {
            if (document.getElementById('txtsecconmobile').value.length < 10) {
                    Message('Error', 'Mobile Number contains atleast 10 digits', 'error');
                    document.getElementById('<%= txtsecconmobile.ClientID %>').value = "";
                document.getElementById('txtsecconmobile').focus();
                return false;
            }
            if (!(secMobile.charAt(0) == "9" || secMobile.charAt(0) == "8" || secMobile.charAt(0) == "7" || secMobile.charAt(0) == "6")) {
                Message('Error', 'Mobile Number Starts with 6 or 7 or 8 or 9 only', 'error');
                document.getElementById('<%= txtsecconmobile.ClientID %>').value = "";
                document.getElementById('txtsecconmobile').focus();
                return false;
            }
        }
        if (document.getElementById('<%= txtsecmobile.ClientID %>').value != document.getElementById('<%= txtsecconmobile.ClientID %>').value) {
            Message('Error', 'mobile number not matched', 'error');
            document.getElementById('<%= txtsecconmobile.ClientID %>').value = "";
                document.getElementById('<%= txtsecconmobile.ClientID %>').focus();
            return false;
        }


            <%-- FileUpload Validation--%>
        var x = document.getElementById('<%=fileproject.ClientID %>').value;
        if (x == '') {
            Message('Error', 'Please Upload Brief Note of the Project ', 'error');
            document.getElementById('<%=fileproject.ClientID %>').focus();
                return false;
            }
            var ar_name = x.split('.');

            if (ar_name != null) {
                if (ar_name.length == "2") {
                    if (ar_name[ar_name.length - 1].toLowerCase() != "pdf") {
                        Message('Error', 'Please upload file only in pdf format', 'error');

                        document.getElementById('<%=fileproject.ClientID %>').value = "";
                    return false;
                }
            }
            else {
                Message('Error', 'Invalid File Name', 'error');
                document.getElementById('<%=fileproject.ClientID %>').value = "";
                document.getElementById('<%=fileproject.ClientID %>').focus();
                return false;
            }
        }

        var isChecked = $("#checknote").is(":checked");
        if (isChecked == false) {
            Message('Error', 'Please Check Confirmation', 'error');
            return false;
        }
        if (document.getElementById('<%= txtotp.ClientID %>').value == "") {
            Message('Error', 'Please enter OTP', 'error');
            document.getElementById('<%= txtotp.ClientID %>').focus();
            return false;
        }
        if (document.getElementById('<%= hdnotp.ClientID %>').value !== document.getElementById('<%= txtotp.ClientID %>').value) {
            Message('Invalid OTP!', 'Please enter Valid OTP', 'error');
            document.getElementById('<%= txtotp.ClientID %>').focus();
                return false;
            }
        // ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode111", "alert('Excel Format Not matched');", true);

        }

        function ConfirmNum() {
            var MobileNum = $("#txtmobile").val();
            var CnfrmNum = $("#txtconmobile").val();
            if (MobileNum === CnfrmNum) {

            }
            else {
                alert("Please Enter Above Mobile Number Only");
                $("#txtconmobile").val("");
                return false;
            }

        }
        //timer for send otp button

        //function EnableResendOTPButton() {
        //    $("#btnResend").removeAttr("disabled", false);
        //    return false;
        //}




        function ConfirmEmail() {
            var Email = $("#txtemail").val();
            var CnfrmEmail = $("#txtConemail").val();
            if (Email === CnfrmEmail) {

            }
            else {
                alert("Please Enter Above Email Only");
                $("#txtConemail").val("");
                return false;
            }

        }

</script>

<script type="text/javascript">
    function Valtxtfirstchar_alphanumericots(evt, obj) {


        if (obj.value.length == 0) {
            evt = (evt) ? evt : event;
            var charCode = (evt.charCode) ? evt.charCode : ((evt.keyCode) ? evt.keyCode : ((evt.which) ? evt.which : 0));

            if (charCode == 32) {
                obj.value = obj.value.slice(0, -1);
                return false;
            }


            if (charCode == 46) {
                obj.value = obj.value.slice(0, -1);
                return false;
            }



            if ((charCode < 65 || charCode > 90) && (charCode < 97 || charCode > 122) && (charCode < 48 || charCode > 57)) {
                obj.value = obj.value.slice(0, -1);
                return false;
            }
        }
        else {




        }


    }
</script>


<script type="text/javascript">
    //  $("#btnclear").on('click', function () {
    //$("#btnclear").click(function () {
    //     var reset = $("#btnResend");
    //     reset.hide();
    //});

    function Resend() {
        var reset = $('#btnResend');
        reset.hide();
        // return false;
    }
</script>
 <style>
        
        
        .contacts {
            text-align: center;
            color: #fff;
            margin: 10px 0px;
            background: #003f6f;
        }
        
        .card table tr td:first-child,.card table tr td:last-child {
            text-align: center;
        }
        .card table thead{
            color: #fff;
            background: #003f6f;
        }
         body {
            min-height:100vh;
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
        .table-striped > tbody > tr:nth-of-type(odd) > * {
            background-color: #f5f5f5 !important;
        }
        .table-striped > tbody > tr:nth-of-type(even) > * {
            background-color: rgba(0,0, 0, 0.075) !important;
        }
    </style>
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
        section {
                margin-bottom: 45px;
            }
        @media (max-width: 768px) {
            section {
                margin-bottom: 35px;
            }
            .menu-item-has-children ul.list-unstyled.submenuvisible {
                display: block !important;
            }

            .menu-item-has-children ul {
                display: none !important;
            }
        }
    </style>
</html>
