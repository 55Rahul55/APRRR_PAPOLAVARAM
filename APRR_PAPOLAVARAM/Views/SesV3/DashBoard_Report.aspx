<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="DashBoard_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.DashBoard_Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        table tbody tr td input {
            width: auto !important;
        }

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <br />
    <div id="cardContainer" class="row">
        <!-- Cards will be added here using jQuery -->
    </div>
    <script src="/APRRPACK/assets/js/cdnjs.cloudflare.com_ajax_libs_font-awesome_5.11.2_js_all.min.js"></script>
    <link href="/APRRPACK/assets/css/depot.apsbcl.ap.gov.in_depot_Styles_font-awesome.css" rel="stylesheet" />
    <link href="/APRRPACK/assets/css/fonts.googleapis.com_css_family=Poppins_300,400,500,600,700,800.css" rel="stylesheet" />
    <link href="/APRRPACK/assets/font-awesome/font-awesome.css" rel="stylesheet" />
    <link href="/APRRPACK/assets/font-awesome/font-awesome.min.css" rel="stylesheet" />
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

    <script>
        $(document).ready(function () {
            // Data for the cards
            var cardData = [];
            $.ajax({
                type: "POST",
                url: "DashBoard_Report.aspx/GetHabitationWiseReport",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    debugger;
                    var Result = response.d;
                    $(Result).each(function (index, value) {
                        //console.log(value);
                        debugger;
                        var obj = {
                            habitation: value.HABITATION_NAME,
                            percentage: Math.round(((value.All_Family_Members_Completed_HHSID_Cnt / value.Total_HHSID) * 100)) +"%", //"10%",
                            totalHHSID: value.Total_HHSID,
                            totalMembers: value.Total_Family_Members,
                            totalHHSIDCompleted: value.All_Family_Members_Completed_HHSID_Cnt,
                            totalMembersCompleted: value.Ses_Survey_Completed_Members
                        }
                        cardData.push(obj);
                    });
                    console.log(cardData);
                    //${i === cardData.length - 1 ? 'bg-danger' : 'bg-info'}
                    // binding the data to cards
                    for (var i = 0; i < cardData.length; i++) {
                        var cardHtml = `
                <div class="col-xl-3 col-md-6">
                    <div class="card bg-info text-white mb-4">
                        <div class="card-body">
                            <p style="font-size: 11px;">
                                
                               <i class="fa fa-map-marker" style="color:white;"></i><b><span style="color:white;"> &nbsp;${cardData[i].habitation} (${cardData[i].percentage})</span></b>
                          
 <path fill="white" d="M172.268 501.67C26.97 291.031 0 269.413 0 192 0 85.961 85.961 0 192 0s192 85.961 192 192c0 77.413-26.97 99.031-172.268 309.67-9.535 13.774-29.93 13.773-39.464 0z">
</path>
</svg><!-- <i class="fa fa-map-marker"></i> -->&nbsp;</p>
<div class="datacounts">
<!--<svg class="svg-inline--fa fa-home fa-w-18" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="trophy" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 576 512" data-fa-i2svg="">
<path fill="currentColor" d="M552 64H448V24c0-13.3-10.7-24-24-24H152c-13.3 0-24 10.7-24 24v40H24C10.7 64 0 74.7 0 88v56c0 35.7 22.5 72.4 61.9 100.7 31.5 22.7 69.8 37.1 110 41.7C203.3 338.5
  240 360 240 360v72h-48c-35.3 0-64 20.7-64 56v12c0 6.6 5.4 12 12 12h296c6.6 0 12-5.4 12-12v-12c0-35.3-28.7-56-64-56h-48v-72s36.7-21.5 68.1-73.6c40.3-4.6 78.6-19
    110-41.7 39.3-28.3 61.9-65 61.9-100.7V88c0-13.3-10.7-24-24-24zM99.3 192.8C74.9 175.2 64 155.6 64 144v-16h64.2c1 32.6 5.8 61.2 12.8
    86.2-15.1-5.2-29.2-12.4-41.7-21.4zM512 144c0 16.1-17.7 36.1-35.3 48.8-12.5 9-26.7 16.2-41.8 21.4 7-25 11.8-53.6 12.8-86.2H512v16z">
</path>
</svg>--><i class="fa fa-home"></i>&nbsp;<label id="lbl72" >&nbsp;${cardData[i].totalHHSID}/${cardData[i].totalHHSIDCompleted} &nbsp;&nbsp;| Total SC PDFs : 122</label>
</div><div>
  <!--<svg class="svg-inline--fa fa-cart-plus fa-w-18" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="cart-plus" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 576 512" data-fa-i2svg="">
  <path fill="currentColor" d="M504.717 320H211.572l6.545 32h268.418c15.401 0 26.816 14.301 23.403 29.319l-5.517 24.276C523.112 414.668 536 433.828 536 456c0 31.202-25.519 56.444-56.824
      55.994-29.823-.429-54.35-24.631-55.155-54.447-.44-16.287 6.085-31.049 16.803-41.548H231.176C241.553 426.165 248 440.326 248 456c0 31.813-26.528 57.431-58.67
      55.938-28.54-1.325-51.751-24.385-53.251-52.917-1.158-22.034 10.436-41.455 28.051-51.586L93.883 64H24C10.745 64 0 53.255 0 40V24C0 10.745
      10.745 0 24 0h102.529c11.401 0 21.228 8.021 23.513 19.19L159.208 64H551.99c15.401 0 26.816 14.301 23.403 29.319l-47.273 208C525.637 312.246 515.923 320 504.717
      320zM408 168h-48v-40c0-8.837-7.163-16-16-16h-16c-8.837 0-16 7.163-16 16v40h-48c-8.837 0-16 7.163-16 16v16c0 8.837 7.163 16 16 16h48v40c0 8.837 7.163 16 16 16h16c8.837 0
      16-7.163 16-16v-40h48c8.837 0 16-7.163 16-16v-16c0-8.837-7.163-16-16-16z">
</path>
</svg>--><i class="fa fa-users"></i>&nbsp;<strong></strong>${cardData[i].totalMembersCompleted}/${cardData[i].totalMembers} &nbsp; &nbsp; | Total ST PDFs : 100 <br>
 <svg class="svg-inline--fa fa-inr fa-w-16" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="inr" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" data-fa-i2svg=""><g>
  <path fill="currentColor" d="M156.5,447.7l-12.6,29.5c-18.7-9.5-35.9-21.2-51.5-34.9l22.7-22.7C127.6,430.5,141.5,440,156.5,447.7z M40.6,272H8.5 c1.4,21.2,5.4,41.7,11.7,61.1L50,321.2C45.1,305.5,41.8,289,40.6,272z M40.6,240c1.4-18.8,5.2-37,
 11.1-54.1l-29.5-12.6 C14.7,194.3,10,216.7,8.5,240H40.6z M64.3,156.5c7.8-14.9,17.2-28.8,28.1-41.5L69.7,92.3c-13.7,15.6-25.5,32.8-34.9,51.5 L64.3,156.5z M397,
 419.6c-13.9,12-29.4,22.3-46.1,30.4l11.9,29.8c20.7-9.9,39.8-22.6,56.9-37.6L397,419.6z M115,92.4 c13.9-12,29.4-22.3,46.1-30.4l-11.9-29.8c-20.7,9.9-39.8,22.6-56.8,
 37.6L115,92.4z M447.7,355.5c-7.8,14.9-17.2,28.8-28.1,41.5 l22.7,22.7c13.7-15.6,25.5-32.9,34.9-51.5L447.7,355.5z M471.4,272c-1.4,18.8-5.2,37-11.1,54.1l29.5,
 12.6 c7.5-21.1,12.2-43.5,13.6-66.8H471.4z M321.2,462c-15.7,5-32.2,8.2-49.2,9.4v32.1c21.2-1.4,41.7-5.4,61.1-11.7L321.2,462z M240,471.4c-18.8-1.4-37-5.2-54.1-11.1l-12.6,
 29.5c21.1,7.5,43.5,12.2,66.8,13.6V471.4z M462,190.8c5,15.7,8.2,32.2,9.4,49.2h32.1 c-1.4-21.2-5.4-41.7-11.7-61.1L462,190.8z M92.4,397c-12-13.9-22.3-29.4-30.4-46.1l-29.8,11.9c9.9,
     20.7,22.6,39.8,37.6,56.9 L92.4,397z M272,40.6c18.8,1.4,36.9,5.2,54.1,11.1l12.6-29.5C317.7,14.7,295.3,10,272,8.5V40.6z M190.8,50 c15.7-5,32.2-8.2,49.2-9.4V8.5c-21.2,1.4-41.7,5.4-61.1,11.7L190.8,50z M442.3,92.3L419.6,
    115c12,13.9,22.3,29.4,30.5,46.1 l29.8-11.9C470,128.5,457.3,109.4,442.3,92.3z M397,92.4l22.7-22.7c-15.6-13.7-32.8-25.5-51.5-34.9l-12.6,29.5 C370.4,72.1,384.4,81.5,397,92.4z">
 </path>
<circle fill="currentColor" cx="256" cy="364" r="28">
<animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="r" values="28;14;28;28;14;28;"></animate>
  <animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="opacity" values="1;0;1;1;0;1;"></animate>
</circle>
<path fill="currentColor" opacity="1" d="M263.7,312h-16c-6.6,0-12-5.4-12-12c0-71,77.4-63.9,77.4-107.8c0-20-17.8-40.2-57.4-40.2c-29.1,0-44.3,9.6-59.2,28.7
 c-3.9,5-11.1,6-16.2,2.4l-13.1-9.2c-5.6-3.9-6.9-11.8-2.6-17.2c21.2-27.2,46.4-44.7,91.2-44.7c52.3,0,97.4,29.8,97.4,80.2 c0,67.6-77.4,63.5-77.4,107.8C275.7,
  306.6,270.3,312,263.7,312z">
 <animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="opacity" values="1;0;0;0;0;1;">
 </animate></path>
<path fill="currentColor" opacity="0" d="M232.5,134.5l7,168c0.3,6.4,5.6,11.5,12,11.5h9c6.4,0,11.7-5.1,12-11.5l7-168c0.3-6.8-5.2-12.5-12-12.5h-23 C237.7,122,232.2,127.7,
 232.5,134.5z">
 <animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="opacity" values="0;0;1;1;0;0;">
 </animate></path></g></svg><!-- <i class="fa fa-inr"></i> -->&nbsp;<strong>Rs.</strong> 0.00 &nbsp;&nbsp; | Other PDFs : 200 </div>   </div>
<div class="card-footer d-flex align-items-center justify-content-between">
<a class="small text-white stretched-link" target="_blank" href="RetailScanningStatus.aspx?Depot=72&amp;DepotName=Kurnool">View Details</a>
<div class="small text-white">
 <svg class="svg-inline--fa fa-angle-right fa-w-8" aria-hidden="true" focusable="false" data-prefix="fas" data-icon="angle-right" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 512" data-fa-i2svg="">
<path fill="currentColor" d="M224.3 273l-136 136c-9.4 9.4-24.6 9.4-33.9 0l-22.6-22.6c-9.4-9.4-9.4-24.6 0-33.9l96.4-96.4-96.4-96.4c-9.4-9.4-9.4-24.6 0-33.9L54.3
 103c9.4-9.4 24.6-9.4 33.9 0l136 136c9.5 9.4 9.5 24.6.1 34z"></path>
 </svg><!-- <i class="fas fa-angle-right"></i> --></div></div></div></div>
            `;
                        $('#cardContainer').append(cardHtml);
                    }

                },
                error: function (response) {
                    var Res = response;
                }
            });

            //var cardData = [
            //    { habitation: "Habitation 1", percentage: "0%" },
            //    { habitation: "Habitation 2", percentage: "0%" },
            //    { habitation: "Habitation 3", percentage: "0%" },
            //    { habitation: "Habitation 4", percentage: "0%" },
            //    { habitation: "Habitation 5", percentage: "0%" },
            //    { habitation: "Habitation 6", percentage: "0%" },
            //    { habitation: "Habitation 7", percentage: "0%" },
            //    { habitation: "Habitation 8", percentage: "0%" },
            //    { habitation: "Habitation 9", percentage: "0%" },
            //    { habitation: "Habitation 10", percentage: "0%" },
            //    { habitation: "Habitation 11", percentage: "0%" },
            //    { habitation: "Habitation 12", percentage: "0%" },
            //    // ... Repeat for all 30 data entries
            //];

            // Loop through the card data and generate cards
//            for (var i = 0; i < cardData.length; i++) {
//                var cardHtml = `
//                <div class="col-xl-2 col-md-6">
//                    <div class="card ${i === cardData.length - 1 ? 'bg-danger' : 'bg-info'} text-white mb-4">
//                        <div class="card-body">
//                            <p style="font-size: 11px;">
                                
//                               <i class="fa fa-map-marker" style="color:white;"></i><span style="color:white;"> &nbsp;${cardData[i].habitation} (${cardData[i].percentage})</span>
                          
// <path fill="white" d="M172.268 501.67C26.97 291.031 0 269.413 0 192 0 85.961 85.961 0 192 0s192 85.961 192 192c0 77.413-26.97 99.031-172.268 309.67-9.535 13.774-29.93 13.773-39.464 0z">
//</path>
//</svg><!-- <i class="fa fa-map-marker"></i> -->&nbsp;</p>
//<div class="datacounts">
//<svg class="svg-inline--fa fa-trophy fa-w-18" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="trophy" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 576 512" data-fa-i2svg="">
//<path fill="currentColor" d="M552 64H448V24c0-13.3-10.7-24-24-24H152c-13.3 0-24 10.7-24 24v40H24C10.7 64 0 74.7 0 88v56c0 35.7 22.5 72.4 61.9 100.7 31.5 22.7 69.8 37.1 110 41.7C203.3 338.5
//  240 360 240 360v72h-48c-35.3 0-64 20.7-64 56v12c0 6.6 5.4 12 12 12h296c6.6 0 12-5.4 12-12v-12c0-35.3-28.7-56-64-56h-48v-72s36.7-21.5 68.1-73.6c40.3-4.6 78.6-19
//    110-41.7 39.3-28.3 61.9-65 61.9-100.7V88c0-13.3-10.7-24-24-24zM99.3 192.8C74.9 175.2 64 155.6 64 144v-16h64.2c1 32.6 5.8 61.2 12.8
//    86.2-15.1-5.2-29.2-12.4-41.7-21.4zM512 144c0 16.1-17.7 36.1-35.3 48.8-12.5 9-26.7 16.2-41.8 21.4 7-25 11.8-53.6 12.8-86.2H512v16z">
//</path>
//</svg><!-- <i class="fa fa-trophy"></i> -->&nbsp;<asp:label id="lbl72" runat="server">0/96</asp:label>
//</div><div>
//  <svg class="svg-inline--fa fa-cart-plus fa-w-18" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="cart-plus" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 576 512" data-fa-i2svg="">
//  <path fill="currentColor" d="M504.717 320H211.572l6.545 32h268.418c15.401 0 26.816 14.301 23.403 29.319l-5.517 24.276C523.112 414.668 536 433.828 536 456c0 31.202-25.519 56.444-56.824
//      55.994-29.823-.429-54.35-24.631-55.155-54.447-.44-16.287 6.085-31.049 16.803-41.548H231.176C241.553 426.165 248 440.326 248 456c0 31.813-26.528 57.431-58.67
//      55.938-28.54-1.325-51.751-24.385-53.251-52.917-1.158-22.034 10.436-41.455 28.051-51.586L93.883 64H24C10.745 64 0 53.255 0 40V24C0 10.745
//      10.745 0 24 0h102.529c11.401 0 21.228 8.021 23.513 19.19L159.208 64H551.99c15.401 0 26.816 14.301 23.403 29.319l-47.273 208C525.637 312.246 515.923 320 504.717
//      320zM408 168h-48v-40c0-8.837-7.163-16-16-16h-16c-8.837 0-16 7.163-16 16v40h-48c-8.837 0-16 7.163-16 16v16c0 8.837 7.163 16 16 16h48v40c0 8.837 7.163 16 16 16h16c8.837 0
//      16-7.163 16-16v-40h48c8.837 0 16-7.163 16-16v-16c0-8.837-7.163-16-16-16z">
//</path>
//</svg><!-- <i class="fa fa-cart-plus"></i> -->&nbsp;<strong>Sales:</strong> 0 <br>
// <svg class="svg-inline--fa fa-inr fa-w-16" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="inr" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" data-fa-i2svg=""><g>
//  <path fill="currentColor" d="M156.5,447.7l-12.6,29.5c-18.7-9.5-35.9-21.2-51.5-34.9l22.7-22.7C127.6,430.5,141.5,440,156.5,447.7z M40.6,272H8.5 c1.4,21.2,5.4,41.7,11.7,61.1L50,321.2C45.1,305.5,41.8,289,40.6,272z M40.6,240c1.4-18.8,5.2-37,
// 11.1-54.1l-29.5-12.6 C14.7,194.3,10,216.7,8.5,240H40.6z M64.3,156.5c7.8-14.9,17.2-28.8,28.1-41.5L69.7,92.3c-13.7,15.6-25.5,32.8-34.9,51.5 L64.3,156.5z M397,
// 419.6c-13.9,12-29.4,22.3-46.1,30.4l11.9,29.8c20.7-9.9,39.8-22.6,56.9-37.6L397,419.6z M115,92.4 c13.9-12,29.4-22.3,46.1-30.4l-11.9-29.8c-20.7,9.9-39.8,22.6-56.8,
// 37.6L115,92.4z M447.7,355.5c-7.8,14.9-17.2,28.8-28.1,41.5 l22.7,22.7c13.7-15.6,25.5-32.9,34.9-51.5L447.7,355.5z M471.4,272c-1.4,18.8-5.2,37-11.1,54.1l29.5,
// 12.6 c7.5-21.1,12.2-43.5,13.6-66.8H471.4z M321.2,462c-15.7,5-32.2,8.2-49.2,9.4v32.1c21.2-1.4,41.7-5.4,61.1-11.7L321.2,462z M240,471.4c-18.8-1.4-37-5.2-54.1-11.1l-12.6,
// 29.5c21.1,7.5,43.5,12.2,66.8,13.6V471.4z M462,190.8c5,15.7,8.2,32.2,9.4,49.2h32.1 c-1.4-21.2-5.4-41.7-11.7-61.1L462,190.8z M92.4,397c-12-13.9-22.3-29.4-30.4-46.1l-29.8,11.9c9.9,
//     20.7,22.6,39.8,37.6,56.9 L92.4,397z M272,40.6c18.8,1.4,36.9,5.2,54.1,11.1l12.6-29.5C317.7,14.7,295.3,10,272,8.5V40.6z M190.8,50 c15.7-5,32.2-8.2,49.2-9.4V8.5c-21.2,1.4-41.7,5.4-61.1,11.7L190.8,50z M442.3,92.3L419.6,
//    115c12,13.9,22.3,29.4,30.5,46.1 l29.8-11.9C470,128.5,457.3,109.4,442.3,92.3z M397,92.4l22.7-22.7c-15.6-13.7-32.8-25.5-51.5-34.9l-12.6,29.5 C370.4,72.1,384.4,81.5,397,92.4z">
// </path>
//<circle fill="currentColor" cx="256" cy="364" r="28">
//<animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="r" values="28;14;28;28;14;28;"></animate>
//  <animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="opacity" values="1;0;1;1;0;1;"></animate>
//</circle>
//<path fill="currentColor" opacity="1" d="M263.7,312h-16c-6.6,0-12-5.4-12-12c0-71,77.4-63.9,77.4-107.8c0-20-17.8-40.2-57.4-40.2c-29.1,0-44.3,9.6-59.2,28.7
// c-3.9,5-11.1,6-16.2,2.4l-13.1-9.2c-5.6-3.9-6.9-11.8-2.6-17.2c21.2-27.2,46.4-44.7,91.2-44.7c52.3,0,97.4,29.8,97.4,80.2 c0,67.6-77.4,63.5-77.4,107.8C275.7,
//  306.6,270.3,312,263.7,312z">
// <animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="opacity" values="1;0;0;0;0;1;">
// </animate></path>
//<path fill="currentColor" opacity="0" d="M232.5,134.5l7,168c0.3,6.4,5.6,11.5,12,11.5h9c6.4,0,11.7-5.1,12-11.5l7-168c0.3-6.8-5.2-12.5-12-12.5h-23 C237.7,122,232.2,127.7,
// 232.5,134.5z">
// <animate attributeType="XML" repeatCount="indefinite" dur="2s" attributeName="opacity" values="0;0;1;1;0;0;">
// </animate></path></g></svg><!-- <i class="fa fa-inr"></i> -->&nbsp;<strong>Rs.</strong> 0.00 </div>   </div>
//<div class="card-footer d-flex align-items-center justify-content-between">
//<a class="small text-white stretched-link" target="_blank" href="RetailScanningStatus.aspx?Depot=72&amp;DepotName=Kurnool">View Details</a>
//<div class="small text-white">
// <svg class="svg-inline--fa fa-angle-right fa-w-8" aria-hidden="true" focusable="false" data-prefix="fas" data-icon="angle-right" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 256 512" data-fa-i2svg="">
//<path fill="currentColor" d="M224.3 273l-136 136c-9.4 9.4-24.6 9.4-33.9 0l-22.6-22.6c-9.4-9.4-9.4-24.6 0-33.9l96.4-96.4-96.4-96.4c-9.4-9.4-9.4-24.6 0-33.9L54.3
// 103c9.4-9.4 24.6-9.4 33.9 0l136 136c9.5 9.4 9.5 24.6.1 34z"></path>
// </svg><!-- <i class="fas fa-angle-right"></i> --></div></div></div></div>
//            `;
//                $('#cardContainer').append(cardHtml);
//            }
        });

    </script>
    <br />
    <br />
    <%--  <svg class="svg-inline--fa fa-map-marker fa-w-12" aria-hidden="true" focusable="false" data-prefix="fa" data-icon="map-marker" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 384 512" data-fa-i2svg=""></svg>*/--%>
</asp:Content>
