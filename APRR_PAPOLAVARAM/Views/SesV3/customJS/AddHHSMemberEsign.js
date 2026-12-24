var dataType;
var dataobj;
var tempFilePath;
var isPdfSigning;
var KeyID;
var Connstatus = 'N';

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
    //callListCHProvider();
    //callListCertificate();
    //$("#ddlTokens").on("change", callListCertificate);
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
    debugger;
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
        return;
    }
    else {
        var listCertRequest = {
            appID: Math.random().toString().slice(2, 12),
            keyStoreDisplayName: $('#ContentPlaceHolder1_hdntokentype').val(),  //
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


    if ($('#tokenPassword').val() == '') {
        Message('Error', 'Please Enter Password', 'error');
        return;
    }
    callPKCSSign();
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
    var ProjectID = "";
    var HHSID = $('#ContentPlaceHolder1_hdnHHSID').val().trim();
    var FmemberID = $('#ContentPlaceHolder1_hdnfammemberid').val().trim();
    var name = $('#ContentPlaceHolder1_txtnameoffamilymember').val().trim();
    var fathername = $('#ContentPlaceHolder1_txtfathernamewithsurname').val();
    var DOB = $('#ContentPlaceHolder1_txtdateofbirth').val().trim();
    var Gender = $('#ContentPlaceHolder1_ddlgender option:selected').val(); //value 
    var Is_Married = $('#ContentPlaceHolder1_ddlmarried option:selected').val();  //value 
    var aadhaar = $('#ContentPlaceHolder1_txtaadhar').val().trim();
    var caste = $('#ContentPlaceHolder1_ddlcaste option:selected').val();// Value
    var Is_localResiding = $('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val();
    //var sincewhen = $('#ContentPlaceHolder1_txtDate').val().trim();
    var iscattleshedavailable = $('#ContentPlaceHolder1_ddlcattleshed option:selected').val();
    var createdby = $('#ContentPlaceHolder1_hfuserid').val().trim();
    var totaltext = ProjectID
        + "#" + HHSID
        + "#" + FmemberID
        + "#" + name
        + "#" + fathername
        + "#" + DOB
        + "#" + Gender
        + "#" + Is_Married
        + "#" + aadhaar
        + "#" + caste
        + "#" + Is_localResiding
        + "#" + iscattleshedavailable
        + "#" + createdby;

    var datatosend = "";
    var signRequest = {
        appID: Math.random().toString().slice(2, 12),
        keyStorePassphrase: $('#tokenPassword').val().trim(),
        keyStoreDisplayName: $('#ContentPlaceHolder1_hdntokentype').val().trim(),  //
        // keyId: "3639333638393831363731313834303439373234",
        keyId: KeyID,
        dataToSign: totaltext, //totaltext  //$('#dataToSign').val().trim()

        dataType: "TextPKCS7",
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
        url: '/emudraesign/Cipher/Encrypt',
        //  url: 'https://uat-apcrda.aptonline.in:8443/emudraesign/Cipher/Encrypt', 
        crossDomain: true,
        type: "POST",
        headers: accessControlHeader,
        contentType: "application/json",
        success: function (data, keyID) {
            debugger;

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

function CallService(endPoint, data) {
    //  $("#divLoading").addClass('show');
    var dataobj = JSON.parse(data);
    if (dataobj.encryptedRequest == null) {
        HideProgressmaster();
        Message('Error', "Software license was expired. Please check once", 'error');
        return;
    }
    debugger;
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
    debugger;
    if (data.status === 1) {
        decRequest(data.responseData);
    }
    else {
        //data.errorMessage
        var errmsg = data.errorMessage;
        Message('Error', errmsg, 'error');
        return false;
    }
}

function decryptCallComplete() {
    $("#divLoading").removeClass('show');

}

function APICallError(jqXHR, textStatus, errorThrown) {
    debugger;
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
    debugger;
    var ajaxReq = {
        url: '/emudraesign/Cipher/Decrypt',
        //url: 'https://uat-apcrda.aptonline.in:8443/emudraesign/Cipher/Decrypt', 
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
            $("#sdContainer").css("display", "none");//Previously block
            $("#sdPdfContainer").css("display", "none");
            $("#signedData").addClass("divSignedData");

            if (obj.SignedText != "") {
                // sign();
                signnew();
            }

            break;
        case "PKCSBulkSign":
            $("#sdContainer").css("display", "none");
            $("#sdPdfContainer").css("display", "block");
            var items = obj.bulkSignItems;
            for (i = 0; i < items.length; i++) {
                var textArea = $('<textarea />').attr({ 'class': 'form-control divSignedData', 'id': 'signedData' + i });
                textArea.html(items[i].signedData);
                var textCopy = $('<button />').attr({ 'class': "form-control btn-dark", 'onclick': "copyFunction('#signedData" + i + "');" });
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
    debugger;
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
        Connstatus = 'N';
        $('#hdntokenstatus').val('N');
        //$('#ContentPlaceHolder1_buttonsave').prop('disabled', 'disabled');
        //$('#ContentPlaceHolder1_btnreject').prop('disabled', 'disabled');
        Message('Error', 'No Digital Sign device is Connected, Please Connect.', 'error');
        return;
        // alert("No Digital Sign device is Connected, Please Connect.");


    }
    else {
        Connstatus = 'Y';
        $('#hdntokenstatus').val('Y');
        callListCertificate();
        $('#btnforward').prop('disabled', false);
        $('#btnclarify').prop('disabled', false);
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
    debugger;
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
        var option = $('<option/>').attr({ 'value': object.KeyId });  //
        option.html(object.CommonName);
        document.getElementById("lblTokenID").innerHTML = object.KeyStoreID;
        document.getElementById("ContentPlaceHolder1_hdntokenID").value = object.KeyStoreID; // Tokenid;
        KeyID = object.KeyId;
        document.getElementById("ContentPlaceHolder1_hdnKeyID").value = object.KeyId; //  keyid;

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
    if (document.getElementById("ContentPlaceHolder1_hdntokenID").value !== "" && document.getElementById("ContentPlaceHolder1_hdntokenID").value !== undefined) {
        ValidateToken();
    }

}
function ValidateToken() {
    debugger;
    var token = document.getElementById("ContentPlaceHolder1_hdntokenID").value;

    //var userid = document.getElementById("ContentPlaceHolder1_hfuserid").value;
    $.ajax({
        url: '/APRRPACK/Views/SignService.asmx/Validate',
        method: 'post',
        data: "{'tokenid':'" + token + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            debugger;
            var res = data.d;
            console.log(res);
            if (res == "Mismatch") {
                Message('Error!', 'Invalid Token', 'error');
                $('[id*=TokenLoomPopUp]').modal('hide');  // hide
                return false;
            }
            else if (res == "Notexist") {
                Message('Error!', 'To make the digital sign, you are requested to Register the Digital Token in the Registration Form ', 'error');
                $('[id*=TokenLoomPopUp]').modal('hide');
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


//Write a webmethod for Hashcode Insertion and if success update IS_PSCONFIRM
function sign() {
    debugger;
    //var Token_ID = document.getElementById("ContentPlaceHolder1_hdntokenID").value;
    //var DigitalTokenKeyID = document.getElementById("ContentPlaceHolder1_hdnKeyID").value;
    //var SigningText = document.getElementById("ContentPlaceHolder1_hdnUserData").value; //SigningText modified as remarks

    var ProjectID = "";
    var HHSID = $('#ContentPlaceHolder1_hdnHHSID').val().trim();
    var FmemberID = $('#ContentPlaceHolder1_hdnrowid').val().trim();  //Row id
    var name = $('#ContentPlaceHolder1_txtnameoffamilymember').val().trim();
    var fathername = $('#ContentPlaceHolder1_txtfathernamewithsurname').val().trim();
    var DOB = $('#ContentPlaceHolder1_txtdateofbirth').val().trim();
    var Gender = $('#ContentPlaceHolder1_ddlgender option:selected').val(); //value 
    var Is_Married = $('#ContentPlaceHolder1_ddlmarried option:selected').val();  //value 
    var aadhaar = $('#ContentPlaceHolder1_txtaadhar').val().trim();
    var caste = $('#ContentPlaceHolder1_ddlcaste option:selected').val();// Value
    var Is_localResiding = $('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val();
    var sincewhen = $('#ContentPlaceHolder1_txtDate').val().trim();
    var iscattleshedavailable = $('#ContentPlaceHolder1_ddlcattleshed option:selected').val();
    var createdby = $('#ContentPlaceHolder1_hfuserid').val().trim();
    var HashCode = $("#ContentPlaceHolder1_hdnsignedData").val();

    //projectID, HHSID, FamilyMemberID, NameofFamilyMember, FatherName, DateofBirth,
    //    Gender, Is_Married, Aadhaar, caste, IsResiding_in_samedoorNo, sincewhen,
    //    iscattleshedavailable, Hashcode, createdby

    $.ajax({
        url: 'sesHHDetailsView_V3.aspx/Sign',
        method: 'post',
        data: "{'projectID':'" + ProjectID + "','HHSID':'" + HHSID + "','FamilyMemberID':'" + FmemberID + "','NameofFamilyMember': '" + name + "', 'FatherName': '" + fathername + "','DateofBirth': '" + DOB + "', 'Gender': '" + Gender + "', 'Is_Married': '" + Is_Married + "','Aadhaar': '" + aadhaar + "', 'caste': '" + caste + "', 'IsResiding_in_samedoorNo': '" + Is_localResiding + "','sincewhen': '" + sincewhen + "', 'iscattleshedavailable': '" + iscattleshedavailable + "', 'Hashcode': '" + HashCode + "', 'createdby': '" + createdby + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            debugger;
            var result = JSON.parse(data.d);
            console.log(result);
            if (result == "Successfully Inserted" && $('#ContentPlaceHolder1_hdnwhichbutton').val() == 'A') {
                Approve();
                // Message('Success!', 'Saved Successfully', 'success');
                // return false;
            }
            else if (result == "Successfully Inserted" && $('#ContentPlaceHolder1_hdnwhichbutton').val() == 'R') {
                Reject();
            }
            else {
                Message('Error!', 'Something Went Wrong', 'error');

                return false;
            }


            return false;

        },
        error: function (err) {
            console.log(err);
        }
    });

}

function signnew() {
    debugger;
    //var Token_ID = document.getElementById("ContentPlaceHolder1_hdntokenID").value;
    //var DigitalTokenKeyID = document.getElementById("ContentPlaceHolder1_hdnKeyID").value;
    //var SigningText = document.getElementById("ContentPlaceHolder1_hdnUserData").value; //SigningText modified as remarks

    var ProjectID = "";
    var HHSID = $('#ContentPlaceHolder1_hdnHHSID').val().trim();
    var FmemberID = $('#ContentPlaceHolder1_hdnfammemberid').val().trim();
    var name = $('#ContentPlaceHolder1_txtnameoffamilymember').val().trim();
    var fathername = $('#ContentPlaceHolder1_txtfathernamewithsurname').val();
    var DOB = $('#ContentPlaceHolder1_txtdateofbirth').val().trim();
    var Gender = $('#ContentPlaceHolder1_ddlgender option:selected').val(); //value 
    var Is_Married = $('#ContentPlaceHolder1_ddlmarried option:selected').val();  //value 
    var aadhaar = $('#ContentPlaceHolder1_hdnrowid').val().trim();// changed to rowid on 16/08/2023
    var caste = $('#ContentPlaceHolder1_ddlcaste option:selected').val();// Value
    var Is_localResiding = $('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val();
    // var sincewhen = $('#ContentPlaceHolder1_txtDate').val().trim();
    var iscattleshedavailable = $('#ContentPlaceHolder1_ddlcattleshed option:selected').val();
    var Remarks = $("ContentPlaceHolder1_txtremarks").val();
    var createdby = $('#ContentPlaceHolder1_hfuserid').val().trim();

    var totaltext = ProjectID
        + "#" + HHSID
        + "#" + FmemberID
        + "#" + name
        + "#" + fathername
        + "#" + DOB
        + "#" + Gender
        + "#" + Is_Married
        + "#" + aadhaar
        + "#" + caste
        + "#" + Is_localResiding
        + "#" + iscattleshedavailable
        + "#" + Remarks
        + "#" + createdby;

    var Tokenid = $('#ContentPlaceHolder1_hdntokenID').val().trim();
    var digitalkeyid = $('#ContentPlaceHolder1_hdnKeyID').val().trim();
    var siginingtext = totaltext;

    var HashCode = $("#ContentPlaceHolder1_hdnsignedData").val();

    //string projectID, string Aadhaar, string tokenid, string Digitaltokenkeyid, string siginingtext, string hashcode, string createdby

    $.ajax({
        url: 'AddHHSMember.aspx/sign_New',
        method: 'post',
        data: "{'projectID':'" + ProjectID + "','Aadhaar':'" + aadhaar + "','tokenid':'" + Tokenid + "','Digitaltokenkeyid': '" + digitalkeyid + "', 'siginingtext': '" + siginingtext + "','hashcode': '" + HashCode + "','createdby': '" + createdby + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            debugger;
            var result = JSON.parse(data.d);
            console.log(result);
            if (result == "1" && $('#ContentPlaceHolder1_hdnwhichbutton').val() == 'A') {

                $('#ContentPlaceHolder1_buttonsavemain').trigger("click");
                //Approve();
                // Message('Success!', 'Saved Successfully', 'success');
                // return false;
            }
            else if (result == "2" && $('#ContentPlaceHolder1_hdnwhichbutton').val() == 'A') {

                Message('Error!', 'Already Signed', 'error');
                return false;
            }
            else if (result == "Successfully Inserted" && $('#ContentPlaceHolder1_hdnwhichbutton').val() == 'R') {
                Reject();
            }
            else {
                Message('Error!', 'Something Went Wrong', 'error');

                return false;
            }


            return false;

        },
        error: function (err) {
            console.log(err);
        }
    });

}




function Approve() {
    debugger;
    var Remarks = document.getElementById("ContentPlaceHolder1_txtremarks").value;


    //ProjectID, ProjectName, TokenNo, TokenName, CreatedBy
    $.ajax({
        url: 'AddHHSMember.aspx/Approve',
        method: 'post',
        data: "{'Remarks':'" + Remarks + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            debugger;
            var result = JSON.parse(data.d);
            console.log(result);
            //var resultarray = new Array();
            //resultarray = result.split('|');
            if (result == "success") {

                $('#ContentPlaceHolder1_buttonsavemain').trigger("click");
            
                //window.location.href = resultarray[1];

                // return false;
            }
            else {
                Message('Error!', 'Something Went Wrong', 'error');

                return false;
            }


            return false;

        },
        error: function (err) {
            console.log(err);
        }
    });




}

function Reject() {

    var Remarks = document.getElementById("ContentPlaceHolder1_txtremarks").value;


    //ProjectID, ProjectName, TokenNo, TokenName, CreatedBy
    $.ajax({
        url: 'AddHHSMember.aspx/Reject',
        method: 'post',
        data: "{'Remarks':'" + Remarks + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            debugger;
            var result = JSON.parse(data.d);
            console.log(result);
            var resultarray = new Array();
            resultarray = result.split('|');
            if (resultarray[0] == "success") {
                // Message('Success!', 'Saved Successfully', 'success');
                window.location.href = resultarray[1];

                // return false;
            }
            else {
                Message('Error!', 'Something Went Wrong', 'error');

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



function TokenInsertion() {
    var res = {};
    var ProjectID = "";
    // genarete Random Num Start
    var minVal = 10000;
    var maxVal = 99999;
    var UniqueID = Math.floor(Math.random() * (maxVal - minVal + 1)) + minVal;

    //endhdnUserData

    var Token_ID = document.getElementById("ContentPlaceHolder1_hdntokenID").value;
    var DigitalTokenKeyID = document.getElementById("ContentPlaceHolder1_hdnKeyID").value;
    var SigningText = document.getElementById("ContentPlaceHolder1_hdnUserData").value; //Remarks
    var HashCode = document.getElementById("ContentPlaceHolder1_hdnsignedData").value; //Generated Hash
    var CreatedBy = document.getElementById("ContentPlaceHolder1_hfuserid").value;//user iD

    //ProjectID, UniqueID, Token_ID, DigitalTokenKeyID, SigningText, HashCode, CreatedBy
    $.ajax({
        url: '/APRRPACK/Views/SignService.asmx/Insert_UserTokenRegistration',//Change Here
        method: 'post',
        data: "{'ProjectID':'" + ProjectID + "','UniqueID':'" + UniqueID + "','Token_ID':'" + Token_ID + "','DigitalTokenKeyID':'" + DigitalTokenKeyID + "','SigningText':'" + SigningText + "','HashCode':'" + HashCode + "','CreatedBy':'" + CreatedBy + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            debugger;
            var result = data.d;
            console.log(result);
            if (result == "Success") {
                SampleTest();
                Message('Success!', 'Saved Successfully', 'success');

                // return false;
            }
            else if (result == "Already Existed") {
                Message('Error!', 'Already Exists', 'error');

                return false;
            }
            else {
                Message('Error!', 'Something Went Wrong', 'error');

                return false;
            }


            return false;

        },
        error: function (err) {
            console.log(err);
        }
    });




}
