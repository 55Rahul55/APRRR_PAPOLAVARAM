<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HhsApprovedBenficiary_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.HhsApprovedBenficiary_V3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../assets/js/jquery.3.6.0.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/canvas/jquery-3.6.0.min.js" type="text/javascript"></script>
    <link href="../assets/canvas/DatePicker.css" rel="stylesheet" />
    <link href="../assets/canvas/bootstrap.min.css" rel="stylesheet" />

    <%--closing scripts--%>
    <script src="../assets/css/Datepicker.js"></script>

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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <br />
    <br />
    <br />
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <%--style="align-items: center"--%>
                <asp:HiddenField ID="hnduserId" runat="server" />
                <asp:HiddenField ID="hdnDist" runat="server" />
                <asp:HiddenField ID="hdnMandal" runat="server" />

                        <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" style="margin-left:1300px;" CssClass="btn btn-success pull-Center" Text="Back" />
                <div  style="padding-left:600px;">
                <h5 class="formmainheading side" style="align-items: center;">Approved GSWS Data</h5>
                </div>
                <div class="row">
                    <div class="col-sm-4">
                        <label style="padding-left:100px;">Villages<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlVillages" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlVillages_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                    </div>
                    
                </div>
                <div class="row">
                    <%-- ProjectID,	RequisitionID,	PNID,	PNDate,MemberID,	DistrictID,	MandalID,	VillageID,	HHID,	CITIZEN_NAME,	DOB_DT,	UID_NUM,	
IS_MRO_Conformed,	MRO_Conformed_Date,	MRO_USERID,	MRO_Remarks,	IS_PA_Conformed,	PA_Conformed_Date,	PA_USERID,	PA_Remarks--%>
                    <asp:GridView ID="GrdHhsapprovedben" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" HorizontalAlign="Center" OnPreRender="GrdHhsapprovedben_PreRender">
                        <Columns>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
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

                            <asp:TemplateField HeaderText="User Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblUid" Text='<%# Eval("UID_NUM") %>' ItemStyle-Width="120"></asp:Label>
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
                </div>
            </div>
        </div>
    </section>

    <script type="text/javascript">
        function validation() {
            var Village = $("#ContentPlaceHolder1_ddlVillages").val();
            if (Village == "00" || Village == undefined || Village == null) {
                Message('Error', 'Please Select Village', 'error');
                $("#ContentPlaceHolder1_ddlVillages").val("");
                $("#ContentPlaceHolder1_ddlVillages").focus();
                return false;
            }
        }
    </script>
</asp:Content>
