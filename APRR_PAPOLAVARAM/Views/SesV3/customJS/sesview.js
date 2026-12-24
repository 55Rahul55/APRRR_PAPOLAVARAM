var bindtasble = $('#tbltrack');
var tracktable = $('#tbltracktest');
$remove = $('#remove');
selections = [];
var UpdateDetailssuccesscount = 0;
$(function () {
    //  $(".select2").select2();
    //$("#divtbl").hide();
});

function Commonsave(textvalue, hdnfield) {
    debugger;
    UpdateDetailssuccesscount = 0;
    var UpdateDetailscallcount = 0;
    var objtextvalue;
    var successflag;
    var bankdetailsarray = new Array();
    var businessdetailsarray = new Array();
    var disabilitydetailsarray = new Array();
    var educationdetailsarray = new Array();
    //  hdngender hdnmarried   hdnmarriagecertificate  hdnpersonwithdisability   hdnvoterid  hdndrivinglicence   hdnschooltc
    //  hdnstudycertificate  hdnmarkslist   hdnpan    hdnpassportnumber    hdnbankdetails    hdnpettykiranashop
    //  hdncattleshed   hdntoilet  hdnkitchen  hdnotherassests  hdntrees hdnresidonsamedoorno hdnisownerortenant  hdnbusinessdescription hdnareaofbusinessroom
    if (hdnfield == "hdngender" || hdnfield == "hdnmarriagecertificate" ||
        hdnfield == "hdnschooltc" || hdnfield == "hdnstudycertificate" ||
        hdnfield == "hdnpettykiranashop" || hdnfield == "hdnmarkslist" ||
        hdnfield == "hdncattleshed" || hdnfield == "hdntoilet" || hdnfield == "hdnkitchen" || hdnfield == "hdnotherassests" ||
        hdnfield == "hdntrees") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
    }
    else if (hdnfield == "hdnskillsknown" || hdnfield == "hdntypeofdisability" || hdnfield == "hdntypeofbusiness" || hdnfield == "hdnisownerortenant") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").val();
    }
    else if (hdnfield == "hdndate") {
        var DoB = $('#ContentPlaceHolder1_txtdateofbirth').val(); //txtDate
        var sincewhenDate = $('#ContentPlaceHolder1_txtDate').val();
        var converteddob = DoB.split("/").reverse().join("");
        var convertedsincewhenDate = sincewhenDate.split("/").reverse().join("");
        if (converteddob <= convertedsincewhenDate) {
            objtextvalue = sincewhenDate.split("/").reverse().join("-");
        }
        else {
            alert("Some Message for since when");
            $('#ContentPlaceHolder1_txtDate').val("");
            return false;
        }
    }
    else if (hdnfield == "hdndateofbirth") {
        var DoB = $('#ContentPlaceHolder1_txtdateofbirth').val(); //txtDate
        var sincewhenDate = $('#ContentPlaceHolder1_txtDate').val();
        var converteddob = DoB.split("/").reverse().join("");
        var convertedsincewhenDate = sincewhenDate.split("/").reverse().join("");
        if (converteddob <= convertedsincewhenDate) {
            objtextvalue = DoB.split("/").reverse().join("-");
        }
        else {
            alert("Some Message for DOB");
            $('#ContentPlaceHolder1_txtdateofbirth').val("");
            return false;
        }
    }
    else if (hdnfield == "hdnmarried") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {

            var objcolumnIDifsccode = $('#ContentPlaceHolder1_hdnmarriagecertificate').val();


            UpdateDetailscallcount++;
            var resultobj = {};
            resultobj.ColumnID = objcolumnIDifsccode
            resultobj.Value = "No";
            UpdateDetails(resultobj);

            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                successflag = "success";
            }
        }
    }


    else if (hdnfield == "hdnbankdetails") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            var objcolumnIDbankname = $('#ContentPlaceHolder1_hdnbank').val();
            var objcolumnIDbankbranch = $('#ContentPlaceHolder1_hdnbankbranch').val();
            var objcolumnIDbankaccountnumber = $('#ContentPlaceHolder1_hdnbankaccountnumber').val();
            var objcolumnIDifsccode = $('#ContentPlaceHolder1_hdnifsccode').val();
            bankdetailsarray = [objcolumnIDbankname, objcolumnIDbankbranch, objcolumnIDbankaccountnumber, objcolumnIDifsccode];
            if (bankdetailsarray.length != 0) {
                for (let i = 0; i < bankdetailsarray.length; i++) {
                    UpdateDetailscallcount++;
                    var resultobj = {};
                    resultobj.ColumnID = bankdetailsarray[i];
                    resultobj.Value = "";
                    UpdateDetails(resultobj);
                }
            }
            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                //ddlbank txtbankbranch txtbankaccountnumber txtifsccode
                $('#ContentPlaceHolder1_ddlbank').val("0");
                $('#ContentPlaceHolder1_txtbankbranch').val("");
                $('#ContentPlaceHolder1_txtbankaccountnumber').val("");
                $('#ContentPlaceHolder1_txtifsccode').val("");

                successflag = "success";
            }
        }
    }
    else if (hdnfield == "hdnishavingtradeorbusiness") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            //hdntypeofbusiness hdnbusinessdescription hdnisownerortenant hdnareaofbusinessroom
            var objcolumnIDtypeofbusiness = $('#ContentPlaceHolder1_hdntypeofbusiness').val();
            var objcolumnIDbusinessdescription = $('#ContentPlaceHolder1_hdnbusinessdescription').val();
            var objcolumnIDisownerortenant = $('#ContentPlaceHolder1_hdnisownerortenant').val();
            var objcolumnIDareaofbusinessroom = $('#ContentPlaceHolder1_hdnareaofbusinessroom').val();
            businessdetailsarray = [objcolumnIDtypeofbusiness, objcolumnIDbusinessdescription, objcolumnIDisownerortenant, objcolumnIDareaofbusinessroom];
            if (businessdetailsarray.length != 0) {
                for (let i = 0; i < businessdetailsarray.length; i++) {
                    UpdateDetailscallcount++;
                    var resultobj = {};
                    resultobj.ColumnID = businessdetailsarray[i];
                    resultobj.Value = "";
                    UpdateDetails(resultobj);
                }
            }
            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                // ddltypeofbusiness txtbusinessdescription ddlisownerortenant txtareaofbusinessroom

                $('#ContentPlaceHolder1_ddltypeofbusiness').val("0");
                $('#ContentPlaceHolder1_txtbusinessdescription').val("");
                $('#ContentPlaceHolder1_ddlisownerortenant').val("0");
                $('#ContentPlaceHolder1_txtareaofbusinessroom').val("");
                successflag = "success";
            }

        }
    }
    else if (hdnfield == "hdnpersonwithdisability") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            //hdntypeofdisability  hdnsadaremnumber

            var objcolumnIDtypeofdisability = $('#ContentPlaceHolder1_hdntypeofdisability').val();
            var objcolumnIDsadaremnumber = $('#ContentPlaceHolder1_hdnsadaremnumber').val();
            disabilitydetailsarray = [objcolumnIDtypeofdisability, objcolumnIDsadaremnumber];
            if (disabilitydetailsarray.length != 0) {
                for (let i = 0; i < disabilitydetailsarray.length; i++) {
                    UpdateDetailscallcount++;
                    var resultobj = {};
                    resultobj.ColumnID = disabilitydetailsarray[i];
                    resultobj.Value = "";
                    UpdateDetails(resultobj);
                }
            }
            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                //ddltypeofdisability txtsadaremnumber
                $('#ContentPlaceHolder1_ddltypeofdisability').val("0");
                $('#ContentPlaceHolder1_txtsadaremnumber').val("");
                successflag = "success";
            }
        }
    }
    else if (hdnfield == "hdneducationqualification") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").val();
        if (objtextvalue == "686") {
            //hdnmarkslist hdnschooltc hdnstudycertificate
            var objcolumnIDmarkslist = $('#ContentPlaceHolder1_hdnmarkslist').val();
            var objcolumnIDschooltc = $('#ContentPlaceHolder1_hdnschooltc').val();
            var objcolumnIDstudycertificate = $('#ContentPlaceHolder1_hdnstudycertificate').val();
            educationdetailsarray = [objcolumnIDmarkslist, objcolumnIDschooltc, objcolumnIDstudycertificate];
            if (educationdetailsarray.length != 0) {
                for (let i = 0; i < educationdetailsarray.length; i++) {
                    UpdateDetailscallcount++;
                    var resultobj = {};
                    resultobj.ColumnID = educationdetailsarray[i];
                    resultobj.Value = "";
                    UpdateDetails(resultobj);
                }
            }
            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                //ddlmarkslist ddlschooltc ddlstudycertificate
                $('#ContentPlaceHolder1_ddlmarkslist').val("0");
                $('#ContentPlaceHolder1_ddlschooltc').val("0");
                $('#ContentPlaceHolder1_ddlstudycertificate').val("0");
                successflag = "success";
            }
        }
    }
    else if (hdnfield == "hdnpan") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            //hdnpannumber txtpannumber
            var objcolumnIDpannumber = $('#ContentPlaceHolder1_hdnpannumber').val();
            UpdateDetailscallcount++;
            var resultobj = {};
            resultobj.ColumnID = objcolumnIDpannumber;
            resultobj.Value = "";
            UpdateDetails(resultobj);
            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                $('#ContentPlaceHolder1_txtpannumber').val("");
                successflag = "success";
            }
        }
    }
    else if (hdnfield == "hdndrivinglicence") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            //hdnhdndrivinglicencenumber txtdrivinglicence
            var objcolumnIDhdndrivinglicencenumber = $('#ContentPlaceHolder1_hdndrivinglicencenumber').val();
            UpdateDetailscallcount++;
            var resultobj = {};
            resultobj.ColumnID = objcolumnIDhdndrivinglicencenumber;
            resultobj.Value = "";
            UpdateDetails(resultobj);

            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                $('#ContentPlaceHolder1_txtdrivinglicence').val("");
                successflag = "success";
            }
        }
    }
    else if (hdnfield == "hdnpassportnumber") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            //hdnpassport txtpassport
            var objcolumnIDpassport = $('#ContentPlaceHolder1_hdnpassport').val();
            UpdateDetailscallcount++;
            var resultobj = {};
            resultobj.ColumnID = objcolumnIDpassport;
            resultobj.Value = "";
            UpdateDetails(resultobj);

            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                $('#ContentPlaceHolder1_txtpassport').val("");
                successflag = "success";
            }
        }
    }
    else if (hdnfield == "hdnvoterid") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
        if (objtextvalue == "No") {
            //hdnvoteridnumber txtvoterid
            var objcolumnIDvoteridnumber = $('#ContentPlaceHolder1_hdnvoteridnumber').val();
            UpdateDetailscallcount++;
            var resultobj = {};
            resultobj.ColumnID = objcolumnIDvoteridnumber;
            resultobj.Value = "";
            UpdateDetails(resultobj);

            if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
                $('#ContentPlaceHolder1_txtvoterid').val("");
                successflag = "success";
            }
        }
    }
    else {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).val();
    }
    //hdnfield conditions complete-------------------------------------
    var objcolumnID = $('#ContentPlaceHolder1_' + hdnfield).val();
    if (objtextvalue == "" || objtextvalue == "0" || objtextvalue == null || objtextvalue == undefined) {
        alert("Please enter a Value or select a value");
    }
    else {
        if (hdnfield == "hdnbankdetails" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdnishavingtradeorbusiness" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdnpersonwithdisability" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdneducationqualification" && successflag != "success" && objtextvalue == "686") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdnpan" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdndrivinglicence" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdnpassportnumber" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdnvoterid" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else if (hdnfield == "hdnmarried" && successflag != "success" && objtextvalue == "No") {
            alert("some thing went wrong. Please try saving again");
            return false;
        }
        else {
            $('#ContentPlaceHolder1_' + textvalue).css("border", "");
            var resultobj = {};
            resultobj.ColumnID = objcolumnID;
            resultobj.Value = objtextvalue;

            UpdateDetails(resultobj);
            UpdateDetailscallcount++;
        }
    }
    if (UpdateDetailscallcount == UpdateDetailssuccesscount) {
        alert("Successfully Updated");
        $('.fa-edit').removeAttr('hidden', 'hidden');
    }
    else {
        alert("Failed!");
    }
}
function UpdateDetails(resultobj) {//fun start AddHHSMember_V3   AddHHSMember
    // debugger;
    var Result = Ajaxfunctioncall("RROView_V3.aspx", "Updatesesdetails", "dailyobjjson", resultobj);
    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            succ_msg = JSON.parse(Result.d);
        }
    }
    if (succ_msg == "1") {
        //alert(succ_msg);
        return UpdateDetailssuccesscount++;
    }
}

