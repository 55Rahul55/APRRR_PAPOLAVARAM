<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="test2.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.Test2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="../assets/css/all.min.css" />
    <link rel="stylesheet" href="../assets/css/flaticon.css" />
    <link rel="stylesheet" href="../assets/css/animate.min.css" />

    <link rel="stylesheet" href="../assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="../assets/css/slick.css" />
    <link rel="stylesheet" href="../assets/css/style.css" />
    <link rel="stylesheet" href="../assets/css/color.css" />
    <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/bootstrap/bootstrap.min.css" rel="stylesheet" />

   <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>

    <style>
        /*.container{
           text-align:center;
           
       }*/

        .gvRow td:first-child {
            display: none;
        }

        .gvAltRow td:first-child {
            display: none;
        }

        tr.gvHeader {
            display: none;
        }

        .gvHeader table thead th:first-child {
            display: none;
        }

        .gvHeader table tr:first-child {
            display: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <section class="contact-box">
                <div class="container-fluid">
                    <div class="card-style1">

                        <br />
                        <div class="container">
                            <div class="row" style="text-align: center;">
                                <div class="col-sm-3" style="text-align: center; font-weight: bold; font-size: x-large">
                                    <asp:Label runat="server">Input Percentage<span style="color: red">*</span>:
                                    </asp:Label>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-3" style="text-align: center;">
                                    <span style="text-align: center">
                                        <asp:TextBox ID="txtinput" runat="server" CssClass="form-control" /></span>

                                </div>
                                <br />
                                <br />
                                <div class="col-sm-3">
                                    <span>
                                        <asp:Button ID="btnsubmit" runat="server" Text="Submit" OnClick="btnsubmit_Click" Style="text-align: center; font-size: medium; font-weight: bold; background-color: forestgreen; color: white" /></span>
                                </div>
                                <br />
                                <br />
                            </div>

                        </div>
                    </div>
                    <div class="outer-wrapper">
                        <h4 class="formmainheading" style="text-align: center">Table 1</h4>

                        <asp:GridView ID="gvdata1" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" class="table table-bordered table-striped"
                            Width="100%" EmptyDataText="No Records Found" ShowFooter="true" CssClass="gvRow" HeaderStyle-CssClass="gvHeader" AlternatingRowStyle-CssClass="gvAltRow">
                            <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <tr>

                                            <th rowspan="2" colspan="1">S.No.</th>
                                            <th rowspan="2" colspan="1">Habitation </th>
                                            <th rowspan="1" colspan="3">PDF </th>
                                            <th rowspan="1" colspan="3">PAF </th>
                                        </tr>
                                        <tr>
                                            <th>SC</th>
                                            <th>ST</th>
                                            <th>Others</th>
                                            <th>SC</th>
                                            <th>ST</th>
                                            <th>Others</th>
                                        </tr>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <td>
                                            <asp:Label ID="Label23" runat="server" Text='<%# Eval("Sno")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label5" runat="server" Text='<%# Eval("HABITATION_NAME")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label6" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_SC")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label7" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_St")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label8" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_OTHERPDF")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label10" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PAF_SC")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label11" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PAF_St")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label12" runat="server" MaxLength="60" Width="150" Text='<%# Eval("PAF_OTHERPAF")%>'></asp:Label>
                                        </td>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <br />
                    <br />
                    <br />
                    <br />
                    <div class="outer-wrapper">

                        <h4 class="formmainheading" style="text-align: center">Draft Scheme Proforma</h4>
                        <div style="height: 500px; overflow: scroll;">
                            <asp:GridView ID="gridData" runat="server" ShowHeaderWhenEmpty="true" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                Width="100%" EmptyDataText="No Records Found" ShowFooter="true" OnPreRender="gridData_PreRender" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" AlternatingRowStyle-CssClass="gvAltRow">
                                <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField>

                                        <HeaderTemplate>
                                            <tr>

                                                <th rowspan="2">S.No.</th>
                                                <th rowspan="2">Habitation </th>
                                                <th rowspan="2">SES SL.NO </th>
                                                <th rowspan="2">Beneficiary Name </th>
                                                <th rowspan="2">Father's Name with Surname </th>
                                                <th rowspan="2">Family Members </th>
                                                <th rowspan="2">Relation </th>
                                                <th rowspan="2">Caste </th>
                                                <th rowspan="2">Ration card Number</th>
                                                <th colspan="2">Bank Account Details of PDFs/Majorsons/Major daughters </th>
                                                <th rowspan="2">Aadhar Number </th>
                                                <th rowspan="2">Land to land alloted to the PDFs in Ac.Cts</th>
                                                <th rowspan="2">One time sistance allowance @ Rs.36000/- per each PDF </th>
                                                <th rowspan="2">Transportation allowance Rs.50,000/- per each PDF</th>
                                                <th rowspan="2">Payment of cattle shed and petty shop Rs.25,000/- per PDF</th>
                                                <th rowspan="2">One-time amount to artisans and small traders Rs.25,000/- per each PDF</th>
                                                <th rowspan="2">One-time resettlement allowance rs.50,000/- per each PDF </th>
                                                <th rowspan="2">Choce of annuity Rs.500,000/- per each PDF </th>
                                                <th rowspan="2">Special provisions provided for SCc/STs Rs.50,000/- </th>
                                                <th rowspan="2">Fishing Rights involved</th>
                                                <th rowspan="2">Total R&R Benefits to be Sanctioned </th>
                                                <th rowspan="2">R&R Colont Location </th>
                                                <th rowspan="2">Option-1/2/3</th>
                                                <th rowspan="2">Remarks</th>

                                            </tr>
                                            <tr>
                                                <th>Name of the Bank</th>
                                                <th>Bank Account Number</th>

                                            </tr>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <td>
                                                <span>
                                                    <%# Container.DataItemIndex+0 %>
                                                </span>

                                            </td>

                                            <td>

                                                <asp:Label ID="Label5" runat="server" Text='<%# Eval("HABITATION_NAME")%>'></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" MaxLength="50" Width="150" Text='<%# Eval("ROWID")%>'></asp:Label>

                                            </td>

                                            <td>
                                                <asp:Label ID="Label7" runat="server" MaxLength="50" Width="150" Text='<%# Eval("Name")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label8" runat="server" MaxLength="50" Width="150" Text='<%# Eval("FATHER_NAME")%>'></asp:Label>
                                            </td>


                                            <td>
                                                <asp:Label ID="Label9" runat="server" MaxLength="50" Width="150" Text="Null"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label10" runat="server" MaxLength="50" Width="150" Text='<%# Eval("RelationDesc")%>'></asp:Label>
                                            </td>

                                            <td>

                                                <asp:Label ID="Label11" runat="server" MaxLength="50" Width="150" Text='<%# Eval("Caste")%>'></asp:Label>

                                            </td>
                                            <td>

                                                <asp:Label ID="Label12" runat="server" MaxLength="60" Width="150" Text='<%# Eval("Ration_Card")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="txtEast" runat="server" MaxLength="50" Width="150" Text='<%# Eval("NameOfTheBank")%>'></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="txtWest" runat="server" MaxLength="50" Width="150" Text='<%# Eval("BANK_ACCOUNT")%>'></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label13" runat="server" MaxLength="50" Width="150" Text='<%# Eval("AADHAR")%>'></asp:Label>
                                            </td>

                                            <td>
                                                <asp:Label ID="Label14" runat="server" MaxLength="50" Width="150" Text="Null"></asp:Label>
                                            </td>

                                            <td>
                                                <asp:Label ID="Label15" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_Allowance")%>'></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label16" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_Transport")%>'></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label17" runat="server" MaxLength="50" Width="150" Text='<%# Eval("cattle_payment")%>'></asp:Label>
                                            </td>

                                            <td>
                                                <asp:Label ID="Label18" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_tradesrs")%>'></asp:Label>
                                            </td>

                                            <td>
                                                <asp:Label ID="Label19" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_Resetellment")%>'></asp:Label>


                                            </td>
                                            <td>
                                                <asp:Label ID="Label20" runat="server" MaxLength="50" Width="150" Text='<%# Eval("PDF_Annuity")%>'></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label1" runat="server" MaxLength="50"
                                                    Width="150" Text='<%# Eval("SCST_allowance")%>'></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" MaxLength="50"
                                                    Width="150" Text="Null"></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label3" runat="server" MaxLength="50"
                                                    Width="150" Text="Null"></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label21" runat="server" MaxLength="50"
                                                    Width="150" Text="Null"></asp:Label>

                                            </td>
                                            <td>
                                                <asp:Label ID="Label22" runat="server" MaxLength="50"
                                                    Width="150" Text="Null"></asp:Label>

                                            </td>

                                            <td>
                                                <asp:Label ID="Label4" runat="server" MaxLength="50"
                                                    Width="150" Text="Null"></asp:Label>

                                            </td>


                                        </ItemTemplate>



                                    </asp:TemplateField>

                                </Columns>


                            </asp:GridView>
                        </div>
                    </div>

                </div>
                <div class="row" style="text-align: center;">
                    <div class="col-sm-3">
                        <label>Is Family As PAF / PDF <span style="color: red">*</span> :</label><br />
                        <br />
                        <asp:DropDownList runat="server" ID="DropDownList1" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">PAF</asp:ListItem>
                            <asp:ListItem Value="2">PDF</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="container" id="cid">
                        <div class="card-style1">
                            <h5 class="formmainheading" style="text-align: center">Appointment Details</h5>
                            <%-- <asp:HiddenField ID="hdnID" runat="server"  OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"/>
                            <asp:HiddenField ID="hdnProjectID" runat="server" />--%>

                            <div class="row">
                                <div style="height: 500px; overflow: scroll;">
                                    <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                        <asp:GridView ID="grdData2" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                            HorizontalAlign="Center" Font-Bold="True">
                                            <%--OnPreRender="grdData1_PreRender"--%>
                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="S.No." Visible="false" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowId" runat="server" Text="1" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Habitation" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhabitation" runat="server" Text="AA" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PDF-SC" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpdfsc" runat="server" Text="SC" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PDF-ST" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpdfst" runat="server" Text="ST" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PDF-Others" HeaderStyle-Width="220px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpdfothers" runat="server" Text="Others" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PAF-SC" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpafsc" runat="server" Text="PAFSC" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PAF-ST" HeaderStyle-Width="250px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpafst" runat="server" Text="PAFST" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PAF-Others" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpafothers" runat="server" Text="PAFSC" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px">
                                                    <ItemTemplate>
                                                        <asp:CheckBoxList runat="server" ID="chboxaction">
                                                            <%--<asp:ListItem Value="0">Select</asp:ListItem>--%>
                                                        </asp:CheckBoxList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>

                </div>




            </section>
        </div>


        <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>


    </form>
</body>
</html>



<asp:content id="Content1" contentplaceholderid="head" runat="server">
    <link href="../NewFiles/css/latest-style.css" rel="stylesheet" />
    <link href="../NewFiles/css/ui-toggle.css" rel="stylesheet" />
    <script src="../assets/js/jquery-3.6.0.min.js"></script>
    <link href="../assets/DatePicker.css" rel="stylesheet" />
    <link href="../NewFiles/css/ui-toggle.css" rel="stylesheet" />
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
    </style>

    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92 !important;
        }
    </style>


    <style type="text/css">
        .ui-datepicker-month, .ui-datepicker-year {
            color: #167f92;
        }

        /* .table > tbody > tr > td {
            padding: 0px !important;
        }*/

        .col-md-3 {
            width: 30% !important;
        }

        td label {
            margin-right: 15px;
        }

        .select2-container {
            width: 70% !important;
        }
    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            var age = "";
            $("#ContentPlaceHolder1_txtAge").datepicker({
                onSelect: function (value, ui) {
                    var today = new Date();
                    age = today.getFullYear() - ui.selectedYear;
                    $("#ContentPlaceHolder1_txtYearsofage").val(age + "Years");
                },
                showOtherMonths: true,
                changeMonth: true,
                changeYear: true,
                dateFormat: 'mm/dd/yy',
                maxDate: 0
            });


        });

    </script>

