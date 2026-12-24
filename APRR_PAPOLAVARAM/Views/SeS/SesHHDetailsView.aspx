<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SesHHDetailsView.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.SesHHDetailsView" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

   

    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>


    <link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />



     <%-- <link href="//maxcdn.bootstrapcdn.com/bootstrap/3.3.6/css/bootstrap.min.css" type="text/css" rel="stylesheet" />--%>
    <%--<link href="../Styles/bootstrap.min.css" rel="stylesheet" />--%>
 <%--   <link href="../Styles/bootstrap-table.css" rel="stylesheet" />
    <link href="../Styles/bootstrap-dialog.min.css" rel="stylesheet" />--%>



    <%-- <style>
        .fixed-table-header {
            background: #556ee6 !important;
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
            color:white !important;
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
    </style>--%>

    <style type="text/css">
        .fixed-table-container {
            height: auto !important;
        }

        .fixed-table-footer .dataTable {
            background: #0f63ad !important;
        }

        table.dataTable {
            margin-top: 0px !important;
        }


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
      
        function saveDocuments(filecontrolId,columnId) {
            debugger;
            var fileUpload = $("#ContentPlaceHolder1_" + filecontrolId).get(0);
            var files = fileUpload.files;
            var columnid = $("#ContentPlaceHolder1_" + columnId).val();

            var data = new FormData();

            //data.append(fileUpload.name, fileUpload);
            //for (var i = 0; i < files.length; i++) { #ContentPlaceHolder1
            //    data.append(files[i].name, files[i]);
            //}

            data.append(files[0].name, files[0]);

            data.append('ColumnID', columnid);

            $.ajax({
                url: "SESfileupload.ashx",
                type: "POST",
                data: data,
                contentType: false,
                processData: false,
                success: function (result) { alert(result); },
                error: function (err) {
                    alert(err.statusText)
                }
            });
            $("#ContentPlaceHolder1_" + filecontrolId).val(null);
            //evt.preventDefault();
        }
     

    </script>


    <script>



        




    
        function saveDocData(file) {

            //debugger;
            var columnID = $('#ContentPlaceHolder1_hdnfileaadhaar').val();
            var filename = file;
            $.ajax({
                type: 'POST',
                url: 'SesHHDetailsView.aspx/Updatesesdocuments',
                data: { ColID: columnID, FileControlID: filename },
                contentType: "text/plain; charset=utf-8",

                success: function () {
                    alert("Data Added Successfully");
                },
                error: function () {
                    alert("Error while inserting data");
                }
            });
        }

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



        function enable(obj) {
            //debugger;
            disableallothers();
            var myTextbox = $('#ContentPlaceHolder1_' + obj);
            myTextbox.attr('disabled', false);

        }
        function disableallothers() {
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


        }

    </script>




</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">

        <div class="modal fade" id="memberModal" tabindex="-1" role="dialog" aria-labelledby="memberModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5>Track of Updates</h5>
                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="popup3">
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

                        <div class="table-responsive">
                                                    <div runat="server" style="width: 100%;">
                                                        <table id="tbltrack" class=""></table> 
                                                    </div>
                                                </div>

                       
                    </div>

                </div>
            </div>
        </div>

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
                <br /><br />
                <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-warning pull-right" OnClick="btnback_Click" Style="margin-top: 5px" />
                <br /><br />

                <h5 class="formmainheading" style="text-align: center">Basic Details</h5>

                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Name of the Family Member <span style="color: red">*</span> &nbsp; :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' id="fanameoffamilymember" onclick="return enable('txtnameoffamilymember');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i class='fas fa-save' onclick="return Commonsave('txtnameoffamilymember','hdnnameoffamilymember');" style="color: green;"></i>&nbsp; &nbsp;
                                <i onclick="return TrackUpdates('hdnnameoffamilymember')" style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox ID="txtnameoffamilymember" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                        <asp:HiddenField ID="hdnnameoffamilymember" runat="server" />


                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Father's Name with Surname <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtfathernamewithsurname');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i class='fas fa-save' onclick="return Commonsave('txtfathernamewithsurname','hdnfathernamewithsurname');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnfathernamewithsurname')" class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:TextBox ID="txtfathernamewithsurname" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnfathernamewithsurname" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Mother's Name with Surname  <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtmothernamewithsurname');" style="color: red;"></i>&nbsp; &nbsp;
                                 <i class='fas fa-save' onclick="return Commonsave('txtmothernamewithsurname','hdnmothernamewithsurname');" style="color: green;"></i>&nbsp; &nbsp;
                               <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmothernamewithsurname')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox ID="txtmothernamewithsurname" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnmothernamewithsurname" runat="server" />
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
                                <label>Relation with Head of Family<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlreloffamilymemberwithheadoffamily');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i class='fas fa-save' onclick="return Commonsave('ddlreloffamilymemberwithheadoffamily','hdnreloffamilymemberwithheadoffamily');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnreloffamilymemberwithheadoffamily')" class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:DropDownList ID="ddlreloffamilymemberwithheadoffamily" runat="server" CssClass="form-control" Enabled="false" OnSelectedIndexChanged="ddlreloffamilymemberwithheadoffamily_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnreloffamilymemberwithheadoffamily" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Gender <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlgender');" style="color: red;"></i>&nbsp; &nbsp;
                                 <i class='fas fa-save' onclick="return Commonsave('ddlgender','hdngender');" style="color: green;"></i>&nbsp; &nbsp; 
                            <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdngender')" class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:DropDownList ID="ddlgender" runat="server" CssClass="form-control" Enabled="false">
                            <asp:ListItem Value="0" Text="select"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Male"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Female"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Others"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdngender" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Aadhaar No. <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtaadhar');" style="color: red;"></i>&nbsp; &nbsp;
                                 <i class='fas fa-save' onclick="return Commonsave('txtaadhar','hdnaadhar');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large"  onclick="return TrackUpdates('hdnaadhar')"  class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:TextBox ID="txtaadhar" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                        <asp:HiddenField ID="hdnaadhar" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Mobile No. <span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtphone');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i class='fas fa-save' onclick="return Commonsave('txtphone','hdnphone');" style="color: green;"></i>&nbsp; &nbsp;
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnphone')" class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:TextBox ID="txtphone" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                        <asp:HiddenField ID="hdnphone" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Date Of Birth<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtdateofbirth');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i class='fas fa-save' onclick="return Commonsave('txtdateofbirth','hdndateofbirth');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdndateofbirth')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox ID="txtdateofbirth" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                        <asp:HiddenField ID="hdndateofbirth" runat="server" />

                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Caste<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlcaste');" style="color: red;"></i>&nbsp; &nbsp; 
                                <i class='fas fa-save' onclick="return Commonsave('ddlcaste','hdncaste');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdncaste')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlcaste" runat="server" CssClass="form-control" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlcaste_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdncaste" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Sub Caste<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlsubcaste');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlsubcaste','hdnsubcaste');" style="color: green;"></i>&nbsp; &nbsp;
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnsubcaste')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlsubcaste" Enabled="false" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnsubcaste" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Married<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlmarried');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlmarried','hdnmarried');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmarried')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlmarried" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnmarried" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Marriage Certificate Available<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlmarriagecertificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlmarriagecertificate','hdnmarriagecertificate');" style="color: green;"></i>&nbsp; &nbsp;
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnmarriagecertificate')" class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:DropDownList ID="ddlmarriagecertificate" Enabled="false" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnmarriagecertificate" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Ration Card No.<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtrationcardno');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtrationcardno','hdnrationcardno');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnrationcardno')" class="fa fa-eye"></i>

                            </div>
                        </div>
                        <asp:TextBox ID="txtrationcardno" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnrationcardno" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Persons With Disability :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpersonwithdisability');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlpersonwithdisability','hdnpersonwithdisability');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpersonwithdisability')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlpersonwithdisability" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>

                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpersonwithdisability" runat="server" />
                    </div>



                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Voter ID Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlvoterid');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlvoterid','hdnvoterid');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnvoterid')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlvoterid" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnvoterid" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Driving Licence Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddldrivinglicence');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddldrivinglicence','hdndrivinglicence');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdndrivinglicence')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddldrivinglicence" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdndrivinglicence" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is School TC Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlschooltc');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlschooltc','hdnschooltc');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large"  onclick="return TrackUpdates('hdnschooltc')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlschooltc" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnschooltc" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Any Other Study Certificate Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlstudycertificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlstudycertificate','hdnstudycertificate');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large"  onclick="return TrackUpdates('hdnstudycertificate')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlstudycertificate" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnstudycertificate" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Marks List Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlmarkslist');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlmarkslist','hdnmarkslist');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large"  onclick="return TrackUpdates('hdnmarkslist')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlmarkslist" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnmarkslist" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is PAN Card Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpan');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlpan','hdnpan');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpan')" class="fa fa-eye"></i>

                            </div>
                        </div>

                        <asp:DropDownList ID="ddlpan" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpan" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Passport Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpassportnumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlpassportnumber','hdnpassportnumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpassportnumber')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlpassportnumber" Enabled="false" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpassportnumber" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Education Qualification :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddleducationqualification');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddleducationqualification','hdneducationqualification');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdneducationqualification')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddleducationqualification" runat="server" Enabled="false" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdneducationqualification" runat="server" />
                    </div>
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Occupation :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddloccupation');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddloccupation','hdnoccupation');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnoccupation')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddloccupation" runat="server" Enabled="false" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnoccupation" runat="server" />
                    </div>

                </div>

                <!-- Basic Details End -->

                <!-- Bank Details Start -->
                <h5 class="formmainheading" style="text-align: center;">Bank Details </h5>
                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Bank Details Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlbankdetails');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlbankdetails','hdnbankdetails');" style="color: green;"></i>&nbsp; &nbsp; 
                                   <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbankdetails')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlbankdetails" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnbankdetails" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divbankname">

                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Name of Bank :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlbank');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlbank','hdnbank');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbank')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:DropDownList ID="ddlbank" runat="server" Enabled="false" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnbank" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divbankbranch">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Name of Bank Branch :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtbankbranch');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtbankbranch','hdnbankbranch');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbankbranch')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:TextBox ID="txtbankbranch" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnbankbranch" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divaccountnumber">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Bank Account Number :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtbankaccountnumber');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtbankaccountnumber','hdnbankaccountnumber');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnbankaccountnumber')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:TextBox ID="txtbankaccountnumber" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnbankaccountnumber" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divifsc">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>IFSC Code :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtifsccode');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtifsccode','hdnifsccode');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnifsccode')" class="fa fa-eye"></i>
                            </div>
                        </div>

                        <asp:TextBox ID="txtifsccode" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnifsccode" runat="server" />
                    </div>
                </div>

                <!-- Bank Details End -->

                <!-- House Level Details Start -->

                <h5 class="formmainheading" style="text-align: center;">House Level Details </h5>

                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Panchayat Door Number :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtpanchayat');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtpanchayat','hdnpanchayat');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpanchayat')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox ID="txtpanchayat" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnpanchayat" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>House Tax Assessment No. :</label>

                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txthousetax');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txthousetax','hdnhousetax');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnhousetax')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox ID="txthousetax" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnhousetax" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Electricity Consumer Number :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtelectricity');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtelectricity','hdnelectricity');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnelectricity')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox ID="txtelectricity" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnelectricity" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>House Construction Type:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlhousecondition');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlhousecondition','hdnhousecondition');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnhousecondition')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlhousecondition" runat="server" Enabled="false" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnhousecondition" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is  Petty Shop/ Kirana Shop Available :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlpettykiranashop');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlpettykiranashop','hdnpettykiranashop');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnpettykiranashop')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlpettykiranashop" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnpettykiranashop" runat="server" />
                    </div>


                    <div class="col-sm-3" id="Iscattleshedavaialable">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Cattle Shed Available:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlcattleshed');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlcattleshed','hdncattleshed');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdncattleshed')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlcattleshed" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdncattleshed" runat="server" />

                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Toilet Available:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddltoilet');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddltoilet','hdntoilet');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdntoilet')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddltoilet" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdntoilet" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Kitchen Available:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlkitchen');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlkitchen','hdnkitchen');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnkitchen')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlkitchen" runat="server" Enabled="false" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnkitchen" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Any Other Assets :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddlotherassests');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddlotherassests','hdnotherassests');" style="color: green;"></i>&nbsp; &nbsp; 
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnotherassests')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddlotherassests" Enabled="false" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnotherassests" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Is Trees Available in the Premises:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('ddltrees');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('ddltrees','hdntrees');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdntrees')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:DropDownList ID="ddltrees" Enabled="false" runat="server" CssClass="form-control">
                            <asp:ListItem Text="select" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="No" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdntrees" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Annual Income of Family :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('txtannualincomeoffamily');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return Commonsave('txtannualincomeoffamily','hdnannualincomeoffamily');" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" onclick="return TrackUpdates('hdnannualincomeoffamily')" class="fa fa-eye"></i>
                            </div>
                        </div>
                        <asp:TextBox runat="server" Enabled="false" ID="txtannualincomeoffamily" CssClass="form-control"></asp:TextBox>
                        <asp:HiddenField ID="hdnannualincomeoffamily" runat="server" />
                    </div>


                    <div class="row">
                        <div class="col-sm-6" id="divcattlegrid">
                            <div class="d-flex justify-content-between">
                            <div>
                                <label>Cattle Data</label>
                            </div>
                            <div>
                               
                                <i class='fas fa-save' onclick="return UpdateCattleCount();" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>
                            </div>
                        </div>
                            <div class="row" runat="server" id="divCattle">

                                <asp:GridView ID="grdCattle" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No Cattle Data Found" CssClass="table table-bordered " AutoGenerateColumns="false">
                                    <HeaderStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                           <%-- <HeaderTemplate>
                                                 <asp:CheckBox ID="chkcattleHeader" runat="server" />
                                            </HeaderTemplate>--%>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkcattle" runat="server" onclick="return enableGridTextboxes(this);" />
                                                <asp:Label ID="lblcattleid" runat="server" Visible="true" Text='<%# Eval("CattleID") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cattle" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcattle" runat="server" Text='<%# Eval("CattleName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cattle Count" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtcattlecount"  CssClass="gettextinputs" Text='<%# Eval("CattleCount") %>' Enabled="false" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>


                            </div>
                        </div>
                        <div class="col-sm-6">
                            <label>Remarks :</label>
                            <asp:TextBox ID="txtremarks" runat="server" TextMode="MultiLine" Height="80%" CssClass="form-control"></asp:TextBox>
                        </div>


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
                            <asp:TextBox ID="txtprefertomandal" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-sm-3" id="divprefertohabitation">
                            <label>Preferto Habitations :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView39" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:TextBox ID="txtprefertohabitation" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-sm-3" id="divprefertocolony">
                            <label>Preferto Colony :</label><i class='fas fa-edit' style="color: red;"></i> &nbsp; &nbsp;<i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; <i id="hlDocumentView40" runat="server" style="color: dodgerblue; font-size: x-large" cssclass="fa fa-eye"></i>
                            <asp:TextBox ID="txtprefertocolony" runat="server" CssClass="form-control"></asp:TextBox>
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

                <h5 class="formmainheading" style="text-align: center;">Documents</h5>
                <%--   <asp:Image runat="server" ID="imghouse" visible="false"/>--%>
                <%--<iframe id="image" runat="server"  scrolling="no"   width="100%" height="100%" class="" style="overflow:hidden"  seamless="seamless"></iframe>--%>
                <div class="row">
                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Aadhaar Card<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('fileaadhaar');" style="color: red;"></i>&nbsp; &nbsp;
                               <%-- <asp:LinkButton ID="lnkaadhar" runat="server" class='fas fa-save' style="color: green;" OnClick="lnkaadhar_Click"></asp:LinkButton> &nbsp; &nbsp;  --%>
                                <i  class='fas fa-save' style="color: green;" onclick="return saveDocuments('fileaadhaar','hdnfileaadhaar');" ></i> &nbsp; &nbsp;
                                 <asp:HyperLink ID="hlaadhaar" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileaadhaar" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfileaadhaar" runat="server" />

                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Front Ration Card<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filefrontration');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' onclick="return saveDocuments('filefrontration','hdnfilefrontration');" style="color: green;"></i> &nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlfrontrationcardfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filefrontration" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfilefrontration" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Back Ration Card<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filebackration');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                  <asp:HyperLink ID="hlbackrationcardfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filebackration" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfilebackration" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>House<span style="color: red">*</span>:</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filehouse');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i>&nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlhousefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>

                        <asp:LinkButton ID="lnkhousefile" runat="server" Visible="false" Style="color: dodgerblue; font-size: x-large" OnClick="lnkhousefile_Click" CssClass="fa fa-eye"></asp:LinkButton>
                      
                        <asp:FileUpload ID="filehouse" CssClass="form-control" Enabled="false" runat="server" />
                           <asp:HiddenField ID="hdnfilehouse" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divpettykiranashop" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Petty Shop/Kirana Shop :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filepettykiranashop');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                <asp:HyperLink ID="hlpettykiranashop" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepettykiranashop" Enabled="false" CssClass="form-control" runat="server" />
                        <asp:HiddenField ID="hdnfilepettykiranashop" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divcattleshed" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Cattle Shed :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filecattleshed');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp;
                                <asp:HyperLink ID="hlcattleshedfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filecattleshed" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilecattleshed" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Electricity Consumer :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('fileelectricityconsumer');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                <asp:LinkButton ID="lnkelectricityfile" runat="server" style="color: dodgerblue; font-size: x-large" Visible="false" class="fa fa-eye" OnClientClick="window.document.forms[0].target='_blank';"   OnClick="lnkelectricityfile_Click"></asp:LinkButton>
                                <asp:HyperLink ID="hlelectricityfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileelectricityconsumer" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfileelectricityconsumer" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divtoilet" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Toilets :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filetoilets');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp;
                                  <asp:HyperLink ID="hltoiletfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filetoilets" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfiletoilets" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divkitchen" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Kitchen :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filetoilets');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp;
                                <asp:HyperLink ID="hlkitchenfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filekitchen" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilekitchen" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divtrees" runat="server">
                         <div class="d-flex justify-content-between">
                            <div>
                                <label>Trees :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filetrees');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp;
                                <asp:HyperLink ID="hltreesfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                      
                        <asp:FileUpload ID="filetrees" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfiletrees" runat="server" />

                        <i id="hlfiletrees" cssclass="btn btn-primary" runat="server" visible="false">View / Download</i>
                    </div>

                    <div class="col-sm-3" id="divotherassets" runat="server">
                         <div class="d-flex justify-content-between">
                            <div>
                                <label>Other Assets :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('fileotheassets');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlotherassetsfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileotheassets" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfileotheassets" runat="server" />
                    </div>

                    <div class="col-sm-3">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>House Tax Assessment No. :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filehousetaxassessmentnumber1');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlhousetaxassessmentnumber1file" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filehousetaxassessmentnumber1" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilehousetaxassessmentnumber1" runat="server" />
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
                                <label>Persons With Disability :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filepersonwithdisability');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                               <asp:HyperLink ID="hlpersonwithdisabilityfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepersonwithdisability" CssClass="form-control" Enabled="false" runat="server" />
                          <asp:HiddenField ID="hdnfilepersonwithdisability" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divvoter" runat="server">
                             <div class="d-flex justify-content-between">
                            <div>
                                <label>Voter Id :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filevoterid');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                   <asp:HyperLink ID="hlvoteridfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filevoterid" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfilevoterid" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divdriving" runat="server">
                          <div class="d-flex justify-content-between">
                            <div>
                                <label>Driving Licence :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filedrivinglicence');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                               <asp:HyperLink ID="hldrivinglicencefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filedrivinglicence" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfiledrivinglicence" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divschooltc" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>School TC :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('fileschooltc');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                <asp:HyperLink ID="hlschooltcfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileschooltc" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfileschooltc" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divmarkslist" runat="server">
                         <div class="d-flex justify-content-between">
                            <div>
                                <label>Marks List :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filemarkslist');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlmarkslistfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filemarkslist" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilemarkslist" runat="server" />
                    </div>



                    <div class="col-sm-3" id="divpan" runat="server">
                         <div class="d-flex justify-content-between">
                            <div>
                                <label>Pan Card :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filepancard');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                               <asp:HyperLink ID="hlpancardfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepancard" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilepancard" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divpassport" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Passport :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filepassport');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                <asp:HyperLink ID="hlpassportfile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filepassport" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilepassport" runat="server" />
                    </div>

                    <div class="col-sm-3" id="divother" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Other Study Certificate :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('fileotherstudycertificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                               <asp:HyperLink ID="hlotherstudycertificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="fileotherstudycertificate" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfileotherstudycertificate" runat="server" />
                    </div>
                    <div class="col-sm-3" id="divmarriagecertificate" runat="server">
                        <div class="d-flex justify-content-between">
                            <div>
                                <label>Marriage Certificate :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filemarriagecertificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlmarriagecertificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filemarriagecertificate" CssClass="form-control" Enabled="false" runat="server" />
                         <asp:HiddenField ID="hdnfilemarriagecertificate" runat="server" />
                    </div>
                     <div class="col-sm-3" id="divcastecertificate" runat="server">
                          <div class="d-flex justify-content-between">
                            <div>
                                <label>Caste Certificate :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filecastecerificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                <asp:HyperLink ID="hlcastecerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filecastecerificate" CssClass="form-control" Enabled="false" runat="server" /> 
                            <asp:HiddenField ID="hdnfilecastecerificate" runat="server" />
                    </div>
                      <div class="col-sm-3" id="divdivorcecertificate" runat="server">
                              <div class="d-flex justify-content-between">
                            <div>
                                <label>Divorce Certificate :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filedivorcecerificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                              <asp:HyperLink ID="hldivorcecerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filedivorcecerificate" CssClass="form-control" Enabled="false" runat="server" />
                        <asp:HiddenField ID="hdnfiledivorcecerificate" runat="server" />
                    </div>
                     <div class="col-sm-3" id="divbankcertificate" runat="server">
                            <div class="d-flex justify-content-between">
                            <div>
                                <label>Bank Certificate :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filebankcerificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                                 <asp:HyperLink ID="hlbankcerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filebankcerificate" CssClass="form-control" Enabled="false" runat="server" />
                          <asp:HiddenField ID="hdnfilebankcerificate" runat="server" />
                    </div>
                     <div class="col-sm-3" id="divdeathcertificate" runat="server">
                         <div class="d-flex justify-content-between">
                            <div>
                                <label>Death Certificate :</label>
                            </div>
                            <div>
                                <i class='fas fa-edit' onclick="return enable('filedeathcerificate');" style="color: red;"></i>&nbsp; &nbsp;
                                <i class='fas fa-save' style="color: green;"></i> &nbsp; &nbsp; 
                               <asp:HyperLink ID="hldeathcerificatefile" runat="server" Visible="true" Style="color: dodgerblue; font-size: x-large" Target="_blank" CssClass="fa fa-eye"></asp:HyperLink>
                            </div>
                        </div>
                        <asp:FileUpload ID="filedeathcerificate" CssClass="form-control" Enabled="false" runat="server" />
                            <asp:HiddenField ID="hdnfiledeathcerificate" runat="server" />
                    </div>

                    <div class="row">
                        <div class="col-sm-4"></div>
                        <div class="col-sm-4">

                            <asp:Button ID="buttonsave" runat="server" Text="Approve Beneficiary" CssClass="btn btn-success pull-right" OnClick="buttonsave_Click" Width="100%" Style="margin-top: 20px" />
                        </div>
                        <div class="col-sm-4"></div>
                    </div>
                </div>
            </div>

            <!-- Document Details End -->


        </div>





    </section>


    <script type="text/javascript">
        //Person with disability
        $("#ContentPlaceHolder1_ddlpersonwithdisability").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divdisability').css("display", "block");
            }
            else {
                $('#ContentPlaceHolder1_divdisability').css("display", "none");
            }

        });

        //Voter ID
        $("#ContentPlaceHolder1_ddlvoterid").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divvoter').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divvoter').css("display", "none");
            }

        });

        //Driving Licence
        $("#ContentPlaceHolder1_ddldrivinglicence").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divdriving').css("display", "block");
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

        //PAN Card
        $("#ContentPlaceHolder1_ddlpan").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpan').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpan').css("display", "none");
            }

        });

        //Passport
        $("#ContentPlaceHolder1_ddlpassportnumber").change(function () {
            if ($(this).val() == "1") {

                $('#ContentPlaceHolder1_divpassport').css("display", "block");
            }
            else {

                $('#ContentPlaceHolder1_divpassport').css("display", "none");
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


    </script>


    <script type="text/javascript">

        $(document).ready(function () {
            //debugger;
            //Cattle grid
            if ($('#ContentPlaceHolder1_ddlcattleshed').val() == "2") {

                $('#divcattlegrid').css("display", "none");
            }
            else {

                $('#divcattlegrid').css("display", "block");
            }
            //Bank Details
            if ($('#ContentPlaceHolder1_ddlbankdetails').val() == "2") {

                $('#divbankname').css("display", "none");
                $('#divbankbranch').css("display", "none");
                $('#divaccountnumber').css("display", "none");
                $('#divifsc').css("display", "none");
            }
            else {
                $('#divbankname').css("display", "block");
                $('#divbankbranch').css("display", "block");
                $('#divaccountnumber').css("display", "block");
                $('#divifsc').css("display", "block");
            }


        });

        $("#ContentPlaceHolder1_ddlbankdetails").change(function () {
            if ($(this).val() == "2") {

                $('#divbankname').css("display", "none");
                $('#divbankbranch').css("display", "none");
                $('#divaccountnumber').css("display", "none");
                $('#divifsc').css("display", "none");
            }
            else {

                $('#divbankname').css("display", "block");
                $('#divbankbranch').css("display", "block");
                $('#divaccountnumber').css("display", "block");
                $('#divifsc').css("display", "block");
            }

        });




    </script>



   

    <script src="../../assets/assets/js/app.js"></script>
    <script src="../../assets/bootstrap.min.js"></script>
    <script src="../../Plugins/Bootstrap-table/bootstrap-dialog.min.js"></script>
    <script src="../../assets/js/tableExport.js"></script>
    <script src="../../Plugins/Bootstrap-table/jspdf.min.js"></script>
    <script src="../../Plugins/Bootstrap-table/jspdf.plugin.autotable.js"></script>
    <script src="../../Plugins/Bootstrap-table/bootstrap-table.js"></script>

    <script src="../../Plugins/Bootstrap-table/bootstrap-table-export.js"></script>
    <script src="Ajaxfunctions.js"></script>
    <script src="customJS/SesHHDetailsView.js"></script>

    <%--
    <script src="/APSHCLPMU/Plugins/jQuery/jQuery.min.js"></script>
    <script src="/APSHCLPMU/Styles/assets/js/app.js"></script>
    <script src="/APSHCLPMU/Plugins/bootstrap/bootstrap.min.js"></script>
    <script src="../../Plugins/Bootstrap-table/bootstrap-dialog.min.js"></script>
    <script src="/APSHCLPMU/Plugins/Bootstrap-table/tableExport.js"></script>
    <script src="/APSHCLPMU/Plugins/Bootstrap-table/jspdf.min.js"></script>
    <script src="/APSHCLPMU/Plugins/Bootstrap-table/jspdf.plugin.autotable.js"></script>
    <script src="/APSHCLPMU/Plugins/Bootstrap-table/bootstrap-table.js"></script>
    <script src="/APSHCLPMU/Plugins/Bootstrap-table/bootstrap-table.js"></script>
    <script src="/APSHCLPMU/Plugins/Bootstrap-table/bootstrap-table-export.js"></script>--%>
</asp:Content>
