<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HHS_Conformation_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.HHS_Conformation_V3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<link href="../assets/css/Datepicker.css" rel="stylesheet" />--%>
    <script src="../assets/js/jquery.3.6.0.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/canvas/jquery-3.6.0.min.js" type="text/javascript"></script>
   <%-- <link href="../assets/canvas/DatePicker.css" rel="stylesheet" />
    <link href="../assets/canvas/bootstrap.min.css" rel="stylesheet" />--%>

    <%--closing scripts--%>
    <%--<script src="../assets/css/Datepicker.js"></script>--%>

    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92 !important;
        }
    </style>
    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92;
        }

        #ContentPlaceHolder1_HhsConfirmationGrid a {
            color: blue !important;
            font-size: 20px;
        }
    </style>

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


        $("[id*=ContentPlaceHolder1_checkAll]").live("click", function () {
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
            <div class="card-style1" style="min-height: 68vh;">

                <asp:HiddenField ID="hnduserId" runat="server" />
                <asp:HiddenField ID="hdnDist" runat="server" />
                <asp:HiddenField ID="hdnMandal" runat="server" />

                <p style="text-align:right; color:darkred;">Below shown data is received from GSWS, Presenting to review and Approve For SES Survey</p>

                <h5 class="formmainheading" style="align-items: center">HHS Conformation</h5>
                <%--<div class="row">
                            <div class="col-sm-4">
                                <label>Name Of The Project<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlProjectname" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProjectname_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                            </div>
                            <div class="col-sm-4">
                                <label>Requisition<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlrequisition" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlrequisition_SelectedIndexChanged" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-4">
                                <label>PN ID<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlPNID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPNID_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="col-sm-4">
                                <label>DD ID<span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlDDID" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>--%>


                <div class="row">
                    <div class="col-sm-4">
                        <label>Villages<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlVillages" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>

                    <div class="col-sm-1">
                        <br />
                        <asp:Button ID="btnGet" runat="server" OnClick="btnGet_Click" CssClass="btn btn-primary pull-right" Text="Get" />
                    </div>
                     <div class="col-sm-2">
                    </div>
                    <div class="col-sm-3" style="margin-left:200px">
                        <br />
                        <asp:Button runat="server" ID="btnApprove" OnClick="btnApprove_Click" Text="View Approved List" CssClass="btn btn-success pull-Center"
                            Font-Bold="true" />
                    </div>
                </div>

                <br />
                <%--UID_NUM,	CITIZEN_NAME,	DOB_DT,	HHID,	GENDER,	CASTE,	DOOR_NO,OnRowDataBound="HhsConfirmationGrid_RowDataBound1"	RCCARD,	SERVICENUMBER--%>
              
                <asp:GridView ID="HhsConfirmationGrid" runat="server" EmptyDataText="No Records Found" Width="100%"
                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnPreRender="HhsConfirmationGrid_PreRender" HorizontalAlign="Center">
                    <Columns>
                        <asp:TemplateField ItemStyle-HorizontalAlign="center" ItemStyle-Width="100">
                            <HeaderTemplate>
                                <asp:CheckBox ID="checkAll" runat="server"   OnCheckedChanged="checkAll_CheckedChanged" onclick="checkAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Aadhaar" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblUid" Text='<%# Eval("DisplayUID") %>' ItemStyle-Width="120"></asp:Label>
                                <asp:HiddenField ID="hdnaadhaar" Value='<%# Eval("UID_NUM") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="HH ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblHhid" Text='<%# Eval("HHID") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblName" Text='<%# Eval("CITIZEN_NAME") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Date of Birth" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDob" Text='<%# Eval("DOB_DT") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Gender" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblGender" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Caste" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblCaste" Text='<%# Eval("CASTE") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Door Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDoorno" Text='<%# Eval("DOOR_NO") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="RC Card" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblRccard" Text='<%# Eval("RCCARD") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Service Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblServiceno" Text='<%# Eval("SERVICENUMBER") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Project Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120" Visible="false">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblProjectno" Text='<%# Eval("Project_ID") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Requisition Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120" Visible="false">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblRequisitionno" Text='<%# Eval("Requisition_ID") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PN Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120" Visible="false">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPnno" Text='<%# Eval("PNID") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PN Date" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120" Visible="false">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPndate" Text='<%# Eval("PN_Date") %>' ItemStyle-Width="120"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <HeaderStyle BackColor="#003f6f" Font-Bold="True" BorderColor="White" ForeColor="White" />
                    <PagerStyle BackColor="#0f63ad" ForeColor="#000066" HorizontalAlign="Left" />
                    <RowStyle ForeColor="#000066" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                </asp:GridView>
             
                <div class="row" runat="server" id="divRemarks" visible="false">
                    <div class="col-sm-8">
                        <asp:Label runat="server" ID="lblremarks" Text="Remarks" Font-Bold="true"></asp:Label>
                        &nbsp;&nbsp;&nbsp;
                                 <asp:Label runat="server" ID="lbldatetime" Font-Bold="true"></asp:Label>
                        <br />
                        <asp:TextBox runat="server" ID="txtremarks" CssClass="form-control" AutoComplete="off"></asp:TextBox>

                    </div>
                    <div class="col-sm-3" runat="server" id="divapprove_frwd">
                        <div style="text-align: right;">
                            <br />
                            <asp:Button runat="server" ID="btnforwardtopa" OnClientClick="return Validation();" OnClick="btnforwardtopa_Click" Text="Forward to PA" CssClass="btn btn-success pull-Center"
                                Font-Bold="true" />
                        </div>
                    </div>


                    <div class="col-sm-1" runat="server" id="divreject">
                        <div style="text-align: right;">
                            <br />
                            <%-- <asp:Button runat="server" ID="btnreject" Text="Reject" CssClass="btn btn-danger pull-Center"
                                        Font-Bold="true" />--%>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </section>

    <script type="text/javascript">
        function Validation() {
            var Village = $("#ContentPlaceHolder1_ddlVillages").val();
            if (Village == "00" || Village == undefined || Village == null) {
                Message('Error', 'Please Select Village', 'error');
                $("#ContentPlaceHolder1_ddlVillages").val("");
                $("#ContentPlaceHolder1_ddlVillages").focus();
                return false;
            }
            var count = 0;
            var ddlproject;
            var objgridview = document.getElementById('<%= HhsConfirmationGrid.ClientID %>');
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

</asp:Content>