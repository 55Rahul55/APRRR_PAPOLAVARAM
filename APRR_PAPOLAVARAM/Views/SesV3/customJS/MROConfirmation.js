var bindtasble = $('#tbltrack');
$remove = $('#remove');
selections = [];

$(function () {

    //  $(".select2").select2();


    //$("#divtbl").hide();





});

//Single Validation Message for All Fields
function validate(e) {
    //txtrationcardno ddlpersonwithdisability ddlvoterid ddldrivinglicence ddlschooltc ddlstudycertificate ddlmarkslist ddlpan ddlpassportnumber ddleducationqualification ddloccupation
    //txtpanchayat txthousetax txtelectricity ddlhousecondition ddlkitchen  ddltoilet ddlcattleshed ddlpettykiranashop
    //ddlbankdetails ddlbank txtbankbranch txtbankaccountnumber txtifsccode txtannualincomeoffamily ddltrees ddlotherassests

    if ($("#ContentPlaceHolder1_txtnameoffamilymember").val() == ""
        || $('#ContentPlaceHolder1_txtfathernamewithsurname').val() == ""
        || $('#ContentPlaceHolder1_txtmothernamewithsurname').val() == ""
        || $('#ContentPlaceHolder1_ddlreloffamilymemberwithheadoffamily option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlgender option:selected').val() == "0"
        || $('#ContentPlaceHolder1_txtaadhar').val() == ""
        || $('#ContentPlaceHolder1_txtphone').val() == ""
        || $('#ContentPlaceHolder1_txtdateofbirth').val() == ""
        || $('#ContentPlaceHolder1_ddlcaste option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlsubcaste option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlmarried option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlmarriagecertificate option:selected').val() == "0"
        || $('#ContentPlaceHolder1_txtrationcardno').val() == ""
        || $('#ContentPlaceHolder1_ddlpersonwithdisability option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlvoterid option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddldrivinglicence option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlschooltc option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlstudycertificate option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlmarkslist option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlpan option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlpassportnumber option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddleducationqualification option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddloccupation option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlbank option:selected').val() == "0"
        || $('#ContentPlaceHolder1_txtbankbranch').val() == ""
        || $('#ContentPlaceHolder1_txtbankaccountnumber').val() == ""
        || $('#ContentPlaceHolder1_txtifsccode').val() == ""
        || $('#ContentPlaceHolder1_txtpanchayat').val() == ""
        || $('#ContentPlaceHolder1_txthousetax').val() == ""
        || $('#ContentPlaceHolder1_txtelectricity').val() == ""
        || $('#ContentPlaceHolder1_ddlhousecondition option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlkitchen option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddltoilet option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlcattleshed option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlpettykiranashop option:selected').val() == "0"
        || $('#ContentPlaceHolder1_txtannualincomeoffamily').val() == ""
        || $('#ContentPlaceHolder1_ddltrees option:selected').val() == "0"
        || $('#ContentPlaceHolder1_ddlotherassests option:selected').val() == "0"

        ) {
        alert("Please enter all details");
        return false;
    }

    else {
        confirmation(e);
    }

}



