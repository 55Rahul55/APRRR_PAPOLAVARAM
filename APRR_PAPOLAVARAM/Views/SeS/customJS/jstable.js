$(function () {

    GetDistricts('ddldistrict');



});

function GetDistricts(Dept_ctrl) {//fun start
    var Result = Ajaxfunctioncall_WithOutParams("jstable.aspx", "Get_DistrictMaster");


    var yourValue = '0'; // 'Default';
    $("#" + Dept_ctrl).empty();
    $("<option value='0'>--ALL--</option>").appendTo("#" + Dept_ctrl);
    if (Result != '[]') {
       
        var roomdata = JSON.parse(Result.d);

        $.each(roomdata, function (key, value) {
            // debugger;
            $("#" + Dept_ctrl).append($("<option></option>").val(value.DistID).html(value.DistName)); // D.DistID, D.DistName
            //DistID	DistName
        });
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');
      
    }
    else {
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


    }

} //fun end