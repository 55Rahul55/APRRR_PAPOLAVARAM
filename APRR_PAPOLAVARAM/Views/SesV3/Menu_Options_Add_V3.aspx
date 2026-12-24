<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Menu_Options_Add_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Menu_Options_Add_V3" %>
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
                    <h5 style="text-align: center; color: white">Menu Option Add
                    </h5>
                </div>
                <br />
                <br />
                <div style="text-align: left; font-weight: bold;">
                    <div class="row">
                        <div class="col-md-4">
                            <asp:Label ID="Label1" runat="server" Text="Role ID"></asp:Label>
                            <asp:DropDownList ID="roleddl" runat="server" CssClass="form-control">

                            </asp:DropDownList>
                            
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="Label2" runat="server" Text="Option Name"></asp:Label>
                            <asp:TextBox ID="txtoptname" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="Label3" runat="server" Text="Group Name"></asp:Label>
                            <asp:TextBox ID="txtgrpname" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>

                    </div>
                    <br />
                    <div class="row">
                        <div class="col-md-4">

                            <asp:Label ID="Label4" runat="server" Text="Url"></asp:Label>
                            <asp:TextBox ID="txturl" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="Label5" runat="server" Text="Module ID"></asp:Label>
                            <asp:DropDownList ID="ddlmodule" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlmodule_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="Label6" runat="server" Text="Sub Module ID"></asp:Label>
                            <asp:DropDownList ID="ddlSubModule" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>


                    </div>
                    
                    </div>
                <div>
                    <asp:Button ID="btnadd" runat="server" Text="Add" CssClass="btn btn-success" OnClick="btnadd_Click" />
                </div>
                <br />
                <br />
            </div>
        </div>
        </section>
</asp:Content>
