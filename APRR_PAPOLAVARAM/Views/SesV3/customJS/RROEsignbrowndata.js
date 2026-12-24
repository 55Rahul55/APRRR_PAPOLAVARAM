var dataType;
var dataobj;
var tempFilePath;
var isPdfSigning;
var KeyID;
var ButtonCheck;

var accessControlHeader = {
    'Access-Control-Allow-Origin': '*',
    'Content-Type': "application/json",
    'X-Requested-With': 'XMLHttpRequest',
    'Cache-Control': 'no-cache'
};

//$(document).ready(function () {
//    //var Tid = "ePass V 2.0-2C6E0E0E807B8004(ePass2003)";
//    //  $("#ddlTokens").val(Tid);
//    //document.getElementById("ddlTokens")[1].setAttribute('selected', 'selected');
//    //document.getElementById("ddlCert")[1].setAttribute('selected', 'selected');

//    callListCHProvider();
//    callListCertificate();
//    changeContainer()

//    //$("#CBPdfSigning").on("change", changeContainer)
//});

//$(document).ready(function () {
//callListCHProvider();
//$("#ddlTokens").on("change", callListCertificate);
// $("#CBPdfSigning").on("change", changeContainer)
//});
function changeContainer() {
    isPdfSigning = $("#CBPdfSigning");
    //var isPdfSigning= $("#CBPdfSigning").val().toLowerCase() === "on" ? true : false;
    if (isPdfSigning[0].checked) {
        $("#pdfSigningContainer").css("display", "block");
        $("#dataSigningContainer").css("display", "none");
    }
    else {
        $("#pdfSigningContainer").css("display", "none");
        $("#dataSigningContainer").css("display", "block");
    }
}

function callListCHProvider() {
    $("#ddlCert").html("");
    var option = $('<option/>').attr({ 'value': '' });
    option.html("Select Certificate");
    $("#ddlCert").append(option);
    var datatosend = "";
    var listTokenRequest = {
        AppID: Math.random().toString().slice(2, 12),
        tokenStatus: "CONNECTED",
        tokenType: "ALL"
    };
    datatosend = JSON.stringify(listTokenRequest);
    encRequest(datatosend, "ListToken");

}

function callListCertificate() {

    var datatosend = "";
    if ($('#ContentPlaceHolder1_hdntokentype').val().trim() === "") {
        Message('Error', 'Please Register Your Token', 'error');
        return;

    }
    else {
        var listCertRequest = {
            appID: Math.random().toString().slice(2, 12),
            keyStoreDisplayName: $('#ContentPlaceHolder1_hdntokentype').val(),
            certFilter: {
                commonName: "",
                issuerName: "",
                serialNumber: "",
                isNotExpired: ""
            }
        };
        datatosend = JSON.stringify(listCertRequest);
        encRequest(datatosend, "ListCertificate");
    }

}

function callSign() {
    try {
        if ($('#tokenPassword').val() == '') {
            Message('Error', 'Please Enter Password', 'error');
            return;
        }
        ButtonCheck = document.getElementById("ContentPlaceHolder1_hdnbtntype").value;
        callPKCSSign();
    }
    catch (e) {
        Message('Error', 'Please try after sometime', 'error');
        console.log(e.message);
        return;
    }

    //isPdfSigning = $("#CBPdfSigning");
    //if (isPdfSigning[0].checked) {
    //    callPKCSBulkSign();
    //}
    //else {

    //}
}
function callpdfSign() {
    try {
        if ($('#tokenPassword').val() == '') {
            Message('Error', 'Please Enter Password', 'error');
            return;
        }
        ButtonCheck = document.getElementById("ContentPlaceHolder1_hdnbtntype").value;
        callPKCSBulkSign();
    }
    catch (e) {
        Message('Error', 'Please try after sometime', 'error');
        console.log(e.message);
        return;
    }

    //isPdfSigning = $("#CBPdfSigning");
    //if (isPdfSigning[0].checked) {
    //    callPKCSBulkSign();
    //}
    //else {
    //callPKCSSign();
    //}
}
function callPKCSSign() {
    debugger;
    var datatosend = "";
    var signRequest = {
        appID: Math.random().toString().slice(2, 12),
        keyStorePassphrase: $('#tokenPassword').val().trim(),
        keyStoreDisplayName: $('#ContentPlaceHolder1_hdntokentype').val().trim(),
        // keyId: "3639333638393831363731313834303439373234",
        keyId: KeyID,
        dataToSign: $('#ContentPlaceHolder1_txtremarks').val().trim(),
        dataType: "TextPKCS7",
        timeStamp: Date.now()
    };
    datatosend = JSON.stringify(signRequest);
    debugger;
    encRequest(datatosend, "PKCSSign");

}

