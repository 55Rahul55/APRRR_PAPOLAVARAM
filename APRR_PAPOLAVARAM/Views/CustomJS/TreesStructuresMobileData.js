var tblStructure =      $('#tblST');
var tblHorticulture =   $('#tblHT');
var tblForest =         $('#tblFT');
var tblBor =            $('#tblBW');
var tblElectrical =     $('#tblEA');
var tblAgriculture =    $('#tblAC');

$(function () {

    //$("#divtblStructures").css("display", "none");
    //$('#divtblHorticulture').css("display", "none");
    //$('#divtblForest').css("display", "none");
    //$('#divtblBorewells').css("display", "none");
    //$('#divtblElectrical').css("display", "none");
    //$('#divtblAgriculture').css("display", "none");
    GetStructures();
    GetHorticulture();
    GetForest();
    GetBorewells();
    GetElectrical();
    GetAgriculture();
});


//$('#ddlTreeStrapicall').change(function () {
//    var ddltreestrap = $("#ddlTreeStrapicall");
//    if (ddltreestrap.val() == "1") {
//        $("#divtblStructures").css("display", "block");
//        GetStructures();
//    }
//    else {
//        $("#divtblStructures").css("display", "none");
//    }
//    debugger;
//    if (ddltreestrap.val() == "2") {
//        $("#divtblHorticulture").css("display", "block");
//        GetHorticulture();
//    }
//    else {
//        $("#divtblHorticulture").css("display", "none");
//    }

//    if (ddltreestrap.val() == "3") {
//        $("#divtblForest").css("display", "block");
//        GetForest();
//    }
//    else {
//        $("#divtblForest").css("display", "none");
//    }

//    if (ddltreestrap.val() == "4") {
//        $("#divtblBorewells").css("display", "block");
//        GetBorewells();
//    }
//    else {
//        $("#divtblBorewells").css("display", "none");
//    }

//    if (ddltreestrap.val() == "5") {
//        $("#divtblElectrical").css("display", "block");
//        GetElectrical();
//    }
//    else {
//        $("#divtblElectrical").css("display", "none");
//    }

//    if (ddltreestrap.val() == "6") {
//        $("#divtblAgriculture").css("display", "block");
//        GetAgriculture();
//    }
//    else {
//        $("#divtblAgriculture").css("display", "none");
//    }
//})
  
function GetStructures() {

    //Unique_Rowid, VillageName, PN_ID, RSR_SurveyNo, RSR_SubDivision, Extent, NameOfPattadhar, Father_HusbandName, AadharNo,
//    Mobile_Number, East, West, North, South, LandTypeID, ClasificationLand, LandType, Is_Structure, Structure_ID, Structure_Length,
//    Structure_Breath, Remarks, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate, IsActive


    var tablecolumnsarray =
        [
            { 'data': 'Unique_Rowid', 'className': 'text-center' },
            { 'data': 'VillageName', 'className': 'text-center' },
            { 'data': 'PN_ID', 'className': 'text-left' },
            { 'data': 'RSR_SurveyNo', 'className': 'text-left' },
            { 'data': 'RSR_SubDivision', 'className': 'text-left' },
            { 'data': 'Extent', 'className': 'text-right' },
            { 'data': 'NameOfPattadhar', 'className': 'text-right' },
            { 'data': 'Father_HusbandName', 'className': 'text-center' },
            { 'data': 'AadharNo', 'className': 'text-center' },
            { 'data': 'Mobile_Number', 'className': 'text-left' },
            { 'data': 'East', 'className': 'text-left' },
            { 'data': 'West', 'className': 'text-left' },
            { 'data': 'North', 'className': 'text-right' },
            { 'data': 'South', 'className': 'text-right' },
            { 'data': 'LandTypeID', 'className': 'text-left' },
            { 'data': 'ClasificationLand', 'className': 'text-left' },
            { 'data': 'LandType', 'className': 'text-right' },
            { 'data': 'Is_Structure', 'className': 'text-right' },
            { 'data': 'Structure_ID', 'className': 'text-center' },
            { 'data': 'Structure_Length', 'className': 'text-center' },
            { 'data': 'Structure_Breath', 'className': 'text-left' },
            { 'data': 'Remarks', 'className': 'text-left' },
            { 'data': 'CreatedBy', 'className': 'text-left' },
            { 'data': 'CreatedDate', 'className': 'text-right' }
        ];
    GetStructures_fromDB(tablecolumnsarray, "ST");
}
function GetStructures_fromDB(tablecolumnsarray, flag) {
   
    

   // var Result = AjaxcallWithoutParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData","res");
    var Result = Ajaxcall_SingleParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData", "dailyobjjson", flag);
    var Cr_result = Result.d;
    var resnew = JSON.parse(Cr_result);
    if (resnew != '') {
        initializetable(tblStructure, tablecolumnsarray, resnew);
    }
}


