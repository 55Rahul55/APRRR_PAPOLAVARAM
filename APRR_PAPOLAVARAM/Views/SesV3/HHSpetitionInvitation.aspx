<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HHSpetitionInvitation.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.HHSpetitionInvitation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">HHS Petition Invitation                               
                    </h5>
                </div>
                <br />
                <asp:HiddenField runat="server" ID="hdnpetition" />
                <asp:HiddenField runat="server" ID="hhsId" />
                <asp:HiddenField ID="hdnCreatedby" runat="server" />
                <asp:HiddenField ID="hdnhabitation" runat="server" />
                <asp:HiddenField ID="hdncluster" runat="server" />
               <div class="d-flex justify-content-center m-auto w-50 form-control">
                            <asp:Label ID="Label5" runat="server" Style="width: 25%; font-weight: bold;" Text="Petition Type"></asp:Label>
                            <asp:RadioButtonList ID="rblfamily" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblfamily_SelectedIndexChanged">
                                <asp:ListItem Value="1" style="margin-right: 10px;">Add New Family</asp:ListItem>
                                <asp:ListItem Value="2">Add New Member To Existing Family</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                <asp:UpdatePanel ID="up" runat="server">
                    <ContentTemplate>

                        <br />
                       

                        <br />

                        <div runat="server" id="divFamily">
                            <div class="row mx-1" style="text-align: left; font-weight: bold;">

                                <div class="col-md-6">
                                    <asp:Label ID="Label1" runat="server" Text="HouseHold ID"></asp:Label>
                                    <asp:TextBox ID="txthhsid" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txthhsid_TextChanged" onkeypress="return validateAlphanumeric(event);" ></asp:TextBox> 
                                </div>
                                <div class="col-md-3">
                                    <asp:Label ID="Label7" runat="server" Text="Habitation"></asp:Label>
                                    <asp:DropDownList ID="ddlhabitation" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlhabitation_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>

                                </div>
                                <div class="col-md-3">
                                    <asp:Label ID="Label4" runat="server" Text="Cluster"></asp:Label>
                                    <asp:DropDownList ID="ddlcluster" runat="server" CssClass="form-control"></asp:DropDownList>

                                </div>


                            </div>
                            <div class="row mx-1" style="text-align: left; font-weight: bold;">
                                <div class="col-md-6">
                                    <asp:Label ID="Label2" runat="server" Text="Family Head Aadhar"></asp:Label>
                                    <asp:TextBox ID="txtaadhar" runat="server" CssClass="form-control" onkeypress="return onlyNumbers(event);"  MaxLength="12"></asp:TextBox> <%--onchange="return preValidate()"--%>
                                </div>
                                <div class="col-md-6">
                                    <asp:Label ID="Label3" runat="server" Text="Family Head Name"></asp:Label>
                                    <asp:TextBox ID="txtname" runat="server" CssClass="form-control" onkeypress=" OnlyalphSpace();"></asp:TextBox>
                                </div>
                            </div>

                            <div class="formmainheading1">
                                <h5 style="text-align: center; color: white">Family  Member Details                              
                                </h5>
                            </div>
                            <table class="table table-bordered" style="margin-top: 0px !important;">
                                <thead class="thead-dark">
                                    <tr>
                                        <th>
                                            <asp:Label ID="lblfamilymembername" runat="server" Text="Family Member Name" Style="font-weight: bold; font-size: 15px;"></asp:Label>
                                        </th>
                                        <th>
                                            <asp:Label ID="lblfamilymemberaadhar" runat="server" Text="Family Member Aadhar" Style="font-weight: bold; font-size: 15px;" MaxLength="12"></asp:Label>
                                        </th>
                                        <th>
                                            <asp:Label ID="lblrelationdropdown" runat="server" Text="Relation to Head of the Family Member" Style="font-weight: bold; font-size: 15px;"></asp:Label>
                                        </th>
                                        <th>
                                            <asp:Label ID="lblaction" runat="server" Text="Action" Style="font-weight: bold; font-size: 15px;"></asp:Label>
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtfammemname" runat="server" CssClass="form-control" onkeypress=" OnlyalphSpace();"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtfammemaadhar" runat="server" CssClass="form-control" onkeypress="return onlyNumbers(event);" MaxLength="12"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlrelation" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnadd" runat="server" Text="Add" CssClass="btn btn-success" OnClick="btnadd_Click" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>

                            <div id="divfamilydetails" runat="server">
                            <asp:GridView runat="server" ID="familydetgrid"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered " OnRowCommand="familydetgrid_RowCommand">
                                <Columns>
                                    <asp:BoundField HeaderText="Family Members Name" DataField="Family Members Name" />
                                    <asp:BoundField HeaderText="Family Member Aadhar" DataField="Family Member Aadhar" />
                                    <asp:TemplateField HeaderText="Relation to Head of the Family Member">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("RelationtoHeadofFamilyMember") %>' ID="lblHeadRelationText"></asp:Label>
                                            <asp:HiddenField runat="server" ID="hdnrelation" Value='<%#Eval("RelationtoHeadValue") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField ButtonType="Button" CommandName="DeleteRow" Text="Delete" ControlStyle-CssClass="btn btn-danger" HeaderText="Action" />
                                </Columns>
                                <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                <RowStyle ForeColor="#000066" />
                                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#00547E" />
                            </asp:GridView>
                                </div>
                                  </div>
                            </ContentTemplate>
                   <%-- <Triggers>
                        <asp:PostBackTrigger ControlID="btnsave" />
                    </Triggers>--%>
                </asp:UpdatePanel>
                <div runat="server" id="divsave" visible="false">
                  <div class="row mx-1" style="text-align: left;" >
                   
                    <div class="col-md-6">
                        <asp:Label ID="lblAttach" runat="server" Style="font-weight: bold;">Aadhar File<span style="color: red;">*</span></asp:Label>
                        <asp:FileUpload ID="txtAttach" runat="server" CssClass="form-control" />
                    </div>
                     <div class="col-md-6">
                        <asp:Label ID="lblremarks" Enabled="true" runat="server" Text="Remarks" Style="font-weight: bold;"></asp:Label>
                        <asp:TextBox ID="txtremarks" runat="server" TextMode="MultiLine" Height="60%" Style="margin-bottom: 0px; font-size: small;" CssClass="form-control" MaxLength="5000" oninput="updatecharcount()"></asp:TextBox>
                        <asp:Label ID="lblcount" runat="server" Style="font-size: small;"></asp:Label>
                    </div>
                </div>
                             <div class="col-md-12 pb-1" >
                    <asp:Button ID="btnsave" runat="server" Text="Save" Style="text-align: center" CssClass="btn btn-success" OnClick="btnsave_Click" OnClientClick="return validations();" />
                </div>
                  </div>  
      
            </div>
               </div>
        
    </section>
    <script type="text/javascript">
        function updatecharcount() {
            var textbox = document.getElementById('<%=txtremarks.ClientID%>');
            var charcount = textbox.value.length;
            var remaining = 5000 - charcount;
            var label = document.getElementById('<%=lblcount.ClientID%>');
            label.innerText = remaining + " Characters Remaining";
        }
    </script>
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
            if ($("#ContentPlaceHolder1_rblfamily input:radio:checked").val() == undefined) {

                Message('Error', 'Please Select Petition Type', 'error');
                return false;
            }
            var HHSID = $("#ContentPlaceHolder1_txthhsid").val();
            if (HHSID == "" || HHSID == undefined || HHSID == null) {
                Message('Error', 'Please Enter HouseHold ID ', 'error');
                $("#ContentPlaceHolder1_txthhsid").val("");
                $("#ContentPlaceHolder1_txthhsid").focus();
                return false;
            }

            var Habitaion = $("#ContentPlaceHolder1_ddlhabitation").val();
            if (Habitaion == "00" || Habitaion == undefined || Habitaion == null) {
                Message('Error', 'Please Select Habitation ', 'error');
                $("#ContentPlaceHolder1_ddlhabitation").val("");
                $("#ContentPlaceHolder1_ddlhabitation").focus();
                return false;
            }
            var Cluster = $("#ContentPlaceHolder1_ddlcluster").val();
            if (Cluster == "00" || Cluster == undefined || Cluster == null) {
                Message('Error', 'Please Select Cluster ', 'error');
                $("#ContentPlaceHolder1_ddlcluster").val("");
                $("#ContentPlaceHolder1_ddlcluster").focus();
                return false;
            }

            var Aadhaar = $("#ContentPlaceHolder1_txtaadhar").val();
            if (Aadhaar == "" || Aadhaar == undefined || Aadhaar == null) {
                Message('Error', 'Please Enter Aadhar Number', 'error');
                $("#ContentPlaceHolder1_txtaadhar").val("");
                $("#ContentPlaceHolder1_txtaadhar").focus();
                return false;
            }
        }

    </script>
</asp:Content>
