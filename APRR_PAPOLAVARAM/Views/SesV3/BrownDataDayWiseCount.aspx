<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="BrownDataDayWiseCount.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.BrownDataDayWiseCount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="/APRRPACK/assets/assets/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" />
    <script src="/APRRPACK/assets/assets/libs/sweetalert2/sweetalert2.min.js"></script>
    <style>
        .content-box {
            padding: 35px 0px 60px 0px;
        }

        .card-style1 {
            background: #fff;
            box-shadow: 0px 9px 19px #a39f9f;
        }

        .formmainheading1 {
            background: #ff6a00;
            color: #fff;
            padding: 5px;
            text-align: center;
            margin: 10px 0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>

    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <asp:HiddenField runat="server" ID="hdnmandalid" />
            <asp:HiddenField runat="server" ID="hdndisid" />
            <asp:HiddenField runat="server" ID="hdnuserid" />
            <div class="content-box">

                <div class="container-fluid">
                    <div class="row">
                        <div class="d-md-flex justify-content-between">
                            <h5 class="formmainheading" style="text-align: center;">&nbsp;&nbsp;
                              Brown Data Day Wise Counts                             
                            </h5>
                        </div>
                    </div>
                    <div class="card-style1" style="padding: 3%;">
                        <br />

                        <div class="row px-1 mt-3">

                            <div class="col-sm-3">
                                <label>Distict <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlDistrictName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrictName_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Mandal </label>
                                <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label>Project Name <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlProjectName" runat="server" CssClass="form-control" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label id="lblDOB" runat="server">Date <span style="color: red">*</span></label>
                                <asp:TextBox ID="txtDate" AutoComplete="off" runat="server" CssClass="form-control" Style="width: 100%;" onkeypress="return false;">
                                </asp:TextBox>
                            </div>

                            <div class="btns " style="padding: 12px 17px; text-align: right">
                                <asp:Button ID="btnSubmit" runat="server" Text="Get Details" CssClass="btn btn-success" OnClientClick="return validatedata()" OnClick="btnSubmit_Click" />

                            </div>
                        </div>



                        <div class=" " runat="server" id="div2" style="overflow: auto;">
                            <asp:GridView ID="Habitationgrid" runat="server" ShowHeaderWhenEmpty="true"
                                Width="100%" AutoGenerateColumns="false" ShowFooter="true"
                                class="table table-bordered mt-0">

                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Created Date" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldate" runat="server" Text='<%# Eval("CreatedDate","{0:dd-MM-yyyy}") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Habitation Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblhabitationname" runat="server" Text='<%# Eval("HabitationName") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotal" Text="Total" runat="server" Style="font-weight: bold;"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="PDF Count" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblcount" runat="server" Text='<%# Eval("Total_PDF_Count") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotalCount" runat="server" Style="font-weight: bold;"></asp:Label>
                                        </FooterTemplate>
                                        <FooterStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>

                                <EmptyDataTemplate>
                                    <div>NO RECORDS FOUND</div>
                                </EmptyDataTemplate>

                                <FooterStyle BackColor="#074a86" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
                                <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
                            </asp:GridView>
                        </div>

                    </div>
                </div>

            </div>
        </ContentTemplate>
        <Triggers>
        </Triggers>
    </asp:UpdatePanel>

    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />

    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/assets/Jquery.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/css/Datepicker.js"></script>

    <script type="text/javascript">

        var jq = jQuery.noConflict();


        function DateofBirth() {

            var DateofBirthcadre = jq('#ContentPlaceHolder1_txtDate').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy',
                endDate: new Date(),
                todayHighlight: true,
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var disabled = date > today;

                    if (disabled) {
                        return {
                            enabled: false,
                            classes: 'disabled-future-date',
                            tooltip: 'Future dates are not selectable'
                        };
                    }
                    return true;
                }
            }).on('changeDate', function (selected) {

            });

            jq('#ContentPlaceHolder1_txtDate').prop('readonly', true);
        }

        jq(document).ready(function () {

            DateofBirth();


            if (typeof (Sys) !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    DateofBirth();
                });
            }
        });
    </script>


    <script>
        function validatedata() {

            var ddlDistrictName = $('#ContentPlaceHolder1_ddlDistrictName').val();

            if (ddlDistrictName == "" || ddlDistrictName == "0" || ddlDistrictName == null || ddlDistrictName == undefined) {
                Message('Error', 'Please select District', 'error');
                return false;
            }
            //var ddlMandal = $('#ContentPlaceHolder1_ddlMandal').val();

            //if (ddlMandal == "" || ddlMandal == "0" || ddlMandal == null || ddlMandal == undefined) {
            //    Message('Error', 'Please select Mandal', 'error');
            //    return false;
            //}
            var ddlProjectName = $('#ContentPlaceHolder1_ddlProjectName').val();

            if (ddlProjectName == "" || ddlProjectName == "0" || ddlProjectName == null || ddlProjectName == undefined) {
                Message('Error', 'Please select Project Name', 'error');
                return false;
            }

            var txtDateofdeath = $('#ContentPlaceHolder1_txtDate').val();
            if (txtDateofdeath == "" || txtDateofdeath == null || txtDateofdeath == undefined) {
                Message('Error', 'Please enter Date.', 'error');
                return false;
            }

            return true;
        }
    </script>
</asp:Content>
