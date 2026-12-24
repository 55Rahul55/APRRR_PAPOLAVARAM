function Ajaxcall(pagename, methodname, inputparamJSON, inputobj) {

    var retresponse = '';
    var urlmethod = "/" + methodname;
    $.ajax({

        type: "POST",
        url: pagename + urlmethod,
        data: JSON.stringify({ inputparamJSON: inputobj }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (data) {
            //debugger;
            var msg = data.d;
            retresponse = data;
            //retresponse = msg;
        },
        error: function (xhr, errorType, exception) {
            var responsetext;
            try {
                responsetext = jQuery.parseJSON(xhr.responsetext);
                alert('error message' + responsetext.Message);
            }
            catch (e) {
                responsetext = xhr.responsetext;
                alert(responsetext);
            }
        }
    });
    return retresponse;
}


function AjaxcallWithoutParam(pagename, methodname) {

    var retresponse = '';
    var urlmethod = "/" + methodname;
    $.ajax({

        type: "POST",
        url: pagename + urlmethod,
        data: '{}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (data) {
            //debugger;
            var msg = data.d;
            retresponse = data;
            //retresponse = msg;
        },
        error: function (xhr, errorType, exception) {
            var responsetext;
            try {
                responsetext = jQuery.parseJSON(xhr.responsetext);
                alert('error message' + responsetext.Message);
            }
            catch (e) {
                responsetext = xhr.responsetext;
                alert(responsetext);
            }
        }
    });
    return retresponse;
}



function Ajaxcall_SingleParam(pagename, methodname, inputparamJSON, inputobj) {

    var retresponse = '';
    var urlmethod = "/" + methodname;
    $.ajax({

        type: "POST",
        url: pagename + urlmethod,
        data: '{Singleparam:"' + inputobj + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        beforeSend: function () {

        },
        success: function (data) {
            //debugger;
            var msg = data.d;
            retresponse = data;
            //retresponse = msg;
        },
        complete: function () {

        },
        failure: function (response) {
            alert(response.d);
        },
        error: function (xhr, errorType, exception) {
            var responsetext;
            try {
                responsetext = jQuery.parseJSON(xhr.responsetext);
                alert('error message' + responsetext.Message);
            }
            catch (e) {
                responsetext = xhr.responsetext;
                alert(responsetext);
            }
        }
    });
    return retresponse;
}


function initializetable(tablename, columnsarray, Result) {
    var table = tablename.DataTable({
        autoWidth: true,
        bLengthChange: true,
        lengthMenu: [[10, 25, -1], [10, 25, "All"]],
        bFilter: true,
        bSort: true,
        bInfo: false,        
        data: Result,
        "oLanguage": {
            "sEmptyTable": "No Records Found!"
        },
        bPaginate: true,
        columns: columnsarray
    });
}