function callPKCSBulkSign() {
    var TempFilePath = $('#ContentPlaceHolder1_hdnfilepath').val().trim();
    var datatosend = "";
    var signRequest = {
        appID: Math.random().toString().slice(2, 12),
        keyStorePassphrase: $('#tokenPassword').val().trim(),
        keyStoreDisplayName: $('#ContentPlaceHolder1_hdntokentype').val().trim(),
        //   keyStoreDisplayName: $('#ddlTokens').val().trim(),
        keyId: KeyID
    };
    datatosend = JSON.stringify(signRequest);
    encRequest(datatosend, "PKCSBulkSign", TempFilePath);

}

function encRequest(datatosend, type) {
    var ajaxReq = {
        url: '/emudraesign/Cipher/Encrypt',
        crossDomain: true,
        type: "POST",
        headers: accessControlHeader,
        contentType: "application/json",
        success: function (data, keyID) {
            dataType = type;
            dataobj = JSON.parse(data);
            tempFilePath = dataobj.tempFilePath;
            console.log(data);
            CallService(type, data);

        },
        error: APICallError,
        data: JSON.stringify({ 'Type': type, 'Data': datatosend })
    };
    $.ajax(ajaxReq);
}

function encRequest(datatosend, type, TempFilePath) {
    var ajaxReq = {
        url: '/emudraesign/Cipher/Encrypt',
        crossDomain: true,
        type: "POST",
        headers: accessControlHeader,
        contentType: "application/json",
        success: function (data, keyID) {
            dataType = type;
            dataobj = JSON.parse(data);
            tempFilePath = dataobj.tempFilePath;
            console.log(data);
            CallService(type, data);

        },
        error: APICallError,
        data: JSON.stringify({ 'Type': type, 'Data': datatosend, 'TempFilePath': TempFilePath })
    };
    $.ajax(ajaxReq);
}

function CallService(endPoint, data) {
    debugger;
    var dataobj = JSON.parse(data);
    if (dataobj.encryptedRequest == null) {
        HideProgressmaster();
        Message('Error', "Software license was expired. Please check once", 'error');
        return;
    }
    $("#divLoading").addClass('show');
    var ajaxReq = {
        url: 'https://localhost.emudhra.com:26769/DSC/' + endPoint,
        crossDomain: true,
        type: "POST",
        headers: accessControlHeader,
        data: data,
        success: serviceCallSuccess,
        error: APICallError
    };
    $.ajax(ajaxReq);
}

function serviceCallSuccess(data) {
    if (data.status === 1) {
        decRequest(data.responseData);
    }
    else {
        // HideProgressmaster();
        Message('Error', data.errorMessage, 'error');
        return;
    }
}

function decryptCallComplete() {
    $("#divLoading").removeClass('show');

}

function APICallError(jqXHR, textStatus, errorThrown) {
    if (jqXHR.status === 0) {
        Message('Error', 'Please check any one of the cause 1.emBridge service is not running 2.emBridge is not installed', 'error');
        // $("#btnErrorPopup").click();
        // $("#errorMessage").html('<b>Please check any one of the cause</b></br><ul><li>emBridge service is not running</li><li>emBridge is not installed</li></ul>');
    } else if (jqXHR.status === 404) {
        // $("#btnErrorPopup").click();
        Message('Error', 'Requested endpoint not found. [404]', 'error');
        //  $("#errorMessage").html('Requested endpoint not found. [404]');

    } else if (jqXHR.status === 500) {
        // $("#btnErrorPopup").click();
        Message('Error', 'Internal Server Error [500].', 'error');
        // $("#errorMessage").html('Internal Server Error [500].');
    } else if (exception === 'parsererror') {
        //  $("#btnErrorPopup").click();
        Message('Error', 'Requested JSON parse failed.', 'error');
        // $("#errorMessage").html('Requested JSON parse failed.');
    } else if (exception === 'timeout') {
        //  $("#btnErrorPopup").click();
        Message('Error', 'Time out error.', 'error');
        // $("#errorMessage").html('Time out error.');
    } else if (exception === 'abort') {
        // $("#btnErrorPopup").click();
        Message('Error', 'Ajax request aborted.', 'error');
        // $("#errorMessage").html('Ajax request aborted.');
    } else {
        // $("#btnErrorPopup").click();
        Message('Error', 'Requst Time out.', 'error');
        console.log(jqXHR.responseText);
        //  $("#errorMessage").html('Uncaught Error.\n' + jqXHR.responseText);
    }
}

