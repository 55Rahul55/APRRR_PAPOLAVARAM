<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SesDataforRROficerRPT.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SesDataforRROficerRPT" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
        Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
    <style>
        /*.form-group {
            position: relative;
        }
        .viewbtn a {
            position: absolute;
            right: 0px;
            bottom: 0px;
            padding: 8px;
            min-width: 70px;
        }*/
        .viewbtn {
            display: flex;
            justify-content: space-between
        }

            .viewbtn input {
                max-width: 50% !important;
            }

        .outerCon {
            overflow: hidden;
        }

        #ContentPlaceHolder1_pnlupload input {
            margin-bottom: 0px
        }

        .outerCon iframe {
            width: inherit;
            height: inherit;
            overflow-x: hidden;
            overflow-y: scroll;
        }

            .outerCon iframe::-webkit-scrollbar {
                display: none;
            }

        .icon {
            display: none;
        }
        /*.aspNetDisabled {
            background: #a4c1ed !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #a4c1ed !important;
        }*/

        /*#ContentPlaceHolder1_hlDocumentView {
            color: blue !important;
        }*/
        #ContentPlaceHolder1_txtremarks {
            height: 453px;
            box-shadow: 0px 0px 10px #918c8c;
            margin-bottom: 10px;
        }
        /*body {
            height: 100vh;
        }*/
        #ContentPlaceHolder1_pnlform {
            width: 100% !important;
        }

        .registrationform {
            margin-top: 10px !important;
            padding: 20px;
        }

        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        textarea {
            height: 25em;
        }

        .outer-wrapper {
            height: 530px !important;
        }
        .text_align_center .f1bg{
            text-align:start;
        }
    </style>
    <script type="text/javascript">       

        function val(e) {

            var ddlDistrictName = document.getElementById('<%= ddlDistrictName.ClientID %>').value;
            if (ddlDistrictName == "0" || ddlDistrictName == null || ddlDistrictName == "") {
                Message('Error', 'Please Select District', 'error')
                document.getElementById('<%= ddlDistrictName.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlMandal = document.getElementById('<%= ddlMandal.ClientID %>').value;
            if (ddlMandal == "0" || ddlMandal == null || ddlMandal == "") {
                Message('Error', 'Please Select Mandal', 'error')
                document.getElementById('<%= ddlMandal.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            <%--var ddlVillage = document.getElementById('<%= ddlVillage.ClientID %>').value;
            if (ddlVillage == "0" || ddlVillage == null || ddlVillage == "") {
                Message('Error', 'Please Select  Village', 'error')
                document.getElementById('<%= ddlVillage.ClientID %>').focus();
                e.preventDefault();
                return false;
            }--%>

            var ddlHabitation = document.getElementById('<%= ddlHabitation.ClientID %>').value;
            if (ddlHabitation == "0" || ddlHabitation == null || ddlHabitation == "") {
                Message('Error', 'Please Select Habitation Name', 'error')
                document.getElementById('<%= ddlHabitation.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <asp:UpdatePanel ID="up1" runat="server" class="container">
            <ContentTemplate>
                <asp:Panel ID="pnlform" runat="server">
                    <div class="container">
                        <div class="registrationform">
                            <div class="col-md-12 nomar p-2">


                                <div class="">
                                    <div class="forms1 text_align_center" style="border: 2px solid #2c587e; border-radius: 5px; margin-bottom: 2px">
                                        <h6 class="text-center formmainheading" style="margin: 5px;">Project Details</h6>

                                        <div class="row nomar">
                                            <div class="col-md-3 f1bg py-2">
                                                <div class="form-group">
                                                    <label class="formlabel">District:</label>
                                                    <asp:DropDownList ID="ddlDistrictName" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrictName_SelectedIndexChanged"  CssClass="form-control" Style="font-size: 16px" >
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3 f1bg py-2">
                                                <div class="form-group">
                                                    <label class="formlabel">Mandal:</label>
                                                    <asp:DropDownList ID="ddlMandal" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged"  CssClass="form-control" Style="font-size: 16px" >
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <%--<div class="col-md-3 f1bg">
                                                <div class="form-group">
                                                    <label class="formlabel">Village:</label>
                                                    <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged"  CssClass="form-control" Style="font-size: 16px">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>--%>
                                            <div class="col-md-3 f1bg py-2">
                                                <div class="form-group">
                                                    <label class="formlabel">Habitation:</label>
                                                    <asp:DropDownList ID="ddlHabitation" runat="server"  CssClass="form-control" Style="font-size: 16px">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3 f1bg py-2">
                                                <div class="form-group">
                                                   <asp:Button ID="btnDetails" runat="server" Text="Get Details" CssClass="btn btn-success mt-4"
                                            OnClientClick="return val(event)" OnClick="btnDetails_Click" />
                                                </div>
                                            </div>
                                        </div>


                                        


                                    </div>
                                </div>


                            </div>
                            <div class="row">               
                <div class="table-responsive" style="overflow:scroll;height:none"">
                    <div id="divdt" runat="server" visible="false">
                        <div style="width: 100%;" align="center" class="tablediv">
                            
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="800px"
                                DocumentMapWidth="100%" Font-Names="Verdana" Font-Size="8pt" PromptAreaCollapsed="True"
                                BackColor="#dbdbdb" ShowParameterPrompts="true">
                            </rsweb:ReportViewer>
                        </div>
                    </div>
                </div>
            </div>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>
</asp:Content>
