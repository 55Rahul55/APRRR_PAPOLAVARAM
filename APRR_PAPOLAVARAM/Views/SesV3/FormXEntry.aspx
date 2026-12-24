<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="FormXEntry.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.FormXEntry" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <%--<link href="../assets/css/Datepicker.css" rel="stylesheet" />--%>
    
    <script src="/APRR/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="/APRR/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/canvas/jquery-3.6.0.min.js" type="text/javascript"></script>
    <%--<link href="../assets/canvas/DatePicker.css" rel="stylesheet" />--%>
    <link href="../assets/canvas/bootstrap.min.css" rel="stylesheet" />
    <link href="../../assets/DatePicker.css" rel="stylesheet" />

    <%--closing scripts--%>
   <script src="../assets/js/jquery.3.6.0.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    
    <script src="../../assets/css/Datepicker.js"></script>

    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92 !important;
        }
    </style>
    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92;
        }

        nav ul li a {
            color: #fff !important;
        }
           .card-style1 {
 padding: 0px !important;
}
          table.table.table-bordered{
              margin-bottom:0px;
          }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container">
            <div class="card-style1">

                <asp:HiddenField ID="hnduserId" runat="server" />

                <h5 class="formmainheading" style="align-items: center">From X Entry</h5>

                <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>
                        <div class="row px-1">
                            <div class="col-sm-4">
                                <label>District<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddldist" runat="server" OnSelectedIndexChanged="ddldist_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4">
                                <label>Mandal<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlMandal" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged" runat="server" AutoPostBack="true" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4">
                                <label>Village<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlvillage" runat="server" AutoPostBack="true" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row px-1">
                            <div class="col-sm-4">
                                <label>Name Of The Project<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlpName" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlpName_SelectedIndexChanged" CssClass="form-control">
                                    <%-- <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">Test</asp:ListItem>--%>
                                </asp:DropDownList>
                            </div>
                            <%-- <div class="col-sm-4">
                                <label>Requisition<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlrequisition" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlrequisition_SelectedIndexChanged" CssClass="form-control">
                                    <%--<asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>--%>
                            <div class="col-sm-4">
                                <label>PN ID<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlpnid" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlpnid_SelectedIndexChanged">
                                    <%--<asp:ListItem Value="0">Select</asp:ListItem>--%>
                                </asp:DropDownList>
                            </div>
                           <%-- <div class="col-sm-4">
                                <label>DD Id<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlDD" runat="server" CssClass="form-control">
                                    <%--<asp:ListItem Value="0">Select</asp:ListItem>
                                </asp:DropDownList>
                            </div>--%>
                       
                        
                            <div class="col-sm-4">
                                <label>R&R Scheme ID<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlschimeid" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="1">R&R ID-1</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <h5 class="formmainheading">Enter R&R Scheme Details</h5>

                <div class="row px-1">
                    <div class="col-sm-4">
                        <label>Date Of R&R Scheme Approved<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtdateofRRapproved" runat="server" AutoComplete="off" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-4">
                        <label>Gazette Publication No<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtGpublicationNo" runat="server" AutoComplete="off" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-4">
                        <label>Date Of Gazette Publication<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtdateodGpublication" runat="server" AutoComplete="off" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <div class="row px-1">
                    <div class="col-sm-4">
                        <label>Fishing Rights<span style="color: red"></span>:</label>
                        <asp:TextBox ID="txtfRights" runat="server" AutoComplete="off" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>

                <div class="row px-1">
                    <div class="col-sm-6">
                        <asp:Button ID="btnsubmit" runat="server" OnClientClick="return validate();" OnClick="btnsubmit_Click" CssClass="btn btn-primary pull-right" Text="Submit" />
                    </div>
                </div>

                <div id="FormXDetails" runat="server">
                    <div class="table-responsive" style="overflow: auto;">
                        <table id="tblFormXDetails" class="table table-bordered  tbldatatable d-l-spacing" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>S.No</th>
                                    <th>Name Of The Project</th>
                                    <th>District</th>
                                    <th>Mandal</th>
                                    <th>Village</th>
                                   <%-- <th>Requisition</th>--%>
                                    <th>PN ID</th>
                                    <%--<th>DD Id</th>--%>
                                    <th>R&R Scheme ID</th>
                                    <th>Date Of R&R Scheme Approved</th>
                                    <th>Gazette Publication No</th>
                                    <th>Date Of Gazette Publication</th>
                                    <th>Fishing Rights</th>

                                </tr>
                            </thead>
                        </table>
                    </div>
                </div>

            </div>
        </div>
    </section>

     <script>
        $(function () {

            var UserID = $("#ContentPlaceHolder1_hnduserId").val();
            debugger;
            $.ajax({
                type: "POST",
                url: "FormXEntry.aspx/GetFormXDetails",
                async: true,
                data: "{'UserID':'" + UserID + "'}",

                contentType: "application/json",
                beforeSend: function () {
                    $("#loader").show();
                },

                success: function (res) {
                    console.log(res)
                    if (res.d == "" || res.d == [] || res.d == '[]') {
                        $("#FormXDetails").hide();
                        alert('No Entry Data found');
                        //$("#divdata").hide();
                        return false;

                    }

                    else {


                        $("#FormXDetails").show();
                        var t = $('#tblFormXDetails').DataTable({

                            data: res.d,
                            "destroy": true,
                            "pageLength": "10",
                            "searching": true,
                            //"scrollY": 'auto',
                            responsive: true,
                            order: [[1, 'asc']],

                            columns: [

                                {
                                    'data': null, 'className': 'text-center',

                                },
                                //NameOfTheProject,Requistion,PNID,DDID,RRSchemeID,DateOfRRSchemeApproved,GazettePubilicationNo    
                                //, DateOfGazettePublication, FishingRights,

                                {
                                    'data': 'NameOfTheProject', 'className': 'textalign-left',

                                },
                                {
                                    'data': 'DistName', 'className': 'textalign_center',

                                },
                                {
                                    'data': 'MandalName', 'className': 'textalign_center',

                                },
                                {
                                    'data': 'VillageName', 'className': 'textalign_center',

                                },
                                //{
                                //    'data': 'Requisition', 'className': 'textalign_center',
                                //},
                                {
                                    'data': 'PNID', 'className': 'textalign_center',
                                },
                                //{
                                //    'data': 'DDID', 'className': 'textalign_center',
                                //},
                                {
                                    'data': 'RRSchemeID', 'className': 'text-right',
                                },

                                {
                                    'data': 'DateOfRRScheme', 'className': 'textalign_center',
                                },

                                {
                                    'data': 'GazettePublication', 'className': 'textalign_center',
                                },

                                {
                                    'data': 'DateOfGazettePublication', 'className': 'textalign_center',

                                },


                                {
                                    'data': 'fishingRights', 'className': 'textalign_center',
                                },





                            ],





                        });
                        t.on('order.dt search.dt', function () {
                            t.column(0, { search: 'applied', order: 'applied' }).nodes().each(function (cell, i) {
                                cell.innerHTML = i + 1;
                                t.cell(cell).invalidate('dom');
                            });
                        }).draw();

                        if ((res.d) == "") {
                            ErrorAlert("No Data Found ");
                            return false;
                        }
                    }
                },
                error: function (err) {
                    //ErrorLog(err);
                    alert("Something went wrong! Please Try Again Later");
                    $("#loader").hide();
                },
                complete: function (data) {
                    // Hide image container
                    $("#loader").hide();

                }
            });

        });
     </script>


    <script type="text/javascript">
        var date = new Date();
        var currentDate = date.getDate();
        $('[id*=txtdateofRRapproved]').datepicker({
            changeMonth: true,
            changeYear: true,
            //endDate: "currentDate",
            maxDate: 0,
            format: "dd/mm/yyyy",
            autoclose: true


        });
    </script>
     
    <script type="text/javascript">
        var date = new Date();
        var currentDate = date.getDate();
        $('[id*=txtdateodGpublication]').datepicker({
            changeMonth: true,
            changeYear: true,
            //endDate: "currentDate",
            maxDate: 0,
            format: "dd/mm/yyyy",
            autoclose: true


        });
    </script>

   <%-- <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $(document).ready(function () {

                $("#ContentPlaceHolder1_txtdateodGpublication,#ContentPlaceHolder1_txtdateofRRapproved").datepicker({
                    showOtherMonths: true,
                    changeMonth: true,
                    changeYear: true,
                    yearRange: '1800:+0',
                    dateFormat: 'dd/mm/yy'
                    //maxDate: 0
                });
                //DatePicker();
            });
        }
    </script>--%>

    <script type="text/javascript">
        function validate() {

            var dist = $("#ContentPlaceHolder1_ddldist").val();
            if (dist == "00" || dist == null || dist == undefined) {
                Message('Error', 'Please Select District', 'error');
                $("#ContentPlaceHolder1_ddldist").val("");
                $("#ContentPlaceHolder1_ddldist").focus();
                return false;
            }
            var Mandal = $("#ContentPlaceHolder1_ddlMandal").val();
            if (Mandal == "00" || Mandal == null || Mandal == undefined) {
                Message('Error', 'Please Select Mandal', 'error');
                $("#ContentPlaceHolder1_ddlMandal").val("");
                $("#ContentPlaceHolder1_ddlMandal").focus();
                return false;
            }
            var village = $("#ContentPlaceHolder1_ddlvillage").val();
            if (village == "00" || village == null || village == undefined) {
                Message('Error', 'Please Select Village', 'error');
                $("#ContentPlaceHolder1_ddlvillage").val("");
                $("#ContentPlaceHolder1_ddlvillage").focus();
                return false;
            }
            var ProjectName = $("#ContentPlaceHolder1_ddlpName").val();
            if (ProjectName == "00" || ProjectName == null || ProjectName == undefined) {
                Message('Error', 'Please Select Project', 'error');
                $("#ContentPlaceHolder1_ddlpName").val("");
                $("#ContentPlaceHolder1_ddlpName").focus();
                return false;
            }

            //var Requisition = $("#ContentPlaceHolder1_ddlrequisition").val();
            //if (Requisition == "00" || Requisition == null || Requisition == undefined) {
            //    Message('Error', 'Please Select Requisition', 'error');
            //    $("#ContentPlaceHolder1_ddlrequisition").val("");
            //    $("#ContentPlaceHolder1_ddlrequisition").focus();
            //    return false;
            //}
            var PNID = $("#ContentPlaceHolder1_ddlpnid").val();
            if (PNID == "00" || PNID == null || PNID == undefined) {
                Message('Error', 'Please Select PN ID', 'error');
                $("#ContentPlaceHolder1_ddlpnid").val("");
                $("#ContentPlaceHolder1_ddlpnid").focus();
                return false;
            }
            //var DDID = $("#ContentPlaceHolder1_ddlDD").val();
            //if (DDID == "00" || DDID == null || DDID == undefined) {
            //    Message('Error', 'Please Select DD ID', 'error');
            //    $("#ContentPlaceHolder1_ddlDD").val("");
            //    $("#ContentPlaceHolder1_ddlDD").focus();
            //    return false;
            //}
            var RR = $("#ContentPlaceHolder1_ddlschimeid").val();
            if (RR == "0" || RR == null || RR == undefined) {
                Message('Error', 'Please Select R&R Scheme ID', 'error');
                $("#ContentPlaceHolder1_ddlschimeid").val("");
                $("#ContentPlaceHolder1_ddlschimeid").focus();
                return false;
            }
            var DateofRR = $("#ContentPlaceHolder1_txtdateofRRapproved").val();
            if (DateofRR == "" || DateofRR == null || DateofRR == undefined) {
                Message('Error', 'Please Select R&R Scheme Approved Date', 'error');
                $("#ContentPlaceHolder1_txtdateofRRapproved").val("");
                $("#ContentPlaceHolder1_txtdateofRRapproved").focus();
                return false;
            }
            var GpublicationNo = $("#ContentPlaceHolder1_txtGpublicationNo").val();
            if (GpublicationNo == "" || GpublicationNo == null || GpublicationNo == undefined) {
                Message('Error', 'Please Enter Gazette publication Number', 'error');
                $("#ContentPlaceHolder1_txtGpublicationNo").val("");
                $("#ContentPlaceHolder1_txtGpublicationNo").focus();
                return false;
            }
            var DateofGP = $("#ContentPlaceHolder1_txtdateodGpublication").val();
            if (DateofGP == "" || DateofGP == null || DateofGP == undefined) {
                Message('Error', 'Please SelectGazette publication Date', 'error');
                $("#ContentPlaceHolder1_txtdateodGpublication").val("");
                $("#ContentPlaceHolder1_txtdateodGpublication").focus();
                return false;
            }
            //var Fishing = $("#ContentPlaceHolder1_txtfRights").val();
            //if (Fishing == "" || Fishing == null || Fishing == undefined) {
            //    Message('Error', 'Please Enter Fishing Rights', 'error');
            //    $("#ContentPlaceHolder1_txtfRights").val("");
            //    $("#ContentPlaceHolder1_txtfRights").focus();
            //    return false;
            //}
        }
    </script>

</asp:Content>
