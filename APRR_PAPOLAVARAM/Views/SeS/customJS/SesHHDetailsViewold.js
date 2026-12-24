var bindtasble = $('#tbltrack');
$remove = $('#remove');
selections = [];

$(function () {

  //  $(".select2").select2();
 

    //$("#divtbl").hide();





});




function Docdetails(colID,fuID) {

    var columnID = $('#ContentPlaceHolder1_' + colID);
    var FileID = $('#ContentPlaceHolder1_' + fuID);

    var resultobj = {};
    resultobj.ColID = columnID.val();
    resultobj.FileControlID = FileID;
    UpdateDocumentDetails(resultobj);

}

       
//   contentType: 'multipart/form-data ; charset=utf-8', contentType: "application/json; charset=utf-8",


  




function UpdateDocumentDetails(resultobj) {//fun start
    //  debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "Updatesesdocuments", "dailyobjjson", resultobj);

    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            succ_msg = JSON.parse(Result.d);
        }


    }


    if (succ_msg.length > 0) {
        alert(succ_msg);






        //for  pop close
        //var modal1 = $("#btnpopupclose", window.parent.document);

        //modal1.click();

    }


}

function Commonsave(textvalue, hdnfield) {
    debugger;
    var objtextvalue;

    //  hdngender hdnmarried   hdnmarriagecertificate  hdnpersonwithdisability   hdnvoterid  hdndrivinglicence   hdnschooltc
    //  hdnstudycertificate  hdnmarkslist   hdnpan    hdnpassportnumber    hdnbankdetails    hdnpettykiranashop
    //  hdncattleshed   hdntoilet  hdnkitchen  hdnotherassests  hdntrees
    if (hdnfield == "hdngender" || hdnfield == "hdnmarried" || hdnfield == "hdnmarriagecertificate" || hdnfield == "hdnpersonwithdisability" || hdnfield == "hdnvoterid" ||
        hdnfield == "hdndrivinglicence" || hdnfield == "hdnschooltc" || hdnfield == "hdnstudycertificate" || hdnfield == "hdnmarkslist" ||
        hdnfield == "hdnpan" || hdnfield == "hdnpassportnumber" || hdnfield == "hdnbankdetails" || hdnfield == "hdnpettykiranashop" ||
        hdnfield == "hdncattleshed" || hdnfield == "hdntoilet" || hdnfield == "hdnkitchen" || hdnfield == "hdnotherassests" || hdnfield == "hdntrees") {

        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
    }
    else {

        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).val();
    }


    var objcolumnID = $('#ContentPlaceHolder1_' + hdnfield);

    var resultobj = {};
    resultobj.ColumnID = objcolumnID.val();
    resultobj.Value = objtextvalue;
    UpdateDetails(resultobj);

}

function UpdateDetails(resultobj) {//fun start
    //  debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "Updatesesdetails", "dailyobjjson", resultobj);

    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            succ_msg = JSON.parse(Result.d);
        }


    }


    if (succ_msg.length > 0) {
        alert(succ_msg);






        //for  pop close
        //var modal1 = $("#btnpopupclose", window.parent.document);

        //modal1.click();

    }


}


function TrackUpdates(ID) {


    var columnid = $('#ContentPlaceHolder1_' + ID).val();



    var resultobj = {};

    resultobj.ColumnID = $('#ContentPlaceHolder1_' + ID).val();

   
    Getsesdetailsupdatetrack(resultobj);
    $("#memberModal").modal('show');





}


function UpdateCattleCount() {
    debugger;
   
    var gridview = document.getElementById('ContentPlaceHolder1_grdCattle'); //GridView1 is the id of ur gridview. grdCattle
    var grdrows = gridview.rows;

    var count = 0;
   
    for (var i = 1; i < grdrows.length; i++) {
        j = i - 1;
        var chk = document.getElementById('ContentPlaceHolder1_grdCattle_chkcattle_' + j);
        if (chk.checked)
        {
            var cattleid = document.getElementById('ContentPlaceHolder1_grdCattle_lblcattleid_' + j).innerHTML;
            var cattlecount = document.getElementById('ContentPlaceHolder1_grdCattle_txtcattlecount_' + j).value;

            var resultobj = {};
            resultobj.CattleCount = cattlecount;
            resultobj.CattleID = cattleid;

           CattleDetails(resultobj);
          
           count++;  //increment count
           
        }
        
           
   

        
    }

    //compare chk count == incremental count
    if (count == callcount)
    {
        alert("Updated Successfully");

    }
    else {
        alert("Something went wrong");

    }

}

var callcount = 0;
function CattleDetails(resultobj) {//fun start
    //  debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "UpdateCattleCount", "dailyobjjson", resultobj);

    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            if (Result.d[1] == '1') {
               return callcount ++;
            }
            else {

                return callcount;
            }
            //succ_msg = JSON.parse(Result.d);

        }


    }


    //if (callcount > 0) {
    //    //alert(succ_msg);
    //    return callcount;
      


    //    //for  pop close
    //    //var modal1 = $("#btnpopupclose", window.parent.document);

    //    //modal1.click();

    //}


}




