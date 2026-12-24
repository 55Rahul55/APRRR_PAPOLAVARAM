var bindtasble = $('#table');
$remove = $('#remove');
selections = [];




$(window).on('load', function () {

    Exp_Confirmation_DistrictWiseReport();
});

function Exp_Confirmation_DistrictWiseReport() {


    var tablecolumns_array = [
        [
            //DistID	DistName
            { title: 'S.No', field: '', align: 'center', valign: 'middle', formatter: indexformeter , rowspan: 2 },
            { title: 'District Name', field: 'DistName', align: 'right', valign: 'middle', sortable: true, visible: true, rowspan: 2 },

            { title: 'District Details', field: '', align: 'center', valign: 'middle', sortable: true, visible: true, colspan: 2 },
           { title: 'District Details', field: '', align: 'center', valign: 'middle', sortable: true, visible: true, colspan: 3 },

        ],
        [
            { title: 'Dist ID', field: 'DistID', align: 'right', valign: 'middle', sortable: true, visible: true, },

            { title: 'District Name', field: 'DistName', align: 'right', valign: 'middle', sortable: true, visible: true, },

            { title: 'Dist ID', field: 'DistID', align: 'right', valign: 'middle', sortable: true, visible: true, },
            { title: 'District Name', field: 'DistName', align: 'left', valign: 'middle', visible: true },
            { title: ' Dist ID', field: 'DistID', align: 'left', valign: 'middle', visible: true }


        ]



    ];


       initTable(bindtasble, "Districtwise  Report", "Districtwise  Report", tablecolumns_array);
    Exp_Confirmation_DistrictWiseReport_FromDB();


}

function Exp_Confirmation_DistrictWiseReport_FromDB() {//fun start

    var CR_report = [];


    var Result = Ajaxfunctioncall_WithOutParams("TestPage.aspx", "Get_Districts");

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



//function goback() {
//    event.preventDefault();
//    history.go(-1);
//    //return false;
//}


function initTable(bindtable, file_name, worksheet_name, column_array) {

    bindtable.bootstrapTable({

        exportOptions: {
            escape: false,
            fileName: file_name
            , worksheetName: worksheet_name
        },
        // exportDataType:$(this).val(),
        //  exportTypes:['excel','pdf'],
        // exportTypes: ['excel', ],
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
    //return $(window).height() - $('h1').outerHeight(true);
    return 610;
    //for default table height
}

function getIdSelections() {
    return $.map($table.bootstrapTable('getSelections'), function (row) {
        return row.SNO
    });
}


function indexformeter(value, row, index) {
    return 1 + index;
}
function footformtr_totaltxt(data) {
    return 'Total';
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
        return result.toFixed(0)
    }, 0);
}



function detailFormatter(index, row) {
    //alert('You Expand, row: ' + JSON.stringify(row));
    var resultobj = {};

    resultobj.ItemType_Id = row.ItemType_Id;
    var tblcontent = BindItemModal(resultobj);

    return tblcontent;
}


function operateFormatter(value, row, index) {

    var statusid = (row.STATUS_ID);

    return [
        //'<a class="like" href="javascript:void(0)" title="Like">',
        //'<i class="glyphicon glyphicon-heart"></i>',
        //'</a>  ',
        //'<a class="save" href="javascript:void(0)" title="save">',
        //'<i class="glyphicon glyphicon-saved"></i>',
        //'</a>  ',

        '<a class="Edit" href="javascript:void(0)" title="Edit">',
        '<i class="glyphicon glyphicon-edit"></i>',
        '</a>  '

        ,
        '<a class="remove" href="javascript:void(0)" title="Remove">',
        '<i class="glyphicon glyphicon-remove"></i>',
        '</a>'
    ].join('');

}



//window.operateEvents = {
//    'click .like': function (e, value, row, index) {
//        alert('You click like action, row: ' + JSON.stringify(row));
//    },



//    'click .getseclist': function (e, value, row, index) {
//        //var encrstring = "DistId=" + $.trim(row.Dist_ID) + "&Divisionid=" + $.trim(row.Division_ID) + "&SubDivisionid=" + $.trim(row.SubDIvCode);    DistrictID  DistrictName


//        var encrstring = "DistId=" + $.trim(row.DistrictID) + "&DistrictName=" + $.trim(row.DistrictName);
//        var encripted_Params = GetEncripted_String(encrstring);


//        var pageurl = "ConstituencyExpReport.aspx?" + encripted_Params;

//        window.open(pageurl, '_self');


//    }

//};

function Linkformater_attendance(value, row, index) {

    var chekstatus = row.Attendance_Status;


    if ($.trim(chekstatus) == "A") {
        return { checked: false }
        // return '<input type="checkbox"  class="btn btn-success setattendance"/> ';
    }
    else {
        return { checked: true }
        // return '<input type="checkbox" checked="true" class="btn btn-success setattendance"/> ';
    }
}

function Linkformater_secrtlist(value, row, index) {

    return '<a class="text-primay getseclist" href="javascript:void(0)" title="Status" name="2"> ' + value + '</a>  ';

}

function Linkformater_statusview(value, row, index) {
    //<i class="glyphicon glyphicon-eye-open"></i>

    return '<a class="statusview" href="javascript:void(0)" title="Status" name="2">' + value + ' </a>  ';

}

function Linkformater_ChangeRequest(value, row, index) {


    return '<a class="btn btn-warning reqhistory" href="javascript:void(0)" title="Status" name="2"> Action</a>  ';

}

function Linkformater_ViewEmp(value, row, index) {


    return '<a class="btn btn-warning viewempesr" href="javascript:void(0)" title="Action" name="2"> Action</a>  ';

}






