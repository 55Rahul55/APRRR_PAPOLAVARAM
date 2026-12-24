<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master"
     AutoEventWireup="true" CodeBehind="jstable.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.jstable" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <link href="../Styles/Datatables/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/buttons.dataTables.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/font-awesome.min.css" rel="stylesheet" />
    <link href="../Styles/Datatables/fixedHeader.dataTables.min.css" rel="stylesheet" />
    <script src="../assets/assets/js/jquery-3.6.0.min.js"></script>

     <style>
        .outerCon {
            overflow: hidden;
        }

            .outerCon iframe {
                width: inherit;
                height: inherit;
                overflow-x: hidden;
                overflow-y: scroll;
            }

                .outerCon iframe::-webkit-scrollbar {
                    display: none;
                }

        .icon {
            display: none;
        }
        /*.aspNetDisabled {
            background: #a4c1ed !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #a4c1ed !important;
        }*/

        /*#ContentPlaceHolder1_hlDocumentView {
            color: blue !important;
        }*/

        .aspNetDisabled {
            background: #829bb1 !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #829bb1 !important;
        }

        #ContentPlaceHolder1_txtremarks {
            height: 45px;
            box-shadow: 0px 0px 10px #918c8c;
        }

        #ContentPlaceHolder1_pnlform {
            width: 100% !important;
        }

        .registrationform {
            margin-top: 10px !important;
            padding: 20px;
        }

        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/
        tbody tr:nth-child(even) {
            background: #f1f1f1 !important;
        }

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                  
                <div class="row">
                    <div class="col-sm-4">
                        <label>District : <span style="color: red">*</span></label>
                        <select id="ddldistrict" style="width: 100%;" class="personalSelectClass form-control select2">
                                    <option value="0">--ALL--</option>
                                </select>

                         
                    </div>

                    <div class="col-sm-4">
                        <label>Mandal :<span style="color: red">*</span></label>
                        <asp:DropDownList runat="server" ID="ddlmandal" CssClass="form-control"></asp:DropDownList>
                    </div>
                    
                </div>
                <div class="row">
                    <div class="col-sm-4">
                    </div>
                    <div class="col-sm-4" style="vertical-align: middle; text-align: center">
                        <br />
                        <asp:Button ID="btnsubmit" runat="server" Text="Submit" CssClass="btn btn-success"/>

                    </div>
                </div>
                </div>
            </div>
        </section>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>

    <script src="customJS/jstable.js"></script>
  <%--  <script src="../Styles/Ajaxfunctions.js"></script>--%>
        <br /><br />
   
 <script type="text/javascript">
        $(function () {
           // BindLabels();
            BindFinalDistrict();
        });
       
       

        function BindFinalDistrict() {


            var DistId = $("#ddldistrict").val();

            debugger;
            $.ajax({
                type: "POST",
                url: "jstable.aspx/Get_DistrictMaster",
                data: "{'DistID':'" + DistId + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    var Result = response.d;

                    var table = $('#tabledata').DataTable({

                        bLengthChange: true,
                        lengthMenu: [[5, 10, 15, 20, 25, -1], [5, 10, 15, 20, 25, "All"]],
                        bFilter: true,
                        bSort: true,
                        data: Result,

                        bPaginate: true,
                        dom: 'Bfrtip',
                        dom: 'Blfrtip',


                        columns: [
                                        { 'data': 'SNO', 'className': 'text-center' }, //  D.DistID, D.DistName
                                       { 'data': 'DistName', 'className': 'text-left' }
                                        //{ 'data': 'AgentDeptName', 'className': 'text-left' }
                                        


                        ],
                        
                        buttons: [
                            {
                                extend: 'copyHtml5',
                                text: '<i class="fa fa-copy"></i>',
                                titleAttr: 'Copy'
                            },
                            

                             {
                            extend: 'pdfHtml5',
                            text: '<i class="fa fa-file-pdf"></i>',
                            className: 'red',
                            pageSize: 'A3',
                            titleAttr: 'PDF',
                            title: 'District Details',

                            orientation: 'landscape',
                            filename: 'District Details',
                            //exportOptions: {
                            //    columns: [ 1, 2, 3, 4, 5, 6, 7, 8, 9]
                            //},
                            customize: function (doc) {
                                doc.content[1].table.widths = ['5%', '10%', '10%', '10%', '20%', '10%', '10%', '12%', '14%']
                            }
                        },

                         //{

                         //    text: '<i class="fa fa-refresh" id="btnrefresh"></i>',
                         //    titleAttr: 'Refresh',


                         //},


                          {
                              extend: 'excelHtml5',
                              title: 'Project Details',
                              text: '<i class="fa fa-file-excel-o"></i>',
                              titleAttr: 'Excel',
                              "oSelectorOpts": { filter: 'applied', order: 'current' },
                              exportOptions: {
                                  modifier: {
                                      page: 'all'
                                  },
                                  format: {

                                      header: function (data, columnIdx) {

                                          if (columnIdx == 0) {
                                              return 'SNO';
                                          }
                                          if (columnIdx == 1) {
                                              return 'District Name';
                                          }
                                          else {
                                              return data;
                                          }
                                      }
                                  }
                              }
                          },
                        
                        {

                            //extend: 'Html5',
                            text: '<i class="fa fa-toggle-down" id="btnpaginationshow"></i>',
                            titleAttr: 'Show Pagination',

                        },
                        {

                            //extend: 'Html5',
                            text: '<i class="fa fa-toggle-up" id="btnpaginationoff"></i>',
                            titleAttr: 'Hide Pagination',

                        },
                        {

                            extend: 'colvis',
                            //text: '<i class="fa fa-caret-square-o-down"></i>',
                            text: '<i class="fa fa-th"></i>',
                            titleAttr: 'Columns',

                        }

                        ]

                    });
                    debugger;
                    var oSettings;
                    oSettings = table.settings();
                    $('#btnpaginationshow').on('click', function () {
                        oSettings[0]._iDisplayLength = oSettings[0].fnRecordsTotal();
                        //set display length of dataTables settings to the total records available
                        table.draw();  //draw the table
                    });
                    $('#btnpaginationoff').on('click', function () {
                        oSettings[0]._iDisplayLength = 5;
                        //set display length of dataTables settings to the total records available
                        table.draw();  //draw the table
                    });
                  
                },

                error: function (response) {
                    var Res = response;

                }


            });

        }
</script>
    
</asp:Content>
