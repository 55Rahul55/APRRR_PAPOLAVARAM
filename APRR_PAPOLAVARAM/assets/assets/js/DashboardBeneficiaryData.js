
var bindtasble = $('#table'),
            $remove = $('#remove'),
            selections = [];

$(function () {
    GetDistrictwiseBeneficiaryData();
    
});




function GetDistrictwiseBeneficiaryData() {


    var tablecolumns_array = [
                             [
                                 //DistName	MandalId	MandalName	BenCnt	NotGrounded	PerNotGrounded	Grounded	Pergrd
                                 //Sno	DistName	MandalId	MandalName	BenCnt	NotGrounded	PerNotGrounded	Grounded	Pergrd
                                        { title: 'S.No.', field: 'Sno', align: 'center', valign: 'middle', visible: true },
                                        
                                       { title: 'Mandal Name', field: 'MandalName', align: 'left', valign: 'middle', sortable: true, visible: true, footerFormatter: footformtr_totaltxt },
                                       { title: 'No. of Beneficiaries', field: 'BenCnt', align: 'right', valign: 'middle', sortable: true, visible: true, footerFormatter: footformtr_totalAmount },
                                       { title: 'No. of Beneficiaries Grounded', field: 'Grounded', align: 'right', valign: 'middle', sortable: true, visible: true, footerFormatter: footformtr_totalAmount },
                                       { title: 'Grounded Percentage', field: 'Pergrd', align: 'right', valign: 'middle', sortable: true, visible: true },
                                       { title: 'No. of Beneficiaries Not Grounded', field: 'NotGrounded', align: 'right', valign: 'middle', sortable: true, visible: true, footerFormatter: footformtr_totalAmount },
                             { title: 'Not Grounded Percentage', field: 'PerNotGrounded', align: 'right', valign: 'middle', sortable: true, visible: true }




                             ]

    ];

    initTable(bindtasble, "District Wise Beneficiary Data", "District Wise Beneficiary Data", tablecolumns_array);
    GetDistrictwiseBeneficiaryData_FromDB();

}

function GetDistrictwiseBeneficiaryData_FromDB() {//fun start
    var CR_report = [];
    var Result = Ajaxfunctioncall_WithOutParams("DashboardNew.aspx", "GetDistrictwiseBeneficiaryData");

    //var Result = Ajaxfunctioncall("ViewUnderEmployees.aspx", "GetUnderEmployeeDetails_Admin", "dailyobjjson", resultobj);

    if (Result != '') {

        if (Result.d.length > 0) {

            var result_dt = JSON.parse(Result.d);
            CR_report = result_dt;
        }

    }

    bindtasble.bootstrapTable('load', CR_report);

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
        showFooter: true,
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
        //if (index % 2 == 1) {
        //    $detail.html('Loading from ajax request...');
        //    $.get('LICENSE', function (res) {
        //        $detail.html(res.replace(/\n/g, '<br>'));
        //    });
        //}
    });
    bindtable.on('all.bs.table', function (e, name, args) {
        console.log(name, args);
    });
    
    $(window).resize(function () {
        bindtable.bootstrapTable('resetView', {
            height: getHeight()
        });
    });


}

function getHeight() {
    //return $(window).height() - $('h1').outerHeight(true);
    return 610;
    //for default table height
}

function getIdSelections() {
    return $.map($table.bootstrapTable('getSelections'), function (row) {
        return row.SNO
    });
}



function detailFormatter(index, row) {
    //alert('You Expand, row: ' + JSON.stringify(row));
    var resultobj = {};

    resultobj.ItemType_Id = row.ItemType_Id;
    var tblcontent = BindItemModal(resultobj);

    return tblcontent;
}




function footformtr_totaltxt(data) {
    return 'Total';
}
//footformtr_totalmandays
function footformtr_totalAmount(data) {
    var field = this.field;
    return data.map(function (row) {
        var prval = row[field];

        return +prval;

    }).reduce(function (sum, i) {
        var x = parseFloat(sum);
        var y = isNaN(parseFloat(i)) ? 0 : parseFloat(i);
        let result = x + y;
        return result.toFixed(0)
    }, 0);
}

function footformtr_totalDeptAmount(data) {
    var field = this.field;
    return data.map(function (row) {
        var prval = row[field];
        return +prval;

    }).reduce(function (sum, i) { return sum + i; }, 0);
}