function validateNew(e) {
    if ($("#ContentPlaceHolder1_txtnameoffamilymember").val() == "") {
        alert("Please enter Name of Family Member");
        $("#ContentPlaceHolder1_txtnameoffamilymember").css("border", "1px solid Red");
        document.getElementById("lblnameoffamilymember").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_txtfathernamewithsurname').val() == "") {
        alert("Please enter Father Name with Surname");
        $("#ContentPlaceHolder1_txtnameoffamilymember").css("border", "1px solid Red");
        document.getElementById("lblfathernamewithsurname").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_txtmothernamewithsurname').val() == "") {
        alert("Please enter Mother Name with Surname");
        $("#ContentPlaceHolder1_txtmothernamewithsurname").css("border", "1px solid Red");
        document.getElementById("lblmothernamewithsurname").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlreloffamilymemberwithheadoffamily option:selected').val() == "0") {
        alert("Please select Relation with Family Member");
        $("#ContentPlaceHolder1_ddlreloffamilymemberwithheadoffamily").css("border", "1px solid Red");
        document.getElementById("lblreloffamilymemberwithheadoffamily").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlgender option:selected').val() == "0") {
        alert("Please enter select Gender");
        $("#ContentPlaceHolder1_ddlgender").css("border", "1px solid Red");
        document.getElementById("lblgender").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_txtaadhar').val() == "") {
        alert("Please enter Aadhaar Number");
        $("#ContentPlaceHolder1_txtaadhar").css("border", "1px solid Red");
        document.getElementById("lblaadhar").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_txtphone').val() == "") {
        alert("Please enter Phone Number");
        $("#ContentPlaceHolder1_txtphone").css("border", "1px solid Red");
        document.getElementById("lblphone").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_txtdateofbirth').val() == "") {
        alert("Please enter Date of Birth");
        $("#ContentPlaceHolder1_txtdateofbirth").css("border", "1px solid Red");
        document.getElementById("lbldateofbirth").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlcaste option:selected').val() == "0") {
        alert("Please select Caste");
        $("#ContentPlaceHolder1_ddlcaste").css("border", "1px solid Red");
        document.getElementById("lblcaste").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlsubcaste option:selected').val() == "0") {
        alert("Please select SubCaste");
        $("#ContentPlaceHolder1_ddlsubcaste").css("border", "1px solid Red");
        document.getElementById("lblsubcaste").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlmarried option:selected').val() == "0") {
        alert("Please select Is Married");
        $("#ContentPlaceHolder1_ddlmarried").css("border", "1px solid Red");
        document.getElementById("lblmarried").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlmarriagecertificate option:selected').val() == "0") {
        alert("Please select Is Marriage Certificate Available");
        $("#ContentPlaceHolder1_ddlmarriagecertificate").css("border", "1px solid Red");
        document.getElementById("lblmarriagecertificate").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_txtrationcardno').val() == "") {
        alert("Please enter Rationcard Number");
        $("#ContentPlaceHolder1_txtrationcardno").css("border", "1px solid Red");
        document.getElementById("lblrationcardno").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpersonwithdisability option:selected').val() == "0") {
        alert("Please select Is person With Diability");
        $("#ContentPlaceHolder1_ddlpersonwithdisability").css("border", "1px solid Red");
        document.getElementById("lblpersonwithdisability").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlvoterid option:selected').val() == "0") {
        alert("Please select Is voter ID Available");
        $("#ContentPlaceHolder1_ddlvoterid").css("border", "1px solid Red");
        document.getElementById("lblvoterid").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddldrivinglicence option:selected').val() == "0") {
        alert("Please select Is Driving Licence Available");
        $("#ContentPlaceHolder1_ddldrivinglicence").css("border", "1px solid Red");
        document.getElementById("lbldrivinglicence").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlschooltc option:selected').val() == "0") {
        alert("Please select Is School TC Available");
        $("#ContentPlaceHolder1_ddlschooltc").css("border", "1px solid Red");
        document.getElementById("lblschooltc").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlstudycertificate option:selected').val() == "0") {
        alert("Please select Any Other Study Certificate Available");
        $("#ContentPlaceHolder1_ddlstudycertificate").css("border", "1px solid Red");
        document.getElementById("lblstudycertificate").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlmarkslist option:selected').val() == "0") {
        alert("Please select Is Mark List Available");
        $("#ContentPlaceHolder1_ddlmarkslist").css("border", "1px solid Red");
        document.getElementById("lblmarkslist").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpan option:selected').val() == "0") {
        alert("Please select Is PAN Available");
        $("#ContentPlaceHolder1_ddlpan").css("border", "1px solid Red");
        document.getElementById("lblpan").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpassportnumber option:selected').val() == "0") {
        alert("Please select Is Passport Available");
        $("#ContentPlaceHolder1_ddlpassportnumber").css("border", "1px solid Red");
        document.getElementById("lblpassportnumber").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddleducationqualification option:selected').val() == "0") {
        alert("Please select Educational Qualification");
        $("#ContentPlaceHolder1_ddleducationqualification").css("border", "1px solid Red");
        document.getElementById("lbleducationqualification").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddloccupation option:selected').val() == "0") {
        alert("Please select Occupation");
        $("#ContentPlaceHolder1_ddloccupation").css("border", "1px solid Red");
        document.getElementById("lbloccupation").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "0") {
        alert("Please select Is Bank Details Available");
        $("#ContentPlaceHolder1_ddlbankdetails").css("border", "1px solid Red");
        document.getElementById("lblbankdetails").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "1" && $('#ContentPlaceHolder1_ddlbank option:selected').val() == "0") {
        alert("Please select a Bank");
        $("#ContentPlaceHolder1_ddlbank").css("border", "1px solid Red");
        document.getElementById("lblbank").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "1" && $('#ContentPlaceHolder1_txtbankbranch').val() == "") {
        alert("Please enter Name of Bank Branch");
        $("#ContentPlaceHolder1_txtbankbranch").css("border", "1px solid Red");
        document.getElementById("lblbankbranch").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "1" && $('#ContentPlaceHolder1_txtbankaccountnumber').val() == "") {
        alert("Please enter Account Number");
        $("#ContentPlaceHolder1_txtbankaccountnumber").css("border", "1px solid Red");
        document.getElementById("lblbankaccountnumber").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "1" && $('#ContentPlaceHolder1_txtifsccode').val() == "") {
        alert("Please enter IFSC Code");
        $("#ContentPlaceHolder1_txtifsccode").css("border", "1px solid Red");
        document.getElementById("lblifsccode").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_txtpanchayat').val() == "") {
        alert("Please enter Panchayat Door Number");
        $("#ContentPlaceHolder1_txtpanchayat").css("border", "1px solid Red");
        document.getElementById("lblpanchayat").scrollIntoView();

        return false;
    }
    else if ($('#ContentPlaceHolder1_txthousetax').val() == "") {
        alert("Please enter House Tax Assessment Number");
        $("#ContentPlaceHolder1_txthousetax").css("border", "1px solid Red");
        document.getElementById("lblhousetax").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_txtelectricity').val() == "") {
        alert("Please enter Electricity Consumer Number");
        $("#ContentPlaceHolder1_txtelectricity").css("border", "1px solid Red");
        document.getElementById("lblelectricity").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlhousecondition option:selected').val() == "0") {
        alert("Please enter House Construction Type");
        $("#ContentPlaceHolder1_ddlhousecondition").css("border", "1px solid Red");
        document.getElementById("lblhousecondition").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpettykiranashop option:selected').val() == "0") {
        alert("Please enter Is  Petty Shop/Kirana Shop Available");
        $("#ContentPlaceHolder1_ddlpettykiranashop").css("border", "1px solid Red");
        document.getElementById("lblpettykiranashop").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlcattleshed option:selected').val() == "0") {
        alert("Please enter Is Cattle Shed Available");
        $("#ContentPlaceHolder1_ddlcattleshed").css("border", "1px solid Red");
        document.getElementById("lblcattleshed").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddltoilet option:selected').val() == "0") {
        alert("Please enter Is Toilet Available");
        $("#ContentPlaceHolder1_ddltoilet").css("border", "1px solid Red");
        document.getElementById("lbltoilet").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlkitchen option:selected').val() == "0") {
        alert("Please enter Is Kitchen Available");
        $("#ContentPlaceHolder1_ddlkitchen").css("border", "1px solid Red");
        document.getElementById("lblkitchen").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlotherassests option:selected').val() == "0") {
        alert("Please enter Any Other Assets");
        $("#ContentPlaceHolder1_ddlotherassests").css("border", "1px solid Red");
        document.getElementById("lblotherassests").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddltrees option:selected').val() == "0") {
        alert("Please enter Is Trees Available in the Premises");
        $("#ContentPlaceHolder1_ddltrees").css("border", "1px solid Red");
        document.getElementById("lbltrees").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_txtannualincomeoffamily').val() == "") {
        alert("Please enter Annual Income of Family");
        $("#ContentPlaceHolder1_txtannualincomeoffamily").css("border", "1px solid Red");
        document.getElementById("lblannualincomeoffamily").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val() == "0") {
        alert("Please select is Residing on same Door Number");
        $("#ContentPlaceHolder1_ddlresidonsamedoorno").css("border", "1px solid Red");
        document.getElementById("lblresidonsamedoorno").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpersonwithdisability option:selected').val() == "1" && $('#ContentPlaceHolder1_txtsadaremnumber').val() == "") {
        alert("Please enter SADAREM Number");
        $("#ContentPlaceHolder1_txtsadaremnumber").css("border", "1px solid Red");
        document.getElementById("lblsadaremnumber").scrollIntoView();

        return false;


    }
    else if ($('#ContentPlaceHolder1_ddlpersonwithdisability option:selected').val() == "1" && $('#ContentPlaceHolder1_ddltypeofdisability option:selected').val() == "0") {
        alert("Please select Type of Disability");
        $("#ContentPlaceHolder1_ddltypeofdisability").css("border", "1px solid Red");
        document.getElementById("lbltypeofdisability").scrollIntoView();

        return false;

    }
    else if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness option:selected').val() == "0") {
        alert("Please select Is having Trade or Business");
        $("#ContentPlaceHolder1_ddlishavingtradeorbusiness").css("border", "1px solid Red");
        document.getElementById("lblishavingtradeorbusiness").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness option:selected').val() == "1" && $('#ContentPlaceHolder1_ddltypeofbusiness option:selected').val() == "0") {
        alert("Please select Type of Business");
        $("#ContentPlaceHolder1_ddltypeofbusiness").css("border", "1px solid Red");
        document.getElementById("lbltypeofbusiness").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness option:selected').val() == "1" && $('#ContentPlaceHolder1_txtbusinessdescription').val() == "") {
        alert("Please enter Business Description");
        $("#ContentPlaceHolder1_txtbusinessdescription").css("border", "1px solid Red");
        document.getElementById("lblbusinessdescription").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness option:selected').val() == "1" && $('#ContentPlaceHolder1_ddlisownerortenant option:selected').val() == "0") {
        alert("Please select  Is Owner or Tenant");
        $("#ContentPlaceHolder1_ddlisownerortenant").css("border", "1px solid Red");
        document.getElementById("lblisownerortenant").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness option:selected').val() == "1" && $('#ContentPlaceHolder1_txtareaofbusinessroom').val() == "0") {
        alert("Please enter Area of Business Room");
        $("#ContentPlaceHolder1_txtareaofbusinessroom").css("border", "1px solid Red");
        document.getElementById("lblareaofbusinessroom").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val() == "Y" && $('#ContentPlaceHolder1_txtDate').val() == "") {
        alert("Please select Date");
        $("#ContentPlaceHolder1_txtDate").css("border", "1px solid Red");
        document.getElementById("lblDate").scrollIntoView();

        return false;

    }
    else if ($('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val() == "N" && $('#ContentPlaceHolder1_txtresidancelocation').val() == "") {

        alert("Please enter Residance location");
        $("#ContentPlaceHolder1_txtresidancelocation").css("border", "1px solid Red");
        document.getElementById("lblresidancelocation").scrollIntoView();

        return false;

    }
    else if ($("#ContentPlaceHolder1_chkconfirmation").is(':checked') == false) {
        alert('please Accept the Acknowledgement');
        e.preventDefault();
        return false;
    }
    else {
        //if (confirm('Are you sure to approve benificiary') == false) {
        //    e.preventDefault();
        //    return false;
        //   }
        if (confirm('Are you sure to approve benificiary') == false) {
            e.preventDefault();
            return false;
        }
        else {
            //$('#TokenLoomPopUp').modal('show');
            //e.preventDefault();
        }

    }

}