function GetHorticulture() {

    //Unique_Rowid, VillageID, VillageName, PN_ID, RSR_SurveyNo, RSR_SubDivision, Extent, NameOfPattadhar, Father_HusbandName, AadharNo, Mobile_Number,
//    East, West, North, South, LandTypeID, ClasificationLand, LandType, Is_Horticulture_Tree, Horticulture_Tree_ID, Tree_Name,
//    Tree_Image, Tree_Age, Desription, CreatedBy, CreatedDate


    var tablecolumnsarray =
        [
            { 'data': 'Unique_Rowid', 'className': 'text-center' },
            { 'data': 'VillageName', 'className': 'text-center' },
            { 'data': 'PN_ID', 'className': 'text-left' },
            { 'data': 'RSR_SurveyNo', 'className': 'text-left' },
            { 'data': 'RSR_SubDivision', 'className': 'text-left' },
            { 'data': 'Extent', 'className': 'text-right' },
            { 'data': 'NameOfPattadhar', 'className': 'text-right' },
            { 'data': 'Father_HusbandName', 'className': 'text-center' },
            { 'data': 'AadharNo', 'className': 'text-center' },
            { 'data': 'Mobile_Number', 'className': 'text-left' },
            { 'data': 'East', 'className': 'text-left' },
            { 'data': 'West', 'className': 'text-left' },
            { 'data': 'North', 'className': 'text-right' },
            { 'data': 'South', 'className': 'text-right' },
            { 'data': 'LandTypeID', 'className': 'text-left' },
            { 'data': 'ClasificationLand', 'className': 'text-left' },
            { 'data': 'LandType', 'className': 'text-right' },
            { 'data': 'Is_Horticulture_Tree', 'className': 'text-right' },
            { 'data': 'Horticulture_Tree_ID', 'className': 'text-center' },
            { 'data': 'Tree_Name', 'className': 'text-center' },
            { 'data': 'Tree_Image', 'className': 'text-left' },
            { 'data': 'Tree_Age', 'className': 'text-left' },
            { 'data': 'Desription', 'className': 'text-left' },
            { 'data': 'CreatedBy', 'className': 'text-left' },
            { 'data': 'CreatedDate', 'className': 'text-right' }
        ];

    GetHorticulture_fromDB(tablecolumnsarray, "HT");
}
function GetHorticulture_fromDB(tablecolumnsarray, flag) {
    var Result = Ajaxcall_SingleParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData", "dailyobjjson", flag);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tblHorticulture, tablecolumnsarray, resnew);
    }
}


function GetForest() {
    //Unique_Rowid, VillageID, VillageName, PN_ID, RSR_SurveyNo, RSR_SubDivision, Extent, NameOfPattadhar, Father_HusbandName,
//    AadharNo, Mobile_Number, East, West, North, South, LandTypeID, ClasificationLand, LandType,
//    Is_Forest_Tree, Forest_Tree_ID, Tree_Name, Tree_Image, Tree_Age, Desription, CreatedBy, CreatedDate
    var tablecolumnsarray =
        [
            { 'data': 'Unique_Rowid', 'className': 'text-center' },
            { 'data': 'VillageName', 'className': 'text-center' },
            { 'data': 'PN_ID', 'className': 'text-left' },
            { 'data': 'RSR_SurveyNo', 'className': 'text-left' },
            { 'data': 'RSR_SubDivision', 'className': 'text-left' },
            { 'data': 'Extent', 'className': 'text-right' },
            { 'data': 'NameOfPattadhar', 'className': 'text-right' },
            { 'data': 'Father_HusbandName', 'className': 'text-center' },
            { 'data': 'AadharNo', 'className': 'text-center' },
            { 'data': 'Mobile_Number', 'className': 'text-left' },
            { 'data': 'East', 'className': 'text-left' },
            { 'data': 'West', 'className': 'text-left' },
            { 'data': 'North', 'className': 'text-right' },
            { 'data': 'South', 'className': 'text-right' },
            { 'data': 'LandTypeID', 'className': 'text-left' },
            { 'data': 'ClasificationLand', 'className': 'text-left' },
            { 'data': 'LandType', 'className': 'text-right' },
            { 'data': 'Is_Forest_Tree', 'className': 'text-right' },
            { 'data': 'Forest_Tree_ID', 'className': 'text-center' },
            { 'data': 'Tree_Name', 'className': 'text-center' },
            { 'data': 'Tree_Image', 'className': 'text-left' },
            { 'data': 'Tree_Age', 'className': 'text-left' },
            { 'data': 'Desription', 'className': 'text-left' },
            { 'data': 'CreatedBy', 'className': 'text-left' },
            { 'data': 'CreatedDate', 'className': 'text-right' }
        ];

    GetForest_fromDB(tablecolumnsarray, "FT");
}
function GetForest_fromDB(tablecolumnsarray, flag) {
    var Result = Ajaxcall_SingleParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData", "dailyobjjson", flag);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tblForest, tablecolumnsarray, resnew);
    }
}