function decRequest(encryptedJson) {
    debugger;
    var datatosend = encryptedJson;
    //if (tempFilePath != null)
    //    while (/\\/.test(tempFilePath))
    //        tempFilePath = tempFilePath.replace('\\', '/');
    var ajaxReq = {
        url: '/emudraesign/Cipher/Decrypt',
        type: "POST",
        contentType: "application/json",
        success: decryptCallSuccess,
        complete: decryptCallComplete,
        error: APICallError,
        data: JSON.stringify({ 'Type': dataType, 'Data': encryptedJson, 'TempFilePath': tempFilePath })
    };
    $.ajax(ajaxReq);
}

function decryptCallSuccess(data) {
    debugger;
    obj = JSON.parse(data);
    switch (dataType) {
        case "ListToken":
            var tokenData = obj.tokens;
            generateDropDown(tokenData, "ddlTokens");
            break;
        case "ListCertificate":
            var certData = obj.Certificates;
            generateCertDropDown(certData, "ddlCert");
            break;
        case "PKCSSign":
            $("#signedData").html(obj.SignedText);
            document.getElementById("ContentPlaceHolder1_hdnsignedData").value = obj.SignedText;
            document.getElementById("ContentPlaceHolder1_hdnUserData").value = $('#ContentPlaceHolder1_txtremarks').val().trim();
            $("#sdContainer").css("display", "none");
            $("#sdPdfContainer").css("display", "none");
            $("#signedData").addClass("divSignedData");
            ShowProgressmaster();
            if (ButtonCheck == 'F') {
                $("[id*=btnaccept]").click();
            }
            else if (ButtonCheck == 'R') {
                $("[id*=btnreject]").click();
            }
            else if (ButtonCheck == 'L') {
                $("[id*=btnfowardLAO]").click();
            }
            else if (ButtonCheck == 'NONCRR') {
                $("[id*=btnapprovecrr]").click();
            }
            else if (ButtonCheck == 'DRPN') {
                $("[id*=btndraft]").click();

            }
            //todo
            //var ajaxReq = {
            //    url: 'SampleeSign.aspx/GetData',
            //    type: "POST",
            //    contentType: "application/json",
            //    success: onSuccess,
            //    error: APICallError,
            //    data: "{'token':}"
            //};
            //$.ajax(ajaxReq);

            break;
        case "PKCSBulkSign":
            //$("#sdContainer").css("display", "none");
            //$("#sdPdfContainer").css("display", "block");
            var items = obj.bulkSignItems;
            console.log(items);
            document.getElementById("ContentPlaceHolder1_hdnpdfsigndata").value = items[0].signedData;
            ShowProgressmaster();
            if (document.getElementById("ContentPlaceHolder1_hdnpdfsigndata").value != "") {
                callPKCSSign();
            }

            //if (ButtonCheck == 'F') {
            //    $("[id*=btnaccept]").click();
            //}
            //else if (ButtonCheck == 'R') {
            //    $("[id*=btnreject]").click();
            //}
            //else if (ButtonCheck == 'L') {
            //    $("[id*=btnfowardLAO]").click();
            //}
            //else if (ButtonCheck == 'NONCRR') {
            //    $("[id*=btnapprovecrr]").click();
            //}
            //for (i = 0; i < items.length; i++) {
            //    var textArea = $('<textarea />').attr({ 'class': 'form-control divSignedData', 'id': 'signedData' + i });
            //    textArea.html(items[i].signedData);
            //    var textCopy = $('<button />').attr({ 'class': "form-control btn-dark", 'onclick': "copyFunction('#signedData" + i + "');" });
            //    textCopy.html("Copy Signed Data")
            //    var div = $('<div />');
            //    div.append(textArea);
            //    div.append(textCopy);
            //    $("#sdPdfContainer").append(div);
            //}
            break;
    }
}

