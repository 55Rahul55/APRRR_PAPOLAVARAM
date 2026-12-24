<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TableSixEstimatesforRR.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.TableSixEstimatesforRR" %>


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

        #table6 tbody tr:first-child {
            background: #074a86;
            color: white;
        }

        #table6 tr:nth-child(2) td span {
            width: 27%;
            margin-top: 10px;
        }

        #table6 tr th {
            width: 50%;
        }

        #ContentPlaceHolder1_grdDetails tfoot {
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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Estimate for Housing                              
                    </h5>
                </div>
                <asp:UpdatePanel ID="UP1" runat="server">
                    <ContentTemplate>
                        <div>
                            <div class="row mx-1" style="text-align: left; font-weight: bold;">
                                <div class="col-md-4">
                                    <asp:Label ID="Label1" runat="server">District <span style="color: red">*</span>:</asp:Label>
                                    <asp:DropDownList ID="ddlDist" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlDist_SelectedIndexChanged"
                                        AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-md-4">
                                    <asp:Label ID="Label2" runat="server" Text="Name">Mandal <span style="color: red">*</span>:</asp:Label>
                                    <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control"
                                        OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-md-4">
                                    <asp:Label ID="Label3" runat="server" Text="Name">Habitation <span style="color: red">*</span>:</asp:Label>
                                    <asp:DropDownList ID="ddlHabitation" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <asp:Label ID="Label5" runat="server" Text="Name">Cost per House(in Rs)
                                        <span style="color: red">*</span>:
                                    </asp:Label>
                                    <asp:TextBox ID="txtHousing" runat="server" CssClass="form-control decimal" onkeypress="onlyNum()" MaxLength="7" AutoComplete="off" onkeyup="Preventfirst(this.id)"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <asp:Label ID="Label6" runat="server" Text="Name">Taxes & Provisions <span style="color: red">*</span>:</asp:Label>
                                    <asp:TextBox ID="txtaxes" runat="server" CssClass="form-control decimal" onkeypress="onlyNum()" MaxLength="7" AutoComplete="off" onkeyup="Preventfirst(this.id)"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <asp:Label ID="Label4" runat="server" Text="Name">Remarks <span style="color: red">*</span>:</asp:Label>
                                    <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>



                            <%--<table class="table table-bordered" id="table6" >
                               <tr>
                                 
                                   <th>Construction of Housing(220 BCs PDFs) @3.55 lakhs</th>
                                   <th colspan="3">Taxes & Provisions</th>
                               </tr>
                           
                                <tr>
                                    <td >
                                        <div class="d-flex" >
                                              <asp:Label ID="lbl1" runat="server">Cost in Lakhs</asp:Label>
                                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                      
                                    </td>
                                    <td  >
                                        <div class="d-flex" >
                                        <asp:Label ID="Label4" runat="server">Cost in Lakhs</asp:Label>
                                        <asp:TextBox ID="txtResandSocial" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                    </td>
                                </tr>

                               
                            </table>--%>

                            <div style="text-align: center">
                                <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-success" OnClientClick="return val(event)"
                                    OnClick="btnsave_Click" />
                            </div>
                            <br />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>




                <div class="mx-2">
                    <div class="table-responsive">
                        <asp:GridView ID="grdDetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" ShowFooter="true" OnPreRender="grdDetails_PreRender" OnRowDataBound="grdDetails_RowDataBound" class="table table-bordered tbldatatables"
                            HorizontalAlign="Center">
                            <Columns>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%-- District_ID	DistName	Mandal_ID	MandalName	Habitation_ID	HABITATION_NAME	ConstructionOfHousing_Amount	
                              Taxes_and_Provisions	Remarks--%>

                                <asp:TemplateField HeaderText="District Code" runat="server" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldid" runat="server" Text='<%# Eval("District_ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="District Name" ItemStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldname" runat="server" Text='<%# Eval("DistName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <div style="text-align: center">
                                            <asp:Label runat="server" Text="Total"></asp:Label>
                                        </div>
                                    </FooterTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="MandalId" runat="server" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmid" runat="server" Text='<%# Eval("Mandal_ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mandal Name" ItemStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmname" runat="server" Text='<%# Eval("MandalName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="HabitationID" runat="server" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblhabid" runat="server" Text='<%# Eval("Habitation_ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Habitation Name" ItemStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lblvname" runat="server" Text='<%# Eval("HABITATION_NAME") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Construction Of Housing" ItemStyle-HorizontalAlign="right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbcode" runat="server" Text='<%# Eval("ConstructionOfHousing_Amount") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <div style="text-align: right">
                                            <asp:Label runat="server" ID="lblhouseCon"></asp:Label>
                                        </div>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Taxes and Provisions" ItemStyle-HorizontalAlign="right">
                                    <ItemTemplate>
                                        <asp:Label ID="lblaadhar" runat="server" Text='<%# Eval("Taxes_and_Provisions") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <div style="text-align: right">
                                            <asp:Label runat="server" ID="lbltaxs"></asp:Label>
                                        </div>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remarks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldept" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action" Visible="false">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="BtnDBDelete" runat="server" class="btn btn-danger" OnClientClick="return confirm('Do you want to Delete this record?');" Text="Delete" OnClick="BtnDBDelete_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </section>



    <script type="text/javascript">
        function val(e) {
          <%--  var txtname = document.getElementById('<%= txtcname.ClientID %>').value;
        if (txtname == "" || txtname == null) {
            Message('Error', 'Please Enter Colony Name ', 'error');
            document.getElementById('<%= txtcname.ClientID %>').focus();
            e.preventDefault();
            return false;
        }--%>
            var ddldistricts = document.getElementById('<%= ddlDist.ClientID %>').value;
            if (ddldistricts == "" || ddldistricts == null) {
                Message('Error', 'Please Select District', 'error')
                document.getElementById('<%= ddlDist.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlmandal = document.getElementById('<%= ddlMandal.ClientID %>').value;
            if (ddlmandal == "" || ddlmandal == null) {
                Message('Error', 'Please Select Mandal', 'error')
                document.getElementById('<%= ddlMandal.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlhabitation = document.getElementById('<%= ddlHabitation.ClientID %>').value;
            if (ddlhabitation == "" || ddlhabitation == null) {
                Message('Error', 'Please Select Habitation', 'error')
                document.getElementById('<%= ddlHabitation.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var Housing = document.getElementById('<%= txtHousing.ClientID %>').value;
            if (Housing == "" || Housing == null) {
                Message('Error', 'Please Enter Construction of Housing', 'error');
                document.getElementById('<%= txtHousing.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var Tax = document.getElementById('<%= txtaxes.ClientID %>').value;
            if (Tax == "" || Tax == null) {
                Message('Error', 'Please Enter Taxes & Provisions', 'error');
                document.getElementById('<%= txtaxes.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var Remarks = document.getElementById('<%= txtremarks.ClientID %>').value;
            if (Remarks == "" || Remarks == null) {
                Message('Error', 'Please Enter Remarks', 'error');
                document.getElementById('<%= txtremarks.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        //allow only alphabets
        function validateAlphabets() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Za-z ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }
        }
        //allow only numbers
        function onlyNum() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[0-9. ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }

        }

        function Preventfirst(txt) {
            var txtbx = txt;
            var extent = document.getElementById('' + txtbx + '').value;
            if (extent.charAt(0) == '.') {
                document.getElementById('' + txtbx + '').value = null;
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
            $('#<%=grdDetails.ClientID%>').prepend($("<thead></thead>").append($('#<%=grdDetails.ClientID%>').find("tr:first"))).dataTable();

        }
    </script>
</asp:Content>