function GetBorewells() {
    //Unique_Rowid, VillageID, VillageName, PN_ID, RSR_SurveyNo, RSR_SubDivision, Extent, NameOfPattadhar, Father_HusbandName, AadharNo, Mobile_Number,
//    East, West, North, South, LandTypeID, ClasificationLand, LandType, Is_Bore_Well, Bore_Wells_ID, Bore_Wells_Name, Bore_Wells_Image,
//    Bore_Wells_Age, Desription, CreatedBy, CreatedDate
    var tablecolumnsarray =
        [
            { 'data': 'Unique_Rowid', 'className': 'text-center' },
            { 'data': 'VillageName', 'className': 'text-center' },
            { 'data': 'PN_ID', 'className': 'text-left' },
            { 'data': 'RSR_SurveyNo', 'className': 'text-left' },
            { 'data': 'RSR_SubDivision', 'className': 'text-left' },
            { 'data': 'Extent', 'className': 'text-right' },
            { 'data': 'NameOfPattadhar', 'className': 'text-right' },
            { 'data': 'Father_HusbandName', 'className': 'text-center' },
            { 'data': 'AadharNo', 'className': 'text-center' },
            { 'data': 'Mobile_Number', 'className': 'text-left' },
            { 'data': 'East', 'className': 'text-left' },
            { 'data': 'West', 'className': 'text-left' },
            { 'data': 'North', 'className': 'text-right' },
            { 'data': 'South', 'className': 'text-right' },
            { 'data': 'LandTypeID', 'className': 'text-left' },
            { 'data': 'ClasificationLand', 'className': 'text-left' },
            { 'data': 'LandType', 'className': 'text-right' },
            { 'data': 'Is_Bore_Well', 'className': 'text-right' },
            { 'data': 'Bore_Wells_ID', 'className': 'text-center' },
            { 'data': 'Bore_Wells_Name', 'className': 'text-center' },
            { 'data': 'Bore_Wells_Image', 'className': 'text-left' },
            { 'data': 'Bore_Wells_Age', 'className': 'text-left' },
            { 'data': 'Desription', 'className': 'text-left' },
            { 'data': 'CreatedBy', 'className': 'text-left' },
            { 'data': 'CreatedDate', 'className': 'text-right' }
        ];

    GetBorewells_fromDB(tablecolumnsarray, "BW");
}
function GetBorewells_fromDB(tablecolumnsarray, flag) {
    var Result = Ajaxcall_SingleParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData", "dailyobjjson", flag);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tblBor, tablecolumnsarray, resnew);
    }
}