function approveBeneficiary() {
    if (confirm('Are you sure to approve benificiary') == false) {
        //e.preventDefault();
        return false;
    }
    else {

    }


}


function confirmation(e) {

    if ($("#ContentPlaceHolder1_chkconfirmation").is(':checked') == false) {

        alert('please tick the check box');
        e.preventDefault();
        return false;


    }
    else {

        if (confirm('Are you sure to approve benificiary') == false) {
            e.preventDefault();
            return false;
        }
        else {

        }
    }
}


function Docdetails(colID, fuID) {

    var columnID = $('#ContentPlaceHolder1_' + colID);
    var FileID = $('#ContentPlaceHolder1_' + fuID);

    var resultobj = {};
    resultobj.ColID = columnID.val();
    resultobj.FileControlID = FileID;
    UpdateDocumentDetails(resultobj);

}

//   contentType: 'multipart/form-data ; charset=utf-8', contentType: "application/json; charset=utf-8",


function UpdateDocumentDetails(resultobj) {//fun start
    //  //debugger;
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



function savecastDetails() {

    var caste = $('#ContentPlaceHolder1_ddlcaste').val();
    var castecolumnID = $('#ContentPlaceHolder1_hdncaste').val();
    var subcaste = $('#ContentPlaceHolder1_ddlsubcaste').val();
    var subcasteColumnID = $('#ContentPlaceHolder1_hdnsubcaste').val();

    if (caste == null || caste == "" || caste == undefined
        || castecolumnID == null || castecolumnID == "" || castecolumnID == undefined
           || subcaste == null || subcaste == "" || subcaste == undefined
         || subcasteColumnID == null || subcasteColumnID == "" || subcasteColumnID == undefined) {

        alert("Please select caste and subcaste fields");

    }
    else {
        for (i = 0; i < 2; i++) {
            if (i = 1) {
                $('#ContentPlaceHolder1_ddlcaste').css("border", "");
                var resultobj = {};
                resultobj.ColumnID = castecolumnID;
                resultobj.Value = caste;
                UpdatecasteDetails(resultobj);
            }
            if (i = 2) {
                $('#ContentPlaceHolder1_ddlsubcaste').css("border", "");
                var resultobj = {};
                resultobj.ColumnID = subcasteColumnID;
                resultobj.Value = subcaste;
                UpdatecasteDetails(resultobj);
            }


        }
        if (castcallcount = 2) {
            alert("Upadted Successfully!");

        }
        else {
            alert("some thing went wrong! Please try again");
        }


    }




}


var castcallcount = 0;
function UpdatecasteDetails(resultobj) {//fun start
    //  //debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "Updatesesdetails", "dailyobjjson", resultobj);

    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            if (Result.d[1] == '1') {
                return castcallcount++;
            }
            else {

                return castcallcount;
            }
            // succ_msg = JSON.parse(Result.d);
        }
    }
    //if (succ_msg.length > 0) {
    //    alert(succ_msg);
    //    //for  pop close
    //    //var modal1 = $("#btnpopupclose", window.parent.document);
    //    //modal1.click();
    //}
}



