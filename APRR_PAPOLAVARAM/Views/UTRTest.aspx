<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="UTRTest.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.UTRTest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="CustomJS/jquery-3.4.1.js"></script>
    <script src="CustomJS/EsignRR.js"></script>
    <script type="text/javascript">
        function Register() {

            debugger;
            //Ajax Call
            //Token_ID, Issuer_Name, Serial_Number, Org_Name, Address, label_No, Valid_From, Valid_To, Createdby, Is_Active
            //lblTokenID lblIssuerName lblSerialNo lblOrgName lblAddress lblNum lblValidFrom lblValidTo
            var Token_ID = 'HS32303280248542';
            var Issuer_Name = 'Verasys Sub CA 2022';
            var Serial_Number = '132020581263560';
            var Org_Name = 'Personal';
            var Address = 'C=IN,ST=Andhra Pradesh,TelephoneNumber=edd139c3539348c5462eb6609cd5ab2cfe4fb3f09aa825561128de2ac6ad7526,PostalCode=533284,STREET=amudalabanda \, Gangavaram \, East Godavari,Pseudonym=d41d8cd98f00b204e9800998ecf8427e,SERIALNUMBER=74fa70394edf9e9b1ea55d485657fc6b0c42e6b1d44ac5bcacfc45217d65e9fb,O=Personal,CN=Kosu Anasuya';

            var ValidFormDate = '2023-09-12TO9:25:50Z';
            const FormDate = ValidFormDate.split("TO");
            var Valid_From = FormDate[0];
            var ValidFormDate = '2025-09-12TO9:25:50Z';
            const ToDate = ValidFormDate.split("TO");
            var Valid_To = ToDate[0];
            var Createdby = 'TAH-1521';
            var TokenType = 'HyperPKI HYP2003 CSP India v3.0-HS32303280248542(Kosu Anasuya)';
            var Tokenassignto = 'Kosu Anasuya';
            var Encryptiontype = 'TextPKCS7';
            var KeyID = '3436383139323931363934353130373435383131';
            //var label_No = $("#lblNum").html();
           var label_No = Tokenassignto + " " + Issuer_Name;
            //	
            // Date Validation added new 10-08-2023
            var today = new Date();
            var expireDate = new Date(Valid_To);

            if ((TokenType == "") && (Tokenassignto == "") && (Encryptiontype == "") && (Token_ID == "") && (Issuer_Name == "") && (Serial_Number == "") && (Org_Name == "") && (Address == "") && (label_No == "") && (Valid_From == "") && (Valid_To == "") && (KeyID == "") && (Createdby == "")) {
                //alert('all values are Required');
                Message('Error', 'all values are Required', 'error');
                return false;
            }
            else if (expireDate <= today) {
                Message('Error', 'Token is Expired', 'error');
                return false;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: "UTRTest.aspx/Insert_UserTokenRegistration",
                    data: "{'Token_ID':'" + Token_ID + "','Issuer_Name':'" + Issuer_Name + "','Serial_Number':'" + Serial_Number + "','Org_Name':'" + Org_Name + "','Address':'" + Address + "','label_No':'" + label_No + "','Valid_From':'" + Valid_From + "','Valid_To':'" + Valid_To + "','Createdby':'" + Createdby + "','TokenType':'" + TokenType + "','Tokenassignto':'" + Tokenassignto + "','Encryptiontype':'" + Encryptiontype + "','KeyID':'" + KeyID + "'}",
                    contentType: "application/json; charset==utf-8",
                    dataType: "json",
                    success: function (data) {
                        debugger;
                        if (data.d == "1") {


                            // Message('Success', 'Register Successfully', 'success');
                            alert('Register Successfully');

                            return false;
                        }
                        else if (data.d == "2") {
                            // Message('Error', 'Register Failed', 'error');
                            alert('Already Registered');
                            return false;
                        }
                        else {
                            // Message('Error', 'Register Failed', 'error');
                            alert(' Registration failed');
                            return false;
                        }
                        return false;
                    },
                    error: function (response) {
                        debugger;
                        var Res = response;
                        alert(' Registration failed');
                        return false;
                    }
                });
            }
        }
        function Clearvalues() {
            $("#lblTokenID").html('');
            $("#lblIssuerName").html('');
            $("#lblSerialNo").html('');
            $("#lblOrgName").html('');
            $("#lblAddress").html('');
            $("#lblNum").html('');
            $("#lblValidFrom").html('');
            $("#lblValidTo").html('');
            //$("#ContentPlaceHolder1_hdnUserID").val('');
            $("#lblTokenName").html('');
            $("#lblcertficate").html('');
            $("#lblEncrypt").html('');
            $("#lblKeyID").html('');
        }
    </script>
    <style>
        .token-tbl tr td:first-child {
            width: 20%;
            font-weight: bold !important;
            background: #d7d5d5;
            font-size: 13px !important;
        }

        .token-tbl tr td:nth-child(3) {
            width: 20%;
            font-weight: bold !important;
            background: #d7d5d5;
            font-size: 13px !important;
        }

        .token-tbl {
            border: 1px solid #b5b5b5 !important;
        }

        .card-style1 {
            padding-bottom: 0px;
            padding-top: 5px;
        }
    </style>
    <script type="text/javascript">
        // Disable right-click
        document.addEventListener('contextmenu', (e) => e.preventDefault());

        function ctrlShiftKey(e, keyCode) {
            return e.ctrlKey && e.shiftKey && e.keyCode === keyCode.charCodeAt(0);
        }
        document.onkeydown = (e) => {
            // Disable F12, Ctrl + Shift + I, Ctrl + Shift + J, Ctrl + U

            if (

                event.keyCode === 123 ||
                ctrlShiftKey(e, 'I') ||
                ctrlShiftKey(e, 'J') ||
                ctrlShiftKey(e, 'C') ||
                (e.ctrlKey && e.keyCode === 'U'.charCodeAt(0))

            )

                return false;
        };
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="contact-box">
        <div class="container">
            <div class="card-style1">

                <button type="button" class="btn btn-info btn-lg" data-toggle="modal" data-target="#esignModal" style="display: none" id="btnErrorPopup"></button>
                <div id="esignModal" class="modal fade modal-error" role="dialog">
                    <div class="modal-dialog">

                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header" id="errorHeader">
                                <h5 class="modal-title" id="errorTitle"><i class="fas fa-exclamation-triangle"></i>Error</h5>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close" id="closeError" onclick='return getSetFocus();setGetFocus();'>
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-sm-1">
                                    </div>
                                    <div class="col-sm-10">
                                        <span id="errorMessage"></span>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
                <h5 class="text-center formmainheading">User Token Registration</h5>
                <div class="form-group">
                    <div class="row">
                        <label for="ddlTokens" class="mb-2 fw-bold">Tokens</label>
                        <div class="col-md-9">

                            <div class="input-group ">
                                <select class="form-control" id="ddlTokens">
                                    <option selected>Select Device</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="input-group-append">
                                <button class="btn btn-primary ms-3" type="button" runat="server" id="btnRefreshtoken" onclick="callListCHProvider();">Refresh</button>
                            </div>
                        </div>
                    </div>
                </div>
                <div style="display: none">
                    <div class="form-group">
                        <label for="ddlCert">Certificates  </label>
                        <select class="form-control" id="ddlCert">
                            <option selected>Select Certificate</option>
                        </select>
                    </div>
                    <div class="form-group">
                        <label for="tokenPassword">Password</label>
                        <input type="password" class="form-control" id="tokenPassword" placeholder="Password" />
                    </div>
                    <div id="dataSigningContainer">
                        <div class="form-group">
                            <label for="ddlDataType">Data Type</label>
                            <select class="form-control" id="ddlDataType">
                                <option value="TextPKCS7">TextPKCS7</option>

                            </select>
                        </div>
                    </div>

                    <div class="form-group">
                        <input type="button" class="form-control btn btn-primary" onclick="callSign();" value="Sign" />
                    </div>

                    <div class="form-group" id="sdContainer" style="display: none;">
                        <label for="signedData">Signed Data</label>
                        <textarea class="form-control" id="signedData"></textarea>
                    </div>

                    <div id="divLoading">
                    </div>
                </div>
                <br />
                <%-- <div class="form-group">
             <label for="ID">Token ID </label>
            <asp:textbox cssclass="form-control" id="txttokenid" runat="server" 
                autocomplete="off" >
           </asp:textbox>
        </div>--%>
                <div class="table-responsive">
                    <table class="table table-bordered table-alternative token-tbl">
                        <tr>
                            <td>
                                <label>Token Name: </label>
                            </td>
                            <td>
                                <label id="lblTokenName"></label>
                            </td>

                            <td>
                                <label>Label No: </label>
                            </td>
                            <td>
                                <label id="lblNum"></label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Certificate Name: </label>
                            </td>
                            <td>
                                <label id="lblcertficate"></label>
                            </td>


                            <td>
                                <label>Org name: </label>
                            </td>
                            <td>
                                <label id="lblOrgName"></label>
                            </td>


                        </tr>
                        <tr>
                            <td>
                                <label>EnCryption Type: </label>
                            </td>
                            <td>
                                <label id="lblEncrypt"></label>
                            </td>

                            <td>
                                <label>Key ID : </label>
                            </td>
                            <td>
                                <label id="lblKeyID"></label>
                            </td>


                        </tr>
                        <tr>
                            <td>
                                <label>Token ID: </label>
                            </td>
                            <td>
                                <label id="lblTokenID"></label>
                                <asp:HiddenField ID="hdnUserID" runat="server" />
                            </td>
                            <td>
                                <label>Valid From: </label>
                            </td>
                            <td>
                                <label id="lblValidFrom"></label>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <label>Issuer Name: </label>
                            </td>
                            <td>
                                <label id="lblIssuerName"></label>
                            </td>

                            <td>
                                <label>Valid To : </label>
                            </td>
                            <td>
                                <label id="lblValidTo"></label>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <label>Serial Number: </label>
                            </td>
                            <td>
                                <label id="lblSerialNo"></label>
                            </td>

                            <td>
                                <label>User ID: </label>
                            </td>
                            <td>
                                <label id="lblUserID"></label>
                            </td>

                        </tr>

                        <tr>
                            <td>
                                <label>Address: </label>
                            </td>
                            <td colspan="3">
                                <label id="lblAddress"></label>
                            </td>
                        </tr>
                        <%--    <tr>
                                      
                                    </tr>


                                    <tr>
                                    
                                    </tr>
                                    <tr>
                                  
                                    </tr>
                                      <tr>
                                       
                                    </tr>--%>
                    </table>
                </div>
                <br />
                <div class="form-group" style="text-align: center; padding: 5px;">
                    <asp:Button ID="btnSave" CssClass="btn btn-primary " runat="server" OnClientClick="return Register();" Text="Register" />
                    <asp:Button ID="btnClear" CssClass="btn btn-danger ms-4 " runat="server" OnClick="btnClear_Click" Text="Clear" />
                </div>

            </div>
        </div>
    </div>
</asp:Content>