function Getsesdetailsupdatetrack(resultobj) {


    var tablecolumns_array = [
                             [

                             //    UserID	ColumnName	Old_Value	New_Value	UpdatedDate	SES_SurveyID

                             { title: 'S.No', field: 'Sno', align: 'center', valign: 'middle', sortable: true, formatter:indexformeter },
                             { title: 'User', field: 'UserID', align: 'left', valign: 'middle', sortable: true, visible: true },
                             { title: 'Field Name', field: 'ColumnName', align: 'left', valign: 'middle', sortable: true, },
                             { title: 'Previous Value', field: 'Old_Value', align: 'left', valign: 'middle', sortable: true, visible: true },
                             { title: 'Modified Value', field: 'New_Value', align: 'left', valign: 'middle', sortable: true, visible: true },
                             { title: 'Updated Date', field: 'UpdatedDate', align: 'left', valign: 'middle', sortable: true, visible: true },
                             { title: 'SES SurveyID', field: 'SES_SurveyID', align: 'middle', valign: 'middle', sortable: true, visible: true }
                            // { title: 'PD<br/>Quantity[MT]', field: 'PDQuantity', align: 'right', valign: 'middle', sortable: true, visible: true, footerFormatter: footformtr_totalAmount, footerFormatter: footformtr_totaltxt },
                            
                             ]

    ];


    initTable(bindtasble, "SES Update Details Track", "SES Update Details Track", tablecolumns_array);

    Getsesdetailsupdatetrack_FromDB(resultobj);

}
function footformtr_totaltxt(data) {
    return 'Total';
}
function Linkformater_indentid(value, row, index) {
    return '<a class="text-primay getindent" href="javascript:void(0)" title="Status" name="Indent ID"> ' + value + '</a>  ';
}

function Getsesdetailsupdatetrack_FromDB(resultobj) {//fun start
    var CR_report = [];
    //debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "GetsesDataUpdatedTrack", "dailyobjjson", resultobj);
    // var Result = Ajaxfunctioncall_WithOutParams("JPBulksandReportjs.aspx", "GetBulkSandrpt_JP");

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
        return result.toFixed(0)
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
        pageList: "[5,10,15,20,25, 50, 100, ALL]",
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

window.operateEvents = {
    'change .qntyentry': function (e, value, row, index) {
        //alert('You click like action, row: ' + JSON.stringify(row));

        row.GeneratedQuntity = $(e.target).val();

        //var req_qunty = Number(row.RequestedQuantity);
        //var gen_qunty = Number($(this).val());





        //if (req_qunty == gen_qunty) {
        //    //GeneratedQuntity
        //    row.GeneratedQuntity = $(e.target).val();

        //}
        //else {
        //    $(this).val("");
        //    alert("Please enter Quantity for Indent Generation same as Quantity Requested");
        //    $(this).focus();
        //    // alert(e.target.val("0"))
        //    return false;
        //}
    },
    'click .getindent': function (e, value, row, index) {
        var encrstring = "IndentID=" + $.trim(row.IndentNumber);
        var encripted_Params = GetEncripted_String(encrstring);
        var pageurl = "BulkSandbyGodownDrillReport.aspx?" + encripted_Params;
        //$("#iframepopup").attr("src", pageurl);


        //$("#myModal").modal("show")
        window.open(pageurl, '_self');

    },
    'change .jpremarksentry': function (e, value, row, index) {
        //alert('You click like action, row: ' + JSON.stringify(row));

        row.jpremarks = $(e.target).val();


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
        //if (row.GodownID == "00")
        //{
        //    row.GodownID = "";
        //}
        //  alert(row.GodownID);
    }
};

function Linkformater_godownlist(value, row, index) {

    return '<select id="ddlgodown_' + index + '" style="width: 100%;" class="personalSelectClass form-control select2 godowncls">' +
                                                           ' <option value="00" selected="selected">Choose</option>' +

                                                       ' </select>';

}

function Linkformater_mandaldrill(value, row, index) {

    return '<a class="text-primay getmndldrill" href="javascript:void(0)" title="Status" name="Mandal Name"> ' + value + '</a>  ';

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


function Linkformater_jpremarksentry(value, row, index) {
    var rno = Number(index + 1);
    var qntytxt = "txtjpreamrks_" + rno;

    return "<input type='text' id='" + qntytxt + "'    style='width : 100px;' class='form-control jpremarksentry' onkeypress='return Valtxtfirstchar_alphanumeric(event,this);' maxlength='500'/>";

}

//

//for table binding functions end
/////////////////////////////////////////////////////////////////////////////////////////////////////**************************************\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\