function Commonsave(textvalue, hdnfield) {
    //debugger;
    var objtextvalue;

    //  hdngender hdnmarried   hdnmarriagecertificate  hdnpersonwithdisability   hdnvoterid  hdndrivinglicence   hdnschooltc
    //  hdnstudycertificate  hdnmarkslist   hdnpan    hdnpassportnumber    hdnbankdetails    hdnpettykiranashop
    //  hdncattleshed   hdntoilet  hdnkitchen  hdnotherassests  hdntrees hdnresidonsamedoorno hdnisownerortenant  hdnbusinessdescription hdnareaofbusinessroom
    if (hdnfield == "hdngender" || hdnfield == "hdnmarried" || hdnfield == "hdnmarriagecertificate" || hdnfield == "hdnpersonwithdisability" || hdnfield == "hdnvoterid" ||
        hdnfield == "hdndrivinglicence" || hdnfield == "hdnschooltc" || hdnfield == "hdnstudycertificate" || hdnfield == "hdnmarkslist" ||
        hdnfield == "hdnpan" || hdnfield == "hdnpassportnumber" || hdnfield == "hdnbankdetails" || hdnfield == "hdnpettykiranashop" ||
        hdnfield == "hdncattleshed" || hdnfield == "hdntoilet" || hdnfield == "hdnkitchen" || hdnfield == "hdnotherassests" ||
        hdnfield == "hdntrees" || hdnfield == "hdnishavingtradeorbusiness") {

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
    else {

        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).val();
    }




    var objcolumnID = $('#ContentPlaceHolder1_' + hdnfield);

    if (objtextvalue == "" || objtextvalue == "0" || objtextvalue == null || objtextvalue == undefined) {

        alert("Please enter a Value or select a value");
    }
    else {


        $('#ContentPlaceHolder1_' + textvalue).css("border", "");
        var resultobj = {};
        resultobj.ColumnID = objcolumnID.val();
        resultobj.Value = objtextvalue;
        UpdateDetails(resultobj);
    }



}

