<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="TestNav.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Reports.TestNav" %>




<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="../NewFiles/css/latest-style.css" rel="stylesheet" />
    <link href="../assets/DatePicker.css" rel="stylesheet" />

    <link href="../assets/Plugins/jQuery/jquery-ui.css" rel="stylesheet" />
    <link href="../NewFiles/css/ui-toggle.css" rel="stylesheet" />

    <link href="../assets/DataTables/datatables.min.css" rel="stylesheet" />
    <script src="../assets/DataTables/datatables.min.js"></script>
    <script src="../assets/js/jquery-3.6.0.min.js"></script>

    <style type="text/css">
        .redclr {
            background-color: #c9c9c9 !important;
        }

        #ContentPlaceHolder1_GrdDistReport tfoot {
            background-image: linear-gradient(90deg,rgba(0,63,111,1) 36%,rgba(225,36,84,1)100%) !important;
            color: #fff !important;
        }

        #ContentPlaceHolder1_GrdDistReport tr th:nth-child(1) {
            width: 1200px;
        }

        #ContentPlaceHolder1_GrdMandalReport tfoot {
            background-image: linear-gradient(90deg,rgba(0,63,111,1) 36%,rgba(225,36,84,1)100%) !important;
            color: #fff !important;
        }

        #ContentPlaceHolder1_GrdVillageReport tfoot {
            background-image: linear-gradient(90deg,rgba(0,63,111,1) 36%,rgba(225,36,84,1)100%) !important;
            color: #fff !important;
        }

        .services-two:before {
            background-color: #f4f4f4 !important;
        }

        .sub-common-box {
            padding: 16px 15px 0px !important;
        }

        .inner-pages-common-box {
            padding: 12px 0px 68px !important;
        }

        .excelimage {
            position: absolute;
            right: 284px;
            top: 3px;
            text-align: right;
        }
        /*new button changes*/
        button.dt-button {
            background: transparent !important;
            border: none !important;
            /*padding: 10px !important;*/
            margin: 0px !important;
            line-height: 0px !important;
            height: 32px !important;
        }

            button.dt-button:not(:last-child) {
                border-right: 1px solid #918c8c !important;
            }

        table.dataTable thead tr th {
            text-transform: initial;
        }

        div.dt-buttons {
            margin-left: 160px;
            border: 1px solid #918c8c;
            border-radius: 8px;
            background: transparent;
            /*padding: 0px 15px;*/
            line-height: 10px;
        }

        #tblReportD_wrapper .fa {
            font-size: 18px;
        }

        #tblReportD {
            padding-top: 3px;
            padding-bottom: 7px;
        }

            #tblReportD thead tr th,
            #tblReportD tfoot tr td {
                background-color: transparent !important;
            }



            #tblReportD tfoot tr td {
                text-align: right;
            }


        #tblReportD_wrapper .fa {
            font-size: 18px;
        }

        #tblReportM {
            padding-top: 3px;
            padding-bottom: 7px;
        }

            #tblReportM thead tr th,
            #tblReportM tfoot tr td {
                background-color: transparent !important;
            }

        #ContentPlaceHolder1_GrdBindDist thead tr,
        #ContentPlaceHolder1_GrdBindDist tfoot tr {
            background-image: linear-gradient(90deg,rgba(0,63,111,1) 36%,rgba(225,36,84,1)100%) !important;
            color: #fff !important;
        }

        #ContentPlaceHolder1_GrdMandal thead tr,
        tfoot tr {
            background-image: linear-gradient(90deg,rgba(0,63,111,1) 36%,rgba(225,36,84,1)100%) !important;
            color: #fff !important;
        }



        #tblReportM tfoot tr td {
            text-align: right;
        }

        .paging_simple_numbers {
            background-color: #e0d4d4 !important;
            /*background-color: #003f6f !important;*/
            border-radius: 20px !important;
            padding: 2px !important;
            /* newly added */
            font-size: 13px;
            font-weight: bold;
        }

        .modal-backdrop {
            position: unset !important;
            top: 0;
            left: 0;
            z-index: 1050;
            width: 100vw;
            height: 0;
            /* background-color: #000*/
        }

        #tblReportV {
            padding-top: 3px;
            padding-bottom: 7px;
        }

            #tblReportV thead tr th,
            #tblReportV tfoot tr td {
                background-color: transparent !important;
            }

            #tblReportV thead tr,
            #tblReportV tfoot tr {
                background-image: linear-gradient(90deg,rgba(0,63,111,1) 36%,rgba(225,36,84,1)100%) !important;
                color: #fff !important;
            }

                #tblReportV tfoot tr td {
                    text-align: right;
                }

        .paginate_button.current {
            background-color: #fff !important;
        }

        .paginate_button {
            padding: 8px !important;
            line-height: 10px !important;
        }

        .table-bordered thead tr th,
        .table-bordered tbody tr td {
            border: 1px solid #cfc9c9 !important;
        }
        /*#select2-ContentPlaceHolder1_ddlMandal-container {
            background-color:  #dbd4d4 !important;
        }*/
        .select2-selection__rendered.disabled {
            background-color: #dbd4d4 !important;
        }
        /*new  button changes*/
    </style>
    <style>
        #tblProfile thead tr th:nth-child(1) {
            width: 50px;
            min-width: 50px;
            max-width: 50px;
        }

        #tblProfile thead tr th:nth-child(2) {
            width: 150px;
            min-width: 150px;
            max-width: 150px;
        }

        #tblProfile thead tr th:nth-child(3) {
            width: 120px;
            min-width: 154px;
            max-width: 120px;
        }

        .text-left {
            text-align: left;
        }

        .text-right {
            text-align: right;
        }

        .text-Right {
            text-align: right;
        }

        .pdfHtml5 {
            color: red;
        }

        body {
            background: #fff !important;
        }

        .mb-10 > .row > .col-md-3 .card-body h2 {
            margin-bottom: 10px !important;
        }

        .gvdigital1 {
            margin-bottom: 0px !important;
        }

        .dt-button.buttons-columnVisibility {
            background: #0f63ad !important;
            color: #fff !important;
        }

        .dt-button.active {
            background: #ccc !important;
            color: #111 !important;
        }

        /*table.dataTable tbody tr {
            background-color: white;
        }*/



        button.dt-button {
            color: #111 !important;
            /*background: #fff !important;*/
            /*border: 1px solid #fff !important;*/
            padding: 0.3em !important;
            font-size: 1.5em !important;
            line-height: 0.6em !important;
            margin-right: 6px !important;
            margin-left: 0.123px !important;
            border-color: #ccc !important;
            cursor: pointer !important;
        }

            /*   dt-button buttons columnVisibility {
            color: #111 !important;
            background: #fff !important;
        }*/

            /*div.dt-button-background {
            position: fixed;
        }*/

            button.dt-button i.fa-file-excel {
                color: green;
            }

            button.dt-button i.fa fa-text {
                color: black;
            }


            button.dt-button i.fa-file-pdf-o {
                color: red;
            }

            button.dt-button i.fa-file-text {
                color: blue;
            }

            button.dt-button i.fa-file-refresh-o {
                color: black;
            }

            button.dt-button i.fa-caret-square-o-down {
                color: firebrick;
            }

            button.dt-button i.fa-th {
                color: black;
            }

        /*nagu changes*/
        #btnExcel {
            color: forestgreen;
            position: relative;
            top: 35px;
            z-index: 9999;
            left: 196px;
            padding: 4px 8px;
            border: 1px solid #ccc;
            /*background: #fff;*/
            font-size: 19px;
            line-height: 10px;
            margin-left: 5px;
        }

        /*.table tbody tr {
        }*/

        .dt-button-collection {
            max-height: 250px;
            overflow: auto !important;
            position: absolute !important;
        }

        .dt-buttons {
            position: absolute !important;
        }

        table.dataTable thead th, table.dataTable thead td {
            border-bottom: 1px solid #fff;
        }
    </style>
    <style>
        body {
            background: #fff !important;
        }

        .mb-10 > .row > .col-md-3 .card-body h2 {
            margin-bottom: 10px !important;
        }

        .gvdigital1 {
            margin-bottom: 0px !important;
        }

        .dt-button.buttons-columnVisibility {
            /* background: #0f63ad !important;*/
            color: #fff !important;
        }

        .dt-button.active {
            background: #ccc !important;
            color: #111 !important;
        }

        /*table.dataTable tbody tr {
            background-color: white;
        }*/



        button.dt-button {
            color: #111 !important;
            /*background: #fff !important;*/
            /*border: 1px solid #fff !important;*/
            padding: 0.3em !important;
            font-size: 1.5em !important;
            line-height: 0.6em !important;
            margin-right: 6px !important;
            margin-left: 0.123px !important;
            border-color: #ccc !important;
            cursor: pointer !important;
        }

            /*dt-button buttons columnVisibility {
            color: #111 !important;
            background: #fff !important;
        }*/

            /*div.dt-button-background {
            position: fixed;
        }*/

            button.dt-button i.fa-file-excel-o {
                color: green;
            }

            button.dt-button i.fa fa-text-o {
                color: black;
            }


            button.dt-button i.fa-file-pdf {
                color: red;
            }

            button.dt-button i.fa-file-text-o {
                color: blue;
            }

            button.dt-button i.fa-file-refresh-o {
                color: black;
            }

            button.dt-button i.fa-caret-square-o-down {
                color: firebrick;
            }

            button.dt-button i.fa-th {
                color: black;
            }

        /*nagu changes*/
        #btnExcel {
            color: forestgreen;
            position: relative;
            top: 35px;
            z-index: 9999;
            left: 196px;
            padding: 4px 8px;
            border: 1px solid #ccc;
            /*background: #fff;*/
            font-size: 19px;
            line-height: 10px;
            margin-left: 5px;
        }

        /*.table tbody tr {
        }*/

        .dt-button-collection {
            max-height: 250px;
            overflow: auto !important;
            position: absolute !important;
        }

        .dt-buttons {
            position: absolute !important;
        }

        table.dataTable thead th, table.dataTable thead td {
            border-bottom: 1px solid #fff;
        }
    </style>
    <style>
        /*.services-two {
            padding: 124px 0 0px !important;
        }*/
        .profile-name h4 {
            font-family: inherit !important;
            padding: 9px !important;
        }

        .services-two {
            padding: 50px 0px 0px !important;
        }

        .txt-highlight,
        h5 {
            font-family: inherit !important;
        }

        .mt-3 {
            margin-top: 1.5rem !important;
        }
    </style>
    <style>
        .select2-selection--single {
            border: none !important;
        }

        .select2-selection__clear {
            display: none;
        }

        .select2-selection__rendered {
            display: block !important;
            width: 100% !important;
            padding: 0.375rem 0.75rem !important;
            font-size: 1rem !important;
            line-height: 1.5 !important;
            color: #212529 !important;
            background-clip: padding-box !important;
            -webkit-appearance: none !important;
            border-radius: 0.25rem !important;
            background-color: #f7f7f7 !important;
            border: 1px solid rgb(0 43 92 / 29%) !important;
            transition: border-color .15s ease-in-out,box-shadow .15s ease-in-out !important;
        }
    </style>

    <script src="../Styles/JS/pdfmake.min.js"></script>

    <script src="../assets/Plugins/Bootstrap-table/html2canvas.js"></script>


