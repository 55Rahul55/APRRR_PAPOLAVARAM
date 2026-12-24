<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="PS_HabitationEdit_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PS_HabitationEdit_V3" %>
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
     <script type="text/javascript">
        function validation() {
            var Sachivalayam = document.getElementById("ContentPlaceHolder1_ddlsachivalayam");
            var Cluster = document.getElementById("ContentPlaceHolder1_ddlcluster");
            var Habitation = document.getElementById("ContentPlaceHolder1_txthabitation");
            debugger;
            if (Sachivalayam.selectedIndex == "0") {
                Message("Error", "Please Select Sachivalayam.", "error");
                Sachivalayam.focus();
                return false;
            }
            if (Cluster.selectedIndex == "0") {
              
                Message("Error", "Please Select Cluster.", "error");
                Cluster.focus();
                return false;
            }
            if (Habitation.value == "") {
                
                Message("Error", "Please Enter Habitation.", "error");
                Habitation.focus();
               
                return false;
            }
            return true;
        }

     </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box" style="background: #fff;">
            <div class="container" style="text-align:center">
                     <br />

            <div class="card-style1" runat="server" id="divproforma">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">PS Habitation Edit
                    </h5>
                </div>
                <br />
                <br />
                  <asp:HiddenField ID="hdnDist" runat="server" />
                 <asp:HiddenField ID="hdnCreatedby" runat="server" />
                <asp:HiddenField ID="hdnMandal" runat="server" />
                <asp:HiddenField ID="hdnVillage" runat="server" />
                <div style="font-weight: bold;">
                    <div class="row">
                        <div class="col-md-3"></div>
                          <div class="col-md-2" >
                            <asp:Label ID="lblsecrater" runat="server" Text="Sachivalayam"></asp:Label>
                            </div>
                          <div class="col-md-4">
                                <asp:DropDownList ID="ddlsachivalayam" runat="server" CssClass="form-control"  AutoPostBack="true"  OnSelectedIndexChanged="ddlsecrater_SelectedIndexChanged"></asp:DropDownList>
                           </div>
                        <div class="col-md-3"></div>
                        </div>
                    <div class="row">
                         <div class="col-md-3"></div>
                     <div class="col-md-2">
                            <asp:Label ID="lblcluster" runat="server" Text="Cluster"></asp:Label>
                        </div>
                      <div class="col-md-4">
                       <asp:DropDownList ID="ddlcluster" runat="server" CssClass="form-control"  AutoPostBack="true" ></asp:DropDownList>
                    </div>
                         <div class="col-md-3"></div>
                        </div>
                    <div class="row">
                         <div class="col-md-3"></div>
                        <div class="col-md-2">
                            <asp:Label ID="lblhabitation" runat="server" Text="Habitation"></asp:Label>
                            </div>
                             <div class="col-md-4">
                            <asp:TextBox ID="txthabitation" runat="server" CssClass="form-control" ></asp:TextBox>
                        </div>
                         <div class="col-md-3"></div>
                        </div>
                    </div>
                    <br />
                <div>
                    <asp:Button ID="btnadd" runat="server" Text="Save" CssClass="btn btn-success" onClientClick="return validation();" OnClick="btnadd_Click"  />
                </div>
                <br />
                <br />
            </div>
</div>
    </section>

</asp:Content>
