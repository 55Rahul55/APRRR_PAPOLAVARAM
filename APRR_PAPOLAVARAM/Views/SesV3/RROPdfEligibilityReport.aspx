<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="RROPdfEligibilityReport.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.RROPdfEligibilityReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <link rel="stylesheet" href="/APRR/assets/css/all.min.css" />
    <link rel="stylesheet" href="/APRR/assets/css/flaticon.css" />
    <link rel="stylesheet" href="/APRR/assets/css/animate.min.css" />
    <link href="/APRR/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="/APRR/assets/css/jquery.fancybox.min.css" />
    <link rel="stylesheet" href="/APRR/assets/css/perfect-scrollbar.css" />
    <link rel="stylesheet" href="/APRR/assets/css/slick.css" />
    <link rel="stylesheet" href="/APRR/assets/css/style.css" />
    <link rel="stylesheet" href="/APRR/assets/css/responsive.css" />
    <link rel="stylesheet" href="/APRR/assets/css/color.css" />
    <%--<link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="../assets/css/latest-style.css" rel="stylesheet" />--%>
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

        .buttons {
            float: inherit;
        }

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }

        .modal {
            --bs-modal-width: 1000px !important;
        }

        .fade:not(.show) {
            opacity: initial !important;
        }


        .fade {
            background-color: rgba(0,0,0,0.5) !important;
        }

        .card-style1 {
            padding: 0px;
        }

        .dataTables_filter label {
            display: flex;
            margin-right: 10px;
            margin-top: 3px;
        }

        .dataTables_length {
            margin-top: 4px;
        }
        table.table.table-bordered{
            margin-bottom:0px !important
        }


         .dataTables_scrollHead table thead tr th:nth-child(4){
            min-width:86px !important;
        }
          .dataTables_scrollHead table thead tr th:nth-child(6){
            min-width:54px !important;
        }
           .dataTables_scrollHead table thead tr th:nth-child(7){
            min-width:252px !important;
        }
              .dataTables_scrollHead table thead tr th:nth-child(8){
            min-width:51px !important;
        }
              .dataTables_scrollHead table thead tr th:nth-child(9){
            min-width:40px !important;
        }



        .dataTables_scrollHead table thead tr th:nth-child(10){
            min-width:250px !important;
        }
           .dataTables_scrollBody table tbody tr td:nth-child(7){ 
            min-width:150px !important;
        }
         .dataTables_scrollBody table tbody tr td:nth-child(10){
            min-width:250px !important;
        }
          @media (min-width: 1200px) {        
            
             .logo-info-bar-wrap {
                height: 114px !important;
            }
        }
         nav > div > ul > li {
    
    line-height: 1.7rem !important;
  
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">InEligibility PDF Report</h5>
                </div> 
                <%--<div style="margin-left:87% !important;margin-top:5px !important">
                   <asp:Button ID="btnexcel" runat="server" CssClass="btn btn-success"  Text="Export to Excel" OnClick="btnexcel_Click" /><%--OnClick="btnexcel_Click"
                </div>--%>  
                <div class="" style="overflow: auto; width: 100%">
                    <asp:GridView ID="gvRROeligiblePdfRpt" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered tbldatatable" HorizontalAlign="Center" Visible="true">
                        <%--HABITATION_NAME	NAME	DATE_OF_BIRTH	GENDER	CASTEID	Caste	SUB_CASTEID	SUBCASTE	AADHAR	RATION_CARD	OCCUPATIONID	OCCUPATION	RELATIONID	RELATIONDESC
                            EDUCATION_QUALIFICATIONID	EDUCATIONQUALIFICATION	PHONE_NUMBER	IS_BANK_DETAILS_AVAILABLE	NAME_OF_BANK	NAME_OF_BANK_BRANCH	BANK_ACCOUNT	IFSC
                            FATHER_NAME	MOTHER_NAME	MARRIED_STATUS	FAMILY_REMARKS	SKILLS_REQUIRED	SKILLS_KNOWN	TRIBAL_TYPE	TRIBAL_OPTION	PREFERTO_HABITATIONS	PREFERTO_COLONY	PANCHAYAT_REMARKS
                            PANCHAYAT_DR_NO	HOUSE_TAX_ASSESSMENT_NO	ELECTRICITY_CONSUMER_NO	HOUSE_CONDITION	HouseTypeDesc	CATTLSEHED	ANNUAL_INCOME_FAMILY	CATTLE_LIST_ARRY	PREFERTO_MANDAL
                            IS_MARRIAGE_CERT_AVAILABLE	IS_PDF_PAF	IS_PS_CONFIRM	PS_CONFIRMED_DATE	PS_USER_ID	IS_MRO_CONFIRM	MRO_CONFIRMED_DATE	MRO_USERID	IS_RRO_CONFIRM	RRO_CONFIRMED_DATE
                            RRO_USER_ID	ROWID	IS_DRIVING_LICENSE_AVAILABLE	IS_SCHOOL_TC_AVAILABLE	IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE	IS_MARKS_LIST_AVAILABLE	IS_PAN_AVAILABLE	IS_PASSPORT_AVAILABLE
                            IS_PRETTY_KIRANA_SHOP_AVAILABLE	IS_TOILET_AVAILABLE	IS_KITCHEN_AVAILABLE	IS_TREES_AVAILABLE	ANY_OTHER_ASSETS	IS_DISABLED_PERSON	IS_VOTERCARD_AVAILABLE
                            IS_Residing_inthesameDoornumber	ResidingSince	OtherResidingAddress	Members_GroupedDate_ByPS	SURVEY_NUMBER	SUB_DIVISION	TYPES_OF_DISABILITY	SADAREM_NUMBER	VOTER_ID
                            DRIVING_LICENSE_NUMBER	PAN_NUMBER	PASSPORT_NUMBER	IS_HAVING_TRADE_OR_BUSINESS	TYPE_OF_BUSINESS	BUSINESS_DESCRIPTION	IS_OWNER_OR_TENANT	AREA_OF_BUSINESSROOM	CREATED_BY
                            CREATED_DATE	UPDATED_BY	UPDATED_DATE	ISACTIVE	FamilymemberID	MRO_Remarks	RRO_Remarks	Eligibility	Death_Status	Entitlement_Description	AnnuityOptionDesc	HOUSE_FILE--%>

                        <Columns>                            
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                            

                            <asp:TemplateField HeaderText="Beneficiary NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAME" Text='<%# Eval("NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                                                
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="FATHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFatherName" Text='<%# Eval("FATHER_NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="GENDER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblGENDER" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="RELATION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRELATIONDESC" Text='<%# Eval("RELATIONDESC") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="AGE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAge" Text='<%# Eval("DATE_OF_BIRTH") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SCHOOL MARK LIST/ TC" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMarkLst_TC" Text='<%# Eval("IS_SCHOOL_TC_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MARRIED STATUS" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMarriedStatus" Text='<%# Eval("MARRIED_STATUS") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CASTE" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCaste" Text='<%# Eval("Caste") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>
                            <%--  By RRR--%>
                            <asp:TemplateField HeaderText="SUBCASTE" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSUBCASTE" Text='<%# Eval("SUBCASTE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="HOUSE TYPE" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHouseTypeDesc" Text='<%# Eval("HouseTypeDesc") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DOOR NO/ HOUSE TAX ASSESSMENT NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHOUSE_TAX_ASSESSMENT_NO" Text='<%# Eval("HOUSE_TAX_ASSESSMENT_NO") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="PETTY KIRANA SHOP (Y/N)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_PRETTY_KIRANA_SHOP_AVAILABLE" Text='<%# Eval("IS_PRETTY_KIRANA_SHOP_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>     
                            <asp:TemplateField HeaderText="CATTLE SHED" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCATTLESHED	" Text='<%# Eval("CATTLSEHED") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="FAMILY ANNUAL INCOME" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblANNUAL_INCOME_FAMILY	" Text='<%# Eval("ANNUAL_INCOME_FAMILY") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="RATION CARD" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRATION_CARD" Text='<%# Eval("RATION_CARD") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="AADHAAR" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAADHAR" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="VOTER ID" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVOTER_ID" Text='<%# Eval("VOTER_ID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="OCCUPATION" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblOCCUPATION" Text='<%# Eval("OCCUPATION") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="IS DISABLED PERSON" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_DISABLED_PERSON" Text='<%# Eval("IS_DISABLED_PERSON") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="IS BANK DETAILS AVAILABLE" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_BANK_DETAILS_AVAILABLE" Text='<%# Eval("IS_BANK_DETAILS_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="NAME OF BANK" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAME_OF_BANK" Text='<%# Eval("NAME_OF_BANK") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="NAME OF BANK BRANCH" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAME_OF_BANK_BRANCH" Text='<%# Eval("NAME_OF_BANK_BRANCH") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="BANK ACCOUNT" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBANK_ACCOUNT" Text='<%# Eval("BANK_ACCOUNT") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="IFSC" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIFSC" Text='<%# Eval("IFSC") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="PHOTOGRAPH OF RESIDENCY" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHOUSE_FILE" Text='<%# Eval("HOUSE_FILE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRRO_Remarks" Text='<%# Eval("RRO_Remarks") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="Entitlement Description	" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblEntitlement_Description" Text='<%# Eval("Entitlement_Description") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>   
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Annuity Option Desc" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAnnuityOptionDesc	" Text='<%# Eval("AnnuityOptionDesc") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Eligibility	" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblEligibility" Text='<%# Eval("Eligibility") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate> 
                                    </asp:TemplateField>                                    
                        </Columns>

                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <FooterStyle BackColor="#006699" ForeColor="White" />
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
    <script src="../../assets/assets/js/jquery-3.6.0.min.js"></script>  
    <style>
        .table.table-bordered * {
            font-size: 12px !important;
        }
    </style>   
</asp:Content>
