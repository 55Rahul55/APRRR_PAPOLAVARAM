var bindtasble = $('#tbltrack');
var tracktable = $('#tbltracktest');
$remove = $('#remove');
selections = [];
var UpdateDetailssuccesscount = 0;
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

    debugger;
    var DoB = $('#ContentPlaceHolder1_txtdateofbirth').val(); //txtDate
    var sincewhenDate = $('#ContentPlaceHolder1_txtDate').val();
    var converteddob = DoB.split("/").reverse().join("");
    var convertedsincewhenDate = sincewhenDate.split("/").reverse().join("");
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
        alert("Please enter Mobile Number");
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
    else if ($('#ContentPlaceHolder1_ddlmarried option:selected').val() != "2" && $('#ContentPlaceHolder1_ddlmarriagecertificate option:selected').val() == "0") {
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
    else if ($('#ContentPlaceHolder1_ddloccupation option:selected').val() == "0") {
        alert("Please select Occupation");
        $("#ContentPlaceHolder1_ddloccupation").css("border", "1px solid Red");
        document.getElementById("lbloccupation").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpan option:selected').val() == "0") {
        alert("Please select Is PAN Available");
        $("#ContentPlaceHolder1_ddlpan").css("border", "1px solid Red");
        document.getElementById("lblpan").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpan option:selected').val() == "1" && $('#ContentPlaceHolder1_txtpannumber').val() == "") {
        alert("Please enter PAN number");
        $("#ContentPlaceHolder1_txtpannumber").css("border", "1px solid Red");
        document.getElementById("lblpannumber").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpersonwithdisability option:selected').val() == "0") {
        alert("Please select Is person With Diability");
        $("#ContentPlaceHolder1_ddlpersonwithdisability").css("border", "1px solid Red");
        document.getElementById("lblpersonwithdisability").scrollIntoView();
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
    else if ($('#ContentPlaceHolder1_ddldrivinglicence option:selected').val() == "0") {
        alert("Please select Is Driving Licence Available");
        $("#ContentPlaceHolder1_ddldrivinglicence").css("border", "1px solid Red");
        document.getElementById("lbldrivinglicence").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddldrivinglicence option:selected').val() == "1" && $('#ContentPlaceHolder1_txtdrivinglicence').val() == "") {
        alert("Please enter Driving Licence number");
        $("#ContentPlaceHolder1_txtdrivinglicence").css("border", "1px solid Red");
        document.getElementById("lbldrivinglicencenumber").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpassportnumber option:selected').val() == "0") {
        alert("Please select Is Passport Available");
        $("#ContentPlaceHolder1_ddlpassportnumber").css("border", "1px solid Red");
        document.getElementById("lblpassportnumber").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpassportnumber option:selected').val() == "1" && $('#ContentPlaceHolder1_txtpassport').val() == "") {
        alert("Please enter Passport number");
        $("#ContentPlaceHolder1_txtpassport").css("border", "1px solid Red");
        document.getElementById("lblpassportnumber").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlvoterid option:selected').val() == "0") {
        alert("Please select Is voter ID Available");
        $("#ContentPlaceHolder1_ddlvoterid").css("border", "1px solid Red");
        document.getElementById("lblisvoteridavailable").scrollIntoView();
        return false;
    }

    else if ($('#ContentPlaceHolder1_ddlvoterid option:selected').val() == "1" && $('#ContentPlaceHolder1_txtvoterid').val() == "") {
        alert("Please enter voter ID");
        $("#ContentPlaceHolder1_txtvoterid").css("border", "1px solid Red");
        document.getElementById("lblvoterid").scrollIntoView();
        return false;
    }
  
    else if ($('#ContentPlaceHolder1_ddleducationqualification option:selected').val() == "0") {
        alert("Please select Educational Qualification");
        $("#ContentPlaceHolder1_ddleducationqualification").css("border", "1px solid Red");
        document.getElementById("lbleducationqualification").scrollIntoView();
        return false;
    }
 
    else if ($('#ContentPlaceHolder1_ddleducationqualification option:selected').val() != "686" && $('#ContentPlaceHolder1_ddlschooltc option:selected').val() == "0") {
        alert("Please select Is School TC Available");
        $("#ContentPlaceHolder1_ddlschooltc").css("border", "1px solid Red");
        document.getElementById("lblschooltc").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddleducationqualification option:selected').val() != "686" &&  $('#ContentPlaceHolder1_ddlstudycertificate option:selected').val() == "0") {
        alert("Please select Any Other Study Certificate Available");
        $("#ContentPlaceHolder1_ddlstudycertificate").css("border", "1px solid Red");
        document.getElementById("lblstudycertificate").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddleducationqualification option:selected').val() != "686" && $('#ContentPlaceHolder1_ddlmarkslist option:selected').val() == "0") {
        alert("Please select Is Mark List Available");
        $("#ContentPlaceHolder1_ddlmarkslist").css("border", "1px solid Red");
        document.getElementById("lblmarkslist").scrollIntoView();
        return false;
    }
  
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "0") {
        alert("Please select Is Bank Details Available");
        $("#ContentPlaceHolder1_ddlbankdetails").css("border", "1px solid Red");
        document.getElementById("lblbankdetails").scrollIntoView();
        return false;
    }
       
  
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "1" && $('#ContentPlaceHolder1_ddlbank option:selected').val() == "0") {
        alert("Please select Name of the Bank");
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
        alert("Please enter Bank Account Number");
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
    else if ($('#ContentPlaceHolder1_ddlishavingtradeorbusiness option:selected').val() == "1" && $('#ContentPlaceHolder1_txtareaofbusinessroom').val() == "") {
        alert("Please enter Area of Business Room");
        $("#ContentPlaceHolder1_txtareaofbusinessroom").css("border", "1px solid Red");
        document.getElementById("lblareaofbusinessroom").scrollIntoView();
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
        alert("Please select House Construction Type");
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
    //else if ($('#ContentPlaceHolder1_ddlotherassests option:selected').val() == "0") {
    //    alert("Please enter Any Other Assets");
    //    $("#ContentPlaceHolder1_ddlotherassests").css("border", "1px solid Red");
    //    document.getElementById("lblotherassests").scrollIntoView();
    //    return false;
    //}
    //else if ($('#ContentPlaceHolder1_ddltrees option:selected').val() == "0") {
    //    alert("Please enter Is Trees Available in the Premises");
    //    $("#ContentPlaceHolder1_ddltrees").css("border", "1px solid Red");
    //    document.getElementById("lbltrees").scrollIntoView();
    //    return false;
    //}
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
    else if ($('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val() == "Y" && converteddob > convertedsincewhenDate) {
        alert("Residing since should not be older than Date of birth");
        $("#ContentPlaceHolder1_txtDate").css("border", "1px solid Red");
        document.getElementById("lblDate").scrollIntoView();
        return false;
    }
    //    //-----------------files validation----------------------------

    else if ($('#ContentPlaceHolder1_hdnfileaadhaarflag').val() == "N") {
        alert("please upload aadhaar file");
        $("#ContentPlaceHolder1_fileaadhaar").css("border", "1px solid red");
        document.getelementbyid("lblaadhaarfile").scrollintoview();
        return false;
    }
    else if ($('#ContentPlaceHolder1_hdnfilefrontrationflag').val() == "N") {
        alert("Please upload front ration card file");
        $("#ContentPlaceHolder1_filefrontration").css("border", "1px solid Red");
        document.getElementById("lblfrontrationfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_hdnfilebackrationflag').val() == "N") {
        alert("Please upload back ration card file");
        $("#ContentPlaceHolder1_filebackration").css("border", "1px solid Red");
        document.getElementById("lblbackrationfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_hdnfilehouseflag').val() == "N") {
        alert("Please upload house file");
        $("#ContentPlaceHolder1_filehouse").css("border", "1px solid Red");
        document.getElementById("lblhousefile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpettykiranashop option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilepettykiranashopflag').val() == "N") {
        alert("Please upload pettykiranashop file");
        $("#ContentPlaceHolder1_filepettykiranashop").css("border", "1px solid Red");
        document.getElementById("lblpettykiranashopfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlcattleshed option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilecattleshedflag').val() == "N") {
        alert("Please upload cattle shed file");
        $("#ContentPlaceHolder1_filecattleshed").css("border", "1px solid Red");
        document.getElementById("lblcattleshedfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_hdnfileelectricityconsumerflag').val() == "N") {
        alert("Please upload electricity consumer file");
        $("#ContentPlaceHolder1_fileelectricityconsumer").css("border", "1px solid Red");
        document.getElementById("lblelectricityconsumerfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddltoilet option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfiletoiletsflag').val() == "N") {
        alert("Please upload toilet file");
        $("#ContentPlaceHolder1_filetoilets").css("border", "1px solid Red");
        document.getElementById("lbltoiletsfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlkitchen option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilekitchenflag').val() == "N") {
        alert("Please upload kitchen file");
        $("#ContentPlaceHolder1_filekitchen").css("border", "1px solid Red");
        document.getElementById("lblkitchenfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlotherassests option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfileotheassetsflag').val() == "N") {
        alert("Please upload other assets file");
        $("#ContentPlaceHolder1_fileotheassets").css("border", "1px solid Red");
        document.getElementById("lblotheassetsfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_hdnfilehousetaxassessmentnumber1flag').val() == "N") {
        alert("Please upload house tax assessment number file");
        $("#ContentPlaceHolder1_filehousetaxassessmentnumber1").css("border", "1px solid Red");
        document.getElementById("lblhousetaxassessmentnumber1file").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpersonwithdisability option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilepersonwithdisabilityflag').val() == "N") {
        alert("Please upload disability file");
        $("#ContentPlaceHolder1_filepersonwithdisability").css("border", "1px solid Red");
        document.getElementById("lblpersonwithdisabilityfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlvoterid option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilevoteridflag').val() == "N") {
        alert("Please upload voter id file");
        $("#ContentPlaceHolder1_filevoterid").css("border", "1px solid Red");
        document.getElementById("lblvoteridfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddldrivinglicence option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfiledrivinglicenceflag').val() == "N") {
        alert("Please upload driving licence file");
        $("#ContentPlaceHolder1_filedrivinglicence").css("border", "1px solid Red");
        document.getElementById("lbldrivinglicencefile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlschooltc option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfileschooltcflag').val() == "N") {
        alert("Please upload school tc file");
        $("#ContentPlaceHolder1_fileschooltc").css("border", "1px solid Red");
        document.getElementById("lblschooltcfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlmarkslist option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilemarkslistflag').val() == "N") {
        alert("Please upload marks list file");
        $("#ContentPlaceHolder1_filemarkslist").css("border", "1px solid Red");
        document.getElementById("lblmarkslistfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpan option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilepancardflag').val() == "N") {
        alert("Please upload pancard file");
        $("#ContentPlaceHolder1_filepancard").css("border", "1px solid Red");
        document.getElementById("lblpancardfile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlpassportnumber option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilepassportflag').val() == "N") {
        alert("Please upload passport file");
        $("#ContentPlaceHolder1_filepassport").css("border", "1px solid Red");
        document.getElementById("lblpassportfile").scrollIntoView();
        return false;
    }
    else if ( $('#ContentPlaceHolder1_ddlstudycertificate option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfileotherstudycertificateflag').val() == "N") {
        alert("Please upload other study certificate file");
        $("#ContentPlaceHolder1_fileotherstudycertificate").css("border", "1px solid Red");
        document.getElementById("lblotherstudycertificatefile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlmarriagecertificate option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilemarriagecertificateflag').val() == "N") {
        alert("Please upload marriage certificate file");
        $("#ContentPlaceHolder1_filemarriagecertificate").css("border", "1px solid Red");
        document.getElementById("lblmarriagecertificatefile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_hdnfilecastecerificateflag').val() == "N") {
        alert("Please upload caste certificate file");
        $("#ContentPlaceHolder1_filecastecerificate").css("border", "1px solid Red");
        document.getElementById("lblcastecerificatefile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlmarried option:selected').val() == "4" && $('#ContentPlaceHolder1_hdnfiledivorcecerificateflag').val() == "N") {
        alert("Please upload divorce certificate file");
        $("#ContentPlaceHolder1_filedivorcecerificate").css("border", "1px solid Red");
        document.getElementById("lbldivorcecerificatefile").scrollIntoView();
        return false;
    }
    else if ($('#ContentPlaceHolder1_ddlbankdetails option:selected').val() == "1" && $('#ContentPlaceHolder1_hdnfilebankcerificateflag').val() == "N") {
        alert("Please upload bank certificate file");
        $("#ContentPlaceHolder1_filebankcerificate").css("border", "1px solid Red");
        document.getElementById("lblbankcerificatefile").scrollIntoView();
        return false;
    }
    //else if ($('#ContentPlaceHolder1_hdnfiledeathcerificateflag').val() == "N") {
    //    alert("Please upload death certificate file");
    //    $("#ContentPlaceHolder1_filedeathcerificate").css("border", "1px solid Red");
    //    document.getElementById("lbldeathcerificatefile").scrollIntoView();
    //    return false;
    //}
    else if ($('#ContentPlaceHolder1_txtremarks').val() == "") {
        alert("Please enter Remarks");
        $("#ContentPlaceHolder1_txtremarks").css("border", "1px solid Red");
        document.getElementById("lblremarks").scrollIntoView();
        return false;
    }
    else if ($("#ContentPlaceHolder1_chkconfirmation").is(':checked') == false) {
        alert('please Accept the Acknowledgement');
        e.preventDefault();
        return false;
    }
    else {
        if (confirm('Are you sure to approve benificiary') == false) {
            //e.preventDefault();
           
        return false;
          
        }
        else {
            $('#ContentPlaceHolder1_hdnwhichbutton').val('A');
            callListCHProvider();
            //return false;
        }
        //if (confirm('Are you sure to approve benificiary') == false) {
        //    e.preventDefault();
        //    return false;
        //}
        //else {
          // $('[id*=TokenLoomPopUp]').modal('show');
           
           // document.getElementById("ContentPlaceHolder1_hdnsignedData").value = '';
            //e.preventDefault();
            //return false;
            //$('#TokenLoomPopUp').modal('show');
            //e.preventDefault();
      // }


        //with digital sign
        //$('#ContentPlaceHolder1_hdnwhichbutton').val('A');
        //callListCHProvider();
        //return false;
    }
}

function rejectBen() {
    if (confirm('Are you sure to Reject Benificiary') == false) {
        // e.preventDefault();
        //$('#ContentPlaceHolder1_hdnwhichbutton').val('R');
        //callListCHProvider();
        return false;
        
        






    }
    else {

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
    var Result = Ajaxfunctioncall("sesHHDetailsView_V3.aspx", "Updatesesdetails", "dailyobjjson", resultobj);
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
        hdnfield == "hdntrees" || hdnfield == "hdnresidonsamedoorno") {
        objtextvalue = $('#ContentPlaceHolder1_' + textvalue).find("option:selected").text();
    }
    else if (hdnfield == "hdnskillsknown" || hdnfield == "hdntypeofdisability" || hdnfield == "hdntypeofbusiness" || hdnfield == "hdnisownerortenant" ) {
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
            alert("please compare Date of Birth & Residing Since Dates.Residing date is Older than Date of Birth");
            $('#ContentPlaceHolder1_txtDate').val("");
            return false;
        }
    }
    else if (hdnfield == "hdndateofbirth") {
        var DoB = $('#ContentPlaceHolder1_txtdateofbirth').val(); //txtDate
        var sincewhenDate = $('#ContentPlaceHolder1_txtDate').val();
        var converteddob = DoB.split("/").reverse().join("");
        var convertedsincewhenDate = sincewhenDate.split("/").reverse().join("");
        if ($('#ContentPlaceHolder1_ddlresidonsamedoorno option:selected').val() == "Y") {

           
            if (converteddob <= convertedsincewhenDate) {
                objtextvalue = DoB.split("/").reverse().join("-");
            }
            else {
                alert("please compare Date of Birth & Residing Since Dates.Date of Birth is Older than Residing date");
                $('#ContentPlaceHolder1_txtdateofbirth').val("");
                return false;
            }
        }
        else {
            objtextvalue = DoB.split("/").reverse().join("-");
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
            if (bankdetailsarray.length != 0)
            {
                for (let i = 0; i < bankdetailsarray.length; i++)
                {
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
    else if ( hdnfield == "hdndrivinglicence") {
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
    else if ( hdnfield == "hdnpassportnumber") {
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
function UpdateDetails(resultobj) {//fun start sesHHDetailsView_V3_V3
    // debugger;
    var Result = Ajaxfunctioncall("sesHHDetailsView_V3.aspx", "Updatesesdetails", "dailyobjjson", resultobj);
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
            if (treeecount == "") {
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
    var Result = Ajaxfunctioncall("sesHHDetailsView_V3.aspx", "UpdateTreeCount", "dailyobjjson", resultobj);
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
    var Result = Ajaxfunctioncall("sesHHDetailsView_V3.aspx", "UpdateCattleCount", "dailyobjjson", resultobj);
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
    var tab1 = tracktable.DataTable();
    tab1
        .clear()
        .draw();
    var columnid = $('#ContentPlaceHolder1_' + ID).val();
    var resultobj = {};
    resultobj.ColumnID = $('#ContentPlaceHolder1_' + ID).val();//
    
    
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
    var Result = Ajaxcall("sesHHDetailsView_V3.aspx", "GetsesDataUpdatedTrack", "dailyobjjson", resultobj);
    if (Result.d != '' || Result.d != "") {
        var resnew = JSON.parse(Result.d);
        initializetableprivate(tracktable, tablecolumnsarray, resnew);
    }
    else {
        var resnew = "";
        initializetableprivate(tracktable, tablecolumnsarray, resnew);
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
    var Result = Ajaxcall("sesHHDetailsView_V3.aspx", "GetsesDataUpdatedTrack", "dailyobjjson", resultobj);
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