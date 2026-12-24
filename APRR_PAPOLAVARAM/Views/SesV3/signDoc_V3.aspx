<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="signDoc_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.signDoc_V3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <br />
    <br />
    <br />
    <br />
    <div class="row">






            <div class="col-sm-5">
                     <asp:Label ID="lblImageNames" runat="server">Remarks:</asp:Label>
                <asp:TextBox ID="txtinput"  runat="server" CssClass="form-control" />



              


           <%--     <asp:FileUpload ID="fupload" runat="server" />--%>
              
                <asp:Button ID="btnsave" runat="server"  Text="save" CssClass="btn btn-success" OnClick="btnsave_Click"   />
            </div>
        </div>
        <div class="forms1" style="border: 2px solid #2c587e; border-radius: 3px; padding: 0px 10px; height: 100%">
                                            <asp:LinkButton ID="lnkaddnotes" runat="server" CssClass="btn-bdr btn text-primary fw-bold m-r10" >Add Notes <i class="fa fa-plus-circle"></i></asp:LinkButton>

                                            <asp:LinkButton ID="lnkviewpdf" runat="server" CssClass="btn-bdr btn text-success fw-bold" >View Notes <i class="fa fa-book"></i></asp:LinkButton>
                                            <%--<h1>Requiring Body Registration Details</h1>--%>
                                            <%--  <a href="#" class="btn-bdr btn text-primary fw-bold m-r10">Add Notes <i class="fa fa-plus-circle"></i></a>
                                        <a href="#" class="btn-bdr btn text-success fw-bold">View Notes <i class="fa fa-book"></i></a>--%>


                                            <div class="col-xs-12 col-sm-12 outerCon" style="margin-top: 5px;">

                                                <%--<label class="formlabel">Remarks <span style="color: red">*</span> :</label>--%>
                                                <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control"
                                                    AutoComplete="off" TextMode="MultiLine" MaxLength="550"></asp:TextBox>

                                                <iframe id="ipdf" runat="server" scrolling="no" width="100%" height="327px" class="" style="overflow: hidden; height: 300px" seamless="seamless"></iframe>



                                            </div>

                                            <div class="row">


                                                <%--<div class="col-md-10">
                                               <div class="float-end" style="margin-bottom: 10px;width: 34%;">
                                                <label class="formlabel" style="float: left !important; line-height: 33px; margin-right: 10px;">Forward to <span style="color: red">*</span> : </label>
                                               <asp:DropDownList ID="ddlforwardto" runat="server" CssClass="form-control">
                                                   <asp:ListItem Value="00">Select</asp:ListItem>
                                                   <asp:ListItem Value="1">JC</asp:ListItem>
                                                   <asp:ListItem Value="2">Spl.Collector</asp:ListItem>
                                                       <asp:ListItem Value="3">DRO</asp:ListItem>
                                               </asp:DropDownList>
                                                   </div>
                                           </div>--%>
                                            </div>
                                        </div>


</asp:Content>
