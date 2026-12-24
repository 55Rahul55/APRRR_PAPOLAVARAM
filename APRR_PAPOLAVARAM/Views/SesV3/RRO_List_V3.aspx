<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="RRO_List_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.RRO_List_V3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .outerCon {
            overflow: hidden;
        }

            .outerCon iframe {
                width: inherit;
                height: inherit;
                overflow-x: hidden;
                overflow-y: scroll;
            }

                .outerCon iframe::-webkit-scrollbar {
                    display: none;
                }

        .icon {
            display: none;
        }
        /*.aspNetDisabled {
            background: #a4c1ed !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #a4c1ed !important;
        }*/

        /*#ContentPlaceHolder1_hlDocumentView {
            color: blue !important;
        }*/

        .aspNetDisabled {
            /*background: transparent !important;*/
            cursor: none !important;
            pointer-events: none !important;
            /*border: 1px solid #829bb1 !important;*/
        }

        #ContentPlaceHolder1_grdReqReport tr td {
            cursor: not-allowed;
        }

            #ContentPlaceHolder1_grdReqReport tr td input {
                height: 15px;
                width: 15px;
            }

        #ContentPlaceHolder1_grdreqreportPAF tr td {
            cursor: not-allowed;
        }

            #ContentPlaceHolder1_grdreqreportPAF tr td input {
                height: 15px;
                width: 15px;
            }

        #ContentPlaceHolder1_txtremarks {
            height: 355px;
            box-shadow: 0px 0px 10px #918c8c;
        }

        #ContentPlaceHolder1_txtremarks2 {
            background: #cbffe7 !important;
        }

        #ContentPlaceHolder1_txtremarks1 {
            background: #cbffe7 !important;
        }

        #ContentPlaceHolder1_pnlform {
            width: 100% !important;
        }

        .registrationform {
            margin-top: 10px !important;
            padding: 20px;
        }

        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/
        tbody tr:nth-child(even) {
            background: #f1f1f1 !important;
        }

        .table th {
            background: #245076;
            color: #fff;
            text-align: center;
            font-size: 12px;
        }

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }

        #ContentPlaceHolder1_rblfamilytype tbody {
            display: flex;
            margin-top: 10px;
        }

            #ContentPlaceHolder1_rblfamilytype tbody tr {
                margin-left: 10px;
            }

                #ContentPlaceHolder1_rblfamilytype tbody tr:nth-child(2) {
                    background: none !important;
                }

        #ContentPlaceHolder1_grdreqreportPAF tbody tr td:nth-child(3) a,
        #ContentPlaceHolder1_grdReqReport tbody tr td:nth-child(3) a {
            text-decoration: underline !important;
        }
    </style>
    <style>
        .modal-backdrop {
            position: unset !important;
            top: 0;
            left: 0;
            z-index: 1050;
            width: 100vw;
            height: 100vh;
            background-color: #000;
        }




        .modal-dialog {
            top: 30px;
            right: 375px;
            width: 1245px;
        }

        .modal-body {
            overflow: auto !important;
            height: 500px !important;
            width: 1240px !important;
        }
        /*.modal-header{
            width:228%;
        }*/
        .FixedHeader {
            position: absolute;
        }

        .modal-content {
            width: 1245px !important;
        }

        .modal-footer {
            padding: 2px 6px !important;
        }

        .modal-title {
            font-weight: 700 !important;
            color: #000 !important;
            font-family: inherit !important;
            margin-left: 42%;
            text-align: center !important;
        }


        @media only screen and (max-width:600px) {
            .modal-title {
                margin-left: 15% !important;
                font-size: 16px;
            }

            .modal-dialog {
                top: 178px !important;
            }
        }
    </style>
    <%--  <script type="text/javascript">
        debugger;
        function checkAll(objRef) {
            debugger;
            var GridView = objRef.parentNode.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode.parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked
                        //check all checkboxes
                        //and highlight all rows
                        //row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        //and change rowcolor back to original
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            //row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            //row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }



        function Check_Click(objRef) {
            debugger;
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                //row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    //row.style.backgroundColor = "#C2D69B";
                }
                else {
                    //row.style.backgroundColor = "white";
                }
            }
            //Get the reference of GridView
            var GridView = row.parentNode;
            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];
                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;
        }
    </script>--%>


    <%--mounitha--%>
    <script type="text/javascript">
        debugger;
        function checkAll(objRef) {
            debugger;
            var GridView = objRef.parentNode.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode.parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked
                        //check all checkboxes
                        //and highlight all rows
                        //row.style.backgroundColor = "aqua";
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked
                        //uncheck all checkboxes
                        //and change rowcolor back to original
                        if (row.rowIndex % 2 == 0) {
                            //Alternating Row Color
                            //row.style.backgroundColor = "#C2D69B";
                        }
                        else {
                            //row.style.backgroundColor = "white";
                        }
                        inputList[i].checked = false;
                    }
                }
            }
        }


        $("[id*=ContentPlaceHolder1_checkAllPAf]").live("click", function () {
            var chkHeader = $(this);
            var grid = $(this).closest("table");
            $("input[type=checkbox]", grid).each(function () {
                if (chkHeader.is(":checked")) {
                    $(this).attr("checked", "checked");
                    $("td", $(this).closest("tr")).addClass("selected");
                } else {
                    $(this).removeAttr("checked");
                    $("td", $(this).closest("tr")).removeClass("selected");
                }
            });
        });
        function Check_Click(objRef) {
            debugger;
            //Get the Row based on checkbox
            var row = objRef.parentNode.parentNode.parentNode;
            if (objRef.checked) {
                //If checked change color to Aqua
                //row.style.backgroundColor = "aqua";
            }
            else {
                //If not checked change back to original color
                if (row.rowIndex % 2 == 0) {
                    //Alternating Row Color
                    //row.style.backgroundColor = "#C2D69B";
                }
                else {
                    //row.style.backgroundColor = "white";
                }
            }
            //Get the reference of GridView
            var GridView = row.parentNode;
            //Get all input elements in Gridview
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                //The First element is the Header Checkbox
                var headerCheckBox = inputList[0];
                //Based on all or none checkboxes
                //are checked check/uncheck Header Checkbox
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;
        }
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container">
            <div class="card-style1" style="padding: 0px !important;">
                <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlgrid" runat="server">

                            <div>
                                <asp:HiddenField ID="hdnhabitationid" runat="server" />
                                <asp:HiddenField ID="hdnhabitationname" runat="server" />
                                <div class="row" style="margin: 0px;">
                                    &nbsp;<asp:GridView ID="grdstatus" runat="server" CssClass="table table-bordered " AutoGenerateColumns="false" OnRowCommand="grdstatus_RowCommand">
                                        <HeaderStyle />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Total Requests" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnktotal" runat="server" CommandName="Total" Text='<%# Eval("Total_Requests") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Not Viewed" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkNotViewed" runat="server" CommandName="NotViewed" Text='<%# Eval("Not_Viewed") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Opened" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkopened" runat="server" CommandName="Opened" Text='<%# Eval("Opened") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Forwarded to JC" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkForwardedTOJC" runat="server" CommandName="ForwardedtoJC" Text='<%# Eval("Forwarded_TO_JC") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Returned from JC" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkretfromJC" runat="server" CommandName="ReturnedfromJC" Text='<%# Eval("Returned_from_JC") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Approved" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkApproved" runat="server" CommandName="Approved" Text='<%# Eval("Approved_at_Collector") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Forwarded to LAO" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkLAO" runat="server" CommandName="LAO" Text='<%# Eval("Forwarded_TO_LAO") %>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                </div>

                                <div class="row" runat="server" id="divdashboard" visible="false" style="margin: 0px;">
                                    <div class="row">
                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">
                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">

                                                            <img src="../../assets/images/dashboardimg1.jpg" style="border-radius: 50%; border: 2px solid #fff">
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">No.of Individuals</p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblnoofaffectives" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox dashboardbox2 dashboardborder2">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">


                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">
                                                                Rejected by MRO 
                                                            </p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblmrorejected" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">
                                                            <img src="../../assets/images/dashboardimg2.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right">
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox dashboardborder3">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">
                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">
                                                            <img src="../../assets/images/dashboardimg3.jpg" style="border-radius: 50%; border: 2px solid #fff">
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">Approved [Fwd to MRO]</p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblpsapproved" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-xs-12 col-sm-3">
                                            <div class="dashboardbox dashboardbox2 dashboardborder4">
                                                <div class="innerbox">
                                                    <div class="row" style="margin: 0px">


                                                        <div class="col-xs-6 col-sm-6" style="padding: 5px">
                                                            <p class="dashboardname">Rejected [Rejected by R&R]</p>
                                                            <p class="dashboardvalue">
                                                                <asp:Label ID="lblrejectedbyps" runat="server"></asp:Label>
                                                            </p>
                                                        </div>

                                                        <div class="col-xs-6 col-sm-6" style="padding: 3px">
                                                            <img src="../../assets/images/dashboardimg4.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right">
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>



                                    </div>
                                </div>

                            </div>


                            <div class="row">
                                <div class="col-sm-4">
                                    <h5 class="formmainheading">PDF / PAF Head Details</h5>
                                </div>
                                <div class="col-sm-4 d-flex" style="visibility: hidden;">
                                    <h5 class="formmainheading" style="text-align: center">
                                        <label>Choose Family Type <span style="color: red">*</span>:</label>

                                    </h5>

                                    &nbsp;&nbsp;
                                 <asp:RadioButtonList runat="server" ID="rblfamilytype" AutoPostBack="true" OnSelectedIndexChanged="rblfamilytype_SelectedIndexChanged">
                                     <asp:ListItem Value="0" Text="paf" Selected="True" style="font-weight: bold">PAF</asp:ListItem>
                                     <asp:ListItem Value="1" Text="pdf" style="font-weight: bold">PDF</asp:ListItem>
                                 </asp:RadioButtonList>
                                    <%-- <asp:RadioButton runat="server" ID="rbpaf" Text="PAF" Font-Bold="true" GroupName="Familytype" />
                                    &nbsp;
                                <asp:RadioButton runat="server" ID="rbpdf" Text="PDF" Font-Bold="true" GroupName="Familytype" />--%>
                                </div>
                                <div class="col-sm-4">
                                    <label style="color: red">The Data which was presented in the Red colour is not Approved By RRO</label>
                                    <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" Style="height: 40px" OnClick="btnback_Click" />
                                </div>

                            </div>
                            <br />
                            <div runat="server" id="divPDF" class="container" style="min-height: 350px !important;">

                                <div class="row" style="margin: 0px;">
                                    <asp:HiddenField ID="hfuserid" runat="server" />
                                    <asp:HiddenField ID="hfcreatedby" runat="server" />
                                    <asp:HiddenField ID="hfname" runat="server" />
                                    <asp:HiddenField ID="hfdesignation" runat="server" />
                                    <asp:HiddenField ID="hfrole" runat="server" />

                                    <div>
                                        <asp:GridView ID="grdReqReport" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered"
                                            HorizontalAlign="Center" OnPreRender="grdReqReport_PreRender" Font-Bold="True" OnRowCommand="grdReqReport_RowCommand"
                                            OnRowDataBound="grdReqReport_RowDataBound">

                                            <Columns>

                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHHSID" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <%--<asp:LinkButton ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' CommandArgument='<%# Eval("PDFID") %>'
                                                            CommandName="PdfView" Font-Underline="true"></asp:LinkButton>--%>
                                                        <asp:Label ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PDF Head Name" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNAME" runat="server" Text='<%# Eval("NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="No.of Members in PDF" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMembers" runat="server" Text='<%# Eval("Members") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGENDER" runat="server" Text='<%# Eval("GENDER") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Age" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAge" runat="server" Text='<%# Eval("Age") %>' />
                                                        Yrs
                                                <asp:HiddenField ID="hdnrowid" Value='<%# Eval("ROWID") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Residing in same location since" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblResidingSince" runat="server" Text='<%# Eval("ResidingSince") %>' />

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmrostatus" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrrostatus" runat="server" Text='<%# Eval("RRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rro Remarks" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemarks" runat="server" Text='<%# Eval("RRO_Remarks") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Rro ConfirmDate" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate" runat="server" Text='<%# Eval("RRO_Conformation_Date") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" Visible="false">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="checkAll" AutoPostBack="true" runat="server" onclick="checkAll(this);" OnCheckedChanged="checkAll_CheckedChanged" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chkselect" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRROFlag" runat="server" Text='<%# Eval("RROFlag") %>' />

                                                    </ItemTemplate>
                                                    <%--  <ItemStyle HorizontalAlign="Right"></ItemStyle>--%>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkpdfpaf" runat="server" CommandArgument='<%# Eval("HHSID") %>'
                                                            CommandName="pdfpafupdate" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>

                                    <div class="row" style="display: none;">
                                        <div class="col-sm-8">
                                            <asp:Label runat="server" ID="lblremarks" Text="Remarks" Font-Bold="true"></asp:Label>
                                            &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server" ID="lbldatetime" Font-Bold="true"></asp:Label>

                                            <br />
                                            <asp:TextBox runat="server" ID="txtremarks1" CssClass="form-control" AutoComplete="off"></asp:TextBox>

                                        </div>
                                        <div class="col-sm-3" runat="server" id="divapprove_frwd" visible="false">
                                            <div style="text-align: right;">
                                                <br />
                                                <asp:Button runat="server" ID="btnapprove1" Text="Approve" OnClientClick="return valid()" OnClick="btnapprove1_Click" CssClass="btn btn-success pull-Center"
                                                    Font-Bold="true" />
                                                &nbsp;&nbsp;&nbsp;&nbsp;
                                                 <asp:Button runat="server" ID="btnrejectPDF" Text="Reject" CssClass="btn btn-danger pull-Center" OnClientClick="return valid()" OnClick="btnrejectPDF_Click"
                                                     Font-Bold="true" />
                                            </div>
                                        </div>
                                        <%-- <div class="col-sm-1" runat="server" id="divreject">
                                                <div style="text-align: right;"> 
                                                    <br />
                                                    <asp:Button runat="server" ID="btnreject1" Text="Reject"  CssClass="btn btn-danger pull-Center" OnClick="btnreject1_Click"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>--%>
                                    </div>

                                </div>

                            </div>
                            <div runat="server" id="divPAF" class="container">

                                <div class="row" style="margin: 0px;">
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                    <asp:HiddenField ID="HiddenField2" runat="server" />
                                    <asp:HiddenField ID="HiddenField3" runat="server" />
                                    <asp:HiddenField ID="HiddenField4" runat="server" />
                                    <asp:HiddenField ID="HiddenField5" runat="server" />
                                    <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                        <asp:GridView ID="grdreqreportPAF" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered"
                                            HorizontalAlign="Center" OnPreRender="grdreqreportPAF_PreRender" Font-Bold="True" OnRowCommand="grdreqreportPAF_RowCommand"
                                            OnRowDataBound="grdreqreportPAF_RowDataBound">

                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber1" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHHSID1" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lblPDFID1" runat="server" Text='<%# Eval("PDFID") %>' CommandArgument='<%# Eval("PDFID") %>'
                                                            CommandName="PafView" Font-Underline="true"></asp:LinkButton>
                                                        <%-- <asp:Label ID="lblPDFID1" runat="server" Text='<%# Eval("PDFID") %>' />--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="PAF Head Name" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNAME1" runat="server" Text='<%# Eval("NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No.Of Members in PAF" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMembers1" runat="server" Text='<%# Eval("Members") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGENDER1" runat="server" Text='<%# Eval("GENDER") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Age" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAge1" runat="server" Text='<%# Eval("Age") %>' />
                                                        Yrs
                                                <asp:HiddenField ID="hdnrowid1" Value='<%# Eval("ROWID") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Residing in same location since" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblResidingSince1" runat="server" Text='<%# Eval("ResidingSince") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmrostatus1" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrrostatus1" runat="server" Text='<%# Eval("RRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro Remarks" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemarks1" runat="server" Text='<%# Eval("RRO_Remarks") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro ConfirmDate" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate1" runat="server" Text='<%# Eval("RRO_Conformation_Date") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="checkAllPAf" AutoPostBack="true" runat="server" onclick="checkAll(this);" OnCheckedChanged="checkAllPAf_CheckedChanged" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chkselectPAF" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- Enabled='<%#  Eval("RRO_Status").ToString().Equals("NULL") %>'--%>
                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkpdfpaf" runat="server" CommandArgument='<%# Eval("HHSID") %>'
                                                            CommandName="pdfpafupdate1" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                            </Columns>
                                        </asp:GridView>
                                        <div class="row">
                                            <div class="col-sm-8">
                                                <asp:Label runat="server" ID="lblremarks2" Text="Remarks" Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server" ID="Label2" Font-Bold="true"></asp:Label>

                                                <br />
                                                <asp:TextBox runat="server" ID="txtremarks2" CssClass="form-control" AutoComplete="off"></asp:TextBox>

                                            </div>
                                            <div class="col-sm-3" runat="server" id="div1">
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnapprove2" Text="Approve" OnClientClick="return validPaf()" OnClick="btnapprove2_Click" CssClass="btn btn-success pull-Center"
                                                        Font-Bold="true" />

                                                    &nbsp;&nbsp;&nbsp;&nbsp;

                                                    <asp:Button runat="server" ID="btnreject1" Text="Reject" CssClass="btn btn-danger pull-Center" OnClientClick="return validPaf()" OnClick="btnreject1_Click"
                                                        Font-Bold="true" />
                                                </div>
                                                <div class="col-sm-1" runat="server">
                                                    <div style="text-align: right;">
                                                    </div>
                                                </div>
                                            </div>
                                            <%-- <div class="col-sm-1" runat="server" id="divreject">
                                                <div style="text-align: right;"> 
                                                    <br />
                                                    <asp:Button runat="server" ID="btnreject1" Text="Reject"  CssClass="btn btn-danger pull-Center" OnClick="btnreject1_Click"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>--%>
                                        </div>
                                    </div>


                                </div>

                            </div>

                            <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
                            <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
                        </asp:Panel>
                        <div>
                            <asp:Panel ID="pnlform" runat="server" Visible="false">
                                <div>
                                    <div class="registrationform">
                                        <div class="row">
                                            <div class="col-md-7">
                                                <div class="forms1" style="border: 2px solid #2c587e; border-radius: 5px; height: 100%">
                                                    <%--<h1>Requiring Body Registration Details</h1>--%>
                                                    <h6 class="text-center formmainheading" style="margin: 0px;">Project Details</h6>

                                                    <div class="row nomar">
                                                        <div class="col-md-3 f1bg">
                                                            <label class="formlabel">Name of the Project:</label>
                                                        </div>
                                                        <div class="col-md-3 f2bg">
                                                            <asp:Label ID="lblprojectName" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-md-3 f1bg">
                                                            <label class="formlabel">Name of the Agency/Department:</label>
                                                        </div>
                                                        <div class="col-md-3 f2bg">
                                                            <asp:Label ID="lblAgentname" runat="server" MaxLength="75"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row nomar">
                                                        <div class="col-md-3 f1bg">
                                                            <label class="formlabel">Name of the Department:</label>
                                                        </div>
                                                        <div class="col-md-3 f2bg">
                                                            <asp:Label ID="lbldepttype" runat="server">
                                                            </asp:Label>
                                                        </div>
                                                        <div class="col-md-3 f1bg">
                                                            <label class="formlabel">Department Category:</label>
                                                        </div>
                                                        <div class="col-md-3 f2bg">
                                                            <asp:Label ID="lbldeptcatg" runat="server">
                                                            </asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row nomar">
                                                        <div class="col-md-3 f1bg">
                                                            <label class="formlabel">Estimated Cost Of Project:</label>
                                                        </div>
                                                        <div class="col-md-3 f2bg">
                                                            <asp:Label ID="lblcost" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-md-3 f1bg">
                                                            <label class="formlabel">Submitted Date:</label>
                                                        </div>
                                                        <div class="col-md-3 f2bg">
                                                            <asp:Label ID="lbldate" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <br />
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-4"></div>
                                                        <div class="col-md-3">
                                                            <h6>Combined Sketch</h6>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <h6>DPR</h6>
                                                        </div>

                                                    </div>
                                                    <div class="row" style="margin-bottom: 10px;">
                                                        <div class="col-md-4">
                                                            <h6 style="text-align: right;">Agriculture 1(A)</h6>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:HyperLink ID="hlagricombined" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:HyperLink ID="hlagridpr" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-4">
                                                            <h6 style="text-align: right;">Non Agriculture 1(B)</h6>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:HyperLink ID="hlnonagricombined" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:HyperLink ID="hlnonagridpr" Target="_blank" runat="server" CssClass="btn btn-primary hl" Visible="false">View / Download</asp:HyperLink>
                                                        </div>
                                                    </div>
                                                    <br />
                                                    <div class="row">
                                                        <div class="col-md-4"></div>
                                                        <div class="col-md-3">
                                                            <asp:HyperLink ID="hySIAExempted" Target="_blank" runat="server" CssClass="btn btn-primary hl" NavigateUrl="~/Views/LtrSIAExemption.aspx" Visible="false">SIA Exempted</asp:HyperLink>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:HyperLink ID="hySIANonExempted" Target="_blank" runat="server" CssClass="btn btn-primary hl" NavigateUrl="~/Views/LtrSIANonExemption.aspx" Visible="false">SIA Non Exempted</asp:HyperLink>
                                                        </div>
                                                    </div>


                                                    <%--<h6 class="text-left formmainheading" style="margin: 0px;">Project Address & Contact Details</h6>--%>
                                                    <br />
                                                    <br />
                                                    <div class="row" style="margin: 0px;">

                                                        <div class="col-xs-12 col-sm-6">
                                                        </div>

                                                        <div class="col-xs-12 col-sm-6">
                                                        </div>

                                                        <div class="col-xs-12 ">
                                                            <h6 class="text-center" style="margin: 20px 0px; background: #e1e1e1;">Requisition Report : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:HyperLink ID="hlDocumentView" Target="_blank" runat="server" CssClass="btn btn-primary hl">View / Download</asp:HyperLink>
                                                            </h6>
                                                            <%-- <label class="formlabel">View/Download  :</label>
                                            <input id="btnview" type="button" value="Click Here" onclick="openModal();" />--%>
                                                            <%-- <asp:LinkButton ID="lnkview" runat="server" Text="Click Here"></asp:LinkButton>--%>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-5">

                                                <div class="forms1" style="border: 2px solid #2c587e; border-radius: 3px; padding: 10px; height: 100%">
                                                    <asp:LinkButton ID="lnkaddnotes" runat="server" CssClass="btn-bdr btn text-primary fw-bold m-r10" OnClick="lnkaddnotes_Click">Add Notes <i class="fa fa-plus-circle"></i></asp:LinkButton>

                                                    <asp:LinkButton ID="lnkviewpdf" runat="server" CssClass="btn-bdr btn text-success fw-bold" OnClick="lnkviewpdf_Click">View Notes <i class="fa fa-book"></i></asp:LinkButton>
                                                    <%--<h1>Requiring Body Registration Details</h1>--%>
                                                    <%--  <a href="#" class="btn-bdr btn text-primary fw-bold m-r10">Add Notes <i class="fa fa-plus-circle"></i></a>
                                        <a href="#" class="btn-bdr btn text-success fw-bold">View Notes <i class="fa fa-book"></i></a>--%>


                                                    <div class="col-xs-12 col-sm-12 outerCon" style="margin-top: 5px; height: 444px">

                                                        <%--<label class="formlabel">Remarks <span style="color: red">*</span> :</label>--%>
                                                        <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control"
                                                            AutoComplete="off" TextMode="MultiLine" MaxLength="550"></asp:TextBox>

                                                        <iframe id="ipdf" runat="server" scrolling="no" width="100%" height="100%" class="" style="overflow: hidden" seamless="seamless"></iframe>

                                                    </div>

                                                    <div class="row">


                                                        <%--<div class="col-md-10">
                                               <div class="float-end" style="margin-bottom: 10px;width: 34%;">
                                                <label class="formlabel" style="float: left !important; line-height: 33px; margin-right: 10px;">Forward to <span style="color: red">*</span> : </label>
                                               <asp:DropDownList ID="ddlforwardto" runat="server" CssClass="form-control">
                                                   <asp:ListItem Value="00">Select</asp:ListItem>
                                                   <asp:ListItem Value="1">JC</asp:ListItem>
                                                   <asp:ListItem Value="2">Spl.Collector</asp:ListItem>
                                                       <asp:ListItem Value="3">DRO</asp:ListItem>
                                               </asp:DropDownList>
                                                   </div>
                                           </div>--%>
                                                        <asp:HiddenField ID="hdnstatus" runat="server" />
                                                        <div class="col-md-12">
                                                            <div class="float-end" style="margin-bottom: 10px;">
                                                                <input id="btnforward" type="button" class="btn btn-success" value="Sign & Forward to JC" style="display: none" />

                                                                <input id="btnclarify" type="button" class="btn btn-success" value="Approve" style="display: none" />
                                                            </div>
                                                        </div>
                                                        <br />
                                                        <asp:Button ID="btnaccept" runat="server" CssClass="btn btn-success" Text="Forward to JD"
                                                            OnClick="btnaccept_Click" Style="display: none"></asp:Button>
                                                        <asp:Button ID="btnreject" runat="server" CssClass="btn btn-danger" Text="Clarification Required from Registration Body"
                                                            OnClick="btnreject_Click" Style="display: none"></asp:Button>
                                                        <asp:Button ID="btnfowardLAO" runat="server" CssClass="btn btn-success" Text="Clarification Required from Registration Body"
                                                            OnClick="btnfowardLAO_Click" Style="display: none"></asp:Button>
                                                        <asp:HiddenField ID="hdnregid" runat="server" />
                                                        <asp:HiddenField ID="hdnfilepath" runat="server" />
                                                        <asp:HiddenField ID="hdnflow" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <%-- </div>--%>
                                        </div>
                                        <br />
                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-4"></div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-4"></div>
                                            <div class="col-md-8 text-right">
                                                <div style="margin: auto; float: right">
                                                    <h5 style="margin-top: 10px; float: left; margin-right: 10px">
                                                        <asp:Label ID="lblstatus" runat="server" ForeColor="Green" Visible="false">Approved</asp:Label>

                                                    </h5>
                                                    <input id="btnlao" type="button" class="btn btn-success" value="Forward to LAO" style="display: none; float: left; margin-right: 10px" />
                                                    &nbsp; 
                                                      <asp:LinkButton ID="lnkback" runat="server" CssClass="btn btn-danger" Text="Back" Style="float: left"
                                                          OnClick="lnkback_Click"></asp:LinkButton>

                                                </div>

                                            </div>




                                        </div>
                                    </div>
                            </asp:Panel>
                        </div>


                        <div class="modal fade" id="PopPaf1" tabindex="-1" role="dialog">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h5>Details of PAF</h5>
                                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="pop1">
                                            <span aria-hidden="true">X</span>
                                        </button>
                                    </div>
                                    <div class="modal-body">


                                        <asp:GridView ID="GridView1" ShowHeaderWhenEmpty="true" runat="server"
                                            EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                            HorizontalAlign="Center" OnPreRender="grdreqreportPAF_PreRender" Font-Bold="True" OnRowCommand="grdreqreportPAF_RowCommand"
                                            OnRowDataBound="grdreqreportPAF_RowDataBound">

                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber1" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHHSID1" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lblPDFID1" runat="server" Text='<%# Eval("PDFID") %>' CommandArgument='<%# Eval("PDFID") %>'
                                                            CommandName="PafView" Font-Underline="true"></asp:LinkButton>
                                                        <%-- <asp:Label ID="lblPDFID1" runat="server" Text='<%# Eval("PDFID") %>' />--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="PAF Head Name" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNAME1" runat="server" Text='<%# Eval("NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No.Of Members in PAF" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMembers1" runat="server" Text='<%# Eval("Members") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGENDER1" runat="server" Text='<%# Eval("GENDER") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Age" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAge1" runat="server" Text='<%# Eval("Age") %>' />
                                                        Yrs
                                                <asp:HiddenField ID="hdnrowid1" Value='<%# Eval("ROWID") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Residing in same location since" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblResidingSince1" runat="server" Text='<%# Eval("ResidingSince") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmrostatus1" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrrostatus1" runat="server" Text='<%# Eval("RRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro Remarks" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemarks1" runat="server" Text='<%# Eval("RRO_Remarks") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro ConfirmDate" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate1" runat="server" Text='<%# Eval("RRO_Conformation_Date") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%--<asp:TemplateField HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="checkAllPAf" AutoPostBack="true" runat="server" onclick="checkAll(this);" OnCheckedChanged="checkAllPAf_CheckedChanged" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chkselectPAF" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <%-- Enabled='<%#  Eval("RRO_Status").ToString().Equals("NULL") %>'--%>
                                                <%--   <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkpdfpaf" runat="server" CommandArgument='<%# Eval("HHSID") %>'
                                                            CommandName="pdfpafupdate1" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            </Columns>
                                        </asp:GridView>




                                    </div>


                                </div>
                            </div>
                            <script type="text/javascript">
                                function openModalVillageSociety() {
                                    $('[id*=PopPaf1]').modal('show');
                                }
                            </script>
                        </div>


                        <div class="modal fade" id="PopPdf1" tabindex="-1" role="dialog">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h5>Details of PDF</h5>
                                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="pop2">
                                            <span aria-hidden="true">X</span>
                                        </button>
                                    </div>
                                    <div class="modal-body">
                                        <asp:GridView ID="GridView2" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                            HorizontalAlign="Center" OnPreRender="grdReqReport_PreRender" Font-Bold="True" OnRowCommand="grdReqReport_RowCommand"
                                            OnRowDataBound="grdReqReport_RowDataBound">

                                            <Columns>

                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHHSID" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' CommandArgument='<%# Eval("PDFID") %>'
                                                            CommandName="PdfView" Font-Underline="true"></asp:LinkButton>
                                                        <%--<asp:Label ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' />--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PDF Head Name" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNAME" runat="server" Text='<%# Eval("NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No.Of Members in PDF" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMembers" runat="server" Text='<%# Eval("Members") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblGENDER" runat="server" Text='<%# Eval("GENDER") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Age" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAge" runat="server" Text='<%# Eval("Age") %>' />
                                                        Yrs
                                                <asp:HiddenField ID="hdnrowid" Value='<%# Eval("ROWID") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Residing in same location since" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblResidingSince" runat="server" Text='<%# Eval("ResidingSince") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmrostatus" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro Status" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrrostatus" runat="server" Text='<%# Eval("RRO_Status") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro Remarks" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRemarks" runat="server" Text='<%# Eval("RRO_Remarks") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Rro ConfirmDate" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="Right">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldate" runat="server" Text='<%# Eval("RRO_Conformation_Date") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%-- <asp:TemplateField HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="checkAll" AutoPostBack="true" runat="server" onclick="checkAll(this);" OnCheckedChanged="checkAll_CheckedChanged" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chkselect" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <%-- <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkpdfpaf" runat="server" CommandArgument='<%# Eval("HHSID") %>'
                                                            CommandName="pdfpafupdate" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </div>
                            <script type="text/javascript">
                                function openModalVillageSociety2() {
                                    $('[id*=PopPdf1]').modal('show');
                                }
                            </script>
                        </div>
                    </ContentTemplate>
                    <Triggers>

                        <%--<asp:PostBackTrigger ControlID="grdReqReport" />--%>
                        <asp:PostBackTrigger ControlID="grdstatus" />
                        <%-- <asp:PostBackTrigger ControlID="grdreqreportPAF" />--%>
                        <asp:PostBackTrigger ControlID="GridView1" />
                        <asp:PostBackTrigger ControlID="GridView2" />

                        <asp:PostBackTrigger ControlID="btnaccept" />
                        <asp:PostBackTrigger ControlID="lnkaddnotes" />
                        <asp:PostBackTrigger ControlID="lnkback" />
                        <asp:PostBackTrigger ControlID="lnkviewpdf" />
                        <asp:PostBackTrigger ControlID="btnfowardLAO" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </section>

    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>

    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>

    <script>
        $(document).ready(function () {
            debugger;
            if ($('#ContentPlaceHolder1_grdReqReport_chkselect_0').is(':disabled'))
                $('#ContentPlaceHolder1_grdReqReport_chkselect_0').css('color', 'red');


        });
    </script>

    <script>
        $(document).ready(function () {

            $("#ContentPlaceHolder1_ipdf").contents().find(".icon").hide();

        });
        var object = { status: false, ele: null };
        $(function () {
            $("#btnforward").click(function () {
                if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
                    Message('Error', 'Please Enter Remarks', 'error');
                    document.getElementById('<%= txtremarks.ClientID %>').focus();
                    return false;
                }
               <%--  if (document.getElementById('<%= ddlforwardto.ClientID %>').value == "00") {
                     Message('Error', 'Please Select Forward to', 'error');
            document.getElementById('<%= ddlforwardto.ClientID %>').focus();
            return false;
                 }--%>
                Swal.fire({
                    title: 'Are you sure?',
                    text: 'Do you want Forward to JC',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Yes'

                }).then((result) => {
                    if (result.isConfirmed) {
                        object.status = true;

                        $("[id*=btnaccept]").click();

                    }
                })

            });
            $("#btnclarify").click(function () {
                if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
                    Message('Error', 'Please Enter Remarks', 'error');
                    document.getElementById('<%= txtremarks.ClientID %>').focus();
                    return false;
                }
                Swal.fire({
                    title: 'Are you sure?',
                    text: 'Do you want to Approve',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Yes'

                }).then((result) => {
                    if (result.isConfirmed) {
                        object.status = true;

                        $("[id*=btnreject]").click();

                    }
                })

            });
            $("#btnlao").click(function () {
                if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
                    Message('Error', 'Please Enter Remarks', 'error');
                    document.getElementById('<%= txtremarks.ClientID %>').focus();
                    return false;
                }
                Swal.fire({
                    title: 'Are you sure?',
                    text: 'Do you want Forward to LAO',
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#3085d6',
                    cancelButtonColor: '#d33',
                    confirmButtonText: 'Yes'

                }).then((result) => {
                    if (result.isConfirmed) {
                        object.status = true;

                        $("[id*=btnfowardLAO]").click();

                    }
                })

            });
        });

        function hidebutton(status) {
            if (status == "show") {
                $("#btnforward").css("display", "block");

            }
            else {

                $("#btnforward").css("display", "none");
            }
        }
        function hidereturnbutton(status) {
            if (status == "show") {
                $("#btnclarify").css("display", "block");

            }
            else {

                $("#btnclarify").css("display", "none");
                if (document.getElementById('<%= hdnstatus.ClientID %>').value === '16') {
                    $("#btnlao").css("display", "block");
                    $("#btnlao").prop("disabled", true);
                }


            }
        }
        function hidelaobutton(status) {
            $("#btnlao").css("display", "block");
            if (status == "show") {

                $("#btnlao").prop("disabled", false);


            }
            else {

                $("#btnlao").prop("disabled", true);
            }
        }
        function hidelaobuttonforwardclick(status) {
            $("#btnlao").css("display", "block");
            Message('Error', 'Request Forward failed due to Non Completion of SIA Process', 'error');
        }

        // DataTable Functionality
        $(function () {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                //alert('prm not nulll');
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        CreateDataTable();
                    }
                })
            }

            CreateDataTable();

            function CreateDataTable() {
                // alert('creating datatable');

                $('#ContentPlaceHolder1_grdReqReport').DataTable();

                $('#ContentPlaceHolder1_grdReqReportPAF').DataTable();
            }

        });

    </script>
    <script>
        function valid() {
            var count = 0;
            //var ddlproject;

            var objgridview = document.getElementById('<%= grdReqReport.ClientID %>');
            //var schedule= $("#ContentPlaceHolder1_Grdpndeclaredvillages_ddlschedule").val();

            /*Get all the controls preent in gridview*/
            for (var i = 0; i < objgridview.getElementsByTagName("input").length; i++) {

                /*Get the input control type*/
                var chknode = objgridview.getElementsByTagName("input")[i];

                /*Check weather checkbox is selected or not*/
                if (chknode != null && chknode.type == "checkbox" && chknode.checked) {
                    count = count + 1;
                }

            }
            /*Alert message if none of the checkboc is selected*/
            if (count == 0) {
                Message('Error', 'Please select atleast one record', 'error');
                return false;
            }
        }

    </script>
    <script>
        function validPaf() {
            var count = 0;
            //var ddlproject;

            var objgridview = document.getElementById('<%= grdreqreportPAF.ClientID %>');
            //var schedule= $("#ContentPlaceHolder1_Grdpndeclaredvillages_ddlschedule").val();

            /*Get all the controls preent in gridview*/
            for (var i = 0; i < objgridview.getElementsByTagName("input").length; i++) {

                /*Get the input control type*/
                var chknode = objgridview.getElementsByTagName("input")[i];

                /*Check weather checkbox is selected or not*/
                if (chknode != null && chknode.type == "checkbox" && chknode.checked) {
                    count = count + 1;
                }

            }
            /*Alert message if none of the checkbox  is selected*/
            if (count == 0) {
                Message('Error', 'Please select atleast one record', 'error');
                return false;
            }
        }

    </script>
</asp:Content>
