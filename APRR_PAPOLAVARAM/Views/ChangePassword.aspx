<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true"
    CodeBehind="ChangePassword.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.ChangePassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <%--, shrink-to-fit=no--%>
    <meta name="description" content="" />
    <meta name="keywords" content="" />
    <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="assets/css/all.min.css" />
    <link rel="stylesheet" href="assets/css/animate.min.css" />
    <link rel="stylesheet" href="assets/css/style.css" />
    <link rel="stylesheet" href="assets/css/responsive.css" />
    <link rel="stylesheet" href="assets/css/color.css" />

    <script src="../assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/js/bootstrap.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/bootstrap.bundle.min.js"></script>

    <link href="../assets/assets/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" />
    <script src="../assets/assets/libs/spectrum-colorpicker2/sweetalert2.min.js"></script>
    <script src="../assets/assets/libs/spectrum-colorpicker2/SwalContent.js"></script>
    <link rel="stylesheet" href="assets/css/perfect-scrollbar.css" />

    
     <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="assets/js/header.js"></script>
    <script type="text/javascript">
        function SuccessMsg() {
            Message('Success', 'Password Changed Successfully', 'Success');
        }
    </script>
    <script type="text/javascript">

        function validatedata(e) {

            var OldPassword = document.getElementById('<%= txtCurrentPassword.ClientID %>').value;
            if (OldPassword == "" || OldPassword == null) {
                alert("Please Enter Old Password")
                //Message('Error', 'Please Enter Old Password', 'error');
                document.getElementById('<%= txtCurrentPassword.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var NewPassword = document.getElementById('<%= txtNewPassword.ClientID %>').value;
            if (NewPassword == "" || NewPassword == null) {
                alert("Please Enter New Password")
                document.getElementById('<%= txtNewPassword.ClientID %>').focus();
                e.preventDefault();
                return;
            }
            else if (NewPassword != "" && NewPassword.length < 6) {
                alert("Minimum 6 characters required in New Password")
                document.getElementById('<%= txtNewPassword.ClientID %>').focus();
                e.preventDefault();
                return;
            }
            else if (NewPassword != "" && OldPassword != "" && NewPassword == OldPassword) {
                alert("New Password & Old Password should not be equal")
                document.getElementById('<%= txtNewPassword.ClientID %>').focus();
                //new lines
                document.getElementById('<%=txtConfirmPassword.ClientID %>').value = "";
                document.getElementById('<%=txtNewPassword.ClientID %>').value = "";
                e.preventDefault();
                return;
            }

    var ConfirmPassword = document.getElementById('<%= txtConfirmPassword.ClientID %>').value;
            if (ConfirmPassword == "" || ConfirmPassword == null) {
                alert("Please Enter Confirm Password")
                document.getElementById('<%= txtConfirmPassword.ClientID %>').focus();
                e.preventDefault();
                return;
            }



            if (NewPassword != "" && ConfirmPassword != "" && NewPassword != ConfirmPassword) {
                alert("New Password does not match with Confirm Password")
                document.getElementById('<%= txtConfirmPassword.ClientID %>').focus();
                document.getElementById('<%=txtConfirmPassword.ClientID %>').value = "";
                document.getElementById('<%=txtNewPassword.ClientID %>').value = "";
                e.preventDefault();
                return;
            }

            var CaptchaCode = document.getElementById('<%= txtCaptchaCode.ClientID %>').value;
            if (CaptchaCode == "" || CaptchaCode == null) {
                alert("Please Enter Captcha Code")
                document.getElementById('<%= txtCaptchaCode.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

        }

    </script>
    <style>
        .form-control {
            margin-bottom: 20px;
        }

        .form-label {
            font-weight: 600;
            font-size: 14px;
        }
        .registrationform {
            margin-top: 10px !important;
        }
    </style>
    <style>
        .form-control {
            margin-bottom: 0px;
        }

        .erromsg {
            color: red;
            font-size: 12px;
            display: block;
        }

        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=40);
            opacity: 0.4;
        }

        .modalPopup {
            background-color: #FFFFFF;
            width: 300px;
            border: 3px solid #0DA9D0;
        }

            .modalPopup .header {
                background-color: #2FBDF1;
                height: 30px;
                color: White;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
            }

            .modalPopup .body {
                min-height: 50px;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
            }

            .modalPopup .footer {
                padding: 3px;
            }

            .modalPopup .yes, .modalPopup .no {
                height: 23px;
                color: White;
                line-height: 23px;
                text-align: center;
                font-weight: bold;
                cursor: pointer;
            }

            .modalPopup .yes {
                background-color: #2FBDF1;
                border: 1px solid #0DA9D0;
            }

            .modalPopup .no {
                background-color: #9F9F9F;
                border: 1px solid #5C5C5C;
            }

        .modal-open .modal {
            /*overflow-x: hidden;
            overflow-y: auto;*/
            background: #1514148a !important;
        }

        .modal.show .modal-dialog {
            /*-webkit-transform: translate(0, 0);
            transform: translate(0, 0);
            margin-top: 0px;*/
            /*height: 100vh;
            overflow: auto;*/
        }

        .modal-content {
            text-align: center;
            /*height: 100vh;*/
            /*overflow: auto;*/
        }

        .modal-dialog {
            /*margin-right: 2800px !important;
           
           padding-right:100px;*/
            width: 30%;
            position: fixed;
            top: 30%;
            left: 35%;
            /*margin: 0 auto !important;*/
        }
         @media screen and (max-width:968px) {
            .registrationform{
               
                min-height:345px;
            }
                
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
            <!-- design code -->
            <div class="container-fluid">
                <div class="bg-white p10 registrationform">
                    <div class="d-flex justify-content-center">
                                <%--<h1>Change Password</h1>--%>
                        <div class="col-xs-12 col-sm-6 col-md-3 col-lg-3">
                                    <div class="row">

                                        <div class="form-group">
                                            <div class="">
                                                <label class="form-label">Old Password : </label>


                                                <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="15" placeholder="Enter Old Password"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                            <div class="">
                                                <label class="form-label">New Password : </label>


                                                <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="15"
                                                    placeholder="Enter New password"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group">
                                            <div class="">
                                                <label class="form-label">Confirm Password : </label>


                                                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"
                                                    MaxLength="15" placeholder="Enter Confirm Password"></asp:TextBox>


                                            </div>
                                        </div>
                                    </div>
                             <div class="mb-3">

                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
                                                <%--<label for="username" class="form-label">Captcha :</label>--%>
                                                <div class="row" style="margin-top:10px">
                                                    <div class="col-5 col-xs-5 col-sm-5 col-md-5 col-lg-5">
                                                        <asp:Image ID="Image1" runat="server" src="CImage.aspx" TabIndex="3"
                                                            Style="padding: 0px; width: 100%; border-radius: 3.25rem !important; height: 45px !important;" />
                                                    </div>
                                                    <div class="col-2 col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                                        <%--<img src="../assets/images/refreshsymbol.png" />--%>
                                                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../assets/images/refreshsymbol.png" Style="width: 43px;border:none;outline: none;" />
                                                    </div>
                                                    <div class="col-5 col-xs-5 col-sm-5 col-md-5 col-lg-5">
                                                        <input type="text" class="form-control rounded-pill" id="txtcaptcha" runat="server" onkeypress="SetFocus();" autocomplete="off"
                                                            placeholder="Captcha" />
                                                    </div>


                                                </div>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                    </div>
                                    <!--<div class="row">
                                        <div class="col-md-12">

                                            <asp:UpdatePanel ID="up1" runat="server">
                                                <ContentTemplate>

                                                    <label for="username" class="form-label">Captcha :</label>
                                                    <div class="row">


                                                        <div class="col-md-3 col-lg-5">
                                                            <asp:Image ID="imgCaptcha" runat="server" src="PWDCimage.aspx" TabIndex="3"
                                                                Style="padding: 0px; width: 100%; border-radius: .25rem !important; height: 36px;" />

                                                        </div>
                                                        <div class="col-md-3 col-lg-2 text-center">
                                                            <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="~/Images/refreshsymbol.png" Style="width: 30px; margin-top: 6px;" />
                                                        </div>
                                                        <div class="col-md-3 col-lg-5">


                                                            <asp:TextBox ID="txtCaptchaCode" runat="server" CssClass="form-control" MaxLength="5"
                                                                placeholder="Enter Captcha"></asp:TextBox>
                                                            <ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                                                TargetControlID="txtCaptchaCode" ValidChars="0123456789">
                                                            </ajax:FilteredTextBoxExtender>
                                                        </div>


                                                    </div>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>

                                    </div>-->
                                    <div class="row">
                                        <div class="col-md-12">
                                            <label for="aaaaa" class="form-label" style="visibility: hidden;">sasdadssdfsdffgdfd</label>
                                            <asp:Button ID="btnUpdate" runat="server" class="btn btn-primary waves-effect waves-light"
                                                Text="Update" OnClientClick="return validatedata(event);" OnClick="btnUpdate_Click" style="float:right" />

                                        </div>
                                    </div>

                                <div class="col-sm-offset-2">

                                    <asp:Label ID="ErrorMessage" runat="server" Style="color: red;"></asp:Label>
                                </div>
                            </div>
                            </div>
               </div>
            </div>       
            <%-- design code end --%>
                
            <!-- Modal -->
            <div class="modal fade" id="exampleModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <%--<div class="modal-header">
                            <h5 class="modal-title" id="exampleModalLabel">Modal title</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>--%>
                        <div class="modal-body">
                            <span style="color: green">Password Changed Successfully</span>
                        </div>
                        <div class="modal-footer">
                            <%--<button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>--%>
                            <center> <a href="/APRRPACK/Views/Login.aspx"><button type="button" class="btn btn-primary">Ok</button></a></center>
                        </div>
                    </div>
                </div>
            </div>
            <%--<script src="/APRR_PAPOLAVARAM/assets/js/footer.js"></script>--%>

        <script type="text/javascript">



            function EncryptPassword1_CNF(ele, rno) {
                //debugger;
                var element = $("#" + ele + "");
                if (element.keyCode != 13) {
                    var pwdval = element.val();
                    if (pwdval != '') {
                        var pwd = $.trim(pwdval);
                        var enc_pwd = ($.md5(pwd));
                        element.val(enc_pwd);
                    }
                    return true;
                }
            }

            function EncryptPassword1_OPWD(ele, rno) {
                //debugger;
                var element = $("#" + ele + "");
                if (element.keyCode != 13) {
                    var pwdval = element.val();
                    if (pwdval != '') {
                        var pwd = $.trim(pwdval);
                        var enc_pwd = $.md5($.md5(pwd) + rno);
                        element.val(enc_pwd);
                    }
                    return true;
                }
            }

            function EncryptPassword1_Newpwd(ele, rno) {
                //debugger;
                var element = $("#" + ele + "");
                if (element.keyCode != 13) {
                    var pwdval = element.val();
                    if (pwdval != '') {
                        var pwd = $.trim(pwdval);
                        var enc_pwd = ($.md5(pwd));
                        $("#ContentPlaceHolder1_hdncnfpwd").val(enc_pwd);

                        // element.val(enc_pwd);
                    }
                    return true;
                }
            }

        </script>
    </section>
</asp:Content>


