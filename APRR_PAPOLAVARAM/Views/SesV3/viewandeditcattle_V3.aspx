<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="viewandeditcattle_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.viewandeditcattle_V3" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <%-- <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>--%>
    <script src="../CustomJS/jquery-3.4.1.js"></script>
    <%--<script src="../CustomJS/OwneSign.js"></script>--%>

    <link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />
    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/css/Datepicker.js"></script>
 
    


    <style>
        /*.ajax__calendar_days*/
        .ajax_calendar_container {
            position: absolute !important;
            display: block;
            position: fixed !important;
        }

        .ajax__calendar.ajax_calendar_container {
            z-index: 100 !important;
            display: none;
            position: fixed !important;
        }

        .ajax__calendar_body {
            height: 200px !important;
        }

        .main-content {
            overflow: visible !important;
        }

        .ajax__calendar_dayname {
            width: 5px !important;
        }


        .ajax__calendar_container {
            width: 100% !important;
        }
        /*all days*/
        .ajax__calendar {
            width: 20% !important;
        }

        .ajax__calendar_body {
            width: 100% !important;
        }

        /*.ajax__calendar_container TABLE {
            width: 100% !important;
        }*/

        .ajax__calendar_days {
            width: 80% !important;
        }
    </style>

    <style>
        .fixed-table-header {
            background: #556ee6 !important;
            display: none;
        }

        .columns .columns-right button {
            padding: 6px 12px !important;
        }

        .table-striped tbody tr.odd,
        .table-striped tbody tr.even {
            background-color: transparent !important;
        }

        .fixed-table-container thead th .th-inner,
        .fixed-table-container tbody td .th-inner {
            padding: 8px;
            line-height: 24px;
            vertical-align: top;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            color: white !important;
            background-color: #50a5f1 !important;
        }


        .dataTable thead tr {
            background: #556ee6 !important;
            color: #fff !important;
        }

        .iheading {
            position: absolute;
            font-weight: bold;
            color: #0f63ad;
        }

        table#ContentPlaceHolder1_rdodate td input,
        table#ContentPlaceHolder1_rdodate td label {
            margin-right: 10px;
        }

        #ContentPlaceHolder1_lbldate {
            float: left;
            padding-right: 10px;
            font-weight: bold;
        }

        table#ContentPlaceHolder1_rdodate {
            float: left;
        }

        .backing input {
            margin-top: 2px;
        }
    </style>

    <style type="text/css">
        .fixed-table-container {
            height: auto !important;
        }

        .fixed-table-footer .dataTable {
            background: #0f63ad !important;
        }

        /*table.dataTable {
            margin-top: 0px !important;
        }*/


        table#table thead tr th:nth-child(2) div {
            /*width: 50px !important;*/
        }

        table#table thead tr th:nth-child(8) div {
            /*width: 200px !important;*/
        }

        table#table thead tr th:nth-child(3) div {
            /*width: 200px !important;*/
        }

        table#table thead tr th:nth-child(4) div {
            /*width: 200px !important;*/
            white-space: break-spaces !important;
        }

        table#table thead tr th:nth-child(5) div {
            /*width: 200px !important;*/
            white-space: break-spaces !important;
        }
    </style>


    <style>
        .aspNetDisabled {
            pointer-events: all;
            opacity: 0.65;
        }

        .modal-dialog {
            max-width: 1000px;
            margin: 1.75rem auto;
            padding-top: 150px;
        }

        body {
            font-size: 14px;
        }

        .form-control {
            margin-bottom: 20px;
        }

        label {
            /*font-weight: 600;
            font-size: 14px;
            width: 100%;
            background-color: lightgray;
            border-radius: 15px;
            padding-left: 10px;*/
            font-weight: bold;
            font-style: italic;
            /*background-color: #efefef;*/
            border-radius: 5px;
            padding-left: 4px;
            padding-right: 10px;
        }

        .card-style1 {
            min-height: 414px;
        }

        .formmainheading1 {
            background: #ff6a00;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        /**/ /* ===== Scrollbar CSS ===== */
        /* Firefox */
        * {
            scrollbar-width: thin;
            scrollbar-color: green;
            scrollbar-color: #d5ac68 #f1db9d;
            /*scrollbar-width: thin;*/
            -ms-overflow-style: none;
        }

            /* Chrome, Edge, and Safari */
            *::-webkit-scrollbar {
                max-width: 100vw;
                overflow-x: scroll;
                position: relative;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }


            *::-webkit-scrollbar-track {
                background: #ffffff;
            }

            *::-webkit-scrollbar-thumb {
                background-color: #808080;
                border-radius: 10px;
                border: 6px solid #ffffff;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }

        .outer-wrapper {
            overflow-x: auto;
        }


        tr#trAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trAG:hover td label {
                color: white !important;
            }

        tr#trNonAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trNonAG:hover td label {
                color: white !important;
            }

        #ContentPlaceHolder1_grdCattle th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        #ContentPlaceHolder1_grdtrees th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        /*#ContentPlaceHolder1_grdCattle td:first-child {
            display: none;
        }

        #ContentPlaceHolder1_grdCattle tr:first-child {
            display: none;
        }*/

        @media(max-width:480px) {
            .tabbed {
                min-width: 0px !important;
            }
        }
    </style>

    <style>
        .gvFooter {
            background-color: #2c587e !important;
            color: white;
        }

        .tabbed.round ul li.app1a,
        .tabbed.round ul li.app1a:before,
        .tabbed.round ul li.app1a:after {
            background: #ed9841 !important;
        }
    </style>
    

      <script>

        function enableGridTextboxes(obj) {

            //debugger;
            var rowdata = obj.parentNode.parentNode;
            if (obj.checked) {
                rowdata.cells[2].firstElementChild.disabled = false;

            }
            else {
                rowdata.cells[2].firstElementChild.disabled = true;
            }
        }







      </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid">
            <div class="card-style1 mt-5">
             
                  
                <div class="row" >
                    <div class="col-md-10"> <h5  class="formmainheading1" >Cattle Data</h5></div>
                    <div class="col-md-2">
                        <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" Style="padding: 5px; width: 98%;margin-bottom:10px;" OnClick="btnback_Click" />
                    </div>
                </div>
                   
                   <div class="row">
                             <div class="col-sm-12" id="divcattlegrid">
                          <%--  <div class="d-flex justify-content-between">
                                <div>
                                    <label>Cattle Data</label>
                                </div>
                                <div>
                                    <i class='fas fa-edit' onclick="return enable('','saveCattle');" style="color: red;"></i>&nbsp; &nbsp;
                                <i id="saveCattle" class='fas fa-save' onclick="return UpdateCattleCount();" style="color: green;"></i>&nbsp; &nbsp;
                                <i style="color: dodgerblue; font-size: x-large" class="fa fa-eye"></i>
                                </div>
                            </div>--%>
                            <div class="row" runat="server" id="divCattle">

                                <asp:GridView ID="grdCattle" runat="server" ShowHeaderWhenEmpty="true" EmptyDataText="No Cattle Data Found" CssClass="table table-bordered " AutoGenerateColumns="false">
                                    <HeaderStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <%-- <HeaderTemplate>
                                                 <asp:CheckBox ID="chkcattleHeader" runat="server" />
                                            </HeaderTemplate>--%>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkcattle" runat="server" onclick="return enableGridTextboxes(this);" />
                                                <asp:HiddenField ID="lblcattleid" runat="server"  value='<%# Eval("CattleID") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cattle" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcattle" runat="server" Text='<%# Eval("CattleName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cattle Count" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtcattlecount" CssClass="gettextinputs" Text='<%# Eval("CattleCount") %>' Enabled="false" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>

                   </div>
                   <div class="row"> 
                    <div class="col-md-4"></div>
                    <div class="col-md-4">
                        
                    </div>
                       <div class="col-md-4">
                           <button type="button"  class="btn btn-primary pull-right"  onclick="return UpdateCattleCount();"  >save Cattle</button>

                       </div>
                </div>
                       <br />
                <br />
                <br />
                       </div>
                   </div>

    <script src="customJS/Ajaxfunctions.js"></script>
    <%--<script src="customJS/viewandeditcattle.js"></script>--%>
    <script>
        //CATTLE
        function UpdateCattleCount() {
            debugger;
            var gridview = document.getElementById('ContentPlaceHolder1_grdCattle'); //GridView1 is the id of ur gridview. grdCattle
            var grdrows = gridview.rows;
            var count = 0;
            for (var i = 1; i < grdrows.length; i++) {
                j = i - 1;
                var chk = document.getElementById('ContentPlaceHolder1_grdCattle_chkcattle_' + j);
                if (chk.checked) {
                    var cattleid = document.getElementById('ContentPlaceHolder1_grdCattle_lblcattleid_' + j).value;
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
            var Result = Ajaxfunctioncall("viewandeditcattle_V3.aspx", "UpdateCattleCount", "dailyobjjson", resultobj);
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

        //TREES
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


    </script>

</asp:Content>