</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <link href="../NewFiles/select2/css/select2.min.css" rel="stylesheet" />
    <link href="../NewFiles/css/latest-style.css" rel="stylesheet" />
    <link href="../NewFiles/css/ui-toggle.css" rel="stylesheet" />
    <link href="../assets/DatePicker.css" rel="stylesheet" />
    <link href="../NewFiles/css/ui-toggle.css" rel="stylesheet" />
    <script src="../NewFiles/select2/js/select2.min.js"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:HiddenField ID="hdnRoleID" runat="server" />

    <section class="services-two">
        <div class="services-two__bg" style="background-image: url(../assets/images/shapes/services-two-shape-1.png);"></div>
        <div class="inner-pages-common-box">
            <div class="container-fluid">
                <div class="sub-common-box">
                    <!--tabs start here-->
                    <div class="tab-box">
                        <div class="tab-content">
                            <asp:HiddenField ID="hdnFile" runat="server" />
                            <asp:HiddenField ID="hdnExt" runat="server" />
                            <div class="container-fluid tab-pane active" style="padding: 0px;">
                                <div class="profile-box">
                                    <div class="profile-name">
                                        <h4>Nethannaku Cheyutha Bank Details</h4>
                                    </div>
                                    <div class="row">
                                        <asp:UpdatePanel ID="up1" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col-md-8">
                                                        <div class="row innerdivsstyle" style="margin: 0px;">
                                                            <%--<div class="col-xs-12 col-sm-6 col-md-3 mb-3">

                                                                <label class="labelname">Report Type :<span style="color: red;">* </span></label>
                                                                <asp:DropDownList ID="ddlReport" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlReport_SelectedIndexChanged" CssClass="form-control select2">
                                                                    <asp:ListItem Value="D">District Wise</asp:ListItem>
                                                                    <asp:ListItem Value="M">Mandal Wise</asp:ListItem>
                                                                    <asp:ListItem Value="V">Village Wise</asp:ListItem>
                                                                </asp:DropDownList>

                                                            </div>--%>
                                                          <%--  <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                                                                <label class="labelname">District :<span style="color: red;">* </span></label>
                                                                <asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" CssClass="form-control select2">
                                                                </asp:DropDownList>

                                                            </div>
                                                            <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                                                                <label class="labelname">Mandal :<span style="color: red;">* </span></label>
                                                                <asp:DropDownList ID="ddlMandal" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged" CssClass="form-control select2">
                                                                </asp:DropDownList>

                                                            </div>
                                                            <div class="col-xs-12 col-sm-6 col-md-4 mb-3">
                                                                <label class="labelname">Village :<span style="color: red;">* </span></label>
                                                                <asp:DropDownList ID="ddlVillage" runat="server" onchange="HideButtons();" CssClass="form-control select2">
                                                                </asp:DropDownList>

                                                            </div>--%>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">


                                                        <asp:Button ID="btnGetDetails" class="btn btn-primary mt-4" OnClientClick="return validate();" Text="Get Details" runat="server" OnClick="btnGetDetails_Click" />


                                                       <%-- <div id="btnImage1" class="" style="position: relative; margin-right: 150px">
                                                            <asp:ImageButton ID="btnexport" Visible="false" ImageUrl="~/NewFiles/images/ExcelICon2.png" OnClick="btnexport_Click" runat="server" ToolTip="Click Here Download Excel" Width="45px" Height="45px" Style="position: absolute; bottom: 0; right: 0;" />
                                                        </div>--%>

                                                        <%--<div id="btnImage2" class="" style="position: relative;">
                                                            <asp:ImageButton ID="btnpdfexport" Visible="false" ImageUrl="~/NewFiles/images/ExcelIcon3.png" runat="server" Width="45px" Height="45px" OnClick="btnpdfexport_Click" Style="position: absolute; bottom: 0; right: 0;" />
                                                        </div>--%>
                                                        <%--</div>
                                                    <div class="col-md-2">--%>

                                                        <div id="btnImage2" class="" style="position: relative; margin-right: 220px">
                                                            <asp:ImageButton ID="btnpdfexport" Visible="false" ImageUrl="~/NewFiles/images/pdf.png" runat="server" ToolTip="Click Here Download PDF" Width="45px" Height="45px" OnClick="btnpdfexport_Click" Style="position: absolute; bottom: 0; right: 0;" />
                                                        </div>

                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnGetDetails" />
                                               <%-- <asp:PostBackTrigger ControlID="btnexport" />--%>
                                                <asp:PostBackTrigger ControlID="btnpdfexport" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <br />

                                    <div class="" id="divDistR" runat="server">
                                        <div class="row" id="div1" runat="server">
                                            <div class="table-responsive">
                                                <asp:GridView runat="server" ID="GrdDistReport" AutoGenerateColumns="false" class="table table-bordered table-hover tbldatatable  text-center" EmptyDataText="No Records Found">


                                                    <Columns>
                                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="District Name" HeaderStyle-Width="280px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbldistname" runat="server" Text='<%# Eval("District_Name") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="District ID" Visible="false" HeaderStyle-Width="280px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbldistID" runat="server" Text='<%# Eval("District_Id") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Mandal Name" HeaderStyle-Width="280px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblMandal_Name" runat="server" Text='<%# Eval("Mandal_Name") %>'></asp:Label>
                                                            </ItemTemplate>

                                                            <FooterStyle HorizontalAlign="center" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Mandal ID" Visible="false" HeaderStyle-Width="280px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblMandalId" runat="server" Text='<%# Eval("Mandal_Id") %>'></asp:Label>
                                                            </ItemTemplate>

                                                            <FooterStyle HorizontalAlign="center" />
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Village Name" HeaderStyle-Width="300px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVillage_Name" runat="server" Text='<%# Eval("Village_Name") %>' Width="150px"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Village ID" Visible="false" HeaderStyle-Width="300px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVillageID" runat="server" Text='<%# Eval("Village_Id") %>' Width="150px"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Weaver ID" HeaderStyle-Width="220px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDeptWeaverId" runat="server" Text='<%# Eval("DeptWeaverId") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Name of The Weaver" HeaderStyle-Width="250px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNameofTheWeaver" runat="server" Text='<%# Eval("NameofTheWeaver") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Aadhaar Number" HeaderStyle-Width="200px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblAadharNo" runat="server" Text='<%# Eval("AadharNo") %>'></asp:Label>
                                                            </ItemTemplate>

                                                            <FooterStyle HorizontalAlign="center" />
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Loom Number" HeaderStyle-Width="250px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblGEO_TaggedLoomNo" runat="server" Text='<%# Eval("GEO_TaggedLoomNo") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Bank Name" HeaderStyle-Width="650px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBankName" runat="server" Text='<%# Eval("Cheyutha_Account_BankName") %>' Width="200px"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Branch Name" HeaderStyle-Width="250px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBranchName" runat="server" Text='<%# Eval("Cheyutha_Account_BranchName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="IFSC Code" HeaderStyle-Width="180px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblIFSCCode" runat="server" Text='<%# Eval("Cheyutha_Account_IFSCCode") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="RD1 Account No." HeaderStyle-Width="180px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRD1_ACNo" runat="server" Text='<%# Eval("Cheyutha_Account_RD1_ACNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="RD2 Account No." Visible="false" HeaderStyle-Width="200px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRD2_ACNo" runat="server" Text='<%# Eval("Cheyutha_Account_RD2_ACNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Amount Fixed under RD1" HeaderStyle-Width="200px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="lblAmtfixedRd1" runat="server" Text='<%# Eval("Amount_Fixed_Under_RD1") %>' onkeypress="return onlyNumbers();" AutoComplete="off" CssClass="form-control NameClass"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Deposited Amount per Month" HeaderStyle-Width="180px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtDeposited" runat="server" AutoComplete="off" onkeypress="return onlyNumbers();" CssClass="form-control NameClass"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Deposited Date" HeaderStyle-Width="180px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="left" runat="server">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtDepositedDate" runat="server" DateFormatString="{dd/MM/yyyy}" onkeypress="return false" onkeydown="return false"  CssClass="form-control NameClass" AutoComplete="off"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Action " HeaderStyle-Width="180px" HeaderStyle-HorizontalAlign="Center" runat="server">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnksub" runat="server" Text="Submit" OnClick="lnksub_Click" CssClass="btn btn-primary"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>

                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!--row end-->
                            </div>
                        </div>
                    </div>


                    <!--row end-->
                </div>
                <!--profile-box end-->
            </div>
        </div>
    </section>



    <!--Weaver end-->



    <script type="text/javascript">
        $(document).ready(function () {


            $('.main-header-two__bottom').hide();
            //$('.services-two').css("padding", "50px 0px 0px !important");
            $('.services-two').css({ 'padding': '50px 0px 0px !important' });
            $('.stricky-header').css({ 'display': 'none' });
            $("#ContentPlaceHolder1_ddlReport").select2({
                placeholder: "Select",
                dropdownAutoWidth: true,
                allowClear: true,

            });



            $("#ContentPlaceHolder1_ddlDistrict").select2({
                placeholder: "Select",
                dropdownAutoWidth: true,
                allowClear: true,

            });
            $("#ContentPlaceHolder1_ddlMandal").select2({
                placeholder: "Select",
                dropdownAutoWidth: true,
                allowClear: true,

            });
            $("#ContentPlaceHolder1_ddlVillage").select2({
                placeholder: "Select",
                dropdownAutoWidth: true,
                allowClear: true,

            });


            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $(".select2").select2({ dropdownAutoWidth: true, placeholder: "Select" });

                    }
                });
            };


        });


    </script>
    <script type="text/javascript">
        function validate() {
            var District = $("#ContentPlaceHolder1_ddlDistrict").val();
            if (District == null || District == undefined || District == "" || District == 0 || District == "0") {
                Message('Error', 'Please Select District.', 'error');
                $("#ContentPlaceHolder1_ddlDistrict").focus();
                return false;
            }

            var Mandal = $("#ContentPlaceHolder1_ddlMandal").val();
            if (Mandal == null || Mandal == undefined || Mandal == "" || Mandal == 0 || Mandal == "0" || Mandal == "00") {
                Message('Error', 'Please Select Mandal.', 'error');
                $("#ContentPlaceHolder1_ddlMandal").focus();
                return false;
            }
        }
        function HideButtons() {
            $("#ContentPlaceHolder1_btnpdfexport").hide();
            $("#ContentPlaceHolder1_btnexport").hide();
        }

    </script>
    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_pageLoaded(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $(document).ready(function () {
                debugger;
                $('input[id*=ContentPlaceHolder1_GrdDistReport_txtDepositedDate]').datepicker({
                    dateFormat: 'dd/mm/yy'
                });

            });
        }

        function onlyNumbers(evt) {
            var e = event || evt;
            var charcode = e.which || e.keyCode;
            if (charcode > 31 && (charcode < 48 || charcode > 57))
                return false;
            return true;
        }
    </script>

</asp:Content>

