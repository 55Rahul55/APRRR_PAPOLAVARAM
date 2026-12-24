<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="OldBrownDataDashboard.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.OldBrownDataDashboard" EnableEventValidation="false" %>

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
            font-size: 1px !important;
            font-weight: bold !important;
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

            <div class="content-box">
                <div class="container-fluid ">
                    <div class="card-style1" style="padding: 3%;">
                        <br />
                        <%-- <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-warning pull-right" />--%>
                        <div class="row">
                            <div class="d-md-flex justify-content-between">
                                <h5 class="formmainheading" style="text-align: center;">&nbsp;&nbsp;
                               Details of 54 Submerged Village Awardees in Somasila Project                                 
                                </h5>
                            </div>
                        </div>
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
                                <asp:Button ID="btnSubmit" runat="server" Text="Get Details" CssClass="btn btn-success" OnClientClick="return validatedata()" OnClick="btnSubmit_Click" />

                            </div>
                        </div>

                        <div style="margin-left: 90% !important; margin-top: 5px !important">
                            <asp:Button ID="btnexcel" runat="server" CssClass="btn btn-success" Text="Export to Excel" Visible="false" OnClick="btnexcel_Click" />
                        </div>
                        <br />

                        <div class=" " runat="server" id="div2" style="overflow: auto;">



                            <asp:GridView ID="OldHabitationgrid" ShowHeaderWhenEmpty="true" runat="server" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered "
                                HorizontalAlign="Center" ShowFooter="true" EmptyDataText="No Records Fonud">

                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <thead>
                                                <tr>
                                                   
                                                    <th rowspan="2">S.No</th>
                                                    <th rowspan="2">District Name</th>
                                                    <th rowspan="2">Mandal Name</th>
                                                    <th rowspan="2">Revenue Village</th>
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

                                                </tr>

                                            </thead>
                                        </HeaderTemplate>
                                        <ItemTemplate>

                                            <tr>

                                                <td style="text-align: center">
                                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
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

                                            </tr>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>

                                <EmptyDataTemplate>
                                    <div>NO RECORDS FOUND</div>
                                </EmptyDataTemplate>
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
</asp:Content>
