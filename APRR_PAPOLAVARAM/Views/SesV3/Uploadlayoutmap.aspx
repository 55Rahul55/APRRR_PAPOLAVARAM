<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Uploadlayoutmap.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Uploadlayoutmap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .footright {
            text-align: right;
        }

        .outerCon {
            overflow: hidden;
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

        .aspNetDisabled {
            background: #829bb1 !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #829bb1 !important;
        }

        #ContentPlaceHolder1_txtremarks {
            height: 45px;
            box-shadow: 0px 0px 10px #918c8c;
        }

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

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }

        .form-control {
            margin-bottom: 0px !important;
        }

        .card-style1 {
            padding: 0px !important;
        }

        table.table.table-bordered {
            margin-bottom: 0px;
        }

        #ContentPlaceHolder1_GridRRComponents tbody tr td:last-child {
            text-align: center;
        }

        .rrtbl tr td:first-child {
            width: 17%;
        }

        #ContentPlaceHolder1_gvColonydetails tfoot tr td {
            text-align: right !important;
        }

            #ContentPlaceHolder1_gvColonydetails tfoot tr td:nth-child(2) {
                text-align: center !important;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <br />
       <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
              


                <div class=" ">
                    <h5 class="formmainheading" style="width: 100%; text-align: center; font-size: large">Upload Layout Map</h5>

                    <div class="col-sm-3">
                        <%-- <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                </div>--%>
                    </div>
                </div>

                <asp:HiddenField ID="hdncolID" runat="server" />
                <asp:HiddenField ID="hdnhabitationid" runat="server" />
                  <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>
                <br />
                <div class="row px-1">
                    <div class="col-sm-3">
                        <label>Name of the R & R Colony<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtcname" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>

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
                </div>
                <br />
                 <div class="row px-1">
                    <div class="col-sm-3">
                        <label>Upload Layout Map<span style="color: red">*</span>:</label>
                          <asp:FileUpload ID="layoutfileupload" runat="server" CssClass="form-control"  />
                          </div>
                     <div class="col-sm-3">
                         <br />
                         <label>&nbsp;</label>
                          <asp:Button ID="btnupload" runat="server" CssClass="btn btn-success" Text="Submit" OnClientClick="return validate();" OnClick="btnupload_Click" />
                        <asp:Button ID="btnclear" runat="server"  CssClass="btn btn-danger" Text="Clear" OnClick="btnclear_Click"/>
                       
                     </div>
                   
                 </div>
                <br />
                        </ContentTemplate>
                      <Triggers>
                          <asp:PostBackTrigger ControlID="ddldistricts" />
                           <asp:PostBackTrigger ControlID="ddlmandal" />
                            <asp:PostBackTrigger ControlID="ddlhabitation" />
                           <asp:PostBackTrigger ControlID="btnupload" />
                      </Triggers>
                      </asp:UpdatePanel>
                


              



                

             
            </div>
        </div>
    </section>

<script src="../../assets/bootstrap/jquery.min.js"></script>
    <script src="../../assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>  
    <script>
        function validate() {
            var txtname = document.getElementById('<%= txtcname.ClientID %>').value;
              if (txtname == "" || txtname == null) {
                  Message('Error', 'Please Enter Colony Name ', 'error');
                  document.getElementById('<%= txtcname.ClientID %>').focus();
               
                  return false;
              }
              var ddldistricts = document.getElementById('<%= ddldistricts.ClientID %>').value;
              if (ddldistricts == "" || ddldistricts == null) {
                  Message('Error', 'Please Select District', 'error');
                  document.getElementById('<%= ddldistricts.ClientID %>').focus();
                
                  return false;
              }
              var ddlmandal = document.getElementById('<%= ddlmandal.ClientID %>').value;
              if (ddlmandal == "" || ddlmandal == null) {
                  Message('Error', 'Please Select Mandal', 'error');
                  document.getElementById('<%= ddlmandal.ClientID %>').focus();
                 
                  return false;
              }
              var ddlhabitation = document.getElementById('<%= ddlhabitation.ClientID %>').value;
              if (ddlhabitation == "" || ddlhabitation == null) {
                  Message('Error', 'Please Select Village', 'error');
                  document.getElementById('<%= ddldistricts.ClientID %>').focus();
                
                  return false;
              }
            var flFiledMap = document.getElementById('<%= layoutfileupload.ClientID %>');//.value;
           
            //txtCombinedFilepath

            if (flFiledMap == "" || flFiledMap == null || flFiledMap.files.length == 0) {
                Message('Error', 'Please Upload Layout Map', 'error');
                document.getElementById('<%= layoutfileupload.ClientID %>').focus();
             
                return false;
            }
            else if (flFiledMap != null && flFiledMap.files != null && flFiledMap.files.length > 0 && typeof (flFiledMap.files) != undefined) {

                if (flFiledMap.files[0].type != "application/pdf") {
                    Message('Error', 'Layout Map Must be .pdf file only', 'error')
                   // alert("Accurate extent of the Land proposed for acquisition in each Survey No(Combined Sketch) File .pdf file only");
                    document.getElementById("<%=layoutfileupload.ClientID %>").focus();
                    return false;
                }
              

            }
            return true;

          }
    </script>
</asp:Content>
