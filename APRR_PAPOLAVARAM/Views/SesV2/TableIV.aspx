<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TableIV.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.TableIV" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">



    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>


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


        .gvRow td:first-child {
            display: none;
        }

        .gvAltRow td:first-child {
            display: none;
        }

        .gvHeader table thead th:first-child {
            display: none;
        }

        .freezing {
            position: relative;
            top: expression(this.offsetParent.scrollTop);
            z-index: 10;
        }
    </style>


    <style>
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
            background: #074a86;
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
       table   tr th{
         border:1px solid #fff !important;
         padding:5px;
        }
        table tbody tr td {
        border:1px solid grey;
        padding:5px 0px;
       font-size:larger;
        }
            /*table tbody tr td:nth-child(3) {
             text-align:left;
            }
             table tbody tr td:nth-child(2) {
             text-align:center;
            }*/
        tr.gvHeader {
        display:none;}
    </style>
 

 
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="contact-box" style="background: #fff;">



        <div class="container-fluid">
            <div class="card-style1">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Table 4: <i>Total Land Required for 'Housing','Land to Land' & 'Social & Civic Amenities' </i></h5>
                </div>




                <br />

                <div class="row" runat="server" id="divHabitations">

                    <asp:GridView ID="gvreqland" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="gvreqland_RowDataBound"
                        AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                        AlternatingRowStyle-CssClass="gvAltRow">

                        <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>

                                    <thead style="background-color: #074a86 !important; color: white; font-weight: bold;">

                                        <tr>
                                            <th rowspan="2"">S.No</th>
                                            <th rowspan="2">Component</th>
                                            <th colspan="2">Total Area Required (in Acs.)</th>
                                        </tr>
                              
                                    </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%--    Sno	HABITATION_NAME	Caste	PDF_SC	PDF_St	PDF_OTHERPDF	PAF_SC	PAF_St	PAF_OTHERPAF--%>


                                    <tr>
                                        <td>
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
                                        </td>

                                        <td style="text-align: center">
                                            <asp:Label ID="lblsno" runat="server" Text='<%#Eval("Sno")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblhabitationname" runat="server" Text='<%#Eval("HABITATION_NAME")%>'></asp:Label>
                                        </td>
                                        <td style="text-align: right;">
                                            <asp:Label ID="lblpafothers" runat="server" style="padding-right:10px" Text='<%#Eval("PDF_SC")%>'></asp:Label>
                                        </td>
                                    </tr>


                                </ItemTemplate>

                                <FooterTemplate>

                                    <tr style="background-color: #074a86 !important; color: white; font-weight: bold; border: 1px solid #fff !important; padding: 5px;">
                                        <th rowspan="2"></th>
                                        <th rowspan="2" class="text-center">TOTAL
                                        </th>
                                        <%--  <th   rowspan="2"  >
                                              
                                            </th>--%>

                                        <th style="text-align: right">
                                            <asp:Label ID="lbltotalaceres" runat="server"></asp:Label>
                                        </th>
                                        

                                    </tr>

                                </FooterTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                    </asp:GridView>


                </div>
            </div>
        </div>
    </section>


</asp:Content>