//Track of Documents Start
function TrackUpdatesforDocuments(ID) {
    var tab1 = tracktable.DataTable();
    tab1
        .clear()
        .draw();
    var columnid = $('#ContentPlaceHolder1_' + ID).val();
    var resultobj = {};
    resultobj.ColumnID = $('#ContentPlaceHolder1_' + ID).val();
    $("#ContentPlaceHolder1_hdnreqcolid").val(resultobj.ColumnID);
    // GetsesdetailsupdatetrackforDocuments(resultobj);
    $("#memberModal").modal('show');
    GetDocumentsupdatesTrack(resultobj);
}

function GetDocumentsupdatesTrack(resultobj) {
    var tablecolumnsarray =
        [
            {
                'data': null, 'className': 'text-center'
            },
            { 'data': 'UserID', 'className': 'text-center' },
            { 'data': 'ColumnName', 'className': 'text-left' },
            {
                'data': 'Old_Value', 'className': 'text-left',
                'render': function linkformatter(data, type, value, meta) {
                    if (value.Old_Value == null) {
                        return '<a href="' + value.Old_Value + '" target="_blank"></a>'
                    }
                    else {
                        return '<a href="' + value.Old_Value + '" target="_blank">View</a>'
                    }
                }
            },
            {
                'data': 'New_Value', 'className': 'text-left',
                'render': function linkformatter(data, type, value, meta) {
                    if (value.New_Value == null) {
                        return '<a href="' + value.New_Value + '" target="_blank"></a>'
                    }
                    else {
                        return '<a href="' + value.New_Value + '" target="_blank">View</a>'
                    }
                }
            },
            { 'data': 'UpdatedDate', 'className': 'text-right' },
            { 'data': 'SES_SurveyID', 'className': 'text-right' }
        ];
    GetDocumentsupdatesTrack_fromDB(tablecolumnsarray, resultobj);
}
function GetDocumentsupdatesTrack_fromDB(tablecolumnsarray, resultobj) {
    var Result = Ajaxfunctioncall("sesview_V3.aspx", "GetsesDataUpdatedTrack", "dailyobjjson", resultobj);
    if (Result.d != '' || Result.d != "") {
        var resnew = JSON.parse(Result.d);
        initializetableprivate(tracktable, tablecolumnsarray, resnew);
        $('#ContentPlaceHolder1_btnreqst').val('Request for '+resnew[0].ColumnName+' Document');
    }
    else {
        var resnew = "";
        initializetableprivate(tracktable, tablecolumnsarray, resnew);
        $('#ContentPlaceHolder1_btnreqst').val('Request for Document');
    }
}
//Track of Documents End
//Track Updates Start
function TrackUpdates(ID) {
    var tab1 = tracktable.DataTable();
    tab1
        .clear()
        .draw();
    var columnid = $('#ContentPlaceHolder1_' + ID).val();
    var resultobj = {};
    resultobj.ColumnID = $('#ContentPlaceHolder1_' + ID).val();
    $("#memberModal").modal('show');
    //Getsesdetailsupdatetrack(resultobj);
    GetupdatesTrack(resultobj);
}

