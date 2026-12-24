<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_LAO_RollBack.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_LAO_RollBack" %>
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
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">

        <div class="container" style="text-align:center">

            <br />

            <div class="card-style1" runat="server" id="divproforma">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white"> ADD MENU
                    </h5>
                </div>
                <br />
                <br />
                <div style="font-weight: bold;text-align:left;">
                    <div class="row">
                        <div class="col-md-2"></div>
                        <div class="col-md-4">
                            <asp:Label ID="lblid" runat="server" Text="ID"></asp:Label>
                            <asp:TextBox ID="txtID" runat="server"  CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="lblaadhar" runat="server" Text="Aadhar"></asp:Label>
                            <asp:TextBox ID="txtaadhar" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                          <div class="col-md-2"></div>
                        </div>
                     <div class="row">
                           <div class="col-md-2"></div>
                        <div class="col-md-4">
                            <asp:Label ID="lblsubdivision" runat="server" Text="Sub Division"></asp:Label>
                            <asp:TextBox ID="txtsubdivision" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                         <div class="col-md-4">
                            <asp:Label ID="lblextent" runat="server" Text="Extent"></asp:Label>
                            <asp:TextBox ID="txtextent" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                           <div class="col-md-2"></div>
                         </div>
                    </div>
                 <asp:Button ID="btnsubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnsubmit_Click"/>
                <br />
                <br />
                </div>
            </div>
        </section>
</asp:Content>
