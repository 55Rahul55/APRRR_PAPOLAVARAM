<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Ses_Survey_Ticket_Update.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.Ses_Survey_Ticket_Update" %>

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
        /* .dt-buttons {
            float: right;
            margin-left: 920px;
            margin-top:10px;
        }*/
        #ContentPlaceHolder1_SesSurveyTicketdatagridByStatus thead tr th:nth-child(2),
        #ContentPlaceHolder1_SesSurveyTicketdatagridByStatus thead tr th:nth-child(3),
        #ContentPlaceHolder1_SesSurveyTicketdatagridByStatus thead tr th:nth-child(4),
        #ContentPlaceHolder1_SesSurveyTicketdatagridByStatus thead tr th:nth-child(5) {
            min-width: 100px;
        }

        #ContentPlaceHolder1_SesSurveyTicketdatagridByStatus thead tr th:nth-child(6) {
            min-width: 120px;
        }
    </style>

    <script type="text/javascript">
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
            //headerCheckBox.checked = checked;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <br />

            <div class="card-style1" runat="server" id="divproforma">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Ses Survey Ticket Update
                    </h5>
                </div>

                <br />
                <div style="font-weight: bold;">
                    <div class="row">
                        <div class="col-md-4">
                        </div>
                        <div class="col-md-3" style="text-align: left;">
                            <asp:Label ID="Label1" runat="server" Text="Status"></asp:Label>
                            <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlstatus_SelectedIndexChanged">
                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
                                <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row mx-3">
                    <div class="table-responsive">
                        <asp:GridView runat="server" ID="SesSurveyTicketdatagridByStatus"
                            ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%" OnRowCommand="SesSurveyTicketdatagridByStatus_RowCommand"
                            AutoGenerateColumns="false" CssClass="table table-bordered" OnRowDataBound="SesSurveyTicketdatagridByStatus_RowDataBound">
                            <%--OnPreRender="Polavaramexistingmasterdatagrid_PreRender"--%>
                            <Columns>
                                <asp:TemplateField HeaderText="Select" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="70" ItemStyle-HorizontalAlign="center">
                                    <%--<EditItemTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                    </EditItemTemplate>--%>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkitems" runat="server" onclick="Check_Click(this)" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="USER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="300px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hiddenticketid" Value='<%# Eval("TicketID")  %>' runat="server" />
                                        <asp:Label runat="server" ID="userid" Text='<%# Eval("Created_By") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CREATED DATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="300px">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblcreateddate" Text='<%# Eval("Created_Date") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ISSUE CATEGORY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="300px">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblissuecate" Text='<%# Eval("Issue_CategoryName") %>' ItemStyle-Width="120"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PHONE NUMBER" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="250px">

                                    <ItemTemplate>
                                        <asp:Label ID="lblphonenumber" Text='<%# Eval("Phone_Number")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ISSUE DESCRIPTION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblissuedesc" Text='<%# Eval("Issue_Desc") %>' ItemStyle-Width="120"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UPLOADED FILE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="250px">

                                    <ItemTemplate>
                                        <%--<asp:HyperLink ID="lbluploadfile" Target="_blank" runat="server" Text='<%# Eval("Upload_Doc")  %>' NavigateUrl='<%# Eval("Upload_Doc")  %>'>
                                        </asp:HyperLink>--%>
                                        <asp:LinkButton ID="lnkviewdoc" runat="server" CommandArgument='<%# Eval("Upload_Doc") %>'
                                                 CommandName="viewDoc" style="margin-bottom:10px;">View/Download</asp:LinkButton>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RESOLUTION" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="250px">

                                    <ItemTemplate>
                                        <asp:TextBox ID="txtresolution" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                        <asp:Label ID="lblresoln" Text='<%# Eval("Resolution")  %>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                            </Columns>
                            <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                            <%-- <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                            <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>
                    </div>
                        </div>
                    <div class="row">
                        <div class="col-md-4"></div>
                        <div class="col-md-4">
                            <asp:Button ID="updatebtn" runat="server" Text="Update" OnClick="updatebtn_Click" OnClientClick="return validation();" CssClass="btn btn-success" />
                            <%-- --%>
                        </div>
                        <div class="col-md-4"></div>
                    </div>
                    <br />
                    <br />
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_SesSurveyTicketdatagridByStatus").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_SesSurveyTicketdatagridByStatus").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable();
            }

        });

    </script>
    


    <script lang="javascript" type="text/javascript">
        function validation() {
            debugger;

            debugger;
            var count = 0;
            var Index = 0;

            var objgridview = document.getElementById('<%= SesSurveyTicketdatagridByStatus.ClientID %>');
            /*Get all the controls preent in gridview*/
            for (var i = 0; i < objgridview.getElementsByTagName("input").length; i++) {
                /*Get the input control type*/
                var chknode = objgridview.getElementsByTagName("input")[i];

                /*Check weather checkbox is selected or not*/
                if (chknode != null && chknode.type == "checkbox") {
                    //count = count + 1;

                    var checkone = document.getElementById('ContentPlaceHolder1_SesSurveyTicketdatagridByStatus_chkitems_' + Index);
                    var Resolutiontxt = document.getElementById('ContentPlaceHolder1_SesSurveyTicketdatagridByStatus_txtresolution_' + Index).value;

                    if (Resolutiontxt == '' && checkone.checked == true) {

                        //alert('Please Enter Resolution' + checkone + ' value');
                        //document.getElementById('ContentPlaceHolder1_SesSurveyTicketdatagridByStatus_txtresolution_' + Index).focus();
                        //document.getElementById('ContentPlaceHolder1_SesSurveyTicketdatagridByStatus_txtresolution_' + Index)
                        Message('Error', 'Please Enter Resolution', 'error');
                        return false;
                    }
                    else
                        if (checkone.checked == true) {

                            count = count + 1;
                        }
                    //else {
                    //    count = count + 1;
                    //}

                    Index = Index + 1;
                }

            }
            if (count > 0) {

            }
            else {
                Message('Error', 'Please Select Atleast One Record', 'error');
                return false;
            }
            //new
        }
    </script>
</asp:Content>
