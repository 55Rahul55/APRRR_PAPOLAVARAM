<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" MaintainScrollPositionOnPostback="true" CodeBehind="SESUnavailableDataEntryRRO.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SESUnavailableDataEntryRRO" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>

    <asp:HiddenField ID="hdnrowid" runat="server" />
    <asp:HiddenField ID="hdnHHSid" runat="server" />
    <asp:HiddenField ID="hdnColIdSSC" runat="server" Value="57" />
    <asp:HiddenField ID="hdnColIdTC" runat="server" Value="56" />
    <asp:HiddenField ID="hdnColIdillterate" runat="server" Value="54" />
    <asp:HiddenField ID="hdnColIdrationcard" runat="server" Value="55" />
    <asp:HiddenField ID="hdnFilePath" runat="server" />
    <script src="../../assets/assets/js/jquery-3.6.0.min.js"></script>
    <script type="text/javascript">
        window.onload = function () {
            if (sessionStorage.scrollTop !== undefined) {
                window.scrollTo(0, sessionStorage.scrollTop);
            }
        };
        window.onbeforeunload = function () {
            sessionStorage.scrollTop = window.pageYOffset || document.documentElement.scrollTop;
        };
    </script>
    <script>
        $(document).ready(function () {
            $('#ContenPlaceHolder1_ddlCattleShed').change(function () {
                var selectedVal = $(this).val();//divCattle
                if (selectedVal === "Yes") {
                    $('#txtCattleShed').show();
                }
                else {
                    $('#txtCattleShed').hide();
                }
            });
            var fp = $("#<%= hdnFilePath.ClientID%>").val();
            if (fp && fp.trim() !== "") {
                $("#viewFileBtn").show().attr("href", fp);
            }
            else {
                $("#viewFileBtn").hide();
            }
            function handleSelection(selectedValue) {
                if (selectedValue === "2") {
                    $("#<%= divDob.ClientID%>, #<%= divSup_doc.ClientID%>").show();
                    $("#<%= divillterate.ClientID%>").hide();
                    document.getElementById('<%=lblDoB.ClientID%>').textContent = "Date Of Birth As Per TC";
                }
                if (selectedValue === "1") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").show();
                    $("#<%= divillterate.ClientID%>").hide();
                    $("#<%=lblDoB.ClientID%>").html("Date Of Birth As Per SSC");
                }
                if (selectedValue === "3") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").hide();
                    $("#<%= divillterate.ClientID%>").show();
                }
                if (selectedValue === "0") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").hide();
                    $("#<%= divillterate.ClientID%>").hide();
                }
            }
            setTimeout(function () {
                var preselectedValue = $("#<%=ddlSSC_TC.ClientID%>").val();
                var selectedValue = $("#<%=ddldobproofillterate.ClientID%>").val();
                handleSelection(preselectedValue);
                handleillterateselections(selectedValue);
            }, 500);
            $("#ContenPlaceHolder1_ddlSSC_TC").change(function () {
                var selectedValue = $(this).val();
                handleSelection(selectedValue);
            });
            function handleillterateselections(selectedValue) {
                if (selectedValue == "0") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").hide();
                }
                else if (selectedValue == "1") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").show();
                    $("#<%=lblDoB.ClientID%>").html("Date Of Birth As Per Voter ID");
                }
                else if (selectedValue == "2") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").show();
                    $("#<%=lblDoB.ClientID%>").html("Date Of Birth As Per Ration Card");
                }
            }
            $("#ContenPlaceHolder1_ddldobproofillterate").change(function () {
                var selectedValue = $(this).val();
                handleillterateselections(selectedValue);
            })
            <%--$(document).on("change", "#<%=ddlSSC_TC.ClientID%>", function () {
                
            });--%>
            <%--$("#<%= ddlSSC_TC.ClientID %>").change(function () {
                
                <%--if (selectedValue === "2") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").show();
                    document.getElementById('<%=lblDoB.ClientID%>').textContent = "Date Of Birth As Per TC";
                    //$("<%=lblDoB.ClientID%>").html("Date Of Birth As Per TC");
                }
                if (selectedValue === "1") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").show();
                    $("#<%=lblDoB.ClientID%>").html("Date Of Birth As Per SSC");
                }
                if (selectedValue === "0") {
                    $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").hide();
                }
            });--%>
            $("#<%=ddlRationCard.ClientID%>").change(function () {
                var selectedval = $(this).val();
                if (selectedval === "Yes") {
                    $("#<%=divRationNo.ClientID%>,#<%=divrelation.ClientID%>").show();
                }
                if (selectedval === "No") {
                    $("#<%=divRationNo.ClientID%>,#<%=divrelation.ClientID%>").hide();
                }
            });
            $("#<%=fupSSC_TC.ClientID%>").change(function () {
                var file = $(this).val();
                var allowedextension = /(\.pdf|\.jpg)$/i;
                if (!allowedextension.exec(file)) {
                    alert("Invalid file type! Please upload only PDF or JPG file.")
                    $(this).val('');
                    return false;
                }
            });
            $("#<%=btnSubmit.ClientID%>").click(function (e) {
                var ddlssc = $("#<%=ddlSSC_TC.ClientID%>").val();
                var fileupload = $("#<%=fupSSC_TC.ClientID%>").val();
                var dob = $("#<%=txtdateofbirth.ClientID%>").val();
                var hdnFup = $("#<%=hdnFilePath.ClientID%>").val();
                if (ddlssc === "1" || ddlssc === "2") {
                    if (fileupload === "" && hdnFup === "") {
                        alert("Please upload the document.");
                        e.preventDefault();
                        return false;
                    }
                    if (dob === "") {
                        alert("Please enter Date of Birth.");
                        e.preventDefault();
                        return false;
                    }
                }
                var ddlration = $("#<%=ddlRationCard.ClientID%>").val();
                var txtration = $("#<%=txtRationNo.ClientID%>").val().trim();
                var relation = $("#<%=ddlRelation.ClientID%>").val();

                if (ddlration === "Yes") {
                    if (txtration === "") {
                        alert("Please enter Ration Card Number.");
                        e.preventDefault();
                        return;
                    }
                    if (relation === "0" || relation === "") {
                        alert("Please Select a relation.");
                        e.preventDefault();
                        return;
                    }
                }
                var confirmation = confirm("Are you sure you want to submit the data?");
                if (!confirmation) {
                    e.preventDefault();
                }
            });
            $("#<%= divDob.ClientID%>,#<%= divSup_doc.ClientID%>").hide();
            $("#<%=divRationNo.ClientID%>,<%=divrelation.ClientID%>").show();
        });
    </script>
    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>


            <div class="content-box">
                <div class="container-fluid ">
                    <div class="card-style1">

                        <div class="formmainheading1">
                            <b>HHS ID : </b>
                            <label id="lblhhsid" runat="server"></label>
                            &nbsp; &nbsp; &nbsp; &nbsp;
                    <b>HHS Head Name : </b>
                            <label id="lblheadname" runat="server"></label>
                            &nbsp; &nbsp; &nbsp; &nbsp;
                                               <b>Member Name : </b>
                            <label id="lblmembername" runat="server"></label>
                            &nbsp; &nbsp; &nbsp; &nbsp;
                                               <b>Relation : </b>
                            <label id="lblmemberrelationwithhead" runat="server"></label>
                            &nbsp; &nbsp; &nbsp; &nbsp;
                        </div>
                        <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-warning pull-right" OnClick="btnBack_Click" />
                        <br />
                        <br />
                        <div class=" ">
                            <h5 class="formmainheading" style="width: max-content; text-align: center; font-size: large; margin: 10px 0px;">Unavailable Data</h5>
                        </div>
                        <div class="row px-1 mt-3">
                            <div class="col-sm-3">
                                <label>Husband Name with Surname:</label>
                                <asp:TextBox ID="txthusbandname" runat="server" CssClass="form-control" MaxLength="75" AutoComplete="off"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label>Wife Name with Mother's Surname:</label>
                                <asp:TextBox ID="txtwifename" runat="server" CssClass="form-control" MaxLength="75" AutoComplete="off"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label>Date Of Marriage:</label>
                                <asp:TextBox ID="txtMrgDate" runat="server" CssClass="form-control" onkeypress="return false;"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label>APL/BPL:</label>
                                <asp:DropDownList ID="ddlAPLBPL" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="APL" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="BPL" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label>Whether the Name os included in the Ration Card/Not:</label>
                                <asp:DropDownList ID="ddlNameinRationCard" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label>If the name is recorded in others ration card:</label>
                                <asp:DropDownList ID="ddlRationCard" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3" id="divRationNo" runat="server">
                                <label id="lblrationNo" runat="server">Ration Card Number:</label>
                                <asp:TextBox ID="txtRationNo" runat="server" CssClass="form-control">
                                </asp:TextBox>
                            </div>



                            <div class="col-sm-3" id="divrelation" runat="server">
                                <label>Relation:</label>
                                <asp:DropDownList ID="ddlRelation" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row ">
                            <div class="col-sm-3 mt-lg-4">
                                <label>S.No recorded for photograph in tab:</label>
                                <asp:TextBox ID="txtSnoPhotograph" runat="server" CssClass="form-control">
                                </asp:TextBox>
                            </div>
                            <div class="col-sm-3 mt-lg-4">
                                <label>Offer for developed land:</label>
                                <asp:DropDownList ID="ddlofferforland" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="">Select</asp:ListItem>
                                    <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                    <asp:ListItem Value="No">No</asp:ListItem>
                                    <asp:ListItem Value="NA">NA</asp:ListItem>
                                </asp:DropDownList>
                                <%-- <asp:TextBox ID="txtOfferForLand"  runat="server" CssClass="form-control">
            </asp:TextBox>--%>
                            </div>

                            <div class="col-sm-3">
                                <label>Provision of Housing units in case of displacement:</label>
                                <asp:DropDownList ID="ddlProvisionOfHousingUnits" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="IAY/NTR housing unit will be provided" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="NA" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label>Land for land:</label>
                                <asp:DropDownList ID="ddllandforland" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddllandforland_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Land for Land Identified" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Land for Land to be Identified" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="NA" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mt-lg-4">
                                <label>RSR Survey Number/Extent:</label>
                                <div class="d-flex gap-3">
                                    <asp:TextBox ID="txtRSRSurveyNo" runat="server" CssClass="form-control" placeholder="RSR Survey Number"></asp:TextBox>
                                    <asp:TextBox ID="txtExtent" runat="server" CssClass="form-control" placeholder="Extent"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <label id="Label1" runat="server">Whether member in Registered Co-Op Fishing society in the village:</label>
                                <asp:DropDownList ID="ddlRegisteredCoopFishing" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4 mt-lg-4">
                                <label>Whether the Bank Account is in Operation and in force:</label>
                                <asp:DropDownList ID="ddlBankAcc" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                            </div>


                            <div class="col-sm-4">
                                <label>Whether Cattleshed existing in the house premises as per SES data & on physical verification:</label>
                                <asp:TextBox ID="txtCattleSheddetails" runat="server" CssClass="form-control"></asp:TextBox>
                                <%--  <asp:DropDownList ID="ddlCattleShed" runat="server" CssClass="form-control">
                <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                <asp:ListItem Text="No" Value="No"></asp:ListItem>
            </asp:DropDownList> --%>
                            </div>
                            <div class="col-sm-4" id="divCattle" runat="server" style="display: none">
                                <label>Cattle Shed</label>
                                <asp:TextBox ID="txtCattleShed" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="col-sm-4">
                                <label>Whether the PDF including Major son Major daughter comes under category of :</label>
                                <asp:DropDownList ID="ddlPDF" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Small Farmer" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Marginal Farmer" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Big Farmer" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Private Employee" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Landless Poor" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="Landless Agricultural Labour" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="Government Employee" Value="7"></asp:ListItem>
                                    <asp:ListItem Text="Outsourcing Employee" Value="8"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4">
                                <label>Voters list part/ Name of the Constituency/ Name of the Grama Panchayathi/ Village/ Year:</label>
                                <asp:TextBox ID="txtVoterList" runat="server" CssClass="form-control">
                                </asp:TextBox>
                            </div>
                            <div class="col-sm-4">
                                <label>Present Address:</label>
                                <asp:TextBox ID="txtpresentaddress" runat="server" CssClass="form-control">
                                </asp:TextBox>
                            </div>
                            <div class="col-sm-4" id="divbankname">



                                <label id="lblbank">Name of Bank <span style="color: red">*</span>:</label>


                                <asp:DropDownList ID="ddlbank" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                                <asp:HiddenField ID="hdnbank" runat="server" Value="18" />
                            </div>

                            <div class="col-sm-4" id="divbankbranch">

                                <label id="lblbankbranch">Name of Bank Branch <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtbankbranch" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                <ajax:FilteredTextBoxExtender ID="FTBbankbranch" runat="server" Enabled="true" TargetControlID="txtbankbranch" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890abcdefghijklmnopqrstuvwxyz "></ajax:FilteredTextBoxExtender>
                                <asp:HiddenField ID="hdnbankbranch" runat="server" Value="19" />
                            </div>

                            <div class="col-sm-4" id="divaccountnumber">

                                <label id="lblbankaccountnumber">Bank Account Number <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtbankaccountnumber" runat="server" autocomplete="off" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                <ajax:FilteredTextBoxExtender ID="FTEbankaccountno" runat="server" Enabled="true" TargetControlID="txtbankaccountnumber" ValidChars="1234567890"></ajax:FilteredTextBoxExtender>
                                <asp:HiddenField ID="hdnbankaccountnumber" runat="server" Value="20" />
                            </div>
                            <div class="col-sm-4" id="divifsc">

                                <label id="lblifsccode">IFSC Code <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtifsccode" runat="server" autocomplete="off" CssClass="form-control" MaxLength="11"></asp:TextBox>
                                <ajax:FilteredTextBoxExtender ID="FTEifsc" runat="server" Enabled="true" TargetControlID="txtifsccode" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890abcdefghijklmnopqrstuvwxyz"></ajax:FilteredTextBoxExtender>
                                <asp:HiddenField ID="hdnifsccode" runat="server" Value="21" />
                            </div>
                            <div class="col-sm-4">
                                <label>Details of School Records:</label>
                                <asp:DropDownList ID="ddlSSC_TC" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlSSC_TC_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="SSC" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="TC" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Illiterate" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4" id="divillterate" runat="server">
                                <label>Date of birth proof:</label>
                                <asp:DropDownList ID="ddldobproofillterate" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddldobproofillterate_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Voter ID" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Ration Card" Value="2"></asp:ListItem>

                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4" id="divSup_doc" runat="server">
                                <label>Supporting document:</label>
                                <asp:FileUpload ID="fupSSC_TC" runat="server" CssClass="form-control" />
                                <a id="viewFileBtn" href="#" target="_blank" style="display: none; background-color: blue; color: white; padding: 8px; text-decoration: none; border-radius: 5px;">View File</a>
                            </div>


                            <div class="col-sm-4" id="divDob" runat="server">
                                <label id="lblDoB" runat="server"></label>
                                <asp:TextBox ID="txtdateofbirth" runat="server" CssClass="form-control" onkeypress="return false;">
                                </asp:TextBox>
                            </div>



                        </div>


                        <div class="btns " style="padding: 12px 17px; text-align: right">
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-danger" OnClick="btnClear_Click" />
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnSubmit_Click" />

                        </div>


                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnBack" />
            <asp:PostBackTrigger ControlID="btnSubmit" />
            <asp:PostBackTrigger ControlID="btnClear" />
            <asp:PostBackTrigger ControlID="ddldobproofillterate" />
            <asp:PostBackTrigger ControlID="ddlSSC_TC" />
            <asp:PostBackTrigger ControlID="ddllandforland" />
        </Triggers>
    </asp:UpdatePanel>

    <link href="../../Plugins/jQuery/jquery-ui.css" rel="stylesheet" />
    <script src="../../Plugins/jQuery/jquery-ui.js"></script>
    <script type="text/javascript">
        // debugger;
        var date = new Date();
        var currentDate = date.getDate();
        $('[id*=<%=txtMrgDate.ClientID %>]').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: "1800:" + new Date().getFullYear(),
            endDate: "currentDate",
            maxDate: 0,
            dateFormat: "dd/mm/yy",
            autoclose: true
            //maxDate: new Date(currentYear, currentMonth, currentDate)dd/mm/yyyy  yyyy-mm-dd
        });
        $('[id*=<%=txtdateofbirth.ClientID %>]').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: "1800:" + new Date().getFullYear(),
            endDate: "currentDate",
            maxDate: 0,
            dateFormat: "dd/mm/yy",
            autoclose: true
            //maxDate: new Date(currentYear, currentMonth, currentDate)dd/mm/yyyy  yyyy-mm-dd
        });

        // $('.fa-save').attr('hidden', 'hidden');
        //$('.fa-edit').attr('hidden', 'hidden');
    </script>

    <script type="text/javascript">
        function showAlertAndReload() {
            alert("Updated Successfully!");
            window.location.href = window.location.href;
        }
    </script>
    <script type="text/javascript">
        function ToggleFields() {
            var ddlRation = document.getElementById("ddlRationCard");
            var txtRation = document.getElementById("divRationNo");
            var ddlRelation = document.getElementById("divrelation");

            if (ddlRation.value === "Yes" || ddlRation.value === "Select") {
                txtRation.style.display = "block";
                ddlRelation.style.display = "block";
            }
            else {
                txtRation.style.display = "none";
                ddlRelation.style.display = "none";
            }

        }
    </script>

</asp:Content>
