var tblloginaccess = $('#tblloginaccess');//tbllabenef
var tbllabenef = $('#tbllabenef');

    $(function () {

        $('#divtblloginaccess').hide();
        $('#divtbllabenef').hide();
    });

$('#btngetlogindetails').click(function () {
    $('#divtblloginaccess').show();
    GetLoginData();
   
});
$('#btngetlabenef').click(function () {
    $('#divtbllabenef').show();
    GetLABenefData();
});

function GetLoginData() {
    var USERID = $('#txtloginid').val();
    var PASSWORD = $('#txtpassword').val();
    var resultobj = {};
    resultobj.userid = USERID;
    resultobj.password = PASSWORD;

    var tablecolumnsarray =
        [
                        { 'data': 'Is_LoginAvailable', 'className': 'text-center' },
                        { 'data': 'District_ID', 'className': 'text-center' },
                        { 'data': 'Mandal_ID', 'className': 'text-left' },
                        { 'data': 'Village_ID', 'className': 'text-left' },

                        { 'data': 'VillageName', 'className': 'text-left' },

                        { 'data': 'ClusterID', 'className': 'text-right' },
                        { 'data': 'ClusterName', 'className': 'text-right' }
                          //    'data': 'SNO',
                          //    'data': 'Status',
                          //    targets: -1, // Start with the last
                          //    render: function (data, type, row, meta) {
                          //        var url = row.URL;
                          //        if (type === 'display') {
                          //            data = '<a id="viewreq" class="viewempty" style="color:blue;text-decoration: underline !important;" href="/APRRPACK/Views/Documents.aspx?' + url + '" target="_blank"> <i class="fa fa-file-pdf-o fa-2x pink" style="color:red;"></i></a>';
                          //        }
                          //        return data;
                          //    }
                          //}

        ];

    GetLoginData_fromDB(tablecolumnsarray, resultobj);
}


function GetLoginData_fromDB(tablecolumnsarray, resultobj) {
   
   
    var Result = Ajaxcall("APIMasters.aspx", "GetLoginData", "dailyobjjson", resultobj);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tblloginaccess, tablecolumnsarray, resnew)
    }
}


function GetLABenefData() {
    var LOGINID = $('#txtloginidlabenef').val();
    var DISTRICTID = $('#txtdistrictlabenef').val();
    var MANDALID = $('#txtmandallabenef').val();;
    var VILLAGEID = $('#txtvillagelabenef').val();;

    var resultobj = {};
    resultobj.District_ID = DISTRICTID;
    resultobj.Mandal_ID = MANDALID;
    resultobj.Village_ID = VILLAGEID;
    resultobj.LoginID = LOGINID;

    var tablecolumnsarray =

        [
                        { 'data': 'DistId', 'className': 'text-center' },
                        { 'data': 'MandalID', 'className': 'text-center' },
                        { 'data': 'VillageID', 'className': 'text-left' },
                        { 'data': 'Project_ID', 'className': 'text-left' },

                        { 'data': 'Project_Name', 'className': 'text-left' },

                        { 'data': 'Requisition_ID', 'className': 'text-right' },
                        { 'data': 'PNID', 'className': 'text-right' },


                        { 'data': 'PN_Date', 'className': 'text-center' },
                        { 'data': 'RSR_SurveyNo', 'className': 'text-center' },
                        { 'data': 'RSR_TotalExtent', 'className': 'text-left' },
                        { 'data': 'RSR_SubDivision', 'className': 'text-left' },

                        { 'data': 'RSR_SubDivisionExtent', 'className': 'text-left' },

                        { 'data': 'ClasificationLand', 'className': 'text-right' },
                        { 'data': 'KhataNo', 'className': 'text-right' }
                         

        ];

    GetLABenefData_fromDB(tablecolumnsarray, resultobj);
}

function GetLABenefData_fromDB(tablecolumnsarray, resultobj) {


    var Result = Ajaxcall("APIMasters.aspx", "GetLABenefData", "dailyobjjson", resultobj);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tbllabenef, tablecolumnsarray, resnew)
    }
}