function UpdateDetails(resultobj) {//fun start
    //  //debugger;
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


//Trees
function UpdateTreeCount() {
    //debugger;

    var gridview = document.getElementById('ContentPlaceHolder1_grdtrees'); //GridView1 is the id of ur gridview. grdtrees
    var grdrows = gridview.rows;

    var count = 0;

    for (var i = 1; i < grdrows.length; i++) {
        j = i - 1;
        var chk = document.getElementById('ContentPlaceHolder1_grdtrees_chkTrees_' + j);
        if (chk.checked) {
            var treeid = document.getElementById('ContentPlaceHolder1_grdtrees_lbltreeid_' + j).innerHTML;
            var treeecount = document.getElementById('ContentPlaceHolder1_grdtrees_txttreecount_' + j).value;


            if (cattlecount == "") {

                alert("Tree count can't be empty");
                return false;
            }
            else {

                var resultobj = {};
                resultobj.TreeCount = treeecount;
                resultobj.TreeID = treeid;
            }

            TreeeDetails(resultobj);

            count++;  //increment count

        }





    }

    //compare chk count == incremental count
    if (count == callcounttrees) {
        alert("Updated Successfully");

    }
    else {
        alert("Something went wrong");

    }

}

var callcounttrees = 0;
function TreeeDetails(resultobj) {//fun start
    //  //debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "UpdateTreeCount", "dailyobjjson", resultobj);

    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            if (Result.d[1] == '1') {
                return callcounttrees++;
            }
            else {

                return callcounttrees;
            }
            //succ_msg = JSON.parse(Result.d);

        }


    }
    //    //for  pop close
    //    //var modal1 = $("#btnpopupclose", window.parent.document);

    //    //modal1.click();

    //}


}



