<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="ResetUserPassword.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.ResetUserPassword" %>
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
        }

        .buttons {
            float: inherit;
        }

        .card-style1 {
            padding: 0px !important;
        }

        .mt-2{
            margin-top:10px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Reset User Password
                    </h5>
                </div>
                <div class="d-flex justify-content-center m-auto w-50 form-control">                     
                            <asp:Label ID="lblUser" runat="server" CssClass="form-control" Style="width: 25%; font-weight: bold;" Text="User Name"></asp:Label>
                            <asp:TextBox ID="txtUser" runat="server" CssClass="form-control" ></asp:TextBox>
                        </div>
                <asp:Button ID="btnReset" runat="server" CssClass="mt-2 btn btn-success" Text="Reset" OnClick="btnReset_Click"/>
                </div>
            </div>
    </section>
</asp:Content>
