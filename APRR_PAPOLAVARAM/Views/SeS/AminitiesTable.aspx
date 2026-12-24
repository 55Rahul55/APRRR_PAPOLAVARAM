<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="AminitiesTable.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.AminitiesTable" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <br />
    <div class="row">
        <div class="col-xs-12 col-sm-4">
            <label class="formlabel">File<span style="color: red">*</span> :</label>
            <asp:FileUpload ID="fileproject" CssClass="form-control" runat="server" />
        </div>
           <div class="col-xs-12 col-sm-4">
            <asp:Button runat="server" ID="btnsave" Text="Save"  OnClick="btnsave_Click" />
        </div>
    </div>
   
</asp:Content>