//Cattle
function UpdateCattleCount() {
    //debugger;

    var gridview = document.getElementById('ContentPlaceHolder1_grdCattle'); //GridView1 is the id of ur gridview. grdCattle
    var grdrows = gridview.rows;

    var count = 0;

    for (var i = 1; i < grdrows.length; i++) {
        j = i - 1;
        var chk = document.getElementById('ContentPlaceHolder1_grdCattle_chkcattle_' + j);
        if (chk.checked) {
            var cattleid = document.getElementById('ContentPlaceHolder1_grdCattle_lblcattleid_' + j).innerHTML;
            var cattlecount = document.getElementById('ContentPlaceHolder1_grdCattle_txtcattlecount_' + j).value;

            if (cattlecount == "") {

                alert("cattle count can't be empty");
                return false;
            }
            else {
                var resultobj = {};
                resultobj.CattleCount = cattlecount;
                resultobj.CattleID = cattleid;

            }

            CattleDetails(resultobj);

            count++;  //increment count



        }





    }





    //compare chk count == incremental count
    if (count == callcount) {
        alert("Updated Successfully");

    }
    else {
        alert("Something went wrong");

    }

}

var callcount = 0;
function CattleDetails(resultobj) {//fun start
    //  //debugger;
    var Result = Ajaxfunctioncall("SesHHDetailsView.aspx", "UpdateCattleCount", "dailyobjjson", resultobj);

    if (Result != '[]') {
        if (Result.d == "") {
        }
        else {
            if (Result.d[1] == '1') {
                return callcount++;
            }
            else {

                return callcount;
            }
            //succ_msg = JSON.parse(Result.d);

        }


    }
    //    //for  pop close
    //    //var modal1 = $("#btnpopupclose", window.parent.document);

    //    //modal1.click();

    //}


}

