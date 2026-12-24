<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Polavaram_Data_Search.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.Polavaram_Data_Search" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        #ContentPlaceHolder1_gd_SearchData_Ses tbody tr:first-child{
            vertical-align:middle;
            font-size:small;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box" style="background: #fff;">
        <div class="container">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Polavaram Data Search</h5>
                </div>
                <br />
                <br />
                <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblSearchIn" runat="server" Text="Search In" Style="font-weight: bold;"></asp:Label>
                        <asp:DropDownList ID="ddlSearchIn" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="0"></asp:ListItem>
                            <asp:ListItem Text="HHS MASTER" Value="1"></asp:ListItem>
                            <asp:ListItem Text="SES SURVEY COMPLETED" Value="2"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="Label4" runat="server" Text="Search by" Style="font-weight: bold;"></asp:Label>
                        <asp:DropDownList ID="ddlSearchList" runat="server" CssClass="form-control">
                            <asp:ListItem Text="-- Select --" Value="0"></asp:ListItem>
                            <asp:ListItem Text="HHSID" Value="1"></asp:ListItem>
                            <asp:ListItem Text="AADHAR" Value="2"></asp:ListItem>
                            <asp:ListItem Text="NAME" Value="3"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="Label1" runat="server" Text="Search Value" Style="text-align: left; font-weight: bold;"></asp:Label><br />
                        <asp:TextBox ID="txthhsid" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="col-md-3">
                        <br />
                        <asp:Button ID="btnget" runat="server" Text="GET" CssClass="btn btn-success" OnClick="btnget_Click" />
                    </div>
                </div>
                <div runat="server" id="divnew" style="overflow: scroll;">
                    <asp:GridView runat="server" ID="gd_SearchData"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" CssClass="ContentPlaceHolder1_gd_SearchData table table-bordered table-bordered"
                        OnPreRender="gd_SearchData_PreRender">
                        <Columns>
                            <asp:TemplateField HeaderText="SNO" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblsachivalayamcode" Text='<%# Eval("Sno")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="DISTRICT ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsachicode" Text='<%# Eval("DistrictID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MANDAL ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclusterid" Text='<%# Eval("MandalID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="VILLLAGE ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclustername" Text='<%# Eval("VillageID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MANDAL NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhouseholdid" Text='<%# Eval("MANDAL_NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SACHIVALAYAM CODE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblname" Text='<%# Eval("SACHIVALAYAM_CODE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SACHIVALAYAM NAME " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblgender" Text='<%# Eval("SACHIVALAYAM_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblaadhar" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HOSEHOLD ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldob" Text='<%# Eval("HOSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GENDER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="AADHAR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF BIRTH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("DOB") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="AGE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Age") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CASTE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("CASTE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SUB CASTE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("SUB_CASTE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RC NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("RC_NO") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="OCCUPATION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("OCCUPATION") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RELATION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("RELATION") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="EDUCATION QUALIFICATION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("EDUCATION_QUALIFICATION") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PHONE NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("PHONE_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME OF BANK" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("NAME_OF_BANK") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME OF BANK BRANCH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("NAME_OF_BANK_BRANCH") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BANK ACCOUNT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("BANK_ACCOUNT") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IFSC" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("IFSC") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FATHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("FATHER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MOTHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("MOTHER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PANCHAYAT DR NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("panchayat_dr_no") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HOUSE TAX ASSESSMENT NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("house_tax_assessment_no") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ELECTRICITY CONSUMER NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("electricity_consumer_no") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HOUSE CONDITION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("house_condition") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ANNUAL INCOME FAMILY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("annual_income_family") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FAMILY MEMBER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Family_Member_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DEATH STATUS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Death_Status") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF DEATHS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("DateofDeath") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF MARRIAGE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("DateofMarriage") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ALTERNATIVE CONTACT NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Alternative_ContactNumber") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS SES SURVEY COMPLETED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Is_Ses_Survey_Completed") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="INDIVIDUAL HHS MEMBER REF ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Individual_HHSMemberRefID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER_ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("CLUSTER_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER_NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("CLUSTER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="VOLUNTEER_NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("VOLUNTEER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="VOLUNTEER_MOBILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("VOLUNTEER_MOBILE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CreatedDate" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("CreatedDate") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>



                        </Columns>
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
                <div runat="server" id="divSesData" style="overflow: scroll;">
                    <asp:GridView runat="server" ID="gd_SearchData_Ses"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" CssClass="ContentPlaceHolder1_gd_SearchData_Ses table table-bordered table-bordered"
                        OnPreRender="gd_SearchData_Ses_PreRender">
                        <Columns>
                            <asp:TemplateField HeaderText="DISTRICTID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblDISTRICTID" Text='<%# Eval("DISTRICTID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="MANDAL ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMANDALID" Text='<%# Eval("MANDALID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="VILLAGE ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVILLAGEID" Text='<%# Eval("VILLAGEID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHABITATIONNAME" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHOUSEHOLDID" Text='<%# Eval("HOUSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAME" Text='<%# Eval("NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GENDER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblGENDER" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CASTE ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCASTEID" Text='<%# Eval("CASTEID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SUB CASTE ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSUBCASTEID" Text='<%# Eval("SUB_CASTEID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="AADHAR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAADHAR" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RATION_CARD" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRATION_CARD" Text='<%# Eval("RATION_CARD") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="OCCUPATIONID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblOCCUPATIONID" Text='<%# Eval("OCCUPATIONID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS DISABLED PERSON" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblISDISABLEDPERSON" Text='<%# Eval("IS_DISABLED_PERSON") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RELATION ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRELATIONID" Text='<%# Eval("RELATIONID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="EDUCATION QUALIFICATION ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblEDUCATIONQUALIFICATIONID" Text='<%# Eval("EDUCATION_QUALIFICATIONID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PHONE NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPHONENUMBER" Text='<%# Eval("PHONE_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS BANK DETAILS AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblISBANKDETAILSAVAILABLE" Text='<%# Eval("IS_BANK_DETAILS_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME OF BANK" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAMEOFBANK" Text='<%# Eval("NAME_OF_BANK") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME OF BANK BRANCH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNAMEOFBANKBRANCH" Text='<%# Eval("NAME_OF_BANK_BRANCH") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BANK ACCOUNT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBANKACCOUNT" Text='<%# Eval("BANK_ACCOUNT") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IFSC" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIFSC" Text='<%# Eval("IFSC") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FATHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFATHERNAME" Text='<%# Eval("FATHER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MOTHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMOTHERNAME" Text='<%# Eval("MOTHER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MARRIED_STATUS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMARRIEDSTATUS" Text='<%# Eval("MARRIED_STATUS") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS MARRIAGE CERT AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblISMARRIAGECERTAVAILABLE" Text='<%# Eval("IS_MARRIAGE_CERT_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SKILLS KNOWN" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSKILLS_KNOWN" Text='<%# Eval("SKILLS_KNOWN") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PANCHAYAT DR NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPANCHAYAT_DR_NO" Text='<%# Eval("PANCHAYAT_DR_NO") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HOUSE TAX ASSESSMENT NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHOUSE_TAX_ASSESSMENT_NO" Text='<%# Eval("HOUSE_TAX_ASSESSMENT_NO") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ELECTRICITY CONSUMER NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblELECTRICITY_CONSUMER_NO" Text='<%# Eval("ELECTRICITY_CONSUMER_NO") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HOUSE CONDITION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHOUSE_CONDITION" Text='<%# Eval("HOUSE_CONDITION") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CATTELS EHED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCATTLSEHED" Text='<%# Eval("CATTLSEHED") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ANNUAL INCOME FAMILY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblANNUAL_INCOME_FAMILY" Text='<%# Eval("ANNUAL_INCOME_FAMILY") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS VOTERCARD AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_VOTERCARD_AVAILABLE" Text='<%# Eval("IS_VOTERCARD_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS DRIVING LICENSE AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_DRIVING_LICENSE_AVAILABLE" Text='<%# Eval("IS_DRIVING_LICENSE_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS SCHOOL TC AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_SCHOOL_TC_AVAILABLE" Text='<%# Eval("IS_SCHOOL_TC_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS ANYOTHER STUDYCERTIFICATE AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE" Text='<%# Eval("IS_ANYOTHER_STUDYCERTIFICATE_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS MARKS LIST AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_MARKS_LIST_AVAILABLE" Text='<%# Eval("IS_MARKS_LIST_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS PAN AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_PAN_AVAILABLE" Text='<%# Eval("IS_PAN_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS PASSPORT AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_PSSPORT_AVAILABLE" Text='<%# Eval("IS_PASSPORT_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS PRETTY KIRANA SHOP AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_PRETTY_KIRANA_SHOP_AVAILABLE" Text='<%# Eval("IS_PRETTY_KIRANA_SHOP_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS TOILET AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_TOILET_AVAILABLE" Text='<%# Eval("IS_TOILET_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS KITCHEN AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_KITCHEN_AVAILABLE" Text='<%# Eval("IS_KITCHEN_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS TREES AVAILABLE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_TRESS_AVAILABLE" Text='<%# Eval("IS_TREES_AVAILABLE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ANY OTHER ASSETS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblANY_OTHER_ASSETS" Text='<%# Eval("ANY_OTHER_ASSETS") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF BIRTH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDATEOFBIRTH" Text='<%# Eval("DATEOFBIRTH") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS RESIDING SAME DOOR NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_Residing_inthesameDoornumber" Text='<%# Eval("IS_Residing_inthesameDoornumber") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RESIDING SAME DOOR NUMBER SINCE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblResidinginsameDoornumbersince" Text='<%# Eval("ResidinginsameDoornumbersince") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="OTHER RESIDING ADDRESS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblOtherResidingAddress" Text='<%# Eval("OtherResidingAddress") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TYPES OF DISABILITY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblTYPES_OF_DISABILITY" Text='<%# Eval("TYPES_OF_DISABILITY") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SADAREM NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSADAREM_NUMBER" Text='<%# Eval("SADAREM_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="VOTER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVOTER_ID" Text='<%# Eval("VOTER_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DRIVING LICENSE NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDRIVING_LICENSE_NUMBER" Text='<%# Eval("DRIVING_LICENSE_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PAN NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPAN_NUMBER" Text='<%# Eval("PAN_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PASSPORT NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPASSPORT_NUMBER" Text='<%# Eval("PASSPORT_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS HAVING TRADE OR BUSINESS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_HAVING_TRADE_OR_BUSINESS" Text='<%# Eval("IS_HAVING_TRADE_OR_BUSINESS") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TYPE OF BUSINESS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblTYPE_OF_BUSINESS" Text='<%# Eval("TYPE_OF_BUSINESS") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BUSINESS DESCRIPTION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBUSINESS_DESCRIPTION" Text='<%# Eval("BUSINESS_DESCRIPTION") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS OWNER OR TENANT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIS_OWNER_OR_TENANT" Text='<%# Eval("IS_OWNER_OR_TENANT") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="AREA OF BUSINESSROOM" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAREA_OF_BUSINESSROOM" Text='<%# Eval("AREA_OF_BUSINESSROOM") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DEATH STATUS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDeath_Status" Text='<%# Eval("Death_Status") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF DEATH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDateofDeath" Text='<%# Eval("DateofDeath") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF MARRIAGE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDateofMarriage" Text='<%# Eval("DateofMarriage") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ALTERNATIVE CONTACT NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAlternative_ContactNumber" Text='<%# Eval("Alternative_ContactNumber") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SURVEY STAGE COMPLETED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSurvey_Stage_Completed" Text='<%# Eval("Survey_Stage_Completed") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MEMBER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFamilymemberID" Text='<%# Eval("FamilymemberID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblClusterID" Text='<%# Eval("ClusterID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CREATED BY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCREATED_BY" Text='<%# Eval("CREATED_BY") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Created Date" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCREATED_DATE" Text='<%# Eval("CREATED_DATE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>



                        </Columns>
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

            if ($("#ContentPlaceHolder1_ddlSearchIn").val() == "1") {
                var htmlRow = $("#ContentPlaceHolder1_gd_SearchData").find('tr')[1];
                var text = $(htmlRow).text();
                var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
                if (!IsNoRecords) {
                    $("#ContentPlaceHolder1_gd_SearchData").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                        scrollX: true
                    });
                }
            }


            // ses surevy complete grdiview 
            if ($("#ContentPlaceHolder1_ddlSearchIn").val() == "2") {

                var htmlRow = $("#ContentPlaceHolder1_gd_SearchData_Ses").find('tr')[1];
                var text = $(htmlRow).text();
                var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
                if (!IsNoRecords) {
                    $("#ContentPlaceHolder1_gd_SearchData_Ses").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                        scrollX: true
                    });
                }
            }

        });

    </script>

</asp:Content>
