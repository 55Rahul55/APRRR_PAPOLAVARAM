<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="ResetPassword_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.ResetPassword_V3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }
        /* .dt-buttons {
            float: right;
            margin-left: 920px;
            margin-top:10px;
        }*/
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Reset Password                                      
                    </h5>

                </div>
                <br />
                <asp:HiddenField ID="hdnDist" runat="server" />
               
                <div class="row">
                    <div class="col-md-4"></div>
                    <div class="col-md-4">
                        <asp:Label runat="server" ID="lbluserid" Text="Enter UserID" Style="font-weight:bold"></asp:Label>
                        <asp:TextBox  ID="txtuserid" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    
                </div>
                <asp:Button ID="btn" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btn_Click" />
                
            </div>
        </div>

    </section>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
   
</asp:Content>
