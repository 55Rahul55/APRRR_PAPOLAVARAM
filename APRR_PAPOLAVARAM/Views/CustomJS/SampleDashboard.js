//var bindtasble = $('#table');



$(function () {

    //var resultobj = {};
    GetAPRR_PAPOLAVARAMDistricts('ddlDistrict');
   

    $("#ddlDistrict").change(function () {
        var ddlDistrict = $("#ddlDistrict");
        //$("#ddlProject").empty();
        //$("<option value='0' selected>--ALL--</option>").appendTo("#ddlProject");
        //$("#ddlDistrict").empty();
        //$("<option value='0' selected>--ALL--</option>").appendTo("#ddlDistrict");
        //$('#ddlProject option[value="-1"]').attr('selected', 'selected');
        GetProjectsWise('ddlProject', ddlDistrict.val());

    });

   


});



function GetAPRR_PAPOLAVARAMDistricts(Dept_ctrl) {//fun start
    var Result = Ajaxfunctioncall_WithOutParams("SampleDashboard.aspx", "Get_Districts");


    var yourValue = '0'; // 'Default';
    $("#" + Dept_ctrl).empty();
    //$("<option value='-1' selected>Choose</option>").appendTo("#" + Dept_ctrl);
    $("<option value='0'>--ALL--</option>").appendTo("#" + Dept_ctrl);
    if (Result != '[]') {
        //alert("length=" + Result.d.length + Result.d.ItemType_Name);

        var roomdata = JSON.parse(Result.d);

        $.each(roomdata, function (key, value) {
            // debugger;
            $("#" + Dept_ctrl).append($("<option></option>").val(value.DistID).html(value.DistName));
            //DistID	DistName
        });
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');
        //        $("<option value='999' selected>Others</option>").appendTo("#ddlcurttype");
        //   $("#" + Dept_ctrl).select2("val", yourValue);
    }
    else {
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


    }

} //fun end


//Divisions
function GetProjectsWise(Dept_ctrl, DistrictId) {//fun start
    //  var Result = Ajaxfunctioncall_WithOutParams("DefaultMaster.aspx", "GetLayoutMSTR_AE");

    var Result = Ajaxfunctioncall_singelparam("SampleDashboard.aspx", "GetProjects", "dailyobjjson", DistrictId);

    var yourValue = '0'; // 'Default';
    $("#" + Dept_ctrl).empty();

    $("<option value='0'>--ALL--</option>").appendTo("#" + Dept_ctrl);
    //$("<option value='0' selected>All</option>").appendTo("#" + Dept_ctrl); DivisionID,b.DivisionName  
    if (Result != '[]') {
        //alert("length=" + Result.d.length + Result.d.ItemType_Name);
        if (Result.length > 0) {
            var roomdata = JSON.parse(Result);

            $.each(roomdata, function (key, value) {
                // debugger;
                $("#" + Dept_ctrl).append($("<option></option>").val(value.ProjectID).html(value.Project_Name));
                //ProjectID	Project_Name
            });
            $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');
            //        $("<option value='999' selected>Others</option>").appendTo("#ddlcurttype");
            //  $("#" + Dept_ctrl).select2("val", yourValue);
        }
        else {
            $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


        }
    }
    else {
        $('#' + Dept_ctrl + ' option[value="' + yourValue + '"]').attr('selected', 'selected');


    }

} //Divisions fun end



