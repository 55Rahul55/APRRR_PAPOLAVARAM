var bindtasble = $('#table');

$remove = $('#remove');
selections = [];

$(function () {

    //var resultobj = {};
    GetAPRR_PAPOLAVARAMDistricts('ddlDistrict');
    BindLabels();

    //resultobj.DistId = "0";
    //resultobj.ProjectId = "0";

    //GetDashboardDetails(resultobj);
    //$("#divtbl").show();
    $("#ddlDistrict").change(function () {
        var ddlDistrict = $("#ddlDistrict");
        $("#ddlProject").empty();
        $("<option value='0' selected>--ALL--</option>").appendTo("#ddlProject");
        //$('#ddlProject option[value="-1"]').attr('selected', 'selected');



        GetProjectsWise('ddlProject', ddlDistrict.val());
        //Projects
        var District = $("#ddlDistrict").val();
        var Project = $("#ddlProject").val();
        var resultobj = {};

        resultobj.DistId = District;
        resultobj.ProjectId = Project;

        GetDashboardDetails(resultobj);
        $("#divtbl").show();


    });

    $("#ddlProject").change(function () {


        //Projects
        var District = $("#ddlDistrict").val();
        var Project = $("#ddlProject").val();
        var resultobj = {};

        resultobj.DistId = District;
        resultobj.ProjectId = Project;

        GetDashboardDetails(resultobj);
        $("#divtbl").show();

    });


});













$(document).ready(function () {



    var resultobj = {};

    resultobj.DistId = "0";
    resultobj.ProjectId = "0";
    //resultobj.Flag = ddlSearch.val();
    //resultobj.SecCode = "";
    //resultobj.BenId = SecBenId.val();
    GetDashboardDetails(resultobj);
    $("#divtbl").show();



});




