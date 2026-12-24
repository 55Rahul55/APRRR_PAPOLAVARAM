<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="AddHHSMember_GS.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.AddHHSMember_GS" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<script src="../CustomJS/OwneSign.js"></script>--%>
    <script src="/APRRPACK/assets/js/jquery.min.js"></script>
    <link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />
    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/css/Datepicker.js"></script>
    <%--<script src="CustomJS/esignTokenValidation.js"></script>--%>

    <%--RowID:27489--%>

    <style>
        /*.ajax__calendar_days*/
        .ajax_calendar_container {
            position: absolute !important;
            display: block;
            position: fixed !important;
        }

        .ajax__calendar.ajax_calendar_container {
            z-index: 100 !important;
            display: none;
            position: fixed !important;
        }

        .ajax__calendar_body {
            height: 200px !important;
        }

        .main-content {
            overflow: visible !important;
        }

        .ajax__calendar_dayname {
            width: 5px !important;
        }


        .ajax__calendar_container {
            width: 100% !important;
        }
        /*all days*/
        .ajax__calendar {
            width: 20% !important;
        }

        .ajax__calendar_body {
            width: 100% !important;
        }

        /*.ajax__calendar_container TABLE {
            width: 100% !important;
        }*/

        .ajax__calendar_days {
            width: 80% !important;
        }
    </style>

    <style>
        .fixed-table-header {
            background: #556ee6 !important;
            display: none;
        }

        .columns .columns-right button {
            padding: 6px 12px !important;
        }

        .table-striped tbody tr.odd,
        .table-striped tbody tr.even {
            background-color: transparent !important;
        }

        .fixed-table-container thead th .th-inner,
        .fixed-table-container tbody td .th-inner {
            padding: 8px;
            line-height: 24px;
            vertical-align: top;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            color: white !important;
            background-color: #50a5f1 !important;
        }


        .dataTable thead tr {
            background: #556ee6 !important;
            color: #fff !important;
        }

        .iheading {
            position: absolute;
            font-weight: bold;
            color: #0f63ad;
        }

        table#ContentPlaceHolder1_rdodate td input,
        table#ContentPlaceHolder1_rdodate td label {
            margin-right: 10px;
        }

        #ContentPlaceHolder1_lbldate {
            float: left;
            padding-right: 10px;
            font-weight: bold;
        }

        table#ContentPlaceHolder1_rdodate {
            float: left;
        }

        .backing input {
            margin-top: 2px;
        }
    </style>

    <style type="text/css">
        .fixed-table-container {
            height: auto !important;
        }

        .fixed-table-footer .dataTable {
            background: #0f63ad !important;
        }

        /*table.dataTable {
            margin-top: 0px !important;
        }*/


        table#table thead tr th:nth-child(2) div {
            /*width: 50px !important;*/
        }

        table#table thead tr th:nth-child(8) div {
            /*width: 200px !important;*/
        }

        table#table thead tr th:nth-child(3) div {
            /*width: 200px !important;*/
        }

        table#table thead tr th:nth-child(4) div {
            /*width: 200px !important;*/
            white-space: break-spaces !important;
        }

        table#table thead tr th:nth-child(5) div {
            /*width: 200px !important;*/
            white-space: break-spaces !important;
        }
    </style>


    <style>
        .aspNetDisabled {
            pointer-events: all;
            opacity: 0.65;
        }

        .modal-dialog {
            max-width: 1000px;
            margin: 1.75rem auto;
            padding-top: 150px;
        }

        body {
            font-size: 14px;
        }

        .form-control {
            margin-bottom: 20px;
        }

        label {
            /*font-weight: 600;
            font-size: 14px;
            width: 100%;
            background-color: lightgray;
            border-radius: 15px;
            padding-left: 10px;*/
            font-weight: bold;
            font-style: italic;
            /*background-color: #efefef;*/
            border-radius: 5px;
            padding-left: 4px;
            padding-right: 10px;
        }

        .card-style1 {
            min-height: 414px;
        }

        .formmainheading1 {
            background: #ff6a00;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        /**/ /* ===== Scrollbar CSS ===== */
        /* Firefox */
        * {
            scrollbar-width: thin;
            scrollbar-color: green;
            scrollbar-color: #d5ac68 #f1db9d;
            /*scrollbar-width: thin;*/
            -ms-overflow-style: none;
        }

            /* Chrome, Edge, and Safari */
            *::-webkit-scrollbar {
                max-width: 100vw;
                overflow-x: scroll;
                position: relative;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }


            *::-webkit-scrollbar-track {
                background: #ffffff;
            }

            *::-webkit-scrollbar-thumb {
                background-color: #808080;
                border-radius: 10px;
                border: 6px solid #ffffff;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }

        .outer-wrapper {
            overflow-x: auto;
        }


        tr#trAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trAG:hover td label {
                color: white !important;
            }

        tr#trNonAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trNonAG:hover td label {
                color: white !important;
            }

        #ContentPlaceHolder1_grdCattle th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        #ContentPlaceHolder1_grdtrees th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        /*#ContentPlaceHolder1_grdCattle td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_grdCattle tr:first-child {
            display: none;
        }*/

        @media(max-width:480px) {
            .tabbed {
                min-width: 0px !important;
            }
        }
    </style>
    <style>
        .gvFooter {
            background-color: #2c587e !important;
            color: white;
        }

        .tabbed.round ul li.app1a,
        .tabbed.round ul li.app1a:before,
        .tabbed.round ul li.app1a:after {
            background: #ed9841 !important;
        }
    </style>
    <script>              
        function saveDocuments(filecontrolId, columnId,flag,filetick,fileupload) {
            //debugger;
            var fileUpload = $("#ContentPlaceHolder1_" + filecontrolId).get(0);
            var files = fileUpload.files;

            if (files.length === 0) {
                alert("Please select a file.");
                return;
            }
            var file = files[0];
            var filename = file.name;
            var fileExtension = filename.split('.').pop().toLowerCase();

            if (fileExtension !== "pdf" && fileExtension !== "jpg" && fileExtension !== "jpeg") {
                alert("Only PDF and JPG files are allowed.");
                $("#ContentPlaceHolder1_" +filecontrolId).val(null);
                return;
            }

            var columnid = $("#ContentPlaceHolder1_" + columnId).val();
            var data = new FormData();
            data.append(files[0].name, files[0]);
            data.append('ColumnID', columnid);
            $.ajax({
                url: "SESFileUpload.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (result) {
                    //debugger;
                    alert(result);
                    $("#ContentPlaceHolder1_" + flag).val('Y');
                    $('#ContentPlaceHolder1_' + filecontrolId).css("border", "");
                    $('#' + filetick).removeAttr('hidden', 'hidden');                  
                },
                error: function (err) {
                    alert(err.statusText)
                }
            });
            $("#ContentPlaceHolder1_" + filecontrolId).val(null);            
        }
    </script>


    <script>

        function enableGridTextboxes(obj) {

            //debugger;
            var rowdata = obj.parentNode.parentNode;
            if (obj.checked) {
                rowdata.cells[2].firstElementChild.disabled = false;

            }
            else {
                rowdata.cells[2].firstElementChild.disabled = true;
            }
        }


    </script>





    <script>

        function ochangePDForPAF() { //divprefertohabitation divddloptiontype divprefertocolony divprefertomandal 
            //debugger;
            var ddlpdfpaf = $('#ContentPlaceHolder1_ddlpdfpaf').val();
            if (ddlpdfpaf == "2") {
                $('#divprefertomandal').hide();
                $('#divprefertohabitation').hide();
                $('#divddloptiontype').hide();
                $('#divprefertocolony').hide();
            }
            else {
                $('#divprefertomandal').show();
                $('#divprefertohabitation').show();
                $('#divddloptiontype').show();
                $('#divprefertocolony').show();

            }
        }


        function enable(obj, saveID) {
            //debugger;
            disableallotherinputs();
            disableallothersaveicons();
            var myTextbox = $('#ContentPlaceHolder1_' + obj);
            myTextbox.attr('disabled', false);
            // myTextbox.css("border","");
            $('#' + saveID).removeAttr('hidden', 'hidden');
            //disableallediticons();
        }
        function disableallediticons() {
            $('.fa-edit').attr('hidden', 'hidden');
        }
        function disableallothersaveicons() {
            $('.fa-save').attr('hidden', 'hidden');
        }
        function disableallotherinputs() {
            $("#ContentPlaceHolder1_txtnameoffamilymember,#ContentPlaceHolder1_txtfathernamewithsurname,#ContentPlaceHolder1_txtmothernamewithsurname,#ContentPlaceHolder1_ddlreloffamilymemberwithheadoffamily").attr('disabled', true);
            //ddlgender txtaadhar txtphone txtdateofbirth
            $("#ContentPlaceHolder1_ddlgender,#ContentPlaceHolder1_txtaadhar,#ContentPlaceHolder1_txtphone,#ContentPlaceHolder1_txtdateofbirth").attr('disabled', true);
            //ddlcaste ddlsubcaste ddlmarried ddlmarriagecertificate
            $("#ContentPlaceHolder1_ddlcaste,#ContentPlaceHolder1_ddlsubcaste,#ContentPlaceHolder1_ddlmarried,#ContentPlaceHolder1_ddlmarriagecertificate").attr('disabled', true);
            //txtrationcardno ddlpersonwithdisability ddlbankdetails ddlbank
            $("#ContentPlaceHolder1_txtrationcardno,#ContentPlaceHolder1_ddlpersonwithdisability,#ContentPlaceHolder1_ddlbankdetails,#ContentPlaceHolder1_ddlbank").attr('disabled', true);
            //txtbankbranch txtbankaccountnumber txtifsccode ddlvoterid
            $("#ContentPlaceHolder1_txtbankbranch,#ContentPlaceHolder1_txtbankaccountnumber,#ContentPlaceHolder1_txtifsccode,#ContentPlaceHolder1_ddlvoterid").attr('disabled', true);
            //ddldrivinglicence ddlschooltc ddlstudycertificate ddlmarkslist
            $("#ContentPlaceHolder1_ddldrivinglicence, #ContentPlaceHolder1_ddlschooltc,#ContentPlaceHolder1_ddlstudycertificate,#ContentPlaceHolder1_ddlmarkslist").attr('disabled', true);
            //ddlpan ddlpassportnumber ddleducationqualification ddloccupation
            $("#ContentPlaceHolder1_ddlpan,#ContentPlaceHolder1_ddlpassportnumber,#ContentPlaceHolder1_ddleducationqualification,#ContentPlaceHolder1_ddloccupation").attr('disabled', true);
            //txtannualincomeoffamily ddltrees ddlotherassests ddlkitchen 
            //ddltoilet ddlcattleshed ddlpettykiranashop ddlhousecondition 
            //txtelectricity txthousetax txtpanchayat
            $("#ContentPlaceHolder1_txtannualincomeoffamily, #ContentPlaceHolder1_ddltrees,#ContentPlaceHolder1_ddlotherassests,#ContentPlaceHolder1_ddlkitchen").attr('disabled', true);
            $("#ContentPlaceHolder1_ddltoilet, #ContentPlaceHolder1_ddlcattleshed,#ContentPlaceHolder1_ddlpettykiranashop,#ContentPlaceHolder1_ddlhousecondition").attr('disabled', true);
            $("#ContentPlaceHolder1_txtelectricity, #ContentPlaceHolder1_txthousetax,#ContentPlaceHolder1_txtpanchayat").attr('disabled', true);
            //fileaadhaar filefrontration filebackration filehouse
            $("#ContentPlaceHolder1_fileaadhaar, #ContentPlaceHolder1_filefrontration,#ContentPlaceHolder1_filebackration,#ContentPlaceHolder1_filehouse").attr('disabled', true);
            //filepettykiranashop filecattleshed fileelectricityconsumer filetoilets
            $("#ContentPlaceHolder1_filepettykiranashop, #ContentPlaceHolder1_filecattleshed,#ContentPlaceHolder1_fileelectricityconsumer,#ContentPlaceHolder1_filetoilets").attr('disabled', true);
            //filekitchen filetrees fileotheassets filehousetaxassessmentnumber1
            $("#ContentPlaceHolder1_filekitchen, #ContentPlaceHolder1_filetrees,#ContentPlaceHolder1_fileotheassets,#ContentPlaceHolder1_filehousetaxassessmentnumber1").attr('disabled', true);
            //filepersonwithdisability filevoterid filedrivinglicence fileschooltc
            $("#ContentPlaceHolder1_filepersonwithdisability, #ContentPlaceHolder1_filevoterid,#ContentPlaceHolder1_filedrivinglicence,#ContentPlaceHolder1_fileschooltc").attr('disabled', true);
            //filemarkslist filepancard filepassport fileotherstudycertificate
            $("#ContentPlaceHolder1_filemarkslist, #ContentPlaceHolder1_filepancard,#ContentPlaceHolder1_filepassport,#ContentPlaceHolder1_fileotherstudycertificate").attr('disabled', true);
            //filedeathcerificate filebankcerificate filedivorcecerificate filecastecerificate filemarriagecertificate
            $("#ContentPlaceHolder1_filedeathcerificate, #ContentPlaceHolder1_filebankcerificate,#ContentPlaceHolder1_filedivorcecerificate,#ContentPlaceHolder1_filecastecerificate,#ContentPlaceHolder1_filemarriagecertificate").attr('disabled', true);
            //txtresidancelocation txtDate ddlresidonsamedoorno
            $("#ContentPlaceHolder1_txtresidancelocation,#ContentPlaceHolder1_txtDate,#ContentPlaceHolder1_ddlresidonsamedoorno").attr('disabled', true);
            //txtpannumber txtsadaremnumber txtvoterid txtdrivinglicence txtpassport
            $("#ContentPlaceHolder1_txtpannumber,#ContentPlaceHolder1_txtsadaremnumber,#ContentPlaceHolder1_txtvoterid,#ContentPlaceHolder1_txtdrivinglicence,#ContentPlaceHolder1_txtdrivinglicence").attr('disabled', true);
            //ddltypeofdisability ddlskillsknown ddlishavingtradeorbusiness ddltypeofbusiness txtbusinessdescription ddlisownerortenant txtareaofbusinessroom
            $("#ContentPlaceHolder1_ddltypeofdisability,#ContentPlaceHolder1_ddlskillsknown").attr('disabled', true);
            $("#ContentPlaceHolder1_ddlishavingtradeorbusiness,#ContentPlaceHolder1_ddltypeofbusiness,#ContentPlaceHolder1_txtbusinessdescription,#ContentPlaceHolder1_ddlisownerortenant,#ContentPlaceHolder1_txtareaofbusinessroom").attr('disabled', true);

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
     <section class="contact-box">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>
        <!-- E-Sign Popup Start -->
        <div class="modal fade" id="TokenLoomPopUp" tabindex="-1" role="dialog" aria-labelledby="memberModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5>Token Validated</h5>
                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="popup3">
                            <span aria-hidden="true">X</span>
                        </button>
                    </div>
                    <div class="modal-body  ">
                        <!-- Inner Modal start-->
                        <button type="button" class="btn btn-info btn-lg" data-toggle="modal" data-target="#esignModal" style="display: none" id="btnErrorPopup"></button>


                        <!-- Inner Modal End-->
                        <div class="form-group" style="display: none">
                            <label for="ddlTokens">Tokens</label>
                            <div class="input-group mb-3">
                                <select class="form-control" id="ddlTokens">
                                    <option>Select Device</option>
                                </select>
                                <%--<div class="input-group-append">
                    <button class="btn btn-outline-secondary" type="button" runat="server" id="Button2" onclick="callListCHProvider();">Refresh</button>
                </div>--%>
                            </div>
                        </div>
                        <asp:HiddenField ID="hdntokentype" runat="server" />
                        <asp:HiddenField ID="hdnKeyID" runat="server" />
                        <asp:HiddenField ID="hdnbtntype" runat="server" />
                        <asp:HiddenField ID="hfuserid" runat="server" />
                        <input type="hidden" id="hdntokenstatus" />
                        <label id="lblTokenID" style="display: none"></label>
                        <asp:HiddenField ID="hdntokenID" runat="server" />
                        <div class="form-group">
                            <label for="tokenPassword">Password</label>
                            <input type="password" class="form-control" id="tokenPassword" placeholder="Password" />
                        </div>

                        <%--<div id="dataSigningContainer">
                            <div class="form-group">
                                <label for="dataToSign">Remarks of Officer</label>
                                <textarea class="form-control" id="dataToSign" placeholder="Remarks of Officer"></textarea>
                            </div>

                        </div>--%>


                        <div class="form-group">

                            <input id="btnsignmodel" type="button" class="form-control btn btn-primary" style="background: #007bff !important; color: #fff !important;"
                                onclick="callSign();" value="Sign" />

                            <%--<a onclick="closemodel()" class="btn btn-default">Close</a>--%>
                            <%--<asp:Button ID="btnSign" CssClass="btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" runat="server" OnClientClick="return callSign();" OnClick="btnSign_Click" Text="Sign" />--%>

                            <%--            <input type="button" class="form-control btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" onclick="callSign();" value="Sign" />--%>
                        </div>
                        <div class="form-group" id="sdContainer" style="display: none;">
                            <label for="signedData">Signed Data</label>
                            <textarea class="form-control" id="signedData"></textarea>
                            <asp:HiddenField ID="hdnUserData" runat="server" />
                            <button class="form-control btn-dark" onclick="copyFunction('#signedData');">Copy Signed Data</button>
                        </div>
                        <div class="form-group" id="sdPdfContainer" style="display: none;">
                            <label for="signedData">Signed Data</label>
                            <asp:HiddenField ID="hdnsignedData" runat="server" />
                        </div>
                        <div id="divLoading">
                        </div>
                    </div>

                </div>
            </div>
        </div>
        <!-- E-Sign Popup End -->
        <!-- Esign Error start -->
        <div id="esignModal" class="modal fade modal-error" role="dialog">
            <div class="modal-dialog">

                <!-- Modal content-->
                <div class="modal-content inner-popup">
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
        <!-- Esign Error start -->


        <!-- Track updates Start -->
        <div class="modal fade" id="memberModal" tabindex="-1" role="dialog" aria-labelledby="memberModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5>Track of Updates</h5>
                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="popup1">
                            <span aria-hidden="true">X</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <%-- <a href="https://migapdtcp.ap.gov.in/" target="_blank">    </a>--%>
                        <%--  <img src="../../Images/refreshsymbol.png" style="width: 100%;" class="img-responsive" />--%>
                        <%-- <div class="row">
                            <div class="col-xl-12">
                                <div class="card">
                                    <div class="card-body">
                                        <div class="row" id="divtbl">
                                            <div class="col-xl-12">
                                                <div class="table-responsive">
                                                    <div runat="server" style="width: 100%;">
                                                        
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>--%>

                        <%-- <table id="tbltrack" class=""></table>--%>
                        <div class="row">
                            <div id="divbuttons"></div>
                            <%-- <div class="table-responsive1" style="box-shadow: 0px 0px 5px #404040; padding: 10px; overflow-x: scroll; padding-bottom: 0px;">--%>
                            <%--<h6  style="background: #245076; color: #fff; padding: 10px;">First Table </h6>--%>
                            <div class="table-responsive">
                                <table id="tbltracktest" class="table table-bordered dataTable table-striped " cellspacing="0">
                                    <thead>

                                        <tr>
                                            <th>S.No </th>
                                            <th>User </th>
                                            <th>Field Name </th>
                                            <th>Previous Value </th>
                                            <th>Modified Value </th>
                                            <th>Updated Date </th>
                                            <th>SES Survey ID</th>


                                        </tr>

                                    </thead>
                                </table>

                                <%--    </div>--%>
                            </div>
                        </div>

                    </div>

                </div>
            </div>
        </div>
        <!-- Track updates End -->

        <div class="container-fluid">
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
                <%--  --%>


                <!-- Basic Details Start -->

                
                <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-warning pull-right" OnClick="btnback_Click" Style="margin-top: 5px" />
                <br />
                <br />
                <asp:HiddenField runat="server" ID="hdnHHSID" />
                <asp:HiddenField runat="server" ID="hdnrowid" />
                <asp:HiddenField runat="server" ID="hdnuserid" />
                <asp:HiddenField runat="server" ID="hdnfammemberid" />

                <h5 class="formmainheading">Basic Details</h5>

                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblnameoffamilymember">Name of the Family Member <span style="color: red">*</span> &nbsp; :</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txtnameoffamilymember','savenameoffamilymember');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i id="savenameoffamilymember" class='fas fa-save' onclick="return Commonsave('txtnameoffamilymember','hdnnameoffamilymember');" style="color: green;"></i>&nbsp; &nbsp;
                                <i onclick="return TrackUpdates('hdnnameoffamilymember')" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtnameoffamilymember" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnnameoffamilymember" runat="server" Value="6" />


                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblfathernamewithsurname">Father's Name with Surname <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtfathernamewithsurname','savefathernamewithsurname');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i id="savefathernamewithsurname" class='fas fa-save' onclick="return Commonsave('txtfathernamewithsurname','hdnfathernamewithsurname');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnfathernamewithsurname')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtfathernamewithsurname" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTEfather" runat="server"  Enabled="true" TargetControlID="txtfathernamewithsurname" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz " ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnfathernamewithsurname" runat="server" Value="22" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblmothernamewithsurname">Mother's Name with Surname  <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txtmothernamewithsurname','savemothernamewithsurname');" style="color: red;"></i>&nbsp; &nbsp;
                                 <i id="savemothernamewithsurname" class='fas fa-save' onclick="return Commonsave('txtmothernamewithsurname','hdnmothernamewithsurname');" style="color: green;"></i>&nbsp; &nbsp;
                               <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmothernamewithsurname')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtmothernamewithsurname" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBMother" runat="server"  Enabled="true" TargetControlID="txtmothernamewithsurname" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz " ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnmothernamewithsurname" runat="server" Value="23" />
                    </div>
                    <%--<div class="col-sm-4">
                                <label>Revenue Village <span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlRevVillage" runat="server" CssClass="form-control">
                                    <asp:ListItem>Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>--%>
                    <div class="col-sm-3">
                        <%-- <label>Relation of Family Member with Head of Family<span style="color: red">*</span>:</label>--%>
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblreloffamilymemberwithheadoffamily">Relation with Head of Family<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlreloffamilymemberwithheadoffamily','savereloffamilymemberwithheadoffamily');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i id="savereloffamilymemberwithheadoffamily" class='fas fa-save' onclick="return Commonsave('ddlreloffamilymemberwithheadoffamily','hdnreloffamilymemberwithheadoffamily');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnreloffamilymemberwithheadoffamily')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlreloffamilymemberwithheadoffamily" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlreloffamilymemberwithheadoffamily_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnreloffamilymemberwithheadoffamily" runat="server" Value="14" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblgender">Gender <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlgender','savegender');" style="color: red;"></i>&nbsp; &nbsp;
                                 <i id="savegender" class='fas fa-save' onclick="return Commonsave('ddlgender','hdngender');" style="color: green;"></i>&nbsp; &nbsp; 
                            <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdngender')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlgender" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0" Text="select"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Male"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Female"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Others"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdngender" runat="server" Value="7" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblaadhar">Aadhaar No. <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txtaadhar','saveaadhar');" style="color: red;"></i>&nbsp; &nbsp;
                                 <i id="saveaadhar" class='fas fa-save' onclick="return Commonsave('txtaadhar','hdnaadhar');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnaadhar')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtaadhar" runat="server" CssClass="form-control" autocomplete="off" MaxLength="12"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTEaadhaarno" runat="server"  Enabled="true" TargetControlID="txtaadhar" ValidChars="1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnaadhar" runat="server" Value="10" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblphone">Mobile No. <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtphone','savephone');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i id="savephone" class='fas fa-save' onclick="return Commonsave('txtphone','hdnphone');" style="color: green;"></i>&nbsp; &nbsp;
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnphone')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtphone" runat="server" CssClass="form-control" autocomplete="off" MaxLength="10"></asp:TextBox>
                          <ajax:FilteredTextBoxExtender ID="FTEmobile" runat="server"  Enabled="true" TargetControlID="txtphone" ValidChars="1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnphone" runat="server" Value="16" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbldateofbirth">Date Of Birth<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                               <i class='fas fa-edit' onclick="return enable('txtdateofbirth','savedateofbirth');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i id="savedateofbirth" class='fas fa-save' onclick="return Commonsave('txtdateofbirth','hdndateofbirth');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdndateofbirth')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtdateofbirth" runat="server" CssClass="form-control" autocomplete="off" onkeypress="return false;"></asp:TextBox>

                        <asp:HiddenField ID="hdndateofbirth" runat="server" Value="95" />

                    </div>
                </div>

                <%--     <asp:UpdatePanel runat="server" ID="up1" UpdateMode="Always"> 
                        <ContentTemplate>--%>
                <div class="row">

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblcaste">Caste<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlcaste','savecaste');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i id="savecaste" class='fas fa-save' style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdncaste')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlcaste" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlcaste_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdncaste" runat="server" Value="8" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblsubcaste">Sub Caste<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlsubcaste','savesubcaste');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savesubcaste" class='fas fa-save' onclick="return savecastDetails();" style="color: green;"></i>&nbsp; &nbsp;
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnsubcaste')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlsubcaste" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnsubcaste" runat="server" Value="9" />
                    </div> 


                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblmarried">Is Married<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlmarried','savemarried');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savemarried" class='fas fa-save' onclick="return Commonsave('ddlmarried','hdnmarried');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmarried')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlmarried" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Widow/Widower" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Divorced" Value="4"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnmarried" runat="server" Value="24" />
                    </div>
                    <div class="col-sm-3" id="divmarriagecertificateavailable">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblmarriagecertificate">Is Marriage Certificate Available<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlmarriagecertificate','savemarriagecertificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savemarriagecertificate" class='fas fa-save' onclick="return Commonsave('ddlmarriagecertificate','hdnmarriagecertificate');" style="color: green;"></i>&nbsp; &nbsp;
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmarriagecertificate')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlmarriagecertificate" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                            <asp:ListItem Text="No" Value="No"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnmarriagecertificate" runat="server" Value="25" />
                    </div>

                </div>
                <%--  </ContentTemplate>
                       <Triggers>
                           <asp:AsyncPostBackTrigger  ControlID ="ddlcaste"  EventName="SelectedIndexChanged" />
                       </Triggers>
                    </asp:UpdatePanel>--%>

                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblrationcardno">Ration Card No.<span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtrationcardno','saverationcardno');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saverationcardno" class='fas fa-save' onclick="return Commonsave('txtrationcardno','hdnrationcardno');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnrationcardno')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtrationcardno" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBration" runat="server"  Enabled="true" TargetControlID="txtrationcardno" ValidChars="1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnrationcardno" runat="server" Value="11" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbloccupation">Occupation :</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddloccupation','saveoccupation');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveoccupation" class='fas fa-save' onclick="return Commonsave('ddloccupation','hdnoccupation');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnoccupation')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddloccupation" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnoccupation" runat="server" Value="12" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblskillsknown">Skills Known :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlskillsknown','saveskillsknown');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveskillsknown" class='fas fa-save' onclick="return Commonsave('ddlskillsknown','hdnskillsknown');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnskillsknown')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlskillsknown" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnskillsknown" runat="server" Value="28" />
                    </div>

                </div>

                <!-- Basic Details End -->

                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpan">Is PAN Card Available <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpan','savepan');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepan" class='fas fa-save' onclick="return Commonsave('ddlpan','hdnpan');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpan')" class="fa fa-eye"></i>

                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlpan" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpan" runat="server" Value="88" />

                        <div id="divpannumber">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <label id="lblpannumber">PAN <span style="color: red">*</span>:</label>
                                </div>
                                <%--<div>
                                    <i class='fas fa-edit' onclick="return enable('txtpannumber','savepannumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepannumber" class='fas fa-save' onclick="return Commonsave('txtpannumber','hdnpannumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpannumber')" class="fa fa-eye"></i>
                                </div>--%>
                            </div>
                            <asp:TextBox ID="txtpannumber" runat="server" CssClass="form-control" autocomplete="off" placeholder="Enter PAN" MaxLength="10"></asp:TextBox>
                             <ajax:FilteredTextBoxExtender ID="FTEpan" runat="server"  Enabled="true" TargetControlID="txtpannumber" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890" ></ajax:FilteredTextBoxExtender>
                            <asp:HiddenField ID="hdnpannumber" runat="server" Value="106" />
                        </div>
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpersonwithdisability">Is Persons With Disability <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpersonwithdisability','savepersonwithdisability');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepersonwithdisability" class='fas fa-save' onclick="return Commonsave('ddlpersonwithdisability','hdnpersonwithdisability');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpersonwithdisability')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlpersonwithdisability" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpersonwithdisability" runat="server" Value="13" />

                        <div id="divsadaremnumber">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <label id="lblsadaremnumber">SADAREM Number <span style="color: red">*</span>:</label>
                                </div>
                                <%--<div>
                                    <i class='fas fa-edit' onclick="return enable('txtsadaremnumber','savesadaremnumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savesadaremnumber" class='fas fa-save' onclick="return Commonsave('txtsadaremnumber','hdnsadaremnumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnsadaremnumber')" class="fa fa-eye"></i>
                                </div>--%>
                            </div>
                            <asp:TextBox ID="txtsadaremnumber" runat="server" CssClass="form-control" autocomplete="off" placeholder="Enter SADAREM Number"></asp:TextBox>
                            <ajax:FilteredTextBoxExtender ID="FTBSadarem" runat="server"  Enabled="true" TargetControlID="txtsadaremnumber" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890" ></ajax:FilteredTextBoxExtender>
                            <asp:HiddenField ID="hdnsadaremnumber" runat="server" Value="103" />
                        </div>
                    </div>
                    <div class="col-sm-3" id="divtypeofdisablility">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbltypeofdisability">Type of Disability <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddltypeofdisability','savetypeofdiability');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savetypeofdiability" class='fas fa-save' onclick="return Commonsave('ddltypeofdisability','hdntypeofdisability');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdntypeofdisability')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddltypeofdisability" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdntypeofdisability" runat="server" Value="102" />

                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbldrivinglicence">Is Driving Licence Available <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddldrivinglicence','savedrivinglicence');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savedrivinglicence" class='fas fa-save' onclick="return Commonsave('ddldrivinglicence','hdndrivinglicence');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdndrivinglicence')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddldrivinglicence" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdndrivinglicence" runat="server" Value="84" />

                        <div id="divdrivinglicence">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <label id="lbldrivinglicencenumber">Driving Licence <span style="color: red">*</span>:</label>
                                </div>
                                <%--<div>
                                    <i class='fas fa-edit' onclick="return enable('txtdrivinglicence','savedrivinglicencenumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savedrivinglicencenumber" class='fas fa-save' onclick="return Commonsave('txtdrivinglicence','hdndrivinglicencenumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdndrivinglicencenumber')" class="fa fa-eye"></i>
                                </div>--%>
                            </div>
                            <asp:TextBox ID="txtdrivinglicence" runat="server" CssClass="form-control" autocomplete="off" placeholder="Enter Driving Licence"></asp:TextBox>
                            <ajax:FilteredTextBoxExtender ID="FTBdrivinglicence" runat="server"  Enabled="true" TargetControlID="txtdrivinglicence" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"></ajax:FilteredTextBoxExtender>
                            <asp:HiddenField ID="hdndrivinglicencenumber" runat="server" Value="105" />
                        </div>
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblispassportnumberavailable">Is Passport Available <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpassportnumber','savepassportnumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepassportnumber" class='fas fa-save' onclick="return Commonsave('ddlpassportnumber','hdnpassportnumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpassportnumber')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlpassportnumber" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpassportnumber" runat="server" Value="89" />
                        <div id="divpassportnumber">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <label id="lblpassportnumber">Passport Number <span style="color: red">*</span>:</label>
                                </div>
                                <%--<div>
                                    <i class='fas fa-edit' onclick="return enable('txtpassport','savepassport');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepassport" class='fas fa-save' onclick="return Commonsave('txtpassport','hdnpassport');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpassport')" class="fa fa-eye"></i>
                                </div>--%>
                            </div>
                            <asp:TextBox ID="txtpassport" runat="server" CssClass="form-control" autocomplete="off" placeholder="Enter Passport Number"></asp:TextBox>
                            <ajax:FilteredTextBoxExtender ID="FTBpassport" runat="server"  Enabled="true" TargetControlID="txtpassport" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890" ></ajax:FilteredTextBoxExtender>
                            <asp:HiddenField ID="hdnpassport" runat="server" Value="107" />
                        </div>
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblisvoteridavailable">Is Voter ID Available <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlvoterid','savevoterid');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savevoterid" class='fas fa-save' onclick="return Commonsave('ddlvoterid','hdnvoterid');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnvoterid')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlvoterid" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnvoterid" runat="server" Value="83" />

                        <div id="divvoteridnumber">
                            <div class="d-flex justify-content-between">
                                <div>
                                    <label id="lblvoterid">Voter ID <span style="color: red">*</span>:</label>
                                </div>
                                <%--<div>
                                    <i class='fas fa-edit' onclick="return enable('txtvoterid','savevoteridnumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savevoteridnumber" class='fas fa-save' onclick="return Commonsave('txtvoterid','hdnvoteridnumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnvoteridnumber')" class="fa fa-eye"></i>
                                </div>--%>
                            </div>
                            <asp:TextBox ID="txtvoterid" runat="server" CssClass="form-control" autocomplete="off" placeholder="Enter Voter ID"></asp:TextBox>
                            <ajax:FilteredTextBoxExtender ID="FTBvoterid" runat="server"  Enabled="true" TargetControlID="txtvoterid" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"></ajax:FilteredTextBoxExtender>
                            <asp:HiddenField ID="hdnvoteridnumber" runat="server" Value="104" />
                        </div>
                    </div>
                </div>
                <!-- Education Details Start -->
                <h5 class="formmainheading">Education Details</h5>
                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbleducationqualification">Education Qualification <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddleducationqualification','saveeducationqualification');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveeducationqualification" class='fas fa-save' onclick="return Commonsave('ddleducationqualification','hdneducationqualification');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdneducationqualification')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddleducationqualification" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdneducationqualification" runat="server" Value="15" />
                    </div>



                    <div class="col-sm-3" id="divmarklistavailabile">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblmarkslist">Is Marks List Available <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlmarkslist','savemarkslist');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savemarkslist" class='fas fa-save' onclick="return Commonsave('ddlmarkslist','hdnmarkslist');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmarkslist')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlmarkslist" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnmarkslist" runat="server" Value="87" />
                    </div>
                    <div class="col-sm-3" id="divschooltcavailabile">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblschooltc">Is School TC Available <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlschooltc','saveschooltc');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveschooltc" class='fas fa-save' onclick="return Commonsave('ddlschooltc','hdnschooltc');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnschooltc')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlschooltc" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnschooltc" runat="server" Value="85" />
                    </div>
                    <div class="col-sm-3" id="divstudycertavailabile">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblstudycertificate">Any Other Study Cert. Available <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlstudycertificate','savestudycertificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savestudycertificate" class='fas fa-save' onclick="return Commonsave('ddlstudycertificate','hdnstudycertificate');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnstudycertificate')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlstudycertificate" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnstudycertificate" runat="server" Value="86" />
                    </div>

                </div>

                <!-- Education Details End -->

                <!-- Bank Details Start -->
                <h5 class="formmainheading">Bank Details</h5>
                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbankdetails">Is Bank Details Available <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlbankdetails','savebankdetails');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savebankdetails" class='fas fa-save' onclick="return Commonsave('ddlbankdetails','hdnbankdetails');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbankdetails')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlbankdetails" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnbankdetails" runat="server" Value="17" />
                    </div>
                    <div class="col-sm-3" id="divbankname">

                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbank">Name of Bank <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlbank','savebank');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savebank" class='fas fa-save' onclick="return Commonsave('ddlbank','hdnbank');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbank')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlbank" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnbank" runat="server" Value="18" />
                    </div>

                    <div class="col-sm-3" id="divbankbranch">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbankbranch">Name of Bank Branch <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtbankbranch','savebankbranch');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savebankbranch" class='fas fa-save' onclick="return Commonsave('txtbankbranch','hdnbankbranch');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbankbranch')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox ID="txtbankbranch" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBbankbranch" runat="server"  Enabled="true" TargetControlID="txtbankbranch" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnbankbranch" runat="server" Value="19" />
                    </div>

                    <div class="col-sm-3" id="divaccountnumber">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbankaccountnumber">Bank Account Number <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txtbankaccountnumber','savebankaccountnumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savebankaccountnumber" class='fas fa-save' onclick="return Commonsave('txtbankaccountnumber','hdnbankaccountnumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbankaccountnumber')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox ID="txtbankaccountnumber" runat="server" autocomplete="off" CssClass="form-control" MaxLength="50"></asp:TextBox>
                         <ajax:FilteredTextBoxExtender ID="FTEbankaccountno" runat="server"  Enabled="true" TargetControlID="txtbankaccountnumber" ValidChars="1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnbankaccountnumber" runat="server" Value="20" />
                    </div>
                    <div class="col-sm-3" id="divifsc">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblifsccode">IFSC Code <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtifsccode','saveifsccode');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveifsccode" class='fas fa-save' onclick="return Commonsave('txtifsccode','hdnifsccode');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnifsccode')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox ID="txtifsccode" runat="server" autocomplete="off" CssClass="form-control" MaxLength="11"></asp:TextBox>
                         <ajax:FilteredTextBoxExtender ID="FTEifsc" runat="server"  Enabled="true" TargetControlID="txtifsccode" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnifsccode" runat="server" Value="21" />
                    </div>
                </div>

                <!-- Bank Details End -->


                <!-- Business Details Start -->
                <h5 class="formmainheading">Business Details</h5>
                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblishavingtradeorbusiness">Is Having Trade or Business <span style="color: red">*</span>:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlishavingtradeorbusiness','saveishavingtradeorbusiness');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveishavingtradeorbusiness" class='fas fa-save' onclick="return Commonsave('ddlishavingtradeorbusiness','hdnishavingtradeorbusiness');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnishavingtradeorbusiness')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlishavingtradeorbusiness" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnishavingtradeorbusiness" runat="server" Value="108" />
                    </div>

                    <div class="col-sm-3" id="divtypeofbusiness">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbltypeofbusiness">Type of Business <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddltypeofbusiness','savetypeofbusiness');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savetypeofbusiness" class='fas fa-save' onclick="return Commonsave('ddltypeofbusiness','hdntypeofbusiness');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdntypeofbusiness')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddltypeofbusiness" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdntypeofbusiness" runat="server" Value="109" />
                    </div>


                    <div class="col-sm-3" id="divbusinessdescription">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbusinessdescription">Business Description <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtbusinessdescription','savebusinessdescription');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savebusinessdescription" class='fas fa-save' onclick="return Commonsave('txtbusinessdescription','hdnbusinessdescription');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbusinessdescription')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox runat="server" ID="txtbusinessdescription" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnbusinessdescription" runat="server" Value="110" />
                    </div>
                    <div class="col-sm-3" id="divisownerortenant">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblisownerortenant">Is Owner or Tenant <span style="color: red">*</span>:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlisownerortenant','saveisownerortenant');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveisownerortenant" class='fas fa-save' onclick="return Commonsave('ddlisownerortenant','hdnisownerortenant');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnisownerortenant')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:DropDownList ID="ddlisownerortenant" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Owner" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Tenant" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnisownerortenant" runat="server" Value="111" />
                    </div>


                    <div class="col-sm-3" id="divareaofbusinessroom">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblareaofbusinessroom">Area of Business Room :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtareaofbusinessroom','saveareaofbusinessroom');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveareaofbusinessroom" class='fas fa-save' onclick="return Commonsave('txtareaofbusinessroom','hdnareaofbusinessroom');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnareaofbusinessroom')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox runat="server" ID="txtareaofbusinessroom" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBareaofbusinessroom" runat="server"  Enabled="true" TargetControlID="txtareaofbusinessroom" ValidChars="1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnareaofbusinessroom" runat="server" Value="112" />
                    </div>
                </div>

                <!-- Business Details End -->

                <!-- House Level Details Start -->

                <h5 class="formmainheading">House Details </h5>

                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpanchayat">Panchayat Door Number :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtpanchayat','savepanchayat');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepanchayat" class='fas fa-save' onclick="return Commonsave('txtpanchayat','hdnpanchayat');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpanchayat')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtpanchayat" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBpanchayat" runat="server"  Enabled="true" TargetControlID="txtpanchayat" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890/- "></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnpanchayat" runat="server" Value="35" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblhousetax">House Tax Assessment No. :</label>

                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txthousetax','savehousetax');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savehousetax" class='fas fa-save' onclick="return Commonsave('txthousetax','hdnhousetax');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnhousetax')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox ID="txthousetax" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBhousetax" runat="server"  Enabled="true" TargetControlID="txthousetax" ValidChars="1234567890"></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnhousetax" runat="server" Value="36" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblelectricity">Electricity Consumer Number :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtelectricity','saveelectricity');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveelectricity" class='fas fa-save' onclick="return Commonsave('txtelectricity','hdnelectricity');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnelectricity')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox ID="txtelectricity" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBelectricity" runat="server"  Enabled="true" TargetControlID="txtelectricity" ValidChars="1234567890"></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnelectricity" runat="server" Value="37" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblhousecondition">House Construction Type:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlhousecondition','savehousecondition');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savehousecondition" class='fas fa-save' onclick="return Commonsave('ddlhousecondition','hdnhousecondition');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnhousecondition')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlhousecondition" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnhousecondition" runat="server" Value="38" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpettykiranashop">Is  Petty Shop/ Kirana Shop Available :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlpettykiranashop','savepettykiranashop');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savepettykiranashop" class='fas fa-save' onclick="return Commonsave('ddlpettykiranashop','hdnpettykiranashop');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpettykiranashop')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlpettykiranashop" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpettykiranashop" runat="server" Value="90" />
                    </div>


                    <div class="col-sm-3" id="Iscattleshedavaialable">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblcattleshed">Is Cattle Shed Available:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlcattleshed','savecattleshed');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savecattleshed" class='fas fa-save' onclick="return Commonsave('ddlcattleshed','hdncattleshed');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdncattleshed')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlcattleshed" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdncattleshed" runat="server" Value="39" />

                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbltoilet">Is Toilet Available:</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddltoilet','savetoilet');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savetoilet" class='fas fa-save' onclick="return Commonsave('ddltoilet','hdntoilet');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdntoilet')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddltoilet" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdntoilet" runat="server" Value="91" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblkitchen">Is Kitchen Available:</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlkitchen','savekitchen');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savekitchen" class='fas fa-save' onclick="return Commonsave('ddlkitchen','hdnkitchen');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnkitchen')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlkitchen" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnkitchen" runat="server" Value="92" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblotherassests">Any Other Assets :</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('ddlotherassests','saveotherassests');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveotherassests" class='fas fa-save' onclick="return Commonsave('ddlotherassests','hdnotherassests');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnotherassests')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlotherassests" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnotherassests" runat="server" Value="94" />
                    </div>

              <%--      <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbltrees">Is Trees Available in the Premises:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddltrees','savetrees');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savetrees" class='fas fa-save' onclick="return Commonsave('ddltrees','hdntrees');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdntrees')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddltrees" Enabled="false" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdntrees" runat="server" Value="93" />
                    </div>--%>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblannualincomeoffamily">Annual Income of Family :</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txtannualincomeoffamily','saveannualincomeoffamily');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveannualincomeoffamily" class='fas fa-save' onclick="return Commonsave('txtannualincomeoffamily','hdnannualincomeoffamily');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnannualincomeoffamily')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:TextBox runat="server" ID="txtannualincomeoffamily" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBannualincomeoffamily" runat="server"  Enabled="true" TargetControlID="txtannualincomeoffamily" ValidChars="1234567890" ></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnannualincomeoffamily" runat="server" Value="40" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblresidonsamedoorno">Residing on same Door No. :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('ddlresidonsamedoorno','saveresidonsamedoorno');" style="color: red;"></i>&nbsp; &nbsp;
                          <i id="saveresidonsamedoorno" class='fas fa-save' onclick="return Commonsave('ddlresidonsamedoorno','hdnresidonsamedoorno');" style="color: green;"></i>&nbsp; &nbsp;
                          <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnresidonsamedoorno')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>
                        <asp:DropDownList ID="ddlresidonsamedoorno" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnresidonsamedoorno" runat="server" Value="96" />
                    </div>

                    <div class="col-sm-3" id="divcalander" style="display: none">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblDate">Since When? :</label>
                            </div>
                           <%-- <div>
                                <i class='fas fa-edit' onclick="return enable('txtDate','saveDate');" style="color: red;"></i>&nbsp; &nbsp;
                                     <i id="saveDate" class='fas fa-save' onclick="return Commonsave('txtDate','hdndate');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdndate')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox ID="txtDate" runat="server" Style="margin: 0px;"
                            CssClass="form-control" AutoComplete="off" onkeypress="return false;"></asp:TextBox>
                        <asp:HiddenField ID="hdndate" runat="server" Value="97" />

                    </div>

                    <div class="col-sm-3" id="divresidencelocation" style="display: none">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblresidancelocation">Residance Location :</label>
                            </div>
                            <%--<div>
                                <i class='fas fa-edit' onclick="return enable('txtresidancelocation','saveresidancelocation');" style="color: red;"></i>&nbsp; &nbsp;
                          <i id="saveresidancelocation" class='fas fa-save' onclick="return Commonsave('txtresidancelocation','hdnresidancelocation');" style="color: green;"></i>&nbsp; &nbsp;
                          <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnresidancelocation')" class="fa fa-eye"></i>
                            </div>--%>
                        </div>

                        <asp:TextBox ID="txtresidancelocation" runat="server" Style="margin: 0px;" TextMode="MultiLine"
                            CssClass="form-control" AutoComplete="off"></asp:TextBox>
                        <ajax:FilteredTextBoxExtender ID="FTBresidancelocation" runat="server"  Enabled="true" TargetControlID="txtresidancelocation" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890,. "></ajax:FilteredTextBoxExtender>
                        <asp:HiddenField ID="hdnresidancelocation" runat="server" Value="98" />

                    </div>

                



                   
                    <div class="row">
                        <div class="col-sm-3"></div>
                        <div class="col-sm-6">
                            <label id="lblremarks">Remarks :</label>
                            <asp:TextBox ID="txtremarks" runat="server" autocomplete="off" TextMode="MultiLine" Height="80%" CssClass="form-control"></asp:TextBox>
                            <ajax:FilteredTextBoxExtender ID="FTBremarks" runat="server"  Enabled="true" TargetControlID="txtremarks" ValidChars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" ></ajax:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-3"></div>
                    </div>


                    <div class="row" runat="server" visible="false" style="display: none">
                        <div class="col-sm-3">
                            <label>Is PDF or PAF :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView37" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:DropDownList ID="ddlpdfpaf" onchange="return ochangePDForPAF();" runat="server" CssClass="form-control">
                                <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                <asp:ListItem Text="PDF" Value="1"></asp:ListItem>
                                <asp:ListItem Text="PAF" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-3" id="divprefertomandal">
                            <label>Preferto Mandal :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView38" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:TextBox ID="txtprefertomandal" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>

                        </div>

                        <div class="col-sm-3" id="divprefertohabitation">
                            <label>Preferto Habitations :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView39" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:TextBox ID="txtprefertohabitation" autocomplete="off" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-sm-3" id="divprefertocolony">
                            <label>Preferto Colony :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView40" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:TextBox ID="txtprefertocolony" runat="server" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-sm-3" id="divddloptiontype">
                            <label>Option Type :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView41" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:DropDownList ID="ddloptiontype" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>

                    </div>
                    <%--  <div class="row">
                        <div class="col-sm-4"></div>
                        <div class="col-sm-4">
                            <asp:Button ID="btnsave" runat="server" Text="Update Details" CssClass="btn btn-success pull-right" Width="100%" Style="margin-top: 20px" />
                        </div>

                        <div class="col-sm-4"></div>
                    </div>--%>
                </div>

                <br />
                <!-- House Level Details End -->

                <!-- Document Details Start -->

                <h5 class="formmainheading">Documents</h5>
                <%--   <asp:Image runat="server" ID="imghouse" visible="false"/>--%>
                <%--<iframe id="image" runat="server"  scrolling="no"   width="100%" height="100%" class="" style="overflow:hidden"  seamless="seamless"></iframe>--%>
                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblaadhaarfile">Aadhaar Card<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <%--TrackUpdatesforDocuments --%>
                                 <i   id="savefileaadhaar" class='fas fa-upload' onclick="return saveDocuments('fileaadhaar','hdnfileaadhaar','hdnfileaadhaarflag','aadhaaruploaded','savefileaadhaar');" style="color: blue;"></i>&nbsp; &nbsp;
                               <i  id="aadhaaruploaded" class='fas fa-check'  style="color: green;" ></i>&nbsp; &nbsp;
                               <%-- <asp:LinkButton ID="lnkaadhar" runat="server" class='fas fa-save' style="color: green;" OnClick="lnkaadhar_Click"></asp:LinkButton> &nbsp; &nbsp;  --%>
                              
                                 <%-- <i onclick="return TrackUpdatesforDocuments('hdnfileaadhaar');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlaadhaar" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileaadhaar" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfileaadhaar" runat="server" Value="51" />
                        <asp:HiddenField ID="hdnfileaadhaarflag" runat="server" />

                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblfrontrationfile">Front Ration Card<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilefrontration" class='fas fa-upload' onclick="return saveDocuments('filefrontration','hdnfilefrontration','hdnfilefrontrationflag','frontrationuploaded','savefilefrontration');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="frontrationuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                               <%--  <i onclick="return TrackUpdatesforDocuments('hdnfilefrontration');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlfrontrationcardfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filefrontration" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilefrontration" runat="server" Value="61" />
                        <asp:HiddenField ID="hdnfilefrontrationflag" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbackrationfile">Back Ration Card<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilebackration" class='fas fa-upload' onclick="return saveDocuments('filebackration','hdnfilebackration','hdnfilebackrationflag','backrationuploaded','savefilebackration');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="backrationuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                               <%--   <asp:HyperLink ID="hlbackrationcardfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                                <%--<i onclick="return TrackUpdatesforDocuments('hdnfilebackration');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filebackration" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilebackration" runat="server" Value="66" />
                        <asp:HiddenField ID="hdnfilebackrationflag" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                               <label id="lblhousefile">House<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilehouse" class='fas fa-upload' onclick="return saveDocuments('filehouse','hdnfilehouse','hdnfilehouseflag','housefileuploaded','savefilehouse');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="housefileuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                               <%--  <i onclick="return TrackUpdatesforDocuments('hdnfilehouse');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlhousefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>



                        <asp:FileUpload ID="filehouse" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilehouse" runat="server" Value="45" />
                         <asp:HiddenField ID="hdnfilehouseflag" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divpettykiranashop" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpettykiranashopfile">Petty Shop/Kirana Shop <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilepettykiranashop" class='fas fa-upload' onclick="return saveDocuments('filepettykiranashop','hdnfilepettykiranashop','hdnfilepettykiranashopflag','krinamfileuploaded','savefilepettykiranashop');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="krinamfileuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                            <%--  <i onclick="return TrackUpdatesforDocuments('hdnfilepettykiranashop');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--<asp:HyperLink ID="hlpettykiranashop" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepettykiranashop" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilepettykiranashop" runat="server" Value="46" />
                        <asp:HiddenField ID="hdnfilepettykiranashopflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divcattleshed" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblcattleshedfile">Cattle Shed <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilecattleshed" class='fas fa-upload' onclick="return saveDocuments('filecattleshed','hdnfilecattleshed','hdnfilecattleshedflag','filecattlesheduploaded','savefilecattleshed');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filecattlesheduploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp;
                                <%-- <i onclick="return TrackUpdatesforDocuments('hdnfilecattleshed');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlcattleshedfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filecattleshed" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilecattleshed" runat="server" Value="47" />
                        <asp:HiddenField ID="hdnfilecattleshedflag" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                               <label id="lblelectricityconsumerfile">Electricity Consumer <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                              <i id="savefileelectricityconsumer" class='fas fa-upload' onclick="return saveDocuments('fileelectricityconsumer','hdnfileelectricityconsumer','hdnfileelectricityconsumerflag','fileelectricityconsumeruploaded','savefileelectricityconsumer');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="fileelectricityconsumeruploaded" class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                 <%--     <i onclick="return TrackUpdatesforDocuments('hdnfileelectricityconsumer');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:LinkButton ID="lnkelectricityfile" runat="server" style="color: dodgerblue; font-size: x-large" Visible="false" class="fa fa-eye" OnClientClick="window.document.forms[0].target='_blank';"   OnClick="lnkelectricityfile_Click"></asp:LinkButton>--%>
                                <%--<asp:HyperLink ID="hlelectricityfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileelectricityconsumer" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfileelectricityconsumer" runat="server" Value="50" />
                        <asp:HiddenField ID="hdnfileelectricityconsumerflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divtoilet" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbltoiletsfile">Toilets <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                               <i id="savefiletoilets" class='fas fa-upload' onclick="return saveDocuments('filetoilets','hdnfiletoilets','hdnfiletoiletsflag','toiletuploaded','savefiletoilets');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="toiletuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp;
                                  <%-- <i onclick="return TrackUpdatesforDocuments('hdnfiletoilets');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--  <asp:HyperLink ID="hltoiletfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filetoilets" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfiletoilets" runat="server" Value="43" />
                        <asp:HiddenField ID="hdnfiletoiletsflag" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divkitchen" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblkitchenfile">Kitchen <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilekitchen" class='fas fa-upload' onclick="return saveDocuments('filekitchen','hdnfilekitchen','hdnfilekitchenflag','filekitchenuploaded','savefilekitchen');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filekitchenuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp;
                                 <%--    <i onclick="return TrackUpdatesforDocuments('hdnfilekitchen');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--  <asp:HyperLink ID="hlkitchenfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filekitchen" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilekitchen" runat="server" Value="42" />
                        <asp:HiddenField ID="hdnfilekitchenflag" runat="server" />
                    </div>

            <%--        <div class="col-sm-3" id="divtrees" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Trees :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filetrees','savefiletrees');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="savefiletrees" class='fas fa-save' onclick="return saveDocuments('filetrees','hdnfiletrees');" style="color: green;"></i>&nbsp; &nbsp;
                              <i onclick="return TrackUpdatesforDocuments('hdnfiletrees');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>
                              
                            </div>
                        </div>

                        <asp:FileUpload ID="filetrees" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfiletrees" runat="server" Value="44" />

                        <i id="hlfiletrees" cssclass="btn btn-primary" runat="server" visible="false">View / Download</i>
                    </div>--%>

                    <div class="col-sm-3" id="divotherassets" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblotheassetsfile">Other Assets  <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefileotheassets" class='fas fa-upload' onclick="return saveDocuments('fileotheassets','hdnfileotheassets','hdnfileotheassetsflag','fileotheassetsuploaded','savefileotheassets');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="fileotheassetsuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                               <%--  <i onclick="return TrackUpdatesforDocuments('hdnfileotheassets');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--<asp:HyperLink ID="hlotherassetsfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileotheassets" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfileotheassets" runat="server" Value="48" />
                        <asp:HiddenField ID="hdnfileotheassetsflag" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblhousetaxassessmentnumber1file">House Tax Assessment No.  <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                               <i id="savefilehousetaxassessmentnumber1" class='fas fa-upload' onclick="return saveDocuments('filehousetaxassessmentnumber1','hdnfilehousetaxassessmentnumber1','hdnfilehousetaxassessmentnumber1flag','filehousetaxassessmentnumber1uploaded','savefilehousetaxassessmentnumber1');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filehousetaxassessmentnumber1uploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                <%-- <i onclick="return TrackUpdatesforDocuments('hdnfilehousetaxassessmentnumber1');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--   <asp:HyperLink ID="hlhousetaxassessmentnumber1file" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filehousetaxassessmentnumber1" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilehousetaxassessmentnumber1" runat="server" Value="49" />
                        <asp:HiddenField ID="hdnfilehousetaxassessmentnumber1flag" runat="server" />
                    </div>




                    <%--                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-2 :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i ID="hlDocumentView" runat="server" style="color: dodgerblue; font-size: x-large"  CssClass="fa fa-eye"></i>
                        <asp:FileUpload ID="filehousetaxassessmentnumber2" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-3 :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i ID="hlDocumentView" runat="server" style="color: dodgerblue; font-size: x-large"  CssClass="fa fa-eye"></i>
                        <asp:FileUpload ID="filehousetaxassessmentnumber3" CssClass="form-control" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <label>House Tax Assessment Number-4 :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i ID="hlDocumentView" runat="server" style="color: dodgerblue; font-size: x-large"  CssClass="fa fa-eye"></i>
                        <asp:FileUpload ID="filehousetaxassessmentnumber4" CssClass="form-control" runat="server" />
                    </div>--%>

                    <div class="col-sm-3" id="divdisability" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpersonwithdisabilityfile">Persons With Disability <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilepersonwithdisability" class='fas fa-upload' onclick="return saveDocuments('filepersonwithdisability','hdnfilepersonwithdisability','hdnfilepersonwithdisabilityflag','filepersonwithdisabilityuploaded','savefilepersonwithdisability');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filepersonwithdisabilityuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                           <%-- <i onclick="return TrackUpdatesforDocuments('hdnfilepersonwithdisability');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlpersonwithdisabilityfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepersonwithdisability" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilepersonwithdisability" runat="server" Value="58" />
                        <asp:HiddenField ID="hdnfilepersonwithdisabilityflag" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divvoter" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblvoteridfile">Voter Id <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilevoterid" class='fas fa-upload' onclick="return saveDocuments('filevoterid','hdnfilevoterid','hdnfilevoteridflag','filevoteriduploaded','savefilevoterid');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filevoteriduploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                 <%--<i onclick="return TrackUpdatesforDocuments('hdnfilevoterid');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--   <asp:HyperLink ID="hlvoteridfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filevoterid" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilevoterid" runat="server" Value="54" />
                        <asp:HiddenField ID="hdnfilevoteridflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divdriving" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbldrivinglicencefile">Driving Licence <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefiledrivinglicence" class='fas fa-upload' onclick="return saveDocuments('filedrivinglicence','hdnfiledrivinglicence','hdnfiledrivinglicenceflag','filedrivinglicenceuploaded','savefiledrivinglicence');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filedrivinglicenceuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                 <%--<i onclick="return TrackUpdatesforDocuments('hdnfiledrivinglicence');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--    <asp:HyperLink ID="hldrivinglicencefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filedrivinglicence" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfiledrivinglicence" runat="server" Value="55" />
                        <asp:HiddenField ID="hdnfiledrivinglicenceflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divschooltc" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblschooltcfile">School TC <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefileschooltc" class='fas fa-upload' onclick="return saveDocuments('fileschooltc','hdnfileschooltc','hdnfileschooltcflag','fileschooltcuploaded','savefileschooltc');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="fileschooltcuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                              <%--  <i onclick="return TrackUpdatesforDocuments('hdnfileschooltc');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--<asp:HyperLink ID="hlschooltcfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileschooltc" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfileschooltc" runat="server" Value="56" />
                        <asp:HiddenField ID="hdnfileschooltcflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divmarkslist" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblmarkslistfile">Marks List <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilemarkslist" class='fas fa-upload' onclick="return saveDocuments('filemarkslist','hdnfilemarkslist','hdnfilemarkslistflag','filemarkslistuploaded','savefilemarkslist');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filemarkslistuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                <%--  <i onclick="return TrackUpdatesforDocuments('hdnfilemarkslist');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--  <asp:HyperLink ID="hlmarkslistfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filemarkslist" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilemarkslist" runat="server" Value="57" />
                        <asp:HiddenField ID="hdnfilemarkslistflag" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divpan" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpancardfile">Pan Card <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilepancard" class='fas fa-upload' onclick="return saveDocuments('filepancard','hdnfilepancard','hdnfilepancardflag','filepancarduploaded','savefilepancard');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filepancarduploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                <%-- <i onclick="return TrackUpdatesforDocuments('hdnfilepancard');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlpancardfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepancard" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilepancard" runat="server" Value="59" />
                        <asp:HiddenField ID="hdnfilepancardflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divpassport" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblpassportfile">Passport  <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilepassport" class='fas fa-upload' onclick="return saveDocuments('filepassport','hdnfilepassport','hdnfilepassportflag','filepassportuploaded','savefilepassport');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filepassportuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                <%--  <i onclick="return TrackUpdatesforDocuments('hdnfilepassport');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--  <asp:HyperLink ID="hlpassportfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepassport" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilepassport" runat="server" Value="53" />
                        <asp:HiddenField ID="hdnfilepassportflag" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divother" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblotherstudycertificatefile">Other Study Certificate  <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefileotherstudycertificate" class='fas fa-upload' onclick="return saveDocuments('fileotherstudycertificate','hdnfileotherstudycertificate','hdnfileotherstudycertificateflag','fileotherstudycertificateuploaded','savefileotherstudycertificate');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="fileotherstudycertificateuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                              <%--<i onclick="return TrackUpdatesforDocuments('hdnfileotherstudycertificate');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--<asp:HyperLink ID="hlotherstudycertificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileotherstudycertificate" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfileotherstudycertificate" runat="server" Value="64" />
                        <asp:HiddenField ID="hdnfileotherstudycertificateflag" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divmarriagecertificate" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblmarriagecertificatefile">Marriage Certificate  <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilemarriagecertificate" class='fas fa-upload' onclick="return saveDocuments('filemarriagecertificate','hdnfilemarriagecertificate','hdnfilemarriagecertificateflag','filemarriagecertificateuploaded','savefilemarriagecertificate');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filemarriagecertificateuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                             <%-- <i onclick="return TrackUpdatesforDocuments('hdnfilemarriagecertificate');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--    <asp:HyperLink ID="hlmarriagecertificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filemarriagecertificate" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilemarriagecertificate" runat="server" Value="52" />
                        <asp:HiddenField ID="hdnfilemarriagecertificateflag" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divcastecertificate" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblcastecerificatefile">Caste Certificate <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilecastecerificate" class='fas fa-upload' onclick="return saveDocuments('filecastecerificate','hdnfilecastecerificate','hdnfilecastecerificateflag','filecastecerificateuploaded','savefilecastecerificate');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filecastecerificateuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                               <%--<i onclick="return TrackUpdatesforDocuments('hdnfilecastecerificate');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hlcastecerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filecastecerificate" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilecastecerificate" runat="server" Value="60" />
                        <asp:HiddenField ID="hdnfilecastecerificateflag" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divdivorcecertificate" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lbldivorcecerificatefile">Divorce Certificate <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                               <i id="savefiledivorcecerificate" class='fas fa-upload' onclick="return saveDocuments('filedivorcecerificate','hdnfiledivorcecerificate','hdnfiledivorcecerificateflag','savefiledivorcecerificateuploaded','savefiledivorcecerificate');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="savefiledivorcecerificateuploaded" class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                             <%-- <i onclick="return TrackUpdatesforDocuments('hdnfiledivorcecerificate');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--   <asp:HyperLink ID="hldivorcecerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filedivorcecerificate" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfiledivorcecerificate" runat="server" Value="62" />
                        <asp:HiddenField ID="hdnfiledivorcecerificateflag" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divbankcertificate" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label id="lblbankcerificatefile">Bank Certificate <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i id="savefilebankcerificate" class='fas fa-upload' onclick="return saveDocuments('filebankcerificate','hdnfilebankcerificate','hdnfilebankcerificateflag','filebankcerificateuploaded','savefilebankcerificate');" style="color: blue;"></i>&nbsp; &nbsp;
                                <i id="filebankcerificateuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                                  <%-- <i onclick="return TrackUpdatesforDocuments('hdnfilebankcerificate');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%--  <asp:HyperLink ID="hlbankcerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filebankcerificate" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilebankcerificate" runat="server" Value="63" />
                        <asp:HiddenField ID="hdnfilebankcerificateflag" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divdeathcertificate" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                               <label id="lbldeathcerificatefile">Death Certificate  :</label>
                            </div>
                            <div>
                                <i id="savefiledeathcerificate" class='fas fa-upload' onclick="return saveDocuments('filedeathcerificate','hdnfiledeathcerificate','hdnfiledeathcerificateflag','filedeathcerificateuploaded','savefiledeathcerificate');" style="color: blue;"></i>&nbsp; &nbsp;

                                <i id="filedeathcerificateuploaded"  class='fas fa-check' style="color: green;"></i>&nbsp; &nbsp; 
                               <%-- <i onclick="return TrackUpdatesforDocuments('hdnfiledeathcerificate');" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>--%>
                                <%-- <asp:HyperLink ID="hldeathcerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>--%>
                            </div>
                        </div>
                        <asp:FileUpload ID="filedeathcerificate" CssClass="form-control"  runat="server" />
                        <asp:HiddenField ID="hdnfiledeathcerificate" runat="server" Value="65" />
                        <asp:HiddenField ID="hdnfiledeathcerificateflag" runat="server" />
                    </div>

                    <div id="divapproval" runat="server">
                        <div class="row">

                            <div class="col-sm-4"></div>
                            <div class="col-sm-4">
                                <asp:Label ID="lblchkarea" runat="server">
                                    <asp:CheckBox ID="chkconfirmation" runat="server" />
                                    <b>I Acknowledge that the data is verified and approved.</b>
                                </asp:Label>
                            </div>
                            <div class="col-sm-4"></div>
                        </div>
                        
                        <div class="d-flex justify-content-center align-items-center  " style="text-align:center; gap:10px;">
                            
                                <asp:Button ID="buttonsave" runat="server" Text="Approve Details" CssClass="btn btn-success pull-right" OnClientClick="return validateNew(event);"  OnClick="buttonsave_Click"  Style="margin-top: 8px;margin-bottom:17px" />
                                 <asp:Button ID="buttonsavemain" runat="server" Text="Approve Details" CssClass="btn btn-success pull-right" OnClick="buttonsavemain_Click"   Style="display:none;margin-top: 8px;margin-bottom:17px" />
                            
                                <asp:Button ID="btnreject" runat="server" Text="Reject" CssClass="btn btn-danger pull-left" OnClick="btnreject_Click" OnClientClick="return rejectBen()"  style="margin-top: 8px;margin-bottom:17px;display:none" />
                          

                            <asp:HiddenField ID="hdnwhichbutton" runat="server" />
                           
                        </div>


                    </div>
                </div>
            </div>

            <!-- Document Details End -->


        </div>





    </section>



    <script type="text/javascript">





        //Driving Licence
        $("#ContentPlaceHolder1_ddldrivinglicence").change(function () {
            if ($(this).val() == "1") {


            }
            else {

                $('#ContentPlaceHolder1_divdriving').css("display", "none");
            }

        });

        //School TC
        $("#ContentPlaceHolder1_ddlschooltc").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divschooltc').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divschooltc').css("display", "none");
            }

        });

        //Other Study Certificate
        $("#ContentPlaceHolder1_ddlstudycertificate").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divother').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divother').css("display", "none");
            }

        });

        //Marks List
        $("#ContentPlaceHolder1_ddlmarkslist").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divmarkslist').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divmarkslist').css("display", "none");
            }

        });

        //PAN Card txtpannumber
        $("#ContentPlaceHolder1_ddlpan").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpan').css("display", "block");
                $('#divpannumber').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpan').css("display", "none");
                $('#divpannumber').css("display", "none");
            }

        });

        //Person with disability txtsadaremnumber ddlpersonwithdisability divtypeofdisablility
        $("#ContentPlaceHolder1_ddlpersonwithdisability").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divdisability').css("display", "block");
                $('#divsadaremnumber').css("display", "block");
                $('#divtypeofdisablility').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divdisability').css("display", "none");
                $('#divsadaremnumber').css("display", "none");
                $('#divtypeofdisablility').css("display", "none");
            }

        });
        //divvoteridnumber ddlvoterid
        $("#ContentPlaceHolder1_ddlvoterid").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divvoter').css("display", "block");
                $('#divvoteridnumber').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divvoter').css("display", "none");
                $('#divvoteridnumber').css("display", "none");
            }

        });
        //divdrivinglicence ddldrivinglicence
        $("#ContentPlaceHolder1_ddldrivinglicence").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divdriving').css("display", "block");
                $('#divdrivinglicence').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divdriving').css("display", "none");
                $('#divdrivinglicence').css("display", "none");
            }

        });
        //divpassportnumber ddlpassportnumber
        $("#ContentPlaceHolder1_ddlpassportnumber").change(function () {
            if ($(this).val() == "1") {
                $('#ContentPlaceHolder1_divpassport').css("display", "block");

                $('#divpassportnumber').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpassport').css("display", "none");
                $('#divpassportnumber').css("display", "none");
            }

        });


        //Petty/Kirana Shop
        $("#ContentPlaceHolder1_ddlpettykiranashop").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpettykiranashop').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpettykiranashop').css("display", "none");
            }

        });

        //Cattle Shed
        $("#ContentPlaceHolder1_ddlcattleshed").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divcattleshed').css("display", "block");
                //  $('#ContentPlaceHolder1_divCattle').css("display", "block");
                $('#divcattlegrid').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divcattleshed').css("display", "none");
                // $('#ContentPlaceHolder1_divCattle').css("display", "none");
                $('#divcattlegrid').css("display", "none");
            }

        });

        //trees
        $("#ContentPlaceHolder1_ddltrees").change(function () {
            if ($(this).val() == "1") {

                // $('#ContentPlaceHolder1_divcattleshed').css("display", "block");
                //  $('#ContentPlaceHolder1_divCattle').css("display", "block");
                $('#divtreegrid').css("display", "block");
            }
            else {

                //$('#ContentPlaceHolder1_divcattleshed').css("display", "none");
                // $('#ContentPlaceHolder1_divCattle').css("display", "none");
                $('#divtreegrid').css("display", "none");
            }

        });

        //Residance   txtDate  txtresidancelocation divcalander divresidencelocation
        $("#ContentPlaceHolder1_ddlresidonsamedoorno").change(function () {

            if ($(this).val() == "1") {

                $('#divcalander').css("display", "block");
                $('#divresidencelocation').css("display", "none");


            }
            else if ($(this).val() == "2") {

                $('#divcalander').css("display", "none");
                $('#divresidencelocation').css("display", "block");

            }
            else {


                $('#ContentPlaceHolder1_divcalander').css("display", "none");
                $('#ContentPlaceHolder1_divresidencelocation').css("display", "none");
            }

        });

        //Toilets
        $("#ContentPlaceHolder1_ddltoilet").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divtoilet').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divtoilet').css("display", "none");
            }

        });

        //Kitchen
        $("#ContentPlaceHolder1_ddlkitchen").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divkitchen').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divkitchen').css("display", "none");
            }

        });

        //Other Assets
        $("#ContentPlaceHolder1_ddlotherassests").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divotherassets').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divotherassets').css("display", "none");
            }

        });

        //Trees
        $("#ContentPlaceHolder1_ddltrees").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divtrees').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divtrees').css("display", "none");
            }

        });
        //ddlmarried
        ////$("#ContentPlaceHolder1_ddlmarried").change(function () {
        ////    if ($(this).val() == "1") {

        ////        $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "block");
        ////    }
        ////    else {

        ////        $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "none");
        ////    }
        ////    if ($(this).val() == "") {

        ////        $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "block");
        ////    }
        ////    else {

        ////        $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "none");
        ////    }
        ////});

    </script>


    <script type="text/javascript">

        $(document).ready(function () {
            debugger;
            $('.fa-check').attr('hidden', 'hidden');
            if ($("#ContentPlaceHolder1_hdnfileaadhaarflag").val() == 'Y') {
                $("#aadhaaruploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#aadhaaruploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilefrontrationflag").val() == 'Y') {
                $("#frontrationuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#frontrationuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilebackrationflag").val() == 'Y') {
                $("#backrationuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#backrationuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilehouseflag").val() == 'Y') {
                $("#housefileuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#housefileuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilepettykiranashopflag").val() == 'Y') {
                $("#krinamfileuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#krinamfileuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilecattleshedflag").val() == 'Y') {
                $("#filecattlesheduploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filecattlesheduploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfileelectricityconsumerflag").val() == 'Y') {
                $("#fileelectricityconsumeruploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#fileelectricityconsumeruploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfiletoiletsflag").val() == 'Y') {
                $("#toiletuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#toiletuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilekitchenflag").val() == 'Y') {
                $("#filekitchenuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filekitchenuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfileotheassetsflag").val() == 'Y') {
                $("#fileotheassetsuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#fileotheassetsuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilehousetaxassessmentnumber1flag").val() == 'Y') {
                $("#filehousetaxassessmentnumber1uploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filehousetaxassessmentnumber1uploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilepersonwithdisabilityflag").val() == 'Y') {
                $("#filepersonwithdisabilityuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filepersonwithdisabilityuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilevoteridflag").val() == 'Y') {
                $("#filevoteriduploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filevoteriduploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfiledrivinglicenceflag").val() == 'Y') {
                $("#filedrivinglicenceuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filedrivinglicenceuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfileschooltcflag").val() == 'Y') {
                $("#fileschooltcuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#fileschooltcuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilemarkslistflag").val() == 'Y') {
                $("#filemarkslistuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filemarkslistuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilepancardflag").val() == 'Y') {
                $("#filepancarduploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filepancarduploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilepassportflag").val() == 'Y') {
                $("#filepassportuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filepassportuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfileotherstudycertificateflag").val() == 'Y') {
                $("#fileotherstudycertificateuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#fileotherstudycertificateuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilemarriagecertificateflag").val() == 'Y') {
                $("#filemarriagecertificateuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filemarriagecertificateuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilecastecerificateflag").val() == 'Y') {
                $("#filecastecerificateuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filecastecerificateuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfiledivorcecerificateflag").val() == 'Y') {
                $("#savefiledivorcecerificateuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#savefiledivorcecerificateuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfilebankcerificateflag").val() == 'Y') {
                $("#filebankcerificateuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filebankcerificateuploaded").attr('hidden', 'hidden');
            }

            if ($("#ContentPlaceHolder1_hdnfiledeathcerificateflag").val() == 'Y') {
                $("#filedeathcerificateuploaded").removeAttr('hidden', 'hidden');
            }
            else {
                $("#filedeathcerificateuploaded").attr('hidden', 'hidden');
            }


            $('.fa-save').attr('hidden', 'hidden');
            
            //ddlmarried divmarriagecertificateavailable
            if ($('#ContentPlaceHolder1_ddlmarried').val() == "2") {
                $('#divmarriagecertificateavailable').css("display", "none");
            }
            else {
                $('#divmarriagecertificateavailable').css("display", "block");
            }
            if ($('#ContentPlaceHolder1_ddlmarried').val() == "4") {
                $('#ContentPlaceHolder1_divdivorcecertificate').css("display", "block");
            }
            else {
                $('#ContentPlaceHolder1_divdivorcecertificate').css("display", "none");
            }
            //Edu Qual
            if ($('#ContentPlaceHolder1_ddleducationqualification').val() == "686") {
                //divmarklistavailabile divschooltcavailabile divstudycertavailabile
                $('#divmarklistavailabile').css("display", "none");//1
                $('#ContentPlaceHolder1_divmarkslist').css("display", "none");
                $('#divschooltcavailabile').css("display", "none");//2
                $('#ContentPlaceHolder1_divschooltc').css("display", "none");
                $('#divstudycertavailabile').css("display", "none");//3
                $('#ContentPlaceHolder1_divother').css("display", "none");
            }
            else {
                $('#divmarklistavailabile').css("display", "block");//1
                $('#ContentPlaceHolder1_divmarkslist').css("display", "block");
                $('#divschooltcavailabile').css("display", "block");//2
                $('#ContentPlaceHolder1_divschooltc').css("display", "block");
                $('#divstudycertavailabile').css("display", "block");//3
                $('#ContentPlaceHolder1_divother').css("display", "block");
            }

            //Cattle grid
            if ($('#ContentPlaceHolder1_ddlcattleshed').val() == "2") {

                $('#divcattlegrid').css("display", "none");
            }
            else {

                $('#divcattlegrid').css("display", "block");
            }


            //divtreegrid
            if ($('#ContentPlaceHolder1_ddltrees').val() == "2") {

                $('#divtreegrid').css("display", "none");
            }
            else {

                $('#divtreegrid').css("display", "block");
            }
            //PAN
            if ($("#ContentPlaceHolder1_ddlpan").val() == "1") {

                $('#ContentPlaceHolder1_divpan').css("display", "block");
                $('#divpannumber').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpan').css("display", "none");
                $('#divpannumber').css("display", "none");
            }

            //txtsadaremnumber divtypeofdisablility
            if ($("#ContentPlaceHolder1_ddlpersonwithdisability").val() == "1") {

                $('#ContentPlaceHolder1_divdisability').css("display", "block");
                $('#divsadaremnumber').css("display", "block");
                $('#divtypeofdisablility').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divdisability').css("display", "none");
                $('#divsadaremnumber').css("display", "none");
                $('#divtypeofdisablility').css("display", "none");
            }
            //divvoteridnumber ddlvoterid
            if ($("#ContentPlaceHolder1_ddlvoterid").val() == "1") {

                $('#ContentPlaceHolder1_divvoter').css("display", "block");
                $('#divvoteridnumber').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divvoter').css("display", "none");
                $('#divvoteridnumber').css("display", "none");
            }
            //divdrivinglicence ddldrivinglicence
            if ($("#ContentPlaceHolder1_ddldrivinglicence").val() == "1") {

                $('#ContentPlaceHolder1_divdriving').css("display", "block");
                $('#divdrivinglicence').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divdriving').css("display", "none");
                $('#divdrivinglicence').css("display", "none");
            }
            // divpassportnumber ddlpassportnumber
            if ($("#ContentPlaceHolder1_ddlpassportnumber").val() == "1") {
                $('#ContentPlaceHolder1_divpassport').css("display", "block");

                $('#divpassportnumber').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpassport').css("display", "none");
                $('#divpassportnumber').css("display", "none");
            }
            //Bank Details divbankcertificate
            if ($('#ContentPlaceHolder1_ddlbankdetails').val() == "2") {

                $('#divbankname').css("display", "none");
                $('#divbankbranch').css("display", "none");
                $('#divaccountnumber').css("display", "none");
                $('#divifsc').css("display", "none");
                $('#ContentPlaceHolder1_divbankcertificate').css("display", "none");
            }
            else {
                $('#divbankname').css("display", "block");
                $('#divbankbranch').css("display", "block");
                $('#divaccountnumber').css("display", "block");
                $('#divifsc').css("display", "block");
                $('#ContentPlaceHolder1_divbankcertificate').css("display", "block");
            }
            //ddlishavingtradeorbusinessv     divareaofbusinessroom divisownerortenant divbusinessdescription divtypeofbusiness 
            if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness').val() == "2") {

                $('#divareaofbusinessroom').css("display", "none");
                $('#divisownerortenant').css("display", "none");
                $('#divbusinessdescription').css("display", "none");
                $('#divtypeofbusiness').css("display", "none");

            }
            else {
                $('#divareaofbusinessroom').css("display", "block");
                $('#divisownerortenant').css("display", "block");
                $('#divbusinessdescription').css("display", "block");
                $('#divtypeofbusiness').css("display", "block");


            }



            if ($("#ContentPlaceHolder1_ddlresidonsamedoorno").val() == "Y") {

                $('#divcalander').css("display", "block");
                $('#divresidencelocation').css("display", "none");


            }
            else if ($("#ContentPlaceHolder1_ddlresidonsamedoorno").val() == "N") {

                $('#divcalander').css("display", "none");
                $('#divresidencelocation').css("display", "block");

            }
            else {


                $('#ContentPlaceHolder1_divcalander').css("display", "none");
                $('#ContentPlaceHolder1_divresidencelocation').css("display", "none");
            }
            if ($("#ContentPlaceHolder1_ddlmarriagecertificate").val() == "1") {

                $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "none");
            }

        });

        $('#ContentPlaceHolder1_ddlmarried').change(function () {

            if ($(this).val() == "2") {
                $('#divmarriagecertificateavailable').css("display", "none");
                $('#ContentPlaceHolder1_divdivorcecertificate').css("display", "none");
                $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "none");
            }
            else {
                $('#divmarriagecertificateavailable').css("display", "block");
                if ($('#ContentPlaceHolder1_ddlmarriagecertificate').val() == "1") {
                    $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "block");
                }
                else {
                    $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "none");
                }
            }

            if ($(this).val() == "4") {
                $('#ContentPlaceHolder1_divdivorcecertificate').css("display", "block");
            }
            else {
                $('#ContentPlaceHolder1_divdivorcecertificate').css("display", "none");
            }
        });


        $('#ContentPlaceHolder1_ddleducationqualification').change(function () {
            if ($(this).val() == "686") {
                debugger;
                $('#divmarklistavailabile').css("display", "none");//1
                $('#ContentPlaceHolder1_divmarkslist').css("display", "none");
                $('#divschooltcavailabile').css("display", "none");//2
                $('#ContentPlaceHolder1_divschooltc').css("display", "none");
                $('#divstudycertavailabile').css("display", "none");//3
                $('#ContentPlaceHolder1_divother').css("display", "none");

            }
            else {

                $('#divmarklistavailabile').css("display", "block");//1
                $('#ContentPlaceHolder1_divmarkslist').css("display", "block");
                $('#divschooltcavailabile').css("display", "block");//2
                $('#ContentPlaceHolder1_divschooltc').css("display", "block");
                $('#divstudycertavailabile').css("display", "block");//3
                $('#ContentPlaceHolder1_divother').css("display", "block");

            }
        });







        $("#ContentPlaceHolder1_ddlbankdetails").change(function () {
            if ($(this).val() == "2") {

                $('#divbankname').css("display", "none");
                $('#divbankbranch').css("display", "none");
                $('#divaccountnumber').css("display", "none");
                $('#divifsc').css("display", "none");
                $('#ContentPlaceHolder1_divbankcertificate').css("display", "none");
            }
            else {

                $('#divbankname').css("display", "block");
                $('#divbankbranch').css("display", "block");
                $('#divaccountnumber').css("display", "block");
                $('#divifsc').css("display", "block");
                $('#ContentPlaceHolder1_divbankcertificate').css("display", "block");
            }

        });
        //ddlishavingtradeorbusinessv     divareaofbusinessroom divisownerortenant divbusinessdescription divtypeofbusiness 
        $("#ContentPlaceHolder1_ddlishavingtradeorbusiness").change(function () {
            if ($(this).val() == "2") {
                $('#divareaofbusinessroom').css("display", "none");
                $('#divisownerortenant').css("display", "none");
                $('#divbusinessdescription').css("display", "none");
                $('#divtypeofbusiness').css("display", "none");
            }
            else {

                $('#divareaofbusinessroom').css("display", "block");
                $('#divisownerortenant').css("display", "block");
                $('#divbusinessdescription').css("display", "block");
                $('#divtypeofbusiness').css("display", "block");
            }

        });

        $("#ContentPlaceHolder1_ddlmarriagecertificate").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divmarriagecertificate').css("display", "none");
            }

        });



    </script>
    <!--------------Datatables Start------------->
    <script src="../../Styles/Datatables/jquery.dataTables.min.js"></script>
    <script src="../../Styles/Datatables/dataTables.buttons.min.js"></script>
    <script src="../../Styles/Datatables/jszip.min.js"></script>
    <script src="../../Styles/Datatables/pdfmake.min.js"></script>
    <script src="../../Styles/Datatables/buttons.html5.min.js"></script>
    <script src="../../Styles/Datatables/vfs_fonts.js"></script>
    <script src="../../Styles/Datatables/buttons.html5.min.js"></script>
    <script src="../../Styles/Datatables/buttons.colVis.min.js"></script>
    <script src="../../Styles/Datatables/buttons.print.min.js"></script>
    <script src="../../Styles/Datatables/dataTables.fixedHeader.min.js"></script>
    <script src="../Styles/Datatables/jquery.table2excel.min.js"></script>
    <!--------------Datatables End------------->
    <script src="../../assets/assets/js/app.js"></script>
    <script src="../../assets/bootstrap.min.js"></script>
    <script src="../../assets/js/tableExport.js"></script>
    <script src="../../Plugins/Bootstrap-table/jspdf.min.js"></script>
    <script src="../../Plugins/Bootstrap-table/jspdf.plugin.autotable.js"></script>
    <script src="../../Plugins/Bootstrap-table/bootstrap-table.js"></script>
    <script src="../../Plugins/Bootstrap-table/bootstrap-dialog.min.js"></script>
    <script src="../../Plugins/Bootstrap-table/bootstrap-table-export.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="../CustomJS/AjaxFunctions.js"></script>
    <script src="customJS/Ajaxfunctions.js"></script>
    <%--<script src="customJS/SesHHDetailsView.js"></script>--%>
    <script src="customJS/AddHHSMemberEsign.js"></script>
    <script src="customJS/AddHHSMember.js"></script>


    <script type="text/javascript">

        // debugger;
        var date = new Date();
        var currentDate = date.getDate();
        $('[id*=txtDate]').datepicker({
            changeMonth: true,
            changeYear: true,
            endDate: "currentDate",
            maxDate: 0,
            format: "dd/mm/yyyy",
            autoclose: true
            //maxDate: new Date(currentYear, currentMonth, currentDate)dd/mm/yyyy  yyyy-mm-dd

        });

        $('[id*=txtdateofbirth]').datepicker({
            changeMonth: true,
            changeYear: true,
            endDate: "currentDate",
            maxDate: 0,
            format: "dd/mm/yyyy",
            autoclose: true
            //maxDate: new Date(currentYear, currentMonth, currentDate)dd/mm/yyyy  yyyy-mm-dd

        });

        // $('.fa-save').attr('hidden', 'hidden');
        //$('.fa-edit').attr('hidden', 'hidden');
    </script>
    <style type="text/css">
        .table {
            width: 100% !important;
        }
    </style>
</asp:Content>
