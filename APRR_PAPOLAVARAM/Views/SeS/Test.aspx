<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Test.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.Test" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>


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
    </style>

    <script type="text/javascript">
        debugger;
        function checkAll(objRef) {
            debugger;
            var GridView = objRef.parentNode.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode.parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked
                        //check all checkboxes
                        //and highlight all rows
                        //row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        //and change rowcolor back to original
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            //row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            //row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }


        $("[id*=ContentPlaceHolder1_checkAll]").live("click", function () {
            var chkHeader = $(this);
            var grid = $(this).closest("table");
            $("input[type=checkbox]", grid).each(function () {
                if (chkHeader.is(":checked")) {
                    $(this).attr("checked", "checked");
                    $("td", $(this).closest("tr")).addClass("selected");
                } else {
                    $(this).removeAttr("checked");
                    $("td", $(this).closest("tr")).removeClass("selected");
                }
            });
        });
        function Check_Click(objRef) {
            debugger;
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                //row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    //row.style.backgroundColor = "#C2D69B";
                }
                else {
                    //row.style.backgroundColor = "white";
                }
            }
            //Get the reference of GridView
            var GridView = row.parentNode;
            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];
                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <asp:HiddenField ID="hnduserId" runat="server" />
                <asp:HiddenField ID="hdnDist" runat="server" />
                <asp:HiddenField ID="hdnMandal" runat="server" />
                <h5 class="formmainheading" style="align-items: center">HHS Approved Benficiary</h5>

                <div class="row">
                    <div class="col-sm-4">
                        <label>Villages<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlVillages" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlVillages_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
            </div>
            <div id="DivTest" runat="server">
                <div class="table-responsive" style="overflow: auto;">
                    <table id="Testtbl" class="table table-bordered  tbldatatable d-l-spacing" style="width: 100%">
                        <thead>
                            <tr>
                                <th>S.No</th>
                                <th>HHID</th>
                                <th>CITIZEN NAME</th>
                                <th>DOB</th>
                                <th>User Number</th>
                            </tr>
                        </thead>
                    </table>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">
        $(function () {
            Vill();
        });


        function Vill() {
            var userid = $("#ContentPlaceHolder1_hnduserId").val();
            var Distid = $("#ContentPlaceHolder1_hdnDist").val();
            var Mandalid = $("#ContentPlaceHolder1_hdnMandal").val();
            var Villageid = $("#ContentPlaceHolder1_ddlVillages").val();
            $.ajax({
                type: "POST",
                url: "Test.aspx/GetTestDetails",
                async: true,
                data: "{'userid':'" + userid + "','Distid':'" + Distid + "','Mandalid':'" + Mandalid + "','Villageid':'" + Villageid + "'}",
                contentType: "application/json",
                beforesend: function () {
                    $("#loader").show();
                },

                success: function (res) {
                    if (res.d == "" || res.d == [] || res.d == '[]') {

                    }
                    else {
                        $("#DivTest").show();
                        var t = $('#Testtbl').DataTable({
                            data: res.d,
                            "destroy": true,
                            "pageLength": "10",
                            "searching": true,
                            responsive: true,
                            order: [[1, 'asc']],

                            columns: [
                                {
                                    'data': null, 'className': 'text-center'
                                },
                                 {
                                     'data': 'HHID', 'className': 'textalign_center'
                                 },
                                 {
                                     'data': 'CitizenName', 'className': 'textalign_center'
                                 },
                                 {
                                     'data': 'DOB', 'className': 'textalign_center'
                                 },
                                 {
                                     'data': 'Unumber', 'className': 'textalign_center'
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
                            errorAlert("No Data Found");
                            return false;
                        }
                    }
                },
                error: function (err) {
                    alert("Something Went rong!please Try Again Later");
                    $("#loader").hide();
                },
                complete: function (data) {
                    $("#loader").hide();
                }
            });
        }
    </script>
</asp:Content>