function generateDropDown(objArray, dDMode) {
    var array = [];
    var object;
    var id = "";
    array = objArray;
    i = 0;
    id = "#" + dDMode;
    $(id).html("");
    var option = $('<option/>').attr({ 'value': '' });
    option.html("Select Device");
    $(id).append(option);
    var deviceAvailable = 'false';
    for (var s = 0; s < objArray.length; s++) {
        if (objArray[s].keyStoreDisplayName === 'Save as PFX/P12' || objArray[s].keyStoreDisplayName === 'Microsoft Windows Store')
            continue;
        else
            deviceAvailable = 'true';
    }
    if (deviceAvailable === 'false') {
        $('#btnforward').prop('disabled', true);
        $('#btnclarify').prop('disabled', true);
        $('#btnsignmodel').prop('disabled', true);
        $('#hdntokenstatus').val('N');
        Connstatus = 'N';
        //$('#ContentPlaceHolder1_buttonsave').prop('disabled', 'disabled');
        //$('#ContentPlaceHolder1_btnreject').prop('disabled', 'disabled');
        Message('Error', 'No Digital Sign device is Connected, Please Connect.', 'error');
        return;
        // alert("No Digital Sign device is Connected, Please Connect.");


    }
    else {
        Connstatus = 'Y';
        //  $('[id*=TokenLoomPopUp]').modal('show');
        $('#hdntokenstatus').val('Y');
        callListCertificate();
        $('#btnforward').prop('disabled', false);
        $('#btnclarify').prop('disabled', false);
        $('#btnsignmodel').prop('disabled', false);
    }
    while (i < array.length) {
        object = array[i];
        var option = $('<option/>').attr({ 'value': object.keyStoreDisplayName });
        option.html(object.keyStoreDisplayName);
        if (object.keyStoreDisplayName === 'Save as PFX/P12') { }
        else { $(id).append(option); }
        i++;
    }
    //  var epas = document.getElementById("ContentPlaceHolder1_hdntokentype").value;
    //$(id).val(epas);
    //$(id).attr('disabled',true);
    $(id).focus();
}

function generateCertDropDown(objArray, ddCertMode) {
    var array = [];
    var object;
    var tokenid = "";
    var id = "";
    array = objArray;
    i = 0;
    id = "#" + ddCertMode;
    $(id).html("");
    var option = $('<option/>').attr({ 'value': '' });
    option.html("Select Certificate");
    $(id).append(option);
    while (i < array.length) {
        object = array[i];
        var option = $('<option/>').attr({ 'value': object.KeyId });
        option.html(object.CommonName);
        document.getElementById("lblTokenID").innerHTML = object.KeyStoreID;
        document.getElementById("ContentPlaceHolder1_hdntokenID").value = object.KeyStoreID;
        KeyID = object.KeyId;
        tokenid = object.KeyStoreID;
        document.getElementById("ContentPlaceHolder1_hdnKeyID").value = object.KeyId;
        //document.getElementById('<%=((Label)Master.FindControl("lblTokenID")).ClientID%>').innerHTML = object.KeyStoreID; 
        //hdnissuerName hdnissuerName hdnOrgName hdnAddress hdnLblNum hdnValidFrom hdnValidTo lbltest
        //document.getElementById("lblIssuerName").innerHTML = object.IssuerName;
        //document.getElementById("lblSerialNo").innerHTML = object.SerialNumber;
        //document.getElementById("lblOrgName").innerHTML = object.OrganisationName;
        //document.getElementById("lblNum").innerHTML = object.Label;
        //document.getElementById("lblAddress").innerHTML = object.Subject;
        //document.getElementById("lblValidFrom").innerHTML = object.ValidFrom;
        //document.getElementById("lblValidTo").innerHTML = object.ValidTill;
        //document.getElementById("lblTokenName").innerHTML = object.KeyStoreDisplayName;
        //document.getElementById("lblcertficate").innerHTML = object.CommonName;
        //document.getElementById("lblEncrypt").innerHTML = "TextPKCS7";
        $(id).append(option);
        i++;
    }
    if (tokenid !== "") {
        ValidateToken();
    }

}
function ValidateToken() {
    var token = document.getElementById("ContentPlaceHolder1_hdntokenID").value;
    //var userid = document.getElementById("ContentPlaceHolder1_hfuserid").value;
    $.ajax({
        url: '/APRRPACK/Views/SignService.asmx/Validate',
        method: 'post',
        data: "{'tokenid':'" + token + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            var res = data.d;
            console.log(res);
            if (res == "Mismatch") {
                Message('Error!', 'Invalid Token', 'error');
                $('[id*=TokenLoomPopUp]').modal('hide');
                //  $('[id*=TokenLoomPopUp]').modal('show');
                return false;

            }
            else if (res == "Notexist") {
                Message('Error!', 'To make the digital sign, you are requested to Register the Digital Token in the Registration Form ', 'error');
                $('[id*=TokenLoomPopUp]').modal('hide');
                // $('[id*=TokenLoomPopUp]').modal('show');
                return false;
            }
            else if (res == "Success") {
                $('[id*=TokenLoomPopUp]').modal('show');
                return false;
            }
            return false;

        },
        error: function (err) {
            console.log(err);
        }
    });
}
function copyFunction(id) {
    var $temp = $("<input>");
    $("body").append($temp);
    var x = $(id).html();
    $temp.val(x).select();
    document.execCommand("copy");
    $temp.remove();
}

