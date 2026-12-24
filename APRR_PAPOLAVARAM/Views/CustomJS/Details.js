var bindtasble = $('#table');

$remove = $('#remove');
selections = [];

$(function () {

    //var resultobj = {};


    //resultobj.DistId = "0";
    //resultobj.ProjectId = "0";

    //GetDashboardDetails(resultobj);
    //$("#divtbl").show();

});




$(document).ready(function () {


    $("#btnGet").click(function () {


        var resultobj = {};

        resultobj.DistId = "0";
        resultobj.ProjectId = "0";
        //resultobj.Flag = ddlSearch.val();
        //resultobj.SecCode = "";
        //resultobj.BenId = SecBenId.val();
        GetDashboardDetails(resultobj);
        $("#divtbl").show();





    });
});






function GetDashboardDetails(resultobj) {
    //sec_code  cluster_id VolunteerID ben_id ben_name father_name phase_status ea_was_id layout_no



    var tablecolumns_array = [

          [


              { title: 'S.No', field: 's.no', align: 'center', valign: 'middle', formatter: indexformeter, sortable: true, rowspan: 2 },
             { title: 'Project Name', field: 'Project_Name', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
              { title: 'Agent Dept Name', field: 'Agent_Dept_Name', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
          { title: 'Department Name', field: 'DepartmentName', align: 'right', valign: 'right', sortable: true, visible: true, rowspan: 2 },
          { title: 'Estimated Cost Of Project', field: 'EstimatedCostOfProject', align: 'left', valign: 'middle', sortable: true, visible: true, rowspan: 2 },
            { title: 'Total Land Area Acquired', field: '', align: 'center', valign: 'middle', sortable: true, visible: true, colspan: 2 },


          { title: 'Date', field: 'Date', align: 'right', valign: 'left', sortable: true, visible: true, rowspan: 2 },
          { title: 'Status', field: 'Status', align: 'right', valign: 'left', sortable: true, visible: true, rowspan: 2 }
          ],
          [
                { title: 'Area Agri Land', field: 'Area_Agri_Land', align: 'left', valign: 'middle', sortable: true, visible: true }
                ,
          { title: 'Area Non Agri Land', field: 'Area_NonAgri_Land', align: 'left', valign: 'left', sortable: true, visible: true },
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
    var Result = Ajaxfunctioncall("TestPage.aspx", "GetDashboardDetails", "dailyobjjson", resultobj);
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