</asp:content>
<asp:content id="Content2" contentplaceholderid="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
    <section class="services-two">
        <div class="services-two__bg" style="background-image: url(../assets/images/shapes/services-two-shape-1.png);"></div>
        <div class="">
            <div class="inner-pages-common-box">
                <div class="container-fluid">
                    <div class="sub-common-box">
                        <!--tabs start here-->
                        <div class="tab-box">
                            <ul class="nav nav-pills" role="tablist">
                                <li class="nav-item">
                                    <a class="nav-link " href="LoomProfile.aspx"><i class="fa fa-angle-double-right"></i>
                                        Loom Profile</a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link active" runat="server" href="WaverProfile.aspx" target="_self"><i class="fa fa-angle-double-right"></i>
                                        Weaver Profile</a>
                                </li>

                                <li class="nav-item">
                                    <a class="nav-link" href="WorkerProfile.aspx"><i class="fa fa-angle-double-right"></i>Worker Profile</a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link" href="SocietyProfile.aspx"><i class="fa fa-angle-double-right"></i>Society Profile</a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link" href="MasterWeaverProfile.aspx"><i class="fa fa-angle-double-right"></i>Master Weaver Profile</a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link" href="handloom.aspx"><i class="fa fa-angle-double-right"></i>Geo Tagged Data</a>
                                </li>
                            </ul>
                            <br />
                            <!-- Tab panes -->
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <div class="tab-content">
                                        <div class="container-fluid tab-pane active" style="padding: 0px;">
                                            <div class="profile-box">
                                                <div class="profile-name">
                                                    <h4>Weaver Profile</h4>
                                                    <h5 class="txt-highlight">i.Weaver Details</h5>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-10">
                                                        <div class="row">
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">1.Aadhaar No<span style="color: red;">*</span> </label>
                                                                <%--<input type="text" class="form-control inputbox" />--%>
                                                                <asp:TextBox ID="txtAaddhar" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">2.Name of the Weaver <span style="color: red;">*</span> </label>
                                                                <%--<input type="text" class="form-control inputbox"/>--%>
                                                                <asp:TextBox ID="txtWeaverName" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">3.Department Weaver ID <span style="color: red;">*</span> </label>
                                                                <%-- <input type="text" class="form-control inputbox"/>--%>
                                                                <asp:TextBox ID="txtWaverId" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">4.Gender <span style="color: red;">*</span></label>
                                                                <%-- <div class="form-check form-check-inline">--%>
                                                                <%--<input class="form-check-input" type="radio" name="exampleRadios" id="exampleRadios1" value="a" checked>
                                                            <label class="form-check-label" for="exampleRadios1">Male </label>--%>

                                                                <asp:RadioButtonList ID="rdbgender" runat="server" CssClass="form-control" RepeatDirection="Horizontal">
                                                                    <asp:ListItem Value="rdbMale" Text="Male">Male</asp:ListItem>
                                                                    <asp:ListItem Value="rdbFemale" Text="Female">Female</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                                <%--</div>
                                                        <div class="form-check form-check-inline">
                                                            <%-- <input class="form-check-input" type="radio" name="exampleRadios" id="exampleRadios2" value="b">
                                                            <label class="form-check-label" for="exampleRadios2">Female </label>--%>


                                                                <%-- </div>--%>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">5.Community<span style="color: red;">*</span> </label>
                                                                <%--<input type="text" class="form-control inputbox" />--%>
                                                                <%--<asp:TextBox ID="txtCommunity" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                                <asp:DropDownList ID="ddlCommunity" runat="server" CssClass="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">6.Geo Tagged Loom Number<span style="color: red;">*</span> </label>
                                                                <%--<input type="text" class="form-control inputbox" />--%>
                                                                <asp:TextBox ID="txtLoomno" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">7.Loom Ownership<span style="color: red;">*</span></label>
                                                                <asp:RadioButtonList ID="rbnownership" runat="server" CssClass="form-control" RepeatDirection="Horizontal">
                                                                    <asp:ListItem Value="Own" Text="Owned">Owned</asp:ListItem>
                                                                    <asp:ListItem Value="Not" Text="Notowned">Not Owned</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                                <%--   </div>--%>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">8.Type of Loom<span style="color: red;">*</span> </label>
                                                                <%--<select class="form-control inputbox">
                                                            <option>-- Select --</option>
                                                            <option>Pit</option>
                                                            <option>Frame Loom</option>
                                                        </select>--%>
                                                                <asp:DropDownList ID="ddlLoomType" runat="server" CssClass="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">9.Weaver Working With<span style="color: red;">*</span> </label>
                                                                <%--<select class="form-control inputbox">
                                                            <option>-- Select --</option>
                                                            <option>Individual</option>
                                                            <option>Society</option>
                                                            <option>Master Weaver</option>
                                                        </select>--%>

                                                                <asp:DropDownList ID="ddlWaverwork" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlWaverwork_SelectedIndexChanged" AutoPostBack="true">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname" id="lblwrkname" runat="server">9.1.Master Weaver/Society Name<span style="color: red;">*</span> </label>
                                                                <%--<input type="text" class="form-control inputbox" />--%>
                                                                <asp:TextBox ID="txtWorkName" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>

                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">10.Date Of Birth<span style="color: red;">*</span> </label>
                                                                <%-- <input type="text" class="form-control inputbox datepicker" />--%>
                                                                <asp:TextBox ID="txtAge" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">Age as per Aadhaar<span style="color: red;">*</span> </label>
                                                                <asp:TextBox ID="txtYearsofage" ReadOnly="true" class="form-control" AutoComplete="off" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">11.Mobile Number<span style="color: red;">*</span> </label>
                                                                <%-- <input type="text" class="form-control inputbox" />--%>
                                                                <asp:TextBox ID="txtMobileNo" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname">12.Email ID(Optional)</label>
                                                                <%-- <input type="text" class="form-control inputbox" />--%>
                                                                <asp:TextBox ID="txtEmailId" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="profile-img-box text-center">
                                                            <%--<img src="./images/profile.jpg" class="profile-img">--%>
                                                            <img src="../NewFiles/images/profile.jpg" class="img-thumbnail" cssclass="img-thumbnail" height="150px" width="160px" />
                                                            <asp:FileUpload ID="imgdisplay" runat="server" CssClass="form-control" class="profile-img" />
                                                            <%--<asp:Button ID="btnUpload2" Text="Upload" runat="server" CssClass="btn btn-primary pull-left mt-2 mb-2" style="width:100%" />--%>
                                                            <asp:HiddenField ID="hdnupfileInvoicecopy" runat="server" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <br />


                                                <h5 class="txt-highlight">II.Residential Address</h5>
                                                <div class="row">
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Type of House <span style="color: red;">*</span></label>
                                                        <%--   <div class="form-check form-check-inline">--%>

                                                        <%-- <input class="form-check-input" type="radio" name="exampleRadios" id="exampleRadios5" value="e" checked>
                                                    <label class="form-check-label" for="exampleRadios1">Own House </label>--%>
                                                        <%-- <asp:RadioButton ID="rbnOwn" runat="server" Text="Own House" GroupName="House" />--%>
                                                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" CssClass="form-control" RepeatDirection="Horizontal">
                                                            <asp:ListItem Value="Own" Text="OwnHouse">Own House</asp:ListItem>
                                                            <asp:ListItem Value="Rent" Text="RentHouse">Rent House</asp:ListItem>
                                                        </asp:RadioButtonList>
                                                        <%--   </div>--%>
                                                    </div>

                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">H.No/Door No<span style="color: red;">*</span> </label>
                                                        <%-- <input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtHouseNo" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Street Name<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtStreetName" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">District <span style="color: red;">*</span></label>
                                                        <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control" AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Mandal<span style="color: red;">*</span></label>
                                                        <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Village <span style="color: red;">*</span></label>
                                                        <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-control">
                                                        </asp:DropDownList>
                                                    </div>


                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Pin Code<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtPinCode" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <!--row end-->
                                                <br />
                                                <h5 class="txt-highlight">III.Nethannaku Cheyutha Account details </h5>
                                                <div class="row">
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Name of the Bank<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>

                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Branch Name<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtBranchname" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>

                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">IFSC Code<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtIfscCode" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Savings Bank A/C No<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtBankAccountNo" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">RD-1 A/C No<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtRd1AccountNo" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">RD-2 A/C No<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtRd2AccountNo" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-6 mb-3">
                                                        <label class="labelname">Address Of The Branch<span style="color: red;">*</span> </label>
                                                        <%--<textarea type="text-a" class="form-control inputbox"></textarea>--%>
                                                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Style="height: 34px;" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <br />
                                                <!--row end-->
                                                <h5 class="txt-highlight">IV.Chenetha Mitra  Account details</h5>
                                                <div class="row">
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Name of the Bank<span style="color: red;">*</span> </label>
                                                        <%-- <input type="text" class="form-control inputbox" />--%>
                                                        <%--<asp:TextBox ID="txtNameofBank1" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlBankName" runat="server" CssClass="form-control">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Branch Name <span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtBranch1" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">Bank Account No<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtBankAccountNo2" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                    <div class="col-xs-12 col-sm-3 mb-3">
                                                        <label class="labelname">IFSC Code<span style="color: red;">*</span> </label>
                                                        <%--<input type="text" class="form-control inputbox" />--%>
                                                        <asp:TextBox ID="txtIfsccode2" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <!--row end-->
                                                <br />
                                                <h5 class="txt-highlight">V.Family Details</h5>
                                                <div class="row">
                                                    <div class="col-xs-12 col-sm-3 mb-1">
                                                        <label class="labelname">Total No.Of Family Members<span style="color: red">*</span></label>
                                                        <asp:TextBox ID="txtCount" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtCount_TextChanged" autocomplete="off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <!--table-responsive end-->

                                                <div class="form">
                                                    <%--<div class="row">
                                                        <div class="col-md-12">
                                                            <asp:Button ID="btnAdd" CssClass="btn btn-primary pull-right mt-2 mb-2" runat="server" Text="Add" OnClick="btnAdd_Click" />
                                                        </div>
                                                    </div>--%>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="table-responsive">
                                                                <asp:GridView ID="grdfamilydetails" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-primary sub_grid"
                                                                    Width="100%" EmptyDataText="No Records Found" OnRowDataBound="grdfamilydetails_RowDataBound">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                                                            <ItemStyle Width="5%" />
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Name of The Family Members">
                                                                            <ItemStyle Width="18%" />
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="RelationShip With Weaver">
                                                                            <ItemStyle Width="10%" />
                                                                            <ItemTemplate>
                                                                                <%--<asp:TextBox ID="txtRelationshipwithweaver" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                                                <asp:DropDownList ID="ddlRelationwithweaver" runat="server" CssClass="form-control">
                                                                                </asp:DropDownList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Age">
                                                                            <ItemStyle Width="6%" />
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Educational Qualification">
                                                                            <ItemStyle Width="11%" />
                                                                            <ItemTemplate>
                                                                                <%--<asp:TextBox ID="txtEducationqualification" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                                                <asp:DropDownList ID="ddlEducationalqualification" runat="server" CssClass="form-control">
                                                                                </asp:DropDownList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Aadhaar Number">
                                                                            <ItemStyle Width="15%" />
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtAaddharno" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Present Work">
                                                                            <ItemStyle Width="20%" />
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtPresentwork" runat="server" class="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Whether Member of any Weaver Society" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                                            <ItemStyle Width="15%" />
                                                                            <ItemTemplate>
                                                                                <asp:CheckBox ID="checkbox1" runat="server" />
                                                                                <%--<asp:RadioButton ID="rblyes" runat="server" value="1" Text="Yes" GroupName="Society" />
                                                                                <asp:RadioButton ID="rblno" runat="server" value="2" Text="No" GroupName="Society" />--%>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!--row end-->
                                                <br />
                                                <div class="form">
                                                    <div class="d-flex justify-content-between align-items-center">
                                                        <div class="">
                                                            <h5 class="txt-highlight">VI.Ancillary Workers attached to the Geo tagged loom</h5>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="table-responsive">
                                                                <asp:GridView ID="grdAncillary" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-primary sub_grid"
                                                                    Width="100%" EmptyDataText="No Records Found" OnRowDataBound="grdAncillary_RowDataBound">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="Label24" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Dept WorkerId">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtWorkerID" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Name of the  Worker">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtNameoftheworker" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Aadhaar Number">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Type of Ancillary work">
                                                                            <ItemTemplate>
                                                                                <%--<asp:TextBox ID="txtTypeofAncillarywork" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                                                                <asp:DropDownList ID="ddlTypeancillarywork" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlTypeancillarywork_SelectedIndexChanged">
                                                                                </asp:DropDownList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Work Type">
                                                                            <ItemTemplate>
                                                                                <asp:DropDownList ID="ddlworktype" runat="server" CssClass="form-control">
                                                                                </asp:DropDownList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Conversion Charges  (Wages)">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtConversionCharges" runat="server" class="form-control" Autocomplete="off"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Actions">
                                                                            <ItemTemplate>
                                                                                <asp:LinkButton ID="lnkRemove1" runat="server" class="btn btn-danger" Text="Delete" OnClick="lnkRemove1_Click"></asp:LinkButton>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                            <asp:Button ID="btnAncillary" CssClass="btn btn-primary pull-right mt-1" runat="server" Text="Add" OnClick="btnAncillaryAdd_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <!--row end-->
                                                <h5 class="txt-highlight">VII.Production Details</h5>
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <%--<h5 style="font-size: 18px; font-weight: 500;"><b></b></h5>--%>
                                                        <div class="row mt-3">
                                                            <div class="col-xs-12 col-sm-4 mb-3">
                                                                <label class="labelname txt-highlight">a.Varieties<span style="color: red">*</span></label>
                                                                <asp:DropDownList ID="ddlverieties" runat="server" CssClass="form-control" AutoPostBack="true"
                                                                    OnSelectedIndexChanged="ddlverieties_SelectedIndexChanged1">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-4 mb-3" id="txtgiproducts" runat="server" visible="false">
                                                                <label class="labelname">Telangana State G.I Products<span style="color: red">*</span></label>
                                                                <asp:DropDownList ID="ddlGIproducts" runat="server" CssClass="form-control"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-3 mb-3" id="cluster" runat="server" visible="false">
                                                                <label class="lblcluster">Cluster<span style="color: red">*</span></label>
                                                                <asp:DropDownList ID="ddlcluster" runat="server" CssClass="form-control">
                                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                                    <asp:ListItem Value="1">Cluster1</asp:ListItem>
                                                                    <asp:ListItem Value="2">Cluster2</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-xs-12 col-sm-3 mb-3" id="others" runat="server" visible="false">
                                                                <label class="lblothers">Others<span style="color: red">*</span></label>
                                                                <asp:DropDownList ID="ddlothers" runat="server" CssClass="form-control">
                                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                                    <asp:ListItem Value="1">Others1</asp:ListItem>
                                                                    <asp:ListItem Value="2">Others2</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <label class="labelname txt-highlight"><strong>b.Nature of Yarn</strong><span style="color: red">*</span></label>
                                                        <div class="row">

                                                            <div class="col-md-12">
                                                                <%-- <h5 style="font-size: 18px; font-weight: 500;"><b>1) Nature of Yarn</b></h5>--%>

                                                                <div class="table-responsive">
                                                                    <asp:GridView ID="gvYarn" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-primary sub_grid"
                                                                        Width="100%" EmptyDataText="No Records Found">

                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Sl.No">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="Label25" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                                                    <asp:Label ID="lblYarn" Visible="false" runat="server" Text='<%# Eval("ID") %>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderText="Type Of Yarn">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblYarn1" runat="server" Text='<%# Eval("Name") %>' />

                                                                                </ItemTemplate>

                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Warp(Kgs)">
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="checkbox2" runat="server" AutoPostBack="true" OnCheckedChanged="checkbox2_CheckedChanged" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Weft(Kgs)">
                                                                                <ItemTemplate>

                                                                                    <asp:CheckBox ID="checkbox3" runat="server" AutoPostBack="true" OnCheckedChanged="checkbox3_CheckedChanged" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <%-- onclick="CheckOne(this)"--%>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </div>

                                                            </div>
                                                            <!--table-responsive end-->
                                                        </div>
                                                        <!--table-responsive end-->

                                                        <div class="col-md-12">
                                                            <div class="form">
                                                                <div class="row">
                                                                    <div class="col-xs-12 col-sm-12">
                                                                        <%--<h5 style="font-size: 18px; font-weight: 500;"><b></b></h5>--%>
                                                                        <label class="labelname txt-highlight">c.Item wise Quantity and Value Per Month <span style="color: red">*</span></label>
                                                                    </div>
                                                                </div>
                                                                <br />
                                                                <div class="d-flex justify-content-between align-items-center">
                                                                    <div class="col-xs-12 col-sm-4 mb-1">
                                                                        <label class="labelname">Yarn Type<span style="color: red">*</span></label>
                                                                        <asp:RadioButtonList ID="rbnYarntype" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbnYarntype_SelectedIndexChanged" CssClass="form-control">
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-12">
                                                                    <div class="table-responsive">
                                                                        <asp:GridView ID="grditemquantity" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-primary sub_grid"
                                                                            Width="100%" EmptyDataText="No Records Found" OnRowDataBound="grditemquantity_RowDataBound">
                                                                            <Columns>
                                                                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                                                                    <ItemTemplate>
                                                                                        <asp:Label ID="Label26" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Product Name">
                                                                                    <ItemTemplate>
                                                                                        <asp:DropDownList ID="ddlProductname" AutoPostBack="true" OnSelectedIndexChanged="ddlProductname_SelectedIndexChanged" runat="server" CssClass="form-control">
                                                                                        </asp:DropDownList>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Name of the item">
                                                                                    <ItemTemplate>
                                                                                        <asp:DropDownList ID="ddlNameoftheitem" runat="server" CssClass="form-control">
                                                                                        </asp:DropDownList>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Quantity(Kgs)">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Value/Month(Rs.)">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtValue" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Actions" ItemStyle-HorizontalAlign="Center">
                                                                                    <ItemTemplate>
                                                                                        <asp:LinkButton ID="lnkRemove" runat="server" class="btn btn-danger" Text="Delete"></asp:LinkButton>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </div>
                                                                    <asp:Button ID="btnItemquanitity" CssClass="btn btn-primary pull-right mt-1" runat="server" Text="Add" OnClick="btnItemquanitity_Click" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <!--table-responsive end-->
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-md-4">
                                                            <label class="labelname">Monthly Family Income from the profession(Rs.)<span style="color: red;">*</span> </label>
                                                            <%--<input type="text" class="form-control inputbox" />--%>
                                                            <asp:TextBox ID="txtMonthlyIncome" runat="server" CssClass="form-control" Autocomplete="off"></asp:TextBox>
                                                        </div>
                                                        <div class="col-sm-4"></div>
                                                        <div class="col-sm-4">
                                                            <%--<button type="button" class="btn btn-info btn-block">SUBMIT</button>--%>
                                                            <asp:Button ID="btnsub" CssClass="btn btn-primary pull-right" runat="server" Text="SUBMIT"
                                                                OnClick="btnsub_Click" Style="margin-top: 20px;" />
                                                            <asp:Label ID="lblmsg" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="rbnYarntype" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <!--row end-->

                        </div>
                        <!--profile-box end-->
                    </div>
                </div>
            </div>
        </div>
    </section>
    <!--Weaver end-->
    <%--<script type="text/javascript">

        $(document).ready(function () {

            var formfield = $('#formfield');

            $("#txtCount").change(function () {
                var count = $("#txtCount");

                var selectednuber = $('#txtCount').val();
                //$("#lblrpttype").text(selectedtext);

                var initial_value;
                for (let initial_value = 0; initial_value < selectednuber; initial_value++) {


                }



            });


        });

        //$(function () {
        //  



        //});




        function add() {



            var newField = document.createElement('grdfamilydetails');
           // newField.setAttribute('type', 'text');
            //newField.setAttribute('name', 'text');
            newField.setAttribute('class', 'form-control');
            newField.setAttribute('size', 50);
            newField.setAttribute('placeholder', 'Optional Field');
            formfield.appendChild(newField);




        }

        function remove() {
            var input_tags = formfield.getElementsByTagName('grdfamilydetails');
            if (input_tags.length > 2) {
                formfield.removeChild(input_tags[(input_tags.length) - 1]);
            }
        }


    </script>--%>
    <%-- script for hiding main menu starts --%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('.main-header-two__bottom').hide();
            //$('.services-two').css("padding", "50px 0px 0px !important");
            $('.services-two').css({ 'padding': '50px 0px 0px !important' });
        });
    </script>
    <script type="text/javascript">
        const { hide } = require("@popperjs/core");
        function check() {
            if ($('#ContentPlaceHolder1_gvYarn_checkbox1_0').is(':checked')) {  //txt1 txt2

                $('#ContentPlaceHolder1_gvYarn_checkbox2_0').attr('disabled', false);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_0').attr('disabled', false);
            }
            else if ($('#ContentPlaceHolder1_gvYarn_checkbox1_0').is(':unchecked')) {
                //$('#ContentPlaceHolder1_gvYarn_checkbox2_0').selectable(false);
                //$('#ContentPlaceHolder1_gvYarn_checkbox3_0').selectable(false);
                $('#ContentPlaceHolder1_gvYarn_checkbox2_0').attr('disabled', true);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_0').attr('disabled', true);

            }
            if ($('#ContentPlaceHolder1_gvYarn_checkbox1_1').is(':checked')) {  //txt1 txt2

                $('#ContentPlaceHolder1_gvYarn_checkbox2_1').attr('disabled', false);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_1').attr('disabled', false);
            }
            else if ($('#ContentPlaceHolder1_gvYarn_checkbox1_1').is(':unchecked')) {
                $('#ContentPlaceHolder1_gvYarn_checkbox2_1').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox3_1').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox2_1').attr('disabled', true);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_1').attr('disabled', true);
            }
            if ($('#ContentPlaceHolder1_gvYarn_checkbox1_2').is(':checked')) {  //txt1 txt2

                $('#ContentPlaceHolder1_gvYarn_checkbox2_2').attr('disabled', false);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_2').attr('disabled', false);
            }
            else if ($('#ContentPlaceHolder1_gvYarn_checkbox1_2').is(':unchecked')) {
                $('#ContentPlaceHolder1_gvYarn_checkbox2_2').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox3_2').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox2_2').attr('disabled', true);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_2').attr('disabled', true);
            }
            if ($('#ContentPlaceHolder1_gvYarn_checkbox1_3').is(':checked')) {  //txt1 txt2

                $('#ContentPlaceHolder1_gvYarn_checkbox2_3').attr('disabled', false);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_3').attr('disabled', false);
            }
            else if ($('#ContentPlaceHolder1_gvYarn_checkbox1_3').is(':unchecked')) {
                $('#ContentPlaceHolder1_gvYarn_checkbox2_3').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox3_3').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox2_3').attr('disabled', true);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_3').attr('disabled', true);
            }
            if ($('#ContentPlaceHolder1_gvYarn_checkbox1_4').is(':checked')) {  //txt1 txt2

                $('#ContentPlaceHolder1_gvYarn_checkbox2_4').attr('disabled', false);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_4').attr('disabled', false);
            }
            else if ($('#ContentPlaceHolder1_gvYarn_checkbox1_4').is(':unchecked')) {
                $('#ContentPlaceHolder1_gvYarn_checkbox2_4').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox3_4').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox2_4').attr('disabled', true);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_4').attr('disabled', true);
            }
            if ($('#ContentPlaceHolder1_gvYarn_checkbox1_5').is(':checked')) {  //txt1 txt2

                $('#ContentPlaceHolder1_gvYarn_checkbox2_5').attr('disabled', false);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_5').attr('disabled', false);
            }
            else if ($('#ContentPlaceHolder1_gvYarn_checkbox1_5').is(':unchecked')) {
                $('#ContentPlaceHolder1_gvYarn_checkbox2_5').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox3_5').val("");
                $('#ContentPlaceHolder1_gvYarn_checkbox2_5').attr('disabled', true);
                $('#ContentPlaceHolder1_gvYarn_checkbox3_5').attr('disabled', true);
            }

        }
    </script>
    <%-- script for hiding main menu ends --%>
</asp:content>


