<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePWD.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.ChangePWD" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no" />
    <meta name="description" content="" />
    <meta name="keywords" content="" />
     <link rel="icon" href="/APRRPACK/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link rel="stylesheet" href="/APRRPACK/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/animate.min.css" />

    <%-- <link rel="stylesheet" href="../assets/css/bootstrap.min.css" />--%>
    <link href="/APRRPACK/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
  
    <link rel="stylesheet" href="/APRRPACK/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/style.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/color.css" />
    <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />

    <script type="text/javascript">

        function validatedata(e) {

            var OldPassword = document.getElementById('<%= txtCurrentPassword.ClientID %>').value;
            if (OldPassword == "" || OldPassword == null) {
                alert("Please Enter Old Password")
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
        

        .form-label{
            font-weight:600;
            font-size:14px;
            margin-bottom:0px;
            margin-top:15px;
        }
        .pt input{margin:10px 0px}
        .pswd input{margin-bottom:0px !important}
        .registrationform h1{margin-bottom:0px}
    </style>


</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sm1" runat="server"></asp:ScriptManager>
        <div>

            <main>
               
               <script src="/APRRPACK/assets/js/header.js"></script>

                <section style="background: url('../assets/images/login_bg.jpg')">
                    <div class="container pswd">
                        <div class="d-flex justify-content-evenly registrationform">
                            <%--<div>
                                <img src="/APRRPACK/assets/images/login.jpg" class="img-fluid" />
                            </div>--%>
                            <div>
                                <div class="" style="width: 30%;margin: 0 auto;min-height:339px;padding-top:10px">
                                    <h1>Change Password</h1>

                                    <section>

                                        <div class="row">

                                            <div class="col-md-5">
                                                
                                                    <label class="form-label">Old Password : </label>
                                                </div>
                                            <div class="col-md-7 pt">
                                                    <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="15" placeholder="Enter Old Password"></asp:TextBox>
                                                </div>
                                            
                                            
                                                <div class="col-md-5">
                                                    <label class="form-label">New Password : </label>
                                                    </div>
                                            <div class="col-md-7 pt">

                                                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="15"
                                                        placeholder="Enter New password"></asp:TextBox>
                                                </div>
                                            

                                            <div class="col-md-5">
                                                
                                                    <label class="form-label">Confirm Password : </label>
                                                    </div>
                                            <div class="col-md-7 pt">
                                                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"
                                                        MaxLength="15" placeholder="Enter Confirm Password"></asp:TextBox>


                                                </div>
                                            
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12">

                                                <asp:UpdatePanel ID="up1" runat="server">
                                                    <ContentTemplate>

                                                        <label for="username" class="form-label">Captcha :</label>
                                                        <div class="row">


                                                            <div class="col-md-3 col-lg-5"> <%--PWDCimage.aspx--%>
                                                                <asp:Image ID="imgCaptcha" runat="server" src="CImage.aspx" TabIndex="3"
                                                                    Style="padding: 0px; width: 100%; border-radius: .25rem !important; height: 36px !important;" />

                                                            </div>
                                                            <div class="col-md-3 col-lg-2">
                                                                <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="~/Images/refreshsymbol.png" Style="width: 30px; margin-top: 6px;" />
                                                            </div>
                                                            <div class="col-md-3 col-lg-5">


                                                                <asp:TextBox ID="txtCaptchaCode" runat="server" CssClass="form-control" MaxLength="5"
                                                                    placeholder="Enter Captcha" ></asp:TextBox>
                                                                <ajax:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                                                    TargetControlID="txtCaptchaCode" ValidChars="0123456789">
                                                                </ajax:FilteredTextBoxExtender>
                                                            </div>

                                                            
                                                        </div>

                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <label for="aaaaa" class="form-label" style="visibility: hidden;"> sasdadssdfsdffgdfd</label>
                                                <asp:Button ID="btnUpdate" runat="server" class="btn btn-primary waves-effect waves-light"
                                                    Text="Update" OnClientClick="return validatedata(event);" OnClick="btnUpdate_Click" />
                                                                
                                            </div>
                                        </div>
                                    </section>

                                    <div class="col-sm-offset-2">

                                        <asp:Label ID="ErrorMessage" runat="server" Style="color: red;"></asp:Label>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </section>
                

                <script src="/APRRPACK/assets/js/footer.js"></script>
            </main>



            <script src="/APRRPACK/assets/js/md5.js"></script>

            <script>
                $(document).ready(function () {



                    $("#btnLogin").click(function () {



                        var txtusername = $("#txtusername");

                        if (txtusername.val() == "") {
                            alert("Please enter username");
                            txtusername.focus();
                            return false;
                        }

                        var txtpassword = $("#txtpassword");

                        if (txtpassword.val() == "") {
                            alert("Please enter password");
                            txtpassword.focus();
                            return false;
                        }

                        var txtcaptcha = $("#txtcaptcha");

                        if (txtcaptcha.val() == "") {
                            alert("Please enter Captcha");
                            txtcaptcha.focus();
                            return false;
                        }


                    });

                });


                function EncryptPassword(e) {
                    //debugger;
                    if (e.keyCode == 13) {
                        if (document.getElementById('txtpassword').value != '') {
                            var pwd = document.getElementById('txtpassword').value;
                            var enc_pwd = MD5(pwd);
                            document.getElementById('txtpassword').value = enc_pwd;
                        }
                        return true;
                    }
                }

                function EncryptPassword1(e) {
                    //debugger;
                    if (e.keyCode != 13) {
                        if (document.getElementById('txtpassword').value != '') {
                            var pwd = document.getElementById('txtpassword').value;
                            var enc_pwd = MD5(pwd);
                            document.getElementById('txtpassword').value = enc_pwd;
                        }
                        return true;
                    }
                }


            </script>





        </div>
    </form>
</body>
</html>
