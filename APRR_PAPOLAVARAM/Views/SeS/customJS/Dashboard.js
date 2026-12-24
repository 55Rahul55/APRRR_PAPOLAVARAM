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


//$(document).ready(function () {



//    var resultobj = {};


//    resultobj.DistId = "0";
//    resultobj.ProjectId = "0";

//    GetDashboardDetails(resultobj);
//    $("#divtbl").show();

//});




$(document).ready(function () {


    $("#btnGet").click(function () {
        var ddlSearch = $("#ddlSearch");
        var SecBenId = $("#ddlSearch1");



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

//Project_Name  Agent_Dept_Name  DepartmentName   EstimatedCostOfProject  Area_Agri_Land Area_NonAgri_Land     Date Status


              { title: 'S.No', field: 's.no', align: 'center', valign: 'middle', formatter: indexformeter, sortable: true },
             { title: 'Project Name', field: 'Project_Name', align: 'left', valign: 'middle', sortable: true, visible: true },
              { title: 'Agent Dept Name', field: 'Agent_Dept_Name', align: 'left', valign: 'middle', sortable: true, visible: true },
          { title: 'Department Name', field: 'DepartmentName', align: 'right', valign: 'right', sortable: true, visible: true },
          { title: 'Estimated Cost Of Project', field: 'EstimatedCostOfProject', align: 'left', valign: 'middle', sortable: true, visible: true },

          { title: 'Area Agri Land', field: 'Area_Agri_Land', align: 'left', valign: 'middle', sortable: true, visible: true },
          { title: 'Area Non Agri Land', field: 'Area_NonAgri_Land', align: 'left', valign: 'left', sortable: true, visible: true },

          { title: 'Date', field: 'Date', align: 'right', valign: 'left', sortable: true, visible: true },
          { title: 'Status', field: 'Status', align: 'right', valign: 'left', sortable: true, visible: true }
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





function operateFormatter(value, row, index) {

    var statusid = (row.STATUS_ID);

    return [

                 '<a class="Edit" href="javascript:void(0)" title="Edit">',
                '<i class="glyphicon glyphicon-edit"></i>',
                '</a>  '

                        ,
                        '<a class="remove" href="javascript:void(0)" title="Remove">',
                        '<i class="glyphicon glyphicon-remove"></i>',
                        '</a>'
    ].join('');

}

window.operateEvents = {
    'change .verifydate': function (e, value, row, index) {
        var inputdate = $(e.target).val();;
        var dt = $.datepicker.formatDate('dd/mm/yy', new Date(inputdate));
        row.VerifiedDate = dt;
    },
    'change .qntyentry': function (e, value, row, index) {

    },

    'change .remarks': function (e, value, row, index) {
        row.Remarks = $(e.target).val();

    },



    'click .getseclist': function (e, value, row, index) {
        var encrstring = "MaterialtypeID=" + $.trim(row.MaterialTypeID) + "&MaterialtypeName=" + $.trim(row.MaterialTypeName) + "&SecreID=" + $.trim(row.Sec_Code)

                            + "&ComponentId=" + $.trim(row.ComponentID) + "&ComponentName=" + $.trim(row.ComponentName);
        var encripted_Params = GetEncripted_String(encrstring);


        var pageurl = "BenefeciariesRejection.aspx?" + encripted_Params;

        window.open(pageurl, '_self');

    },

    'change .godowncls': function (e, value, row, index) {

        row.GodownID = $(e.target).val();

    }
};

function Linkformater_verifydate(value, row, index) {
    var rno = Number(index + 1);
    var verdate = "txtverdate_" + rno;

    return "<input type='date' id='" + verdate + "' date-format='dd/mm/yyyy'   style='width : 100px;' class='form-control verifydate' onkeypress='return Nothingtype(event);' maxlength='10'/>";

}

function Linkformater_godownlist(value, row, index) {

    return '<select id="ddlgodown_' + index + '" style="width: 100%;" class="personalSelectClass form-control select2 godowncls">' +
                                                           ' <option value="00" selected="selected">Choose</option>' +

                                                       ' </select>';

}



function Linkformater_attendance_First_half(value, row, index) {

    var chekstatus = row.FirstHalf_Status;

    var rownumber = Number(index + 1);
    var Week_Public_Off_Eligibility = row.Week_Public_Off_Eligibility;
    var fstchckbox_id = "firsthalf_" + rownumber;
    if ($.trim(chekstatus) == "1") {
        //return{checked:false}uncheck
        return '<input type="checkbox" checked="true"  class="btn btn-success firsthalfevent" id="' + fstchckbox_id + '"/> ';
    }
    else if ($.trim(chekstatus) == "14") {
        return '<input type="checkbox" checked="true"  class="btn btn-success firsthalfevent" id="' + fstchckbox_id + '"/> ';
    }
    else {
        //return{checked:true} check

        if (($.trim(Week_Public_Off_Eligibility) == "18")) {
            return '<input type="checkbox"  class="btn btn-success firsthalfevent " disabled id="' + fstchckbox_id + '"/> ';
        }
        else {
            return '<input type="checkbox"  class="btn btn-success firsthalfevent "  id="' + fstchckbox_id + '"/> ';
        }
    }
}
//Linkformater_getseclist

function Linkformater_getseclist(value, row, index) {

    return '<a class="text-primay getseclist" href="javascript:void(0)" title="Status" name="Mandal Name"> ' + value + '</a>  ';

}


function Linkformater_qnttyentry(value, row, index) {
    var rno = Number(index + 1);
    var qntytxt = "txtqnty_" + rno;

    return "<input type='text' id='" + qntytxt + "'    style='width : 100px;' class='form-control qntyentry' onkeypress='return isonlydecimalNumberKeytouch_allowingzero(event,this);' maxlength='5'/>";

}
function Linkformater_remarks(value, row, index) {
    var rno = Number(index + 1);
    var txtremarks = "txtremarks_" + rno;

    return "<input type='text' id='" + txtremarks + "'    style='width : 100px;' class='form-control remarks' onkeypress='return Valtxtfirstchar_alphanumeric(event,this);' maxlength='200'/>";

}

//Linkformater_qnttyentry

//for table binding functions end
/////////////////////////////////////////////////////////////////////////////////////////////////////**************************************\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\