function GetIndividualDataPolavaram() {
    var LOGINID = $('#txtloginidlabenef').val();
    var DISTRICTID = $('#txtdistrictlabenef').val();
    var MANDALID = $('#txtmandallabenef').val();;
    var VILLAGEID = $('#txtvillagelabenef').val();;

    var resultobj = {};
    resultobj.District_ID = DISTRICTID;
    resultobj.Mandal_ID = MANDALID;
    resultobj.Village_ID = VILLAGEID;
    resultobj.LoginID = LOGINID;
    //DistrictID
    //MandalID
    //VillageID
    //MANDAL_NAME
    //SACHIVALAYAM_CODE
    //HABITATION_NAME
    //HHID
    //CITIZEN_NAME
    //GENDER
    //UID_NUM
    //DOB
    //Age
    //CASTE
    //SUB_CASTE
    //RCCARD
    //OCCUPATION
    //RELATION
    //EDUCATION_QUALIFICATION
    //PHONE_NUMBER
    //NAME_OF_BANK
    //NAME_OF_BANK_BRANCH
    //BANK_ACCOUNT
    //IFSC
    //FATHER_NAME
    //MOTHER_NAME
    //FAMILY_REMARKS
    //DOOR_NO
    //house_tax_assessment_no
    //SERVICENUMBER
    //house_condition
    //annual_income_family
    //house_file
    //petty_kirana_file
    //cattleshed_file
    //kitchen_file
    //toilets_file
    //trees_file
    //anyotherassets_file
    //house_tax_assessment_nofile
    //electricity_consumer_nofile
    //house_tax_assessment_nostatus2
    //house_tax_assessment_nostatus3
    //house_tax_assessment_nostatus4
    //CreatedBy
    //CreatedDate
    //UpdatedBy
    //UpdatedDate
    //Is_active
    //Family_Member_ID
    //Death_Status
    //DateofDeath
    //DateofMarriage
    //Alternative_ContactNumber
    //id
    //HOSEHOLD_ID
    //FAMILY_DETAILS
    //aadharimage
    //ration_card_file
    //passportfile
    //voteridfile
    //drivinglicencefile
    //marriagecirtificateimg
    //persondesibilityfile
    //schooltcfile
    //school_marklist
    //caste_certificate
    //pancardfile
    //divorce_certificate
    //bank_details_file
    //other_study_cirtificate_file
    //back_ration_card_file
    //StatusFlag
    //TreeFlag
    //ToiletFlag
    //KitchenFlag
    //KiranaShopFlag
    var tablecolumnsarray =

        [
                        { 'data': 'DistId', 'className': 'text-center' },
                        { 'data': 'MandalID', 'className': 'text-center' },
                        { 'data': 'VillageID', 'className': 'text-left' },
                        { 'data': 'Project_ID', 'className': 'text-left' },

                        { 'data': 'Project_Name', 'className': 'text-left' },

                        { 'data': 'Requisition_ID', 'className': 'text-right' },
                        { 'data': 'PNID', 'className': 'text-right' },


                        { 'data': 'PN_Date', 'className': 'text-center' },
                        { 'data': 'RSR_SurveyNo', 'className': 'text-center' },
                        { 'data': 'RSR_TotalExtent', 'className': 'text-left' },
                        { 'data': 'RSR_SubDivision', 'className': 'text-left' },

                        { 'data': 'RSR_SubDivisionExtent', 'className': 'text-left' },

                        { 'data': 'ClasificationLand', 'className': 'text-right' },
                        { 'data': 'KhataNo', 'className': 'text-right' }


        ];

    GetIndividualDataPolavaram_fromDB(tablecolumnsarray, resultobj);
}

function GetIndividualDataPolavaram_fromDB(tablecolumnsarray, resultobj) {


    var Result = Ajaxcall("APIMasters.aspx", "GetIndividualDataPolavarm", "dailyobjjson", resultobj);
    var resnew = JSON.parse(Result.d);
    if (resnew != '') {
        initializetable(tbllabenef, tablecolumnsarray, resnew)
    }
}

