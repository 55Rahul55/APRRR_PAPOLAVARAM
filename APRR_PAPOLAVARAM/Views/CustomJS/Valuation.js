var bindtasble = $('#table');

$remove = $('#remove');
selections = [];

$(function () {

    Valution();
});


$(document).ready(function () {



});






function GetValuationDetails(resultobj) {

    //    ,'0' as Amount_Allowed_Trees
    //,'0' as Amount_Allowed_Structure
    //,'0' as Amount_Allowed_Crops
    //,'0' as Amount_Damages
    //,'0' as Amount_Tenant
    var tablecolumns_array = [

          [

              { title: 'S.No', field: 's.no', align: 'center', valign: 'middle', formatter: indexformeter, sortable: true, colspan: 1 },
             { title: 'RS No', field: 'RSNo', align: 'left', valign: 'middle', sortable: true, visible: true, colspan: 1 },
              { title: 'Name and Address of the <br> Interested Persons', field: 'Name_Address_IntrstedPersion', align: 'left', valign: 'middle', sortable: true, visible: true, colspan: 1 },
          { title: 'Extent Under LA <br>In Acres', field: 'Extent_Under_LA_Accress', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },
          { title: 'Market Value per Acres  (DeterMined as <br> Provided Under Section 26) (in Rs.)', field: 'Market_Value_Acre', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },
            { title: 'Total Market Value of the <br>Property (Col 4x5) (in Rs.)', field: 'Total_Market_Value', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },


          { title: 'Factor Value As per 1st Schedule of RFCT Act 2013<br>  Read with Sec. 28(1) of GOMSNO.389, Revenue (LA) <br> Dept, Dated 20.11.2014 (in Rs.)', field: 'Factor_Value', align: 'right', valign: 'right', sortable: true, visible: true, colspan: 1 },
          { title: 'Amount Allowed for Trees, Houses or <br> any  other immovable things (Determined as  <br>Provided  under Section 29 (in Rs.)', field: 'Amount_Allowed_Trees', align: 'right', valign: 'left', sortable: true, visible: true, colspan: 1 },
          { title: 'Amount Allowed for Structure (in Rs.)', field: 'Amount_Allowed_Trees', align: 'right', valign: 'left', sortable: true, visible: true, colspan: 1 },
          { title: 'Amount Allowed for Crops <br> (in Rs.)', field: 'Amount_Allowed_Crops', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },
            { title: 'Amount Allowed for Damages <br> (in Rs.)', field: 'Amount_Allowed_Crops', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },
              { title: 'Amount Allowed for Tenant <br> (in Rs.)', field: 'Amount_Allowed_Crops', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },
          { title: 'Compensation for the Property <br> (7+8+9) (in Rs.)', field: 'Compensition_Property', align: 'middle', valign: 'left', sortable: true, visible: true, colspan: 1 },
          { title: 'Solatium U/s 30(1) of LA RR Act 2013 <br>  (100% on Col.No.10) (in Rs.)', field: 'Solatium', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 },
          { title: '12% Additional Market value on Col.No.6 <br>(From the Date of PN/SIA to the Date of Passing<br>  of Award) U/s 30(3) of LA RR Act 2013 (in Rs.) ', field: 'Additional_Market_Values_12_Percentage', align: 'right', valign: 'left', sortable: true, visible: true, colspan: 1 },
          { title: 'Total Compensation (in Rs.)', field: 'Total_Compensition', align: 'right', valign: 'middle', sortable: true, visible: true, colspan: 1 }
          ]
          ,
          [
                { title: '1', field: 's.no', align: 'left', valign: 'middle', formatter: indexformeter, visible: true },
                { title: '2', field: 'RSNo', align: 'left', valign: 'middle', visible: true },
                { title: '3', field: 'Name_Address_IntrstedPersion', align: 'left', valign: 'middle', visible: true },
                { title: '4', field: 'Extent_Under_LA_Accress', align: 'right', valign: 'middle', visible: true },
                { title: '5', field: 'Market_Value_Acre', align: 'right', valign: 'middle', visible: true },
                { title: '6', field: 'Total_Market_Value', align: 'right', valign: 'middle', visible: true },
                { title: '7', field: 'Factor_Value', align: 'right', valign: 'middle', visible: true },
                { title: '8', field: 'Amount_Allowed_Trees', align: 'right', valign: 'middle', visible: true },
                { title: '9', field: 'Amount_Allowed_Structure', align: 'right', valign: 'middle', visible: true },
                { title: '10', field: 'Amount_Allowed_Crops', align: 'right', valign: 'middle', visible: true },
                   { title: '1', field: 'Amount_Damages', align: 'right', valign: 'middle', visible: true },
                      { title: '12', field: 'Amount_Tenant', align: 'right', valign: 'middle', visible: true },
                { title: '13', field: 'Compensition_Property', align: 'right', valign: 'middle', visible: true },
                { title: '14', field: 'Solatium', align: 'right', valign: 'middle', visible: true },
                { title: '15', field: 'Additional_Market_Values_12_Percentage', align: 'right', valign: 'middle', visible: true },
                { title: '16 (13 + 14 +15)', field: 'Total_Compensition', align: 'right', valign: 'middle', visible: true }

          ]

    ];



    initTable(bindtasble, "Valuation Details ", "Valuation Details", tablecolumns_array);

    GetValuationDetails_ReportFromDB(resultobj);

}


//function footformtr_totaltxt(data) {
//    return 'Total';
//}
function footformtr_totaltxt(data) {
    return 'Total';
}



function GetValuationDetails_ReportFromDB(resultobj) {//fun start
    var CR_report = [];
    //debugger;
    var Result = Ajaxfunctioncall("Valuation.aspx", "GetValuationDetails", "dailyobjjson", resultobj);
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
        locale: 'th-TH',
        charset: 'utf-8',
        exportDataType: ['basic', 'all', 'selected'],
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




function Valution() {
    var District = $("#ContentPlaceHolder1_ddlDistrict").val();
    var Project = $("#ContentPlaceHolder1_ddlProjectName").val();
    var ReqNo = $("#ContentPlaceHolder1_ddlReqNo").val();
    var PNID = $("#ContentPlaceHolder1_ddlPN").val();
    var DDNo = $("#ContentPlaceHolder1_ddlDDID").val();
    var SurveryNo = $("#ContentPlaceHolder1_ddlSurveyNo").val();
    var resultobj = {};
    //DistrictID ProjectID RequisitionNo PNID DDID

    resultobj.DistrictID = District;
    resultobj.ProjectID = Project;
    resultobj.RequisitionNo = ReqNo;
    resultobj.PNID = PNID;
    resultobj.DDID = DDNo;
    //resultobj.Flag = ddlSearch.val();
    //resultobj.SecCode = "";
    //resultobj.BenId = SecBenId.val();
    GetValuationDetails(resultobj);
    $("#divtbl").show();

}