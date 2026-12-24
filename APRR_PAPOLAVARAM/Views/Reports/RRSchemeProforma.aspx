<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="RRSchemeProforma.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Reports.RRSchemeProforma" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
        Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
    <script src="/APRR/assets/bootstrap/bootstrap.bundle.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <script src="/APRR/assets/bootstrap/jquery.min.js"></script>
    <%--closing scripts--%>
    <script src="../assets/css/Datepicker.js"></script>
    <style>
        .txtpros {
            height: 100px;
            /*box-shadow: 0px 0px 10px #918c8c;*/
            background-color: #cbffe7 !important;
        }

        .form-control {
            margin-bottom: 20px;
        }
        /*.SumoSelect {
            width: 100% !important;
        }*/
        label {
            font-weight: 600;
            font-size: 14px;
        }

        .card-style1 {
            min-height: 414px;
            padding-top: 0px !important;
            margin-top: 40px !important;
        }
        


        /**/ /* ===== Scrollbar CSS ===== */
        /* Firefox */
        * {
            scrollbar-width: thin;
            scrollbar-color: green;
            scrollbar-color: #d5ac68 #f1db9d;
            /*scrollbar-width: thin;*/
            -ms-overflow-style: none;
        }

            /* Chrome, Edge, and Safari */
            *::-webkit-scrollbar {
                max-width: 100vw;
                overflow-x: scroll;
                position: relative;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }


            *::-webkit-scrollbar-track {
                background: #ffffff;
            }

            *::-webkit-scrollbar-thumb {
                background-color: #808080;
                border-radius: 10px;
                border: 6px solid #ffffff;
                scrollbar-color: #d5ac68 #f1db9d;
                scrollbar-width: thin;
                -ms-overflow-style: none;
            }

        .outer-wrapper {
            overflow-x: auto;
        }


        tr#trAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trAG:hover td label {
                color: white !important;
            }

        tr#trNonAG {
            background-color: #2c587e !important;
            color: white;
        }

            tr#trNonAG:hover td label {
                color: white !important;
            }

        #ContentPlaceHolder1_gvAGData th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }

        

        @media(max-width:480px) {
            .tabbed {
                min-width: 0px !important;
            }
        }

        #ContentPlaceHolder1_gvAGFinal th {
            text-align: center;
            vertical-align: middle;
            background-color: #2c587e !important;
            color: white;
            font-weight: normal;
        }
    </style>
    <style>
        #ContentPlaceHolder1_GrdAppro textarea {
            margin: 0px !important;
        }

        table#ContentPlaceHolder1_GrdAppro {
            border-color: #a7a3a3 !important;
        }

        .gvFooter {
            background-color: #2c587e !important;
            color: white;
        }

        .tabbed.round ul li.app1a,
        .tabbed.round ul li.app1a:before,
        .tabbed.round ul li.app1a:after {
            background: #ed9841 !important;
        }

        .alert-info table {
            width: 100% !important;
        }

        .table tbody,
        .table tbody tr,
        .table tbody tr td {
            background: #fff !important;
        }
        

        
        #ContentPlaceHolder1_gvAGData tbody tr:last-child td {
            background-color: #2c587e !important;
            color: #fff !important;
        }

            #ContentPlaceHolder1_gvAGData tbody tr td .form-control,
            #ContentPlaceHolder1_gvAGData tbody tr:last-child td .form-control {
                margin-bottom: 0px !important;
            }

        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }

        .placeholder {
            background-color: White !important;
        }

        .select-all {
            height: -1px !important;
        }
        .formmainheading {
            display: inline-block !important;
            width: auto !important;
            margin-top: 10px;
            margin:0px 0px 0px 18px;
        }
        .tablediv {
            display: block !important;
            width: 100% !important;
            margin: 0 auto !important;
            text-align: center;
        }
          .card-style1 {
 padding: 0px !important;
}
          .tablediv{
              margin-bottom:20px;
          }
    </style>
    <script type="text/javascript">       

        function val(e) {

            var ddldistricts = document.getElementById('<%= ddldistricts.ClientID %>').value;
            if (ddldistricts == "0" || ddldistricts == null) {
                Message('Error', 'Please Select District', 'error')
                document.getElementById('<%= ddldistricts.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlmandal = document.getElementById('<%= ddlmandal.ClientID %>').value;
            if (ddlmandal == "0" || ddlmandal == null) {
                Message('Error', 'Please Select Mandal', 'error')
                document.getElementById('<%= ddlmandal.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlhabitation = document.getElementById('<%= ddlhabitation.ClientID %>').value;
            if (ddlhabitation == "0" || ddlhabitation == null) {
                Message('Error', 'Please Select Habitation/Village', 'error')
                document.getElementById('<%= ddldistricts.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

        }


    </script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
      <%--  <asp:ScriptManager ID="scrid" runat="server"></asp:ScriptManager>--%>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
               <div class="">
                    <h5 class="formmainheading">RR Scheme Proforma</h5>
                    
                </div>
                <asp:HiddenField ID="hdncolID" runat="server" />
                
                <div class="row">                    

                    <div class="col-sm-3">
                        <label>District <span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddldistricts" AutoPostBack="true" OnSelectedIndexChanged="ddldistricts_SelectedIndexChanged" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <label>Mandal<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlmandal" AutoPostBack="true" OnSelectedIndexChanged="ddlmandal_SelectedIndexChanged" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <label>Habitation/Village<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlhabitation" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <br />
                        <asp:Button ID="btncreate" runat="server" Text="Get Details" CssClass="btn btn-success"
                            OnClientClick="return val(event)" OnClick="btncreate_Click" />
                    </div>
                </div>
                

                <div class="row">               
                <div class="table-responsive">
                    <div id="divdt" runat="server" visible="false">
                        <div style="width: 100%;" align="center" class="tablediv">
                            
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%"
                                DocumentMapWidth="100%" Font-Names="Verdana" Font-Size="8pt" PromptAreaCollapsed="True"
                                BackColor="#dbdbdb" ShowParameterPrompts="true">
                            </rsweb:ReportViewer>
                        </div>
                    </div>
                </div>
            </div>



              


                
            </div>
        </div>
    </section>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script> 
</asp:Content>