function GetDashboardDetails(resultobj) {
    //sec_code  cluster_id VolunteerID ben_id ben_name father_name phase_status ea_was_id layout_no



    var tablecolumns_array = [

          [

//Project_Name  Agent_Dept_Name  DepartmentName   EstimatedCostOfProject  Area_Agri_Land Area_NonAgri_Land     Date Status


              { title: 'S.No', field: 's.no', align: 'center', valign: 'middle', formatter: indexformeter, sortable: true, rowspan: 2 },
             { title: 'Project Name', field: 'Project_Name', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
              { title: 'Agent Dept Name', field: 'Agent_Dept_Name', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
          { title: 'Department Name', field: 'DepartmentName', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
          { title: 'Estimated Cost Of Project', field: 'EstimatedCostOfProject', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
            { title: 'Total Land Area Acquired', field: '', align: 'center', valign: 'middle', sortable: true, visible: true, colspan: 2 },
          { title: 'Date', field: 'Date', align: 'right', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
          { title: 'Status', field: 'Status', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 }
          ],
          [
                { title: 'Area Agri Land', field: 'Area_Agri_Land', align: 'left', valign: 'middle', sortable: true, visible: true },
          { title: 'Area Non Agri Land', field: 'Area_NonAgri_Land', align: 'left', valign: 'middle', sortable: true, visible: true }
          ]

    ];



    initTable(bindtasble, "Beneficiary  Details ", "Beneficiary  Details", tablecolumns_array);

    GetAadhaarDetails_ReportFromDB(resultobj);

}


//function footformtr_totaltxt(data) {
//    return 'Total';
//}
function footformtr_totaltxt(data) {
    return 'Total';
}



function GetAadhaarDetails_ReportFromDB(resultobj) {//fun start
    var CR_report = [];
    //debugger;
    var Result = Ajaxfunctioncall("Testsample.aspx", "GetDashboardDetails", "dailyobjjson", resultobj);
    // var Result = Ajaxfunctioncall_WithOutParams("SearchBeneficiaryDetails.aspx", "GetBeneficiaryDetailsReport");

    if (Result != '') {



        if (Result.d.length > 0) {
            var result_dt = JSON.parse(Result.d);
            CR_report = result_dt;
            bindtasble.bootstrapTable('load', CR_report);


        }
        else {
            bindtasble.bootstrapTable('load', CR_report);
        }

    }
    else {
        bindtasble.bootstrapTable('load', CR_report);
    }




}

function GetAPRR_PAPOLAVARAMDistricts(Dept_ctrl) {//fun start
    var Result = Ajaxfunctioncall_WithOutParams("Testsample.aspx", "Get_Districts");


    var yourValue = '-1'; // 'Default';
    $("#" + Dept_ctrl).empty();
    //$("<option value='-1' selected>Choose</option>").appendTo("#" + Dept_ctrl);
    $("<option value='0'>--ALL--</option>").appendTo("#" + Dept_ctrl);
    if (Result != '[]') {
        //alert("length=" + Result.d.length + Result.d.ItemType_Name);

        var roomdata = JSON.parse(Result.d);

        $.each(roomdata, function (key, value) {
            // debugger;
            $("#" + Dept_ctrl).append($("<option></option>").val(value.DistID).html(value.DistName));
            //DistID	DistName
        });
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');
        //        $("<option value='999' selected>Others</option>").appendTo("#ddlcurttype");
        //   $("#" + Dept_ctrl).select2("val", yourValue);
    }
    else {
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


    }

} //fun end


//Divisions
function GetProjectsWise(Dept_ctrl, DistrictId) {//fun start
    //  var Result = Ajaxfunctioncall_WithOutParams("DefaultMaster.aspx", "GetLayoutMSTR_AE");

    var Result = Ajaxfunctioncall_singelparam("Testsample.aspx", "GetProjects", "dailyobjjson", DistrictId);

    var yourValue = '0'; // 'Default';
    $("#" + Dept_ctrl).empty();

    $("<option value='0'>--ALL--</option>").appendTo("#" + Dept_ctrl);
    //$("<option value='0' selected>All</option>").appendTo("#" + Dept_ctrl); DivisionID,b.DivisionName  
    if (Result != '[]') {
        //alert("length=" + Result.d.length + Result.d.ItemType_Name);
        if (Result.length > 0) {
            var roomdata = JSON.parse(Result);

            $.each(roomdata, function (key, value) {
                // debugger;
                $("#" + Dept_ctrl).append($("<option></option>").val(value.ProjectID).html(value.Project_Name));
                //ProjectID	Project_Name
            });
            $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');
            //        $("<option value='999' selected>Others</option>").appendTo("#ddlcurttype");
            //  $("#" + Dept_ctrl).select2("val", yourValue);
        }
        else {
            $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


        }
    }
    else {
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


    }

} //Divisions fun end



//----------------------------------------------------------------------------------
function footformtr_totaltxt(data) {
    return 'Total';
}
function indexformeter(value, row, index) {
    return 1 + index;
}

function footformtr_totalAmount(data) {
    var field = this.field;
    return data.map(function (row) {
        var prval = row[field];

        return +prval;

    }).reduce(function (sum, i) {
        var x = parseFloat(sum);
        var y = isNaN(parseFloat(i)) ? 0 : parseFloat(i);
        let result = x + y;
        return result.toFixed(2)
        //.toFixed(0)
    }, 0);
}

function initTable(bindtable, file_name, worksheet_name, column_array) {

    bindtable.bootstrapTable({

        exportOptions: {
            escape: false,
            fileName: file_name
                      , worksheetName: worksheet_name
        },
        // exportDataType:$(this).val(),
        //  exportTypes:['excel','pdf'],
        exportTypes: ['excel'],
        toolbar: "#toolbar",
        search: true,
        showRefresh: true,
        showToggle: true,
        showColumns: true,
        showExport: true,
        //        detailView: true,
        //        detailFormatter: "detailFormatter",
        minimumCountColumns: 2,
        showPaginationSwitch: true,
        pagination: true,
        idField: "id",
        pageSize: 10,
        pageList: "[5,10, 25, 50, 100, ALL]",
        showFooter: false,
        height: getHeight(),
        columns: column_array

    });



    // sometimes footer render error.
    setTimeout(function () {
        bindtable.bootstrapTable('resetView');
    }, 200);
    bindtable.on('check.bs.table uncheck.bs.table ' +
                    'check-all.bs.table uncheck-all.bs.table', function () {
                        $remove.prop('disabled', !bindtable.bootstrapTable('getSelections').length);

                        //debugger;
                        // save your data, here just save the current page
                        selections = getIdSelections();
                        // push or splice the selections if you want to save all data selections
                    });
    bindtable.on('expand-row.bs.table', function (e, index, row, $detail) {

    });
    bindtable.on('all.bs.table', function (e, name, args) {
        console.log(name, args);
    });
    $remove.click(function () {
        //   debugger;
        BootstrapDialog.confirm('Are you sure you want to Delete this selected rows?', function (result) {
            if (result) {

                var ids = getIdSelections();
                for (var i = 0; i < ids.length; i++) {
                    var Deletestatus = DeleteEmployees(JSON.stringify(ids[i]));
                    if (Number(Deletestatus) > 0) {
                        //alert('success');
                        bindtable.bootstrapTable('remove', {
                            field: 'SNO',
                            values: ids
                        });
                    }
                    bindtable.bootstrapTable('load', EmployeeData());
                    bindtable.prop('disabled', true);
                }

            }
        });



    });
    $(window).resize(function () {
        bindtable.bootstrapTable('resetView', {
            height: getHeight()
        });
    });





}

function getHeight() {
    return 610;
}

function getIdSelections() {
    return $.map($table.bootstrapTable('getSelections'), function (row) {
        return row.SNO
    });
}


function BindLabels() {

    var DistId = $("#ddlDistrict").val();
    var ProjectId = $("#ddlProject").val();
    //var DistId = $("#ContentPlaceHolder1_gvAncilary1_txtAadhaar_0").val();
    //var ProjectId = $("#ContentPlaceHolder1_gvAncilary1_txtAadhaar_0").val();
    $.ajax({
        type: "POST",
        url: "Testsample.aspx/GetDashboardLabels",
        data: "{'Distid':'" + DistId + "','ProjectID':'" + ProjectId + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            var Result = data.d;
            
            var NoofProjects = Result[0]['TotalProjects'];
            var Approved = Result[0]['ApprovedCount'];
            var Pending = Result[0]['PendingCount'];
            var RequisitionsSubmitted = Result[0]['SubmittedCount'];

            $("#ContentPlaceHolder1_lblNoofProjects").val(NoofProjects);
            $("#ContentPlaceHolder1_lblApproved").val(Approved);
            $("#ContentPlaceHolder1_lblPending").val(Pending);
            $("#ContentPlaceHolder1_lblReqSubmitted").val(RequisitionsSubmitted);

            return false;

        },

        error: function (response) {
            var Res = response;
            // return false;
        }
        //});

    });

}