function GetupdatesTrack(resultobj) {
    var tablecolumnsarray =
        [
            {
                'data': null, 'className': 'text-center'
            },
            { 'data': 'UserID', 'className': 'text-center' },
            { 'data': 'ColumnName', 'className': 'text-left' },
            { 'data': 'Old_Value', 'className': 'text-left' },
            { 'data': 'New_Value', 'className': 'text-left' },
            { 'data': 'UpdatedDate', 'className': 'text-right' },
            { 'data': 'SES_SurveyID', 'className': 'text-center' }
        ];
    GetupdatesTrack_fromDB(tablecolumnsarray, resultobj);
}
function GetupdatesTrack_fromDB(tablecolumnsarray, resultobj) {
    var Result = Ajaxfunctioncall("sesview_V3.aspx", "GetsesDataUpdatedTrack", "dailyobjjson", resultobj);
    if (Result.d != '' || Result.d != "") {
        var resnew = JSON.parse(Result.d);
        initializetableprivate(tracktable, tablecolumnsarray, resnew);
    }
    else {
        var resnew = "";
        initializetableprivate(tracktable, tablecolumnsarray, resnew);
    }
}
//Track Updates End
//----------------------------------------------------------------------------------
function footformtr_totaltxt(data) {
    return 'Total';
}
function Linkformater_indentid(value, row, index) {
    return '<a class="text-primay" href="' + value + '" target="_blank" title="Status" name="Indent ID"> ' + value + '</a>  ';
}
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
            ////debugger;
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
        //   //debugger;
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
//new table binding operations
function initializetableprivate(tablename, columnsarray, Result) {
    var table;
    table = tablename.DataTable({
        responsive: true,
        autoWidth: true,
        bLengthChange: true,
        lengthMenu: [[10, 25, -1], [10, 25, "All"]],//
        bFilter: true,
        bSort: true,
        bInfo: false,
        data: Result,
        "oLanguage": {
            "sEmptyTable": "No Records Found!"
        },
        bPaginate: true,
        "fnRowCallback": function GenerateSN(nRow, aData, iDisplayIndex) { $("td:first", nRow).html(iDisplayIndex + 1) },
        columns: columnsarray,
        //dom: 'lBfrtip',
        // "buttons": [
        // // $.extend(true, {}, {extend : 'excelHtml5'})
        //// {extend : 'excel'}
        //       'copyHtml5', 'csvHtml5', 'excelHtml5'
        // ],
        //        dom: "<'row'<'col-sm-12 col-md-10'f><'col-sm-12 col-md-2'B>>" +
        //"<'row'<'col-sm-12'tr>>" +
        //"<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
        //buttons: [{
        //    extend: 'collection',
        //    className: "btn-dark",
        //    text: 'Export',
        //    buttons:
        //    [{
        //        extend: "excel", className: "btn-dark"
        //    },
        //    {
        //        extend: "pdf", className: "btn-dark"
        //    },
        //     {
        //         extend: "print", className: "btn-dark"
        //     },
        //    ],
        //}],
        // order: [[0, 'asc'], [1, 'asc']],
        destroy: true
    });
    // $('#divbuttons').html(table.buttons().container());
}