function GetElectrical() {
    //Unique_Rowid, VillageID, VillageName, PN_ID, RSR_SurveyNo, RSR_SubDivision, Extent, NameOfPattadhar, Father_HusbandName, AadharNo, Mobile_Number, East, West, North, South, LandTypeID,
//    ClasificationLand, LandType, Is_Electrial_Assets, Electrial_Assets_ID, Electrial_Assets_Name, Electrial_Assets_Image, Electrial_Assets_Age, Desription, CreatedBy, CreatedDate
    var tablecolumnsarray =
        [
            { 'data': 'Unique_Rowid', 'className': 'text-center' },
            { 'data': 'VillageName', 'className': 'text-center' },
            { 'data': 'PN_ID', 'className': 'text-left' },
            { 'data': 'RSR_SurveyNo', 'className': 'text-left' },
            { 'data': 'RSR_SubDivision', 'className': 'text-left' },
            { 'data': 'Extent', 'className': 'text-right' },
            { 'data': 'NameOfPattadhar', 'className': 'text-right' },
            { 'data': 'Father_HusbandName', 'className': 'text-center' },
            { 'data': 'AadharNo', 'className': 'text-center' },
            { 'data': 'Mobile_Number', 'className': 'text-left' },
            { 'data': 'East', 'className': 'text-left' },
            { 'data': 'West', 'className': 'text-left' },
            { 'data': 'North', 'className': 'text-right' },
            { 'data': 'South', 'className': 'text-right' },
            { 'data': 'LandTypeID', 'className': 'text-left' },
            { 'data': 'ClasificationLand', 'className': 'text-left' },
            { 'data': 'LandType', 'className': 'text-right' },
            { 'data': 'Is_Electrial_Assets', 'className': 'text-right' },
            { 'data': 'Electrial_Assets_ID', 'className': 'text-center' },
            { 'data': 'Electrial_Assets_Name', 'className': 'text-center' },
            { 'data': 'Electrial_Assets_Image', 'className': 'text-left' },
            { 'data': 'Electrial_Assets_Age', 'className': 'text-left' },
            { 'data': 'Desription', 'className': 'text-left' },
            { 'data': 'CreatedBy', 'className': 'text-left' },
            { 'data': 'CreatedDate', 'className': 'text-right' }
        ];

    GetElectrical_fromDB(tablecolumnsarray, "EA");
}
function GetElectrical_fromDB(tablecolumnsarray, flag) {
    var Result = Ajaxcall_SingleParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData", "dailyobjjson", flag);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tblElectrical, tablecolumnsarray, resnew);
    }
}





function GetAgriculture() {
    //Unique_Rowid, VillageID, VillageName, PN_ID, RSR_SurveyNo, RSR_SubDivision, Extent, NameOfPattadhar, Father_HusbandName, AadharNo, Mobile_Number, East, West, North, South,
//    LandTypeID, ClasificationLand, LandType, Is_Agriculture_Crop, Agriculture_Crop_ID, Agriculture_Crop_Name, Agriculture_Crop_Image,
//    Agriculture_Crop_Age, Desription, CreatedBy, CreatedDate
    var tablecolumnsarray =
        [
            { 'data': 'Unique_Rowid', 'className': 'text-center' },
            { 'data': 'VillageName', 'className': 'text-center' },
            { 'data': 'PN_ID', 'className': 'text-left' },
            { 'data': 'RSR_SurveyNo', 'className': 'text-left' },
            { 'data': 'RSR_SubDivision', 'className': 'text-left' },
            { 'data': 'Extent', 'className': 'text-right' },
            { 'data': 'NameOfPattadhar', 'className': 'text-right' },
            { 'data': 'Father_HusbandName', 'className': 'text-center' },
            { 'data': 'AadharNo', 'className': 'text-center' },
            { 'data': 'Mobile_Number', 'className': 'text-left' },
            { 'data': 'East', 'className': 'text-left' },
            { 'data': 'West', 'className': 'text-left' },
            { 'data': 'North', 'className': 'text-right' },
            { 'data': 'South', 'className': 'text-right' },
            { 'data': 'LandTypeID', 'className': 'text-left' },
            { 'data': 'ClasificationLand', 'className': 'text-left' },
            { 'data': 'LandType', 'className': 'text-right' },
            { 'data': 'Is_Agriculture_Crop', 'className': 'text-right' },
            { 'data': 'Agriculture_Crop_ID', 'className': 'text-center' },
            { 'data': 'Agriculture_Crop_Name', 'className': 'text-center' },
            { 'data': 'Agriculture_Crop_Image', 'className': 'text-left' },
            { 'data': 'Agriculture_Crop_Age', 'className': 'text-left' },
            { 'data': 'Desription', 'className': 'text-left' },
            { 'data': 'CreatedBy', 'className': 'text-left' },
            { 'data': 'CreatedDate', 'className': 'text-right' }
        ];

    GetAgriculture_fromDB(tablecolumnsarray, "AC");
}
function GetAgriculture_fromDB(tablecolumnsarray, flag) {
    var Result = Ajaxcall_SingleParam("TreesStructuresMobileData.aspx", "Get_TreesStructure_MobileData", "dailyobjjson", flag);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tblAgriculture, tablecolumnsarray, resnew);
    }
}
