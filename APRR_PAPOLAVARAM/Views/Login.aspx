<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Login" %>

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
    
    <link href="../assets/assets/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" />
    <script src="../assets/assets/libs/sweetalert2/sweetalert2.min.js"></script>
    <%--<link rel="stylesheet" href="/APRRPACK/assets/css/bootstrap.min.css" />--%>
    <link href="/APRRPACK/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />

    <link rel="stylesheet" href="/APRRPACK/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/style.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRRPACK/assets/css/color.css" />   
    <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />
    <%--<script src="/APRRPACK/assets/js/jquery.min.js"></script>--%>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
  
    
    <style>



        .form-control {
             margin-bottom: 0px;            
        }
        .bleft {
            border-top-left-radius: 50px;
            border-bottom-left-radius: 50px; 
        }
        .bright {
            border-top-right-radius: 50px;
            border-bottom-right-radius: 50px; 
        }
        input[type="text"],
        input[type="password"] {
            border: 1px solid #ced4da !important;            
        }
        #txtusername, #txtpassword {
            border-left: transparent !important;
        }
        .input-group-text {
            background: transparent !important;
        }
        .registrationform {
            margin: 0px !important;
            border: none;
            border-radius: 15px;
            box-shadow: 0px 0px 5px #4796b5 !important;
        }
        .menu-wrap nav{height:auto;}
        .form-control,
        #btnLogin {
            padding: 0.6rem !important;
        }
        .fa-2x {
        font-size: 1.4em !important;
        color: #0d6efd !important;
        }
        .registrationform::before {
            content: "";
            position: absolute;
            top: 10%;
            left: -6%;
            width: 112%;
            height: 80%;
            background: #f1f3ff;
            z-index: -1;
            border-radius: 15px;
        }

        .copyright {
            position: absolute !important;
            bottom: 0px !important;
            width: 100vh;
        }

        main {
            min-height: 100vh;
        }
        /*.login .registrationform{
            background:url(../assets/images/login-bg.jpg);
        }*/
        header {
            background: #fff !important;
            height: fit-content !important;
        }
        @media screen and (max-width:480px){
    .copyright{
        position:unset !important;
    }
}
        @media screen and (max-width:968px) {
            .headertoggle.visiblemenu{
               
                padding:5px;
            }
            .menu-wrap .container:first-child {
                padding: 0px !important;
            }
            .login {
                margin-top: 60px;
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
    <script>
       
        //divClearMessages
      /*  $(window).on("blur focus", function (e) {
            var prevType = $(this).data("prevType");


            if (prevType != e.type) {   //  script for Please Come Back
                switch (e.type) {
                    case "blur":
                        // Use this if you want to check something after user changes tab
                    case "focus":
                        $.ajax({
                            type: "POST",
                            url: "Login.aspx/CheckIfSessionIsNull", // Call here the Csharp method which checks the session and redirect user
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (retValue) {
                                debugger;
                                //alert("Success");
                                return false;
                                // Do something with the return value from.Net method
                            }
                        });
                        break;
                }
            }

            $(this).data("prevType", e.type);
        })*/
    
        function SetFocus() {
            //debugger;
            var CaptchaCode = document.getElementById('<%= txtcaptcha.ClientID %>').value;
            if (CaptchaCode != "" || CaptchaCode != null) {
                if (CaptchaCode.length == 4) {
                    setTimeout(function () {
                        $("#btnLogin").focus();
                    }, 100)

                }
            }
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sm1" runat="server"></asp:ScriptManager>
        <%--<div style="background: url('../assets/images/login-bg2.jpg'); background-repeat: no-repeat; background-size: cover; height: 100%;">--%>
        <div style="background: url('../assets/images/bg-5.png'); background-repeat: no-repeat; background-size: cover; height: 100%;background-position: center;">

            <main>
                <%--<script src="assets/js/header.js"></script>--%>

                <script src="/APRRPACK/assets/js/header.js"></script>
                <section style="margin-top: 50px;">
                    <div class="container login">
                        <div class="d-flex justify-content-center align-items-center">
                             <div class="col-md-8 " style="position: relative;display:none;">
                                 <h4 style="font-weight:bold;font-style:oblique;"> <b style="color:green">Note:</b>  For Technical related queries, Please contact the mobile number :
                                     9000780707 from 09:30 AM to 6:30PM. <br />
                                      Sunday is Holiday
                                 </h4>
                                 </div>
                            <%--<div>
                                <img src="/APRRPACK/assets/images/login.jpg" class="img-fluid" style="mix-blend-mode: darken;" />
                            </div>--%>
                            <div class="col-md-4 registrationform" style="position: relative;">
                                <div style=" position: relative;padding:50px 20px 20px 20px;"><!-- padding:70px 20px 35px 20px;-->
                                <%--<div style="padding: 20px;">--%>
                                    <div class="dept-prf">
                                        <img src="../assets/images/user-3d.png" style="padding: 9px !important; border-radius: 0px !important;" />
                                    </div>
                                    <%--<div class="text-center">
                                        <h6 class="fw-bold text-center">Department Login</h6>
                                    </div>--%>
                                    <div class="">
                                        <%--<label class="formlabel">User Name</label>--%>
                                        <div class="input-group mb-3">
                                            <span class="input-group-text bleft"><i class="fa fa-user fa-2x"></i></span>
                                            <input type="text" class="form-control bright" id="txtusername" runat="server" placeholder="Enter username" autocomplete="off" />
                                        </div>
                                    </div>
                                    <div class="">
                                        <%--<label class="formlabel">Password</label>--%>

                                        <asp:HiddenField ID="hdnValid" runat="server"></asp:HiddenField>
                                        <input type="hidden" id="hdnserialNo" runat="server" name="txtSerial" value="" />
                                        <input id="hiddenHashMessage" type="hidden" name="hiddenHashMessage" runat="server" />
                                        <div class="input-group mb-3">
                                            <span class="input-group-text bleft"><i class="fa fa-lock fa-2x"></i></span>
                                            <input type="password" class="form-control bright" runat="server" id="txtpassword" autocomplete="off"
                                            placeholder="Enter password" />
                                        </div>
                                    </div>
                                    <div class="mb-3">

                                        <asp:UpdatePanel ID="up1" runat="server">
                                            <ContentTemplate>
                                                <%--<label for="username" class="form-label">Captcha :</label>--%>
                                                <div class="row">
                                                    <div class="col-5 col-xs-5 col-sm-5 col-md-5 col-lg-5">
                                                        <asp:Image ID="imgCaptcha" runat="server" src="CImage.aspx" TabIndex="3"
                                                            Style="padding: 0px; width: 100%; border-radius: 3.25rem !important; height: 45px !important;" />
                                                    </div>
                                                    <div class="col-2 col-xs-2 col-sm-2 col-md-2 col-lg-2">
                                                        <%--<img src="../assets/images/refreshsymbol.png" />--%>
                                                        <asp:ImageButton ID="btnRefresh" runat="server" ImageUrl="../assets/images/refreshsymbol.png" Style="width: 43px;border:none;outline: none;" />
                                                    </div>
                                                    <div class="col-5 col-xs-5 col-sm-5 col-md-5 col-lg-5">
                                                        <input type="text" class="form-control rounded-pill" id="txtcaptcha" runat="server" onkeypress="SetFocus();" autocomplete="off"
                                                            placeholder="Captcha" />
                                                       <%-- <asp:Label ID="lblmsg" runat="server" Text="message" ></asp:Label>--%>
                                                    </div>


                                                </div>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                    </div>
                                    <div class="">                                        
                                            <asp:Button ID="btnLogin" runat="server" class="btn btn-primary rounded-pill btn-block" Text="LOGIN" OnClick="btnLogin_Click" style="width: 100%;font-weight: 700;" />
                                    </div>

                                    <div class="mt-1">
                                        <a href="ForgotPassword.aspx" class="text-danger fw-bold text-center d-block" style="font-size: 13px;">Forgot Password ?</a>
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

                    //$("#txtcaptcha").keyup(function (e,obj) {
                    //    debugger;
                    //    var key = e.target.value.length;
                    //    if (key == 5) {
                    //        $("#btnlogin").focus();
                    //    }
                    //});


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


                function EncryptPassword(e,s) {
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

                function EncryptPassword1(e,s) {
                    //debugger;
                  
                    if (e.keyCode != 13) {
                        if (document.getElementById('txtpassword').value != '') {
                            var pwd = document.getElementById('txtpassword').value;
                            var enc_pwd = MD5(pwd);
                            console.log(enc_pwd);
                            document.getElementById('txtpassword').value = enc_pwd;
                        }
                        return true;
                    }
                }


            </script>
            <script>
                function Message(title, msg, type) {
                    Swal.fire(
                        {
                            title: title,
                            text: msg,
                            icon:type,
                        }
                    )
                };
            </script>

             <script type="text/javascript">
        $('.mobiletoggle').click(function (e) {
            //alert('hi');
            e.preventDefault();
            //$('.headertoggle').css('display', 'block');
            $('.headertoggle').toggleClass('visiblemenu');
            //$('');
        });
    </script>
        </div>

        <style>
            @media (max-width: 968px) {
                section {
                    margin-top: 100px;
                }
                .topbar {
                    display: none;
                }
                .menu-wrap {
                    margin-top: 0px;
                }
                .menu-wrap {
                    background-color: #ebebeb !important;
                }
                .copyright p {
                    text-align: center !important;
                }
                .registrationform {
                    margin-bottom:20px !important;
                }
                 .rspn-mnu-btn {
                    height: 2.2rem !important;
                    margin: 0px !important;
                }
            }
            footer {
                display: none!important;
            }
        </style>
    </form>
</body>
</html>
