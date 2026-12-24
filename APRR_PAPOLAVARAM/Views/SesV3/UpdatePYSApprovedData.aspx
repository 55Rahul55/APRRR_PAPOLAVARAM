<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="UpdatePYSApprovedData.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.UpdatePYSApprovedData" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        table tbody tr td input {
        }

        .buttons {
            float: inherit;
        }

        .card-style1 {
            padding: 0px !important;
        }

        .mt-2{
            margin-top:10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">UPDATE PYS APPROVED DETAILS                               
                    </h5>
                </div>
                <br />
               <div class="d-flex justify-content-center m-auto w-50 form-control">
                            <asp:Label ID="Label5" runat="server" Style="width: 25%; font-weight: bold;" Text="Aadhaar Number"></asp:Label>
                            <asp:TextBox ID="txtAadharNo" runat="server" ></asp:TextBox>
                        </div>
                <asp:Button ID="btnGetData" runat="server" CssClass="mt-2 btn btn-success" Text="Get Details" />
                <asp:UpdatePanel ID="up" runat="server">
                    <ContentTemplate>
                        <br />
                        <br />
                    </ContentTemplate>
                </asp:UpdatePanel>
      
            </div>
          </div>
        
    </section>
    <script type="text/javascript">

        function isAlphabet(evt) {
            evt = (evt) ? evt : event;
            debugger;
            var charCode = (evt.charCode) ? evt.charCode : ((evt.keyCode) ? evt.keyCode : ((evt.which) ? evt.which : 0));
            if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123)) {
                return true;
            }
            else {
                return false;
            }
        }
        function onlyNumbers(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                var mv = $("#hdnDBMobile").val();
                $("#txtMobile").val(mv);
                return false;
            }
            return true;
        }
        function space(evt, thisvalue) {
            var number = thisvalue.value;
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (evt.keyCode == 32) {
                alert("Spaces not allowed");
                var mv = $("#hdnDBMobile").val();
                $("#txtMobile").val(mv);
                return false;
            }
            return true;
        }
        function validateAlphanumeric() {

            var ch = String.fromCharCode(event.keyCode);
            var filter = /^[A-Za-z0-9]/; ///[a-zA-Z]/;


            if (!filter.test(ch)) {
                event.returnValue = false;
            }
        }
        function isEmail() {
            var regex = /^([A-Za-z0-9_\-\.])+\@([A-Za-z0-9_\-\.])+\.([A-Za-z]{2,4})$/;

            if (!regex.test($("#ContentPlaceHolder1_txtemail").val())) {
                $("#ContentPlaceHolder1_txtemail").val("");
                alert('Enter Valid Email')
                return false;  //correct mail
            } else {
                return true;  //wrong mail
            }
        }

        function ValidateEmail(inputText) {
            var mailformat = /^\w+([\.-]?\w+)@\w+([\.-]?\w+)(\.\w{2,3})+$/;
            if (!inputText.value.match(mailformat)) {
                alert("You have entered an invalid email address!");
                $("#ContentPlaceHolder1_txtemail").focus();
                $("#ContentPlaceHolder1_txtemail").val($("#Eamil").val());
                return false;
            }
        }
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


            // The permutation table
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
        function MultipleSpaces(str) {
            var text = str.value;
            var changed = text.replace(/[ ]+/g, " ");
            if (changed != text) {
                str.value = changed;
            }
            var changedDot = text.replace(/[.]+/g, "");
            if (changedDot != text) {
                str.value = changedDot;
            }


        }
        function OnlyalphSpace(evt) {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[a-zA-Z ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }
        }
        function preValidate() {
            if (document.getElementById('ContentPlaceHolder1_txtaadhar').value != "") {
                var aadharCard = document.getElementById('ContentPlaceHolder1_txtaadhar').value;
                for (var i = 0; i <= (aadharCard.length - 1); i++) {
                    var theChar = aadharCard.substring(i, i + 1);
                    if (!((theChar >= '0' && theChar <= '9'))) {
                        //alert("Please Enter Aadhaar Number Correctly");
                        Message('Error', 'Please Enter Aadhaar Number Correctly', 'error');
                        document.getElementById('ContentPlaceHolder1_txtaadhar').focus();
                        document.getElementById('ContentPlaceHolder1_txtaadhar').value = "";
                        return false;
                    }
                }
                if (aadharCard.length != 12) {
                    // alert("Please Enter 12 digit Aadhaar Number");
                    Message('Error', 'Please Enter 12 digit Aadhaar Number', 'error');
                    document.getElementById('ContentPlaceHolder1_txtaadhar').focus();
                    document.getElementById('ContentPlaceHolder1_txtaadhar').value = "";
                    return false;
                }
                var aadd = document.getElementById('ContentPlaceHolder1_txtaadhar').value;
                if (aadd[0] == aadd[1] && aadd[2] == aadd[3] && aadd[0] == aadd[3] && aadd[4] == aadd[5] && aadd[6] == aadd[7] &&
                    aadd[4] == aadd[7] && aadd[8] == aadd[9] && aadd[10] == aadd[11] && aadd[8] == aadd[11]) {
                    //alert("please enter valid Aadhar Number as per UIDAI");
                    Message('Error', 'please enter valid Aadhar Number as per UIDAI', 'error');
                    document.getElementById('ContentPlaceHolder1_txtaadhar').focus();
                    document.getElementById('ContentPlaceHolder1_txtaadhar').value = "";
                    return false;
                }
                var cc = validateVerhoeff(document.getElementById('ContentPlaceHolder1_txtaadhar').value);
                if (!cc) {
                    //alert("Please Enter Valid Aadhaar Number (UID)");
                    Message('Error', 'Please Enter Valid Aadhaar Number (UID)', 'error');
                    document.getElementById('ContentPlaceHolder1_txtaadhar').focus();
                    document.getElementById('ContentPlaceHolder1_txtaadhar').value = "";
                    return false;
                }
            }
            return true
        }

    </script>
    <script>
        function validations() {
        }
    </script>
</asp:Content>
