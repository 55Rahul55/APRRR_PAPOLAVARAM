

function ApprovePDFPAF() {
    debugger;
   // e.preventDefault();
   

    var remaks = $('#ContentPlaceHolder1_txtremarks').val();
    if (remaks == "" || remaks == null) {
        Message('Error', 'please enter remarks', 'error');
        return false;
    }
    else {
        $('#ContentPlaceHolder1_hdnwhichbutton').val('A');
        callListCHProvider();
        return false;
    }
}
function RejectPDF() {
    debugger;
    var remaks = $('#ContentPlaceHolder1_txtremarks').val();
    if (remaks == "" || remaks == null) {
        Message('Error', 'please enter remarks', 'error');
        return false;
    }
    else {
        $('#ContentPlaceHolder1_hdnwhichbutton').val('R');
        callListCHProvider();
        return false;
    }
}

function InEligiblePDF() {
    debugger;
    var remaks = $('#ContentPlaceHolder1_txtremarks').val();
    if (remaks == "" || remaks == null) {
        Message('Error', 'please enter remarks', 'error');
        return false;
    }
    else {
        $('#ContentPlaceHolder1_hdnwhichbutton').val('W');
        callListCHProvider();
        return false;
    }
}

function success() {
    debugger;
    if ($('#ContentPlaceHolder1_hdnesignsucces').val() == 'S') {
        $('#ContentPlaceHolder1_btnapprovemain').trigger("click");
        return true;
    }
}