//Track of Documents Start

function TrackUpdatesforDocuments(ID) {


    var columnid = $('#ContentPlaceHolder1_' + ID).val();

    var resultobj = {};

    resultobj.ColumnID = $('#ContentPlaceHolder1_' + ID).val();

    $("#ContentPlaceHolder1_hdnreqcolid").val(resultobj.ColumnID);


    GetsesdetailsupdatetrackforDocuments(resultobj);
    $("#memberModal").modal('show');





}
function GetsesdetailsupdatetrackforDocuments(resultobj) {


    var tablecolumns_array = [
                             [

                             //    UserID	ColumnName	Old_Value	New_Value	UpdatedDate	SES_SurveyID

                             { title: 'S.No', field: 'Sno', align: 'center', valign: 'middle', sortable: true, formatter: indexformeter },
                             { title: 'User', field: 'UserID', align: 'left', valign: 'middle', sortable: true, visible: true },
                             { title: 'Field Name', field: 'ColumnName', align: 'left', valign: 'middle', sortable: true, },
                             { title: 'Previous Value', field: 'Old_Value', align: 'left', valign: 'middle', sortable: true, visible: true, formatter: Linkformater_indentid },

                             { title: 'Modified Value', field: 'New_Value', align: 'left', valign: 'middle', sortable: true, visible: true, formatter: Linkformater_indentid },
                             { title: 'Updated Date', field: 'UpdatedDate', align: 'left', valign: 'middle', sortable: true, visible: true },
                             { title: 'SES SurveyID', field: 'SES_SurveyID', align: 'middle', valign: 'middle', sortable: true, visible: true }
                            // { title: 'PD<br/>Quantity[MT]', field: 'PDQuantity', align: 'right', valign: 'middle', sortable: true, visible: true, footerFormatter: footformtr_totalAmount, footerFormatter: footformtr_totaltxt },

                             ]

    ];


    initTable(bindtasble, "SES Update Details Track", "SES Update Details Track", tablecolumns_array);

    GetsesdetailsupdatetrackforDocuments_FromDB(resultobj);

}
function GetsesdetailsupdatetrackforDocuments_FromDB(resultobj) {//fun start
    var CR_report = [];
    ////debugger;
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

//Track of Documents End


//Track Updates Start
function TrackUpdates(ID) {


    var columnid = $('#ContentPlaceHolder1_' + ID).val();



    var resultobj = {};

    resultobj.ColumnID = $('#ContentPlaceHolder1_' + ID).val();


    Getsesdetailsupdatetrack(resultobj);
    $("#memberModal").modal('show');





}
function Getsesdetailsupdatetrack(resultobj) {


    var tablecolumns_array = [
                             [

                             //    UserID	ColumnName	Old_Value	New_Value	UpdatedDate	SES_SurveyID

                             { title: 'S.No', field: 'Sno', align: 'center', valign: 'middle', sortable: true, formatter: indexformeter },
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
function Getsesdetailsupdatetrack_FromDB(resultobj) {//fun start
    var CR_report = [];
    ////debugger;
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