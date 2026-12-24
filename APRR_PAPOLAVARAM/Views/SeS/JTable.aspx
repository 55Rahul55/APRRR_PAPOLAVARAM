<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="JTable.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.JTable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../assets/js/jquery.3.6.0.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/canvas/jquery-3.6.0.min.js" type="text/javascript"></script>
    <link href="../assets/canvas/DatePicker.css" rel="stylesheet" />
    <link href="../assets/canvas/bootstrap.min.css" rel="stylesheet" />

    <%--closing scripts--%>
    <script src="../assets/css/Datepicker.js"></script>

    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92 !important;
        }
    </style>
    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92;
        }

        #tbheads tfoot {
            background: #003f6f !important;
            color: white !important;
        }
    </style>



</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">

                <asp:HiddenField ID="hnduserId" runat="server" />

                <h5 class="formmainheading" style="align-items: center">JQuery Table</h5>
                <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>

                <div class="col-xs-12 col-sm-6 col-md-3 mb-3">
                    <asp:Button  runat="server" ID="btn" Text="Show"  OnClientClick="Binddata()" class="btn btn-primary mt-4"/>
                 <%--   <input type="button" id="btnReport" value="Get Details" onclick="Binddata()" 
                         class="btn btn-primary mt-4" />--%>

                </div>
                         </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btn"  EventName="Click"/>
                    </Triggers>
                </asp:UpdatePanel>
                <div id="GetJS" style="display:none"  >
                    <div class="table-responsive" style="overflow: auto;">
                        <table id="tbheads" class="table table-bordered  tbldatatable d-l-spacing" style="width: 100%" >
                            <thead>
                                <tr>
                                    <th>S.No</th>
                                    <th>HHS ID</th>
                                    <th>PDF ID</th>
                                    <th>PDF Head Name</th>
                                    <th>No.Of Members in Family</th>
                                    <th>Gender</th>
                                    <th>Age</th>
                                    <th>Same Location</th>


                                </tr>
                            </thead>
                            <tfoot class="tfoots">
                                <tr>
                                    <th>Total</th>
                                    <th></th>
                                    <th></th>
                                    <th></th>
                                    <th></th>
                                    <th></th>
                                    <th></th>
                                    <th></th>

                                </tr>
                            </tfoot>
                        </table>
                    </div>
                </div>

                <div>
                 <div class="row">
                  <div class="col-sm-4">
                    <asp:Label runat="server">Enter PDF ID</asp:Label>
                    <asp:TextBox runat="server" ID="txtpdfid" CssClass="form-control"></asp:TextBox>
                    </div>
                      <div class="col-sm-4">
                    <asp:Label runat="server">Enter Name</asp:Label>
                    <asp:TextBox runat="server" ID="txtname" CssClass="form-control" ></asp:TextBox>
                    </div>
                    <div class="col-sm-4">
                    <asp:Label runat="server">Enter Members Names</asp:Label>
                    <asp:TextBox runat="server" ID="txtmembernames" CssClass="form-control"></asp:TextBox>
                    </div>
                   </div>
                    <br />
                     <div class="row">
                    <div class="col-md-4">
                    <asp:Label runat="server">Enter Relation with Head</asp:Label>
                    <asp:TextBox runat="server" ID="txtrelation" CssClass="form-control"></asp:TextBox>
                    </div>
                     <div class="col-md-4">
                    <asp:Label runat="server">Enter Age</asp:Label>
                    <asp:TextBox runat="server" ID="txtage" CssClass="form-control"></asp:TextBox>
                    </div>
                     <div class="col-md-4">
                    <asp:Label runat="server">Enter Residing Since</asp:Label>
                    <asp:TextBox runat="server" ID="txtresiding" CssClass="form-control"></asp:TextBox>
                    </div>


                  </div>
                </div>
                <div>
                     <div class="col-md-4">
                   <h4>Dropdown Binding</h4> 
                    <asp:DropDownList runat="server" ID="ddldistrict" CssClass="form-control">
                    </asp:DropDownList>
                          </div>
                </div>
                <div>
                    <h4>Dynamic Grid Binding</h4>
                    <asp:GridView ID="GridPAF" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" AutoPostBack="true"
                        HorizontalAlign="Center" >
                        <Columns>


                            <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblsno1" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblPDFID1" runat="server" Text='<%# Eval("PDFID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                     
                            <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblName1" runat="server" Text='<%# Eval("NAME") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Family Member Names" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblfamilymemberName1" runat="server" Text='<%# Eval("MemberNames") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Relation to PAF Head" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblrelation" runat="server" Text='<%# Eval("Relation") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Age" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblage1" runat="server" Text='<%# Eval("Age") %>' />
                                    Yrs
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Residing Since" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblrsince" runat="server" Text='<%# Eval("ResidingSince") %>' />
                                    Yrs
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                   <asp:LinkButton runat="server" ID="lnkdelete" Text="Delete" OnClick="lnkdelete_Click" CssClass="btn btn-danger"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                          <asp:TemplateField HeaderText="Action" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                   <asp:LinkButton runat="server" ID="lnkedit" Text="Edit"
                                        OnClick="lnkedit_Click" CssClass="btn btn-success"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="row" id="Ancillary" runat="server">
                    <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                        <label class="labelname">1. Department Worker Id</label>
                       
                        <asp:TextBox runat="server" ID="txtworkerid" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                        <label class="labelname">2. Name of the Worker</label>
                        <asp:TextBox ID="txtWorkername" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                        <label class="labelname">3. Aadhaar Number</label>
                        <asp:TextBox ID="txtAadhaar" runat="server" MaxLength="12"  CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                        <label class="labelname">4. Type of Ancillary work</label>
                        <asp:TextBox ID="txttype" runat="server" MaxLength="12"  CssClass="form-control"></asp:TextBox>
                    </div>
                    
                    <div class="col-xs-12 col-sm-6 col-md-7 mb-3" id="divconversion" runat="server">
                        <label class="labelname">5.Conversion Charges(Wages)</label>
                        <asp:TextBox ID="txtConversionCharges" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    <div class="col-xs-12 col-sm-6 col-md-7 mb-3" id="div1" runat="server">
                        <label class="labelname">6. Charges(Wages)</label>
                        <asp:TextBox ID="txtcharges" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    <div class="col-xs-12 col-sm-6 col-md-1 mb-3">
                        <asp:Button ID="Button1" CssClass="btn btn-primary pull-right mt-4" runat="server" Text="ADD" OnClick="Button1_Click" />
                    </div>
                </div>
            </div>
        </div>
    </section>


    <script>

        function Binddata() {
            debugger;
            $('#GetJS').css("display", "block");
            var UserID = $("#ContentPlaceHolder1_hnduserId").val();

            $.ajax({
                type: "POST",
                url: "JTable.aspx/BindSESSurveyReportDataforPS1",
                async: true,
                data: "{'UserID':'" + UserID + "'}",

                contentType: "application/json",
                beforeSend: function () {
                    $("#loader").show();
                },

                success: function (res) {
                    if (res.d == "" || res.d == [] || res.d == '[]') {
                        $("#GetJS").hide();
                        alert('No Entery Data found');
                        //$("#divdata").hide();
                        return false;

                    }

                    else {


                        $("#GetJS").show();
                        var t = $('#tbheads').DataTable({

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

                                {
                                    'data': 'HHSID', 'className': 'textalign_center',

                                },
                                {
                                    'data': 'PDFID', 'className': 'textalign_center',
                                },
                                {
                                    'data': 'PDFHeadName', 'className': 'textalign_center',
                                },
                                {
                                    'data': 'NOOFFamilyMembers', 'className': 'text-center',
                                },
                                {
                                    'data': 'Gender', 'className': 'text-center',
                                },

                                {
                                    'data': 'Age', 'className': 'textalign_center',
                                },

                                {
                                    'data': 'SameLocation', 'className': 'textalign_center',
                                },

                            ],

                            "rowCallback": function (nRow, aData, iDisplayIndex) {
                                var oSettings = this.fnSettings();
                                $("td:first", nRow).html(oSettings._iDisplayStart + iDisplayIndex + 1);
                                return nRow;
                            },
                            "footerCallback": function (row, data, start, end, display) {

                                var api = this.api(), data;

                                // Remove the formatting to get integer data for summation
                                var intVal = function (i) {
                                    return typeof i === 'string' ?
                                        i.replace(/[\$,]/g, '') * 1 :
                                        typeof i === 'number' ?
                                        i : 0;



                                };


                                total2 = api
                                    .column(4)
                                    .data()
                                    .reduce(function (a, b) {
                                        return (intVal(a) + intVal(b)).toFixed();
                                    }, 0);







                                //UPDATE FOOTER

                                $(api.column(4).footer()).html(total2);




                            },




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

        }
       // );
    </script>



</asp:Content>
