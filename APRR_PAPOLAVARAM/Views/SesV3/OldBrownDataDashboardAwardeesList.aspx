<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="OldBrownDataDashboardAwardeesList.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.OldBrownDataDashboardAwardeesList" EnableEventValidation="false" %>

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

    <style>
        .gvHeader table thead th:first-child {
            display: none;
        }

        #ContentPlaceHolder1_OldHabitationgrid tbody tr:first-child {
            display: none;
        }

        #ContentPlaceHolder1_OldHabitationgrid tbody tr:nth-child(odd) {
            display: none;
        }

        #ContentPlaceHolder1_OldHabitationgrid tbody tr td tbody tr {
            display: block !important;
        }

        #ContentPlaceHolder1_grdPopupData tbody tr:first-child {
            display: none;
        }

        #ContentPlaceHolder1_grdPopupData tbody tr:nth-child(odd) {
            display: none;
        }

        #ContentPlaceHolder1_grdPopupDatatbody tr td tbody tr {
            display: block !important;
        }


        table.table.table-bordered {
            margin-bottom: 0px;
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
            <asp:HiddenField runat="server" ID="hdnVillage" />

            <div class="content-box">
                <div class="container-fluid ">
                    <div class="card-style1" style="padding: 3%;">
                        <br />

                        <div class="row">
                            <div class="d-md-flex justify-content-between">
                                <h5 class="formmainheading" style="text-align: center;">&nbsp;&nbsp;
                             Repeated List of Awardees in Somasila Project                           
                                </h5>
                            </div>
                        </div>
                        <%--<asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-warning pull-right" />--%>

                        <div class="row px-1 mt-3">

                            <div class="col-sm-3">
                                <label>Distict <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlDistrictName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrictName_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Mandal <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label>Village Name <span style="color: red">*</span></label>
                                <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-control" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="btns" style="padding: 12px 17px; text-align: right">
                                <asp:Button ID="btnSubmit" runat="server" Text="Get Duplicates" CssClass="btn btn-success" OnClientClick="return validatedata()" OnClick="btnSubmit_Click" />

                            </div>
                        </div>

                        <div style="margin-left: 90% !important; margin-top: 5px !important">
                            <asp:Button ID="btnexcel" runat="server" CssClass="btn btn-success" Text="Export to Excel" Visible="false" OnClick="btnexcel_Click" />
                        </div>
                        <br />

                        <div class=" " runat="server" id="div2" style="overflow: auto;">

                            <asp:HiddenField ID="hfSno" runat="server" />
                            <asp:GridView ID="OldHabitationgrid" ShowHeaderWhenEmpty="true" runat="server" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered "
                                HorizontalAlign="Center" ShowFooter="true"
                                OnRowCommand="Habitationgrid_RowCommand">

                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <thead>
                                                <tr>
                                                    <th rowspan="2">S.No </th>
                                                    <th rowspan="2">District Name</th>
                                                    <th rowspan="2">Mandal Name</th>
                                                    <th rowspan="2">Revenue Village </th>
                                                    <th rowspan="2">Reach</th>
                                                    <th rowspan="2">Unit</th>
                                                    <th rowspan="2">Award No.</th>
                                                    <th rowspan="2" style="padding: 22px;">Award Date</th>
                                                    <th colspan="2">Name of the Awardee</th>
                                                    <th rowspan="2">Father/Husband Name</th>
                                                    <th rowspan="2">Extent of land (in Ac.cts)</th>
                                                    <th rowspan="2">Type of Structure</th>
                                                    <th rowspan="2">Eligible R&R Ex-Gratia as per GO.Ms No.58 Dt:19.03.1980</th>
                                                    <th rowspan="2">Remarks</th>
                                                    <th rowspan="2">Repeated S.No</th>
                                                    <th rowspan="2">Structured Details</th>
                                                </tr>
                                                <tr>
                                                    <th>Surname</th>
                                                    <th>Name</th>
                                                </tr>
                                                <tr>
                                                    <th>1</th>
                                                    <th>2</th>
                                                    <th>3</th>
                                                    <th>4</th>
                                                    <th>5</th>
                                                    <th>6</th>
                                                    <th>7</th>
                                                    <th>8</th>
                                                    <th>9</th>
                                                    <th>10</th>
                                                    <th>11</th>
                                                    <th>12</th>
                                                    <th>13</th>
                                                    <th>14</th>
                                                    <th>15</th>
                                                    <th>16</th>
                                                    <th>17</th>
                                                </tr>

                                            </thead>
                                        </HeaderTemplate>
                                        <ItemTemplate>

                                            <tr>
                                                <td style="text-align: center">
                                                    <asp:Label ID="lblRowNumber" Text='<%# Eval("Sno")  %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                                </td>

                                                <td style="text-align: left">
                                                    <asp:Label ID="lblDistrict_Name" Text='<%# Eval("District_Name")  %>' runat="server"></asp:Label>
                                                </td>

                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblMandal_Name" Text='<%# Eval("Mandal_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblVillage_Name" Text='<%# Eval("Village_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                 </td>
                                                    <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblReach" Text='<%# Eval("Reach") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblUnit" Text='<%# Eval("Unit") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: center">
                                                    <asp:Label runat="server" ID="lblAward_No" Text='<%# Eval("Award_No") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>

                                                <td style="text-align: center">
                                                    <asp:Label runat="server" ID="lblAward_Date" Text='<%# Eval("Award_Date", "{0:dd-MM-yyyy}") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: center">
                                                    <asp:Label runat="server" ID="lblSurname" Text='<%# Eval("Surname") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblFirst_Name" Text='<%# Eval("First_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblRelation_Name" Text='<%# Eval("Relation_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>

                                                <td style="text-align: center">
                                                    <asp:Label runat="server" ID="lblExtent_land" Text='<%# Eval("Extent_land") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblStructure_Type" Text='<%# Eval("Structure_Type") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>

                                                <td style="text-align: center">
                                                    <asp:Label runat="server" ID="lblEligible_ExGratia" Text='<%# Eval("Eligible_ExGratia") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>
                                                <td style="text-align: left">
                                                    <asp:Label runat="server" ID="lblRemarks" Text='<%# Eval("Remarks") %>' ItemStyle-Width="120"></asp:Label>
                                                </td>

                                                <td>
                                                    <asp:HiddenField ID="hfDuplicateSnos" runat="server"
                                                        Value='<%# Eval("Duplicate_Award_Sno") %>' />
                                                    <asp:LinkButton ID="lnkRepeated" runat="server"
                                                        Text='<%# Eval("Duplicate_Award_Sno") %>'
                                                        CommandName="Sno"
                                                        CommandArgument='<%# Eval("Sno") %>'
                                                        Style="color: blue; font-weight: bold" />

                                                </td>


                                                <td>
                                                    <asp:Label ID="lblStructureDetails" runat="server"
                                                        Text='<%# Eval("Duplicate_Award_Structure_Type") %>' />
                                                </td>
                                            </tr>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>
                                    <div>NO RECORDS FOUND</div>
                                </EmptyDataTemplate>

                                <%--  <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
                                <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" CssClass="gvHeader" />
                                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                <RowStyle ForeColor="#000066" />
                                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#00547E" />--%>
                            </asp:GridView>


                        </div>
                        <div class="modal fade" id="popupGridModal" tabindex="-1" role="dialog">
                            <div class="modal-dialog modal-xl" role="document">
                                <div class="modal-content" style="margin-left: -158px; width: 128%;">
                                    <br />

                                    <div class="row">
                                        <div class="d-md-flex justify-content-between">
                                            <h5 class="formmainheading" style="text-align: center; margin-left: 16px;">&nbsp;&nbsp;
                                                      Repeated List of Awardees in Somasila Project                           
                                            </h5>
                                        </div>
                                    </div>
                                    <div class="modal-body">

                                        <asp:GridView ID="grdPopupData" ShowHeaderWhenEmpty="true" runat="server" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered "
                                            HorizontalAlign="Center" ShowFooter="true"
                                            Font-Bold="true">

                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <thead>
                                                            <tr>
                                                                <th rowspan="2">S.No </th>
                                                                <th rowspan="2">District </th>
                                                                <th rowspan="2">Mandal </th>
                                                                <th rowspan="2">Village </th>
                                                                <th rowspan="2">Award No.</th>
                                                                <th rowspan="2" style="padding: 22px;">Award Date</th>
                                                                <th colspan="2">Name of the Awardee</th>
                                                                <th rowspan="2">Father/Husband Name</th>
                                                                <th rowspan="2">Extent of land (in Ac.cts)</th>
                                                                <th rowspan="2">Type of Structure</th>
                                                                <th rowspan="2">Eligible R&R Ex-Gratia as per GO.Ms No.58 Dt:19.03.1980</th>
                                                                <th rowspan="2">Remarks</th>
                                                            </tr>
                                                            <tr>
                                                                <th>Surname</th>
                                                                <th>Name</th>
                                                            </tr>

                                                        </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                        <tr>
                                                            <td style="text-align: center">
                                                                <asp:Label ID="lblRowNumber" Text='<%# Eval("Sno")  %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                                            </td>

                                                            <td style="text-align: left">
                                                                <asp:Label ID="lblDistrict_Name" Text='<%# Eval("District_Name")  %>' runat="server"></asp:Label>
                                                            </td>

                                                            <td style="text-align: left">
                                                                <asp:Label runat="server" ID="lblMandal_Name" Text='<%# Eval("Mandal_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left">
                                                                <asp:Label runat="server" ID="lblVillage_Name" Text='<%# Eval("Village_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center">
                                                                <asp:Label runat="server" ID="lblAward_No" Text='<%# Eval("Award_No") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>

                                                            <td style="text-align: center">
                                                                <asp:Label runat="server" ID="lblAward_Date" Text='<%# Eval("Award_Date", "{0:dd-MM-yyyy}") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: center">
                                                                <asp:Label runat="server" ID="lblSurname" Text='<%# Eval("Surname") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left">
                                                                <asp:Label runat="server" ID="lblFirst_Name" Text='<%# Eval("First_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left">
                                                                <asp:Label runat="server" ID="lblRelation_Name" Text='<%# Eval("Relation_Name") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>

                                                            <td style="text-align: center">
                                                                <asp:Label runat="server" ID="lblExtent_land" Text='<%# Eval("Extent_land") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left">
                                                                <asp:Label runat="server" ID="lblStructure_Type" Text='<%# Eval("Structure_Type") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>

                                                            <td style="text-align: center">
                                                                <asp:Label runat="server" ID="lblEligible_ExGratia" Text='<%# Eval("Eligible_ExGratia") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>
                                                            <td style="text-align: left">
                                                                <asp:Label runat="server" ID="lblRemarks" Text='<%# Eval("Remarks") %>' ItemStyle-Width="120"></asp:Label>
                                                            </td>

                                                        </tr>

                                                    </ItemTemplate>

                                                </asp:TemplateField>

                                            </Columns>

                                            <EmptyDataTemplate>
                                                <div>NO RECORDS FOUND</div>
                                            </EmptyDataTemplate>

                                            <%-- <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
                                            <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" CssClass="gvHeader" />
                                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                            <RowStyle ForeColor="#000066" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" />--%>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </div>
                        </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnexcel" />
        </Triggers>

    </asp:UpdatePanel>

    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />

    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/assets/Jquery.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/css/Datepicker.js"></script>

    <script>
        $(window).on('load', function () {

            table = $('#ContentPlaceHolder1_OldHabitationgrid').DataTable();
            table.destroy();

            if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_OldHabitationgrid')) {

                table = $('#ContentPlaceHolder1_OldHabitationgrid').DataTable({
                    "pageLength": 100,
                    "bAutoWidth": false
                    //"dom": "Bfrtip",
                    //"buttons": [{ extend: 'excelHtml5', footer: true }]
                })
            }

        });
    </script>
    <script>
        function openPopup() {
            var myModal = new bootstrap.Modal(document.getElementById('popupGridModal'));
            myModal.show();
        }
    </script>

    <script>
        function validatedata() {
            if (document.getElementById('<%= ddlDistrictName.ClientID %>').value == "00") {
                Message('Error', 'Please select District', 'error');
                document.getElementById('<%= ddlDistrictName.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlMandal.ClientID %>').value == "00") {
                Message('Error', 'Please select Mandal', 'error');
                document.getElementById('<%= ddlMandal.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlVillage.ClientID %>').value == "00") {
                Message('Error', 'Please select Village', 'error');
                document.getElementById('<%= ddlVillage.ClientID %>').focus();
                return false;
            }
            return true;
        }
    </script>

</asp:Content>
