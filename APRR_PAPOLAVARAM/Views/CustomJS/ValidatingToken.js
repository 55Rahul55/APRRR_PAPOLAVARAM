var dataType;
var dataobj;
var tempFilePath;
var isPdfSigning;
var CertName = "";
var EncType = "";
var SignedData = "";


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

$(document).ready(function () {

   // callListCHProvider();
    $("#ddlTokens").on("change", callListCertificate);
   
   // $("#CBPdfSigning").on("change", changeContainer)
});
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
    if ($('#ddlTokens').val().trim() === "") { }
    else {
        var listCertRequest = {
            appID: Math.random().toString().slice(2, 12),
            keyStoreDisplayName: $('#ddlTokens').val(),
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
    callPKCSSign();

    //isPdfSigning = $("#CBPdfSigning");
    //if (isPdfSigning[0].checked) {
    //    callPKCSBulkSign();
    //}
    //else {
       // callPKCSSign();
    //}
}

function callPKCSSign() {
    debugger;
    var datatosend = "";
    var signRequest = {
        appID: Math.random().toString().slice(2, 12),
        keyStorePassphrase: $('#tokenPassword').val().trim(),
        keyStoreDisplayName: $('#ddlTokens').val().trim(),
        keyId: CertName,
        dataToSign: $('#dataToSign').val().trim(),
        dataType: EncType,
        timeStamp: Date.now()
    };
    datatosend = JSON.stringify(signRequest);
    encRequest(datatosend, "PKCSSign");

}

function callPKCSBulkSign() {
    var datatosend = "";
    var signRequest = {
        appID: Math.random().toString().slice(2, 12),
        keyStorePassphrase: $('#tokenPassword').val().trim(),
        keyStoreDisplayName: $('#ddlTokens').val().trim(),
        keyId: $('#ddlCert').val().trim()
    };
    datatosend = JSON.stringify(signRequest);
    encRequest(datatosend, "PKCSBulkSign");

}

function encRequest(datatosend, type) {
    var ajaxReq = {
        url: 'https://uat-apcrda.aptonline.in:8443/emudraesign/Cipher/Encrypt',
        crossDomain: true,
        type: "POST",
        headers: accessControlHeader,
        contentType: "application/json",
        success: function(data, keyID) {
            dataType = type;
            dataobj = JSON.parse(data);
            tempFilePath = dataobj.tempFilePath;
            console.log(data);
            CallService(type, data);

        },
        error: APICallError,
        data: JSON.stringify({'Type': type, 'Data': datatosend })
    };
    $.ajax(ajaxReq);
}

function CallService(endPoint, data) {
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
}

function decryptCallComplete() {
    $("#divLoading").removeClass('show');

}

function APICallError(jqXHR, textStatus, errorThrown) {
    if (jqXHR.status === 0) {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('<b>Please check any one of the cause</b></br><ul><li>emBridge service is not running</li><li>emBridge is not installed</li></ul>');
    } else if (jqXHR.status === 404) {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('Requested endpoint not found. [404]');

    } else if (jqXHR.status === 500) {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('Internal Server Error [500].');
    } else if (exception === 'parsererror') {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('Requested JSON parse failed.');
    } else if (exception === 'timeout') {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('Time out error.');
    } else if (exception === 'abort') {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('Ajax request aborted.');
    } else {
        $("#btnErrorPopup").click();
        $("#errorMessage").html('Uncaught Error.\n' + jqXHR.responseText);
    }
}

function decRequest(encryptedJson) {
    var datatosend = encryptedJson;
    //if (tempFilePath != null)
    //    while (/\\/.test(tempFilePath))
    //        tempFilePath = tempFilePath.replace('\\', '/');
    var ajaxReq = {
        url: 'https://uat-apcrda.aptonline.in:8443/emudraesign/Cipher/Decrypt',
        type: "POST",
        contentType: "application/json",
        success: decryptCallSuccess,
        complete: decryptCallComplete,
        error: APICallError,
        data: JSON.stringify({ 'Type': dataType, 'Data': encryptedJson, 'TempFilePath': tempFilePath})
    };
    $.ajax(ajaxReq);
}

function decryptCallSuccess(data) {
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
            document.getElementById("ContentPlaceHolder1_hdnsignedData").value = obj.SignedText
            $("#sdContainer").css("display", "block");
            $("#sdPdfContainer").css("display", "none");
            $("#signedData").addClass("divSignedData");

            ////todo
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
            $("#sdContainer").css("display", "none");
            $("#sdPdfContainer").css("display", "block");
            var items = obj.bulkSignItems;
            for (i = 0; i < items.length; i++) {
                var textArea = $('<textarea />').attr({ 'class': 'form-control divSignedData', 'id': 'signedData' + i });
                textArea.html(items[i].signedData);
                var textCopy = $('<button />').attr({ 'class': "form-control btn-dark", 'onclick': "copyFunction('#signedData" + i +"');" });
                textCopy.html("Copy Signed Data")
                var div = $('<div />');
                div.append(textArea);
                div.append(textCopy);
                $("#sdPdfContainer").append(div);
            }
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
    for (var s = 0; s < objArray.length ; s++) {
        if (objArray[s].keyStoreDisplayName === 'Save as PFX/P12' || objArray[s].keyStoreDisplayName === 'Microsoft Windows Store')
            continue;
        else
            deviceAvailable = 'true';
    }
    if (deviceAvailable === 'false') {
        $('#ContentPlaceHolder1_buttonsave').prop('disabled', 'disabled');
        $('#ContentPlaceHolder1_btnreject').prop('disabled', 'disabled');
        Message('Error', 'No Digital Sign device is Connected, Please Connect.', 'error');
        // alert("No Digital Sign device is Connected, Please Connect.");


    }
    while (i < array.length) {
        object = array[i];
        var option = $('<option/>').attr({ 'value': object.keyStoreDisplayName });
        option.html(object.keyStoreDisplayName);
        if (object.keyStoreDisplayName === 'Save as PFX/P12') { }
        else { $(id).append(option); }
        i++;
    }
    $(id).focus();
}

function generateCertDropDown(objArray, ddCertMode) {
    var array = [];
    var object;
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
        //document.getElementById('<%=((Label)Master.FindControl("lblTokenID")).ClientID%>').innerHTML = object.KeyStoreID;
        //hdnissuerName hdnissuerName hdnOrgName hdnAddress hdnLblNum hdnValidFrom hdnValidTo lbltest
        CertName = object.IssuerName;
        document.getElementById("ContentPlaceHolder1_hdnKeyID").value = object.IssuerName;
        //document.getElementById("lblSerialNo").innerHTML = object.SerialNumber;
        //document.getElementById("lblOrgName").innerHTML = object.OrganisationName;
        //document.getElementById("lblNum").innerHTML = object.Label;
        //document.getElementById("lblAddress").innerHTML = object.Subject;
        //document.getElementById("lblValidFrom").innerHTML = object.ValidFrom;
        //document.getElementById("lblValidTo").innerHTML = object.ValidTill;
        //document.getElementById("lblTokenName").innerHTML = object.KeyStoreDisplayName;
        //document.getElementById("lblcertficate").innerHTML = object.CommonName;
        EncType = "TextPKCS7";
        $(id).append(option);
        i++;
    }
}

function copyFunction(id) {
    var $temp = $("<input>");
    $("body").append($temp);
    var x = $(id).html();
    $temp.val(x).select();
    document.execCommand("copy");
    $temp.remove();
}

