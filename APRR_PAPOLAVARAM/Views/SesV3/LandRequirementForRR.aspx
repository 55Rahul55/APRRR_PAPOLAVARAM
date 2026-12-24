<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="LandRequirementForRR.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.LandRequirementForRR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../assets/js/jquery.3.6.0.min.js"></script>
    <script src="/APRR/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <script src="/APRR/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/canvas/jquery-3.6.0.min.js" type="text/javascript"></script>
    <link href="../assets/canvas/DatePicker.css" rel="stylesheet" />
    <link href="../assets/canvas/bootstrap.min.css" rel="stylesheet" />

    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        table tbody tr td input {
        }

        .buttons {
            float: inherit;
        }

        .card-style1 {
            padding: 0px !important;
        }

        /*#table6 tbody tr:first-child {
            background: #074a86;
            color: white;
        }

        #table6 tr:nth-child(2) td span {
            width: 27%;
            margin-top: 10px;
        }

        #table6 tr th {
            width: 50%;
        }*/

        #ContentPlaceHolder1_grdlandrequeriments tfoot {
            background-color: #003f6f !important;
            color: white;
        }

        #tblFormXIDetails tbody tr td:nth-child(2),
        #tblFormXIDetails tbody tr td:nth-child(3),
        #tblFormXIDetails tbody tr td:nth-child(4) {
            text-align: left !important;
        }

        #tblFormXIDetails tbody tr td:nth-child(5),
        #tblFormXIDetails tbody tr td:nth-child(6) {
            text-align: right !important;
        }
        .habittn tbody tr:first-child,
        .habittn tbody tr:last-child{
            background-color:#003f6f;
            color:#fff;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <asp:HiddenField ID="hfuserid" runat="server" />
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Land Requirement for R & R                               
                    </h5>
                </div>
                <asp:UpdatePanel ID="UP1" runat="server">
                    <ContentTemplate>

                        <div class="row mx-1" style="text-align: left; font-weight: bold;">
                            <div class="col-md-3">
                                <asp:Label ID="lblDist" runat="server">District<span style="color:red">*</span></asp:Label>
                                <asp:DropDownList ID="ddlDist" runat="server" CssClass="form-control"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlDist_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-3">
                                <asp:Label ID="lblMandal" runat="server">Mandal<span style="color:red">*</span></asp:Label>
                                <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-3">
                                <asp:Label ID="lblHabi" runat="server">Habitation<span style="color:red">*</span></asp:Label>
                                <asp:DropDownList ID="ddlHabitation" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>

                        <%--Table style="width: 58%; margin: auto"--%>
                        <div class="row mx-3">
                            <table class="table table-bordered tbl habittn" style="width: 75%;">
                                <tr>
                                    <th style="width: 53px;">S No</th>
                                    <th>Component</th>
                                    <th colspan="3">Total Area Reuired(in Acs)</th>
                                </tr>
                                <tr>
                                    <td>1</td>
                                    <td style="text-align: left;">
                                        <asp:Label ID="lblhouse" runat="server">Housing<span style="color:red">*</span></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txthousing" runat="server" MaxLength="7" onkeypress="Preventfirst(this.id)" onkeyup="sum();" CssClass="form-control decimal"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>2</td>
                                    <td style="text-align: left;">
                                        <asp:Label ID="lblSocial" runat="server">Residential basic & Social Amenities<span style="color:red">*</span></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtResandSocial" runat="server" MaxLength="7" onkeypress="Preventfirst(this.id)" onkeyup="sum();" CssClass="form-control decimal"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>3</td>
                                    <td style="text-align: left;">
                                        <asp:Label ID="lblland" runat="server">Land to Land<span style="color:red">*</span></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:TextBox ID="txtLand" runat="server" MaxLength="7" onkeypress="Preventfirst(this.id)"  onkeyup="sum();" CssClass="form-control decimal"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">Total</td>
                                    <td colspan="3">
                                        <asp:Label ID="lbl2" runat="server" CssClass="decimal" onkeypress="Preventfirst(this.id)" onkeyup="sum();"></asp:Label>
                                        <asp:HiddenField ID="hdnvalue" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        
                        <div style="text-align: center">
                            
                            <asp:Button ID="btncreate" runat="server" OnClick="btncreate_Click" OnClientClick="return val(this);" Text="Submit" CssClass="btn btn-success" />
                        </div>

                        <div class="row mx-3">
                            <asp:GridView ID="grdlandrequeriments" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" ShowFooter="true" OnPreRender="grdlandrequeriments_PreRender" OnRowDataBound="grdlandrequeriments_RowDataBound" class="table table-bordered tbldatatables" HorizontalAlign="Center">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="District ID" runat="server" Visible="false">
                                <ItemTemplate>
                                   <asp:Label runat="server" ID="lblDistId" Text='<%# Eval("District_ID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="District Name" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                   <asp:Label runat="server" ID="lblDistName" Text='<%# Eval("DistName") %>'></asp:Label>
                                </ItemTemplate>
                                 <footertemplate>
                                <div style="text-align: center">
                                    <asp:Label runat="server" Text="Total"></asp:Label>
                                </div>
                            </footertemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="Mandal ID" runat="server" Visible="false">
                                <ItemTemplate>
                                     <asp:Label runat="server" ID="lblMandalId" Text='<%# Eval("Mandal_ID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mandal Name" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                   <asp:Label runat="server" ID="lblMandalName" Text='<%# Eval("MandalName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Habitation ID" runat="server" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblHabitationId" runat="server" Text='<%# Eval("Habitation_ID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Habitation Name" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHABITATIONNAME" Text='<%# Eval("HABITATION_NAME") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Housing" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                   <asp:Label runat="server" ID="lblHouse" Text='<%# Eval("AreaRequired_Housing") %>'></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="text-align: right">
                                        <asp:Label runat="server" ID="totalhouse"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Residential basic & Social Amenities" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRbsa" Text='<%# Eval("AreaRequired_RBSA") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="text-align: right">
                                        <asp:Label runat="server" ID="totalRBSA"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Land to Land" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                     <asp:Label runat="server" ID="lblLand" Text='<%# Eval("AreaRequired_Land") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="text-align: right">
                                        <asp:Label runat="server" ID="totalLand"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

        </div>

    </section>
    <script type="text/javascript">
        $(document).ready(function () {


            createDataTable();



        });
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $(".select2").select2({ dropdownAutoWidth: true, placeholder: "Select" });
                    createDataTable();
                    $('.tbldatatable').dataTable({
                        "oLanguage": {
                            "sEmptyTable": "No Records Found"
                        },
                        bPaginate: true,
                        bDestroy: true,
                        bStateSave: true
                    });

                }
            });
        };

        function createDataTable() {
            $('#<%=grdlandrequeriments.ClientID%>').prepend($("<thead></thead>").append($('#<%=grdlandrequeriments.ClientID%>').find("tr:first"))).dataTable();

        }
    </script>
    <script type="text/javascript">
        function Preventfirst(txt) {
            var txtbx = txt;
            var extent = document.getElementById('' + txtbx + '').value;
            if (extent.charAt(0) == '.') {
                document.getElementById('' + txtbx + '').value = null;
                return false;
            }
        }

        $(document).ready(function () {
            sum();
        });
        function sum() {
            /*debugger;*/
            var Housing = document.getElementById('ContentPlaceHolder1_txthousing').value;
            var ResandSocial = document.getElementById('ContentPlaceHolder1_txtResandSocial').value;
            var Land = document.getElementById('ContentPlaceHolder1_txtLand').value;
            if (Housing == "")
                Housing = 0;
            if (ResandSocial == "")
                ResandSocial = 0;
            if (Land == "")
                Land = 0;
            var result = parseFloat(Housing) + parseFloat(ResandSocial) + parseFloat(Land);
            if (!isNaN(result)) {
                //document.getElementById('ContentPlaceHolder1_lbl2').readOnly = true;
                document.getElementById('ContentPlaceHolder1_lbl2').textContent = result;

            }

            var label = document.getElementById("<%=lbl2.ClientID%>");
            label.innerHTML = label.textContent;
            document.getElementById("<%=hdnvalue.ClientID%>").value = label.innerHTML;
        }

        function val(e) {
            var ddldistricts = $("#ContentPlaceHolder1_ddlDist").val();
            if (ddldistricts == "" || ddldistricts == null) {
                Message('Error', 'Please Select District', 'error');
                return false;
            }
            var ddlmandal = $("#ContentPlaceHolder1_ddlMandal").val();
            if (ddlmandal == "" || ddlmandal == null) {
                Message('Error', 'Please Select Mandal', 'error');
                return false;
            }
            var ddlHabi = $("#ContentPlaceHolder1_ddlHabitation").val();
            if (ddlHabi == "0" || ddlHabi == null) {
                Message('Error', 'Please Select Habitation', 'error');
                return false;
            }

            var house = $("#ContentPlaceHolder1_txthousing").val();
            if (house == "" || house == null) {
                Message('Error', 'Please Enter Housing', 'error');
                return false;
            }
            var Rbsa = $("#ContentPlaceHolder1_txtResandSocial").val();
            if (Rbsa == "" || Rbsa == null) {
                Message('Error', 'Please Enter Residential basic & Social Amenities', 'error');
                return false;
            }
            var Land = $("#ContentPlaceHolder1_txtLand").val();
            if (Land == "" || Land == null) {
                Message('Error', 'Please Enter Land to Land', 'error');
                document.getElementById('<%= txtLand.ClientID %>').focus();
                return false;
            }
        }
    </script>
    <script type="text/javascript">

        //only allow decimal values code
        $('.decimal').keypress(function (event) {
            var $this = $(this);
            if ((event.which != 46 || $this.val().indexOf('.') != -1) &&
                ((event.which < 48 || event.which > 57) &&
                    (event.which != 0 && event.which != 8))) {
                event.preventDefault();
            }

            var text = $(this).val();
            if ((event.which == 46) && (text.indexOf('.') == -1)) {
                setTimeout(function () {
                    if ($this.val().substring($this.val().indexOf('.')).length > 3) {
                        $this.val($this.val().substring(0, $this.val().indexOf('.') + 3));
                    }
                }, 1);
            }

            if ((text.indexOf('.') != -1) &&
                (text.substring(text.indexOf('.')).length > 2) &&
                (event.which != 0 && event.which != 8) &&
                ($(this)[0].selectionStart >= text.length - 2)) {
                event.preventDefault();
            }
        });
    </script>

</asp:Content>
