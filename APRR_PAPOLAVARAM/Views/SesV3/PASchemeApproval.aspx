<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="PASchemeApproval.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PASchemeApproval" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
        .outerCon{
    overflow:hidden;
 
}
        #ContentPlaceHolder1_pnlupload input{margin-bottom:0px}
.outerCon iframe{
    width:inherit;
    height:inherit;
   overflow-x : hidden;
	overflow-y: scroll;
}

.outerCon iframe::-webkit-scrollbar {
 display: none;
}
.icon{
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
            margin-bottom:10px;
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
            background-color:#ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }
       .normaltable {
            background-color:#2c587e !important;
            color:white !important;
            text-align:center !important;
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
            border-color:  #245076 !important;
        }
        .btn-success {
            background: #309330 !important;
            border-color:  #309330 !important;
        }
        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }
        textarea{
            height:25em;
        }
        .outer-wrapper{
            height:530px !important;
        }
       
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
      <asp:HiddenField ID="hfSignEnable" runat="server"/> 
    <section class="contact-box">
    <asp:UpdatePanel ID="up1" runat="server" class="container">
        <ContentTemplate>
             
            
    <asp:Panel ID="pnlform" runat="server" >        
        <div class="container">
                        <div class="registrationform">  
                            <div class="col-md-12 nomar">
                               
                                <div class="">
                                    <div class="forms1 text_align_center" style="border: 2px solid #2c587e; border-radius: 5px;margin-bottom:2px">
                                       <h6 class="text-center formmainheading" style="margin: 5px;">Project Details</h6>
                                        
                                          <div class="row nomar">
                                              
                                            <div class="col-md-3 f1bg">
                                                <div class="form-group">
                                                    <label class="formlabel">District:</label>
                                                    <asp:DropDownList ID="ddlDistrict" runat="server" AutoPostBack="true" CssClass="form-control" Style="font-size: 16px" Enabled="false">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3 f1bg">
                                                <div class="form-group">
                                                    <label class="formlabel">Mandal:</label>
                                                    <asp:DropDownList ID="ddlMandal" runat="server" AutoPostBack="true" CssClass="form-control" Style="font-size: 16px"  OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3 f1bg">
                                                <div class="form-group">
                                                    <label class="formlabel">Village:</label>
                                                    <asp:DropDownList ID="ddlVillage" runat="server" AutoPostBack="true" CssClass="form-control" Style="font-size: 16px"  OnSelectedIndexChanged="ddlVillage_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3 f1bg">
                                                <div class="form-group">
                                                    <label class="formlabel">Habitation:</label>
                                                    <asp:DropDownList ID="ddlHabitation" runat="server" CssClass="form-control" Style="font-size: 16px" AutoPostBack="true" OnSelectedIndexChanged="ddlHabitation_SelectedIndexChanged">
                                                     
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                </div>
                                    </div>
                                <div class="col-md-2">

                                </div>
                            </div>   
                                           <asp:Panel ID="pnlcontent" runat="server" Visible="false">
                                               <div class="row">
                                <div class="col-md-6 mb-pdr" style="padding-right:0px">
                                    <asp:Panel ID="pnlupload" runat="server" Visible="false">
                                    <div class="forms1 outer-wrapper btn-font" style="border: 2px solid #2c587e; border-radius: 5px;padding:10px 0px">

                                     
                                        
                                      
                                           <div class="" style="overflow:initial !important;">
                                            
                                               
                                                        
                                             <div class="row mt-5">
                                                 <asp:Panel id="pnlgramsabha" runat="server"> 
                                                 <div class="col-md-12 mb-1">
                                            <div class="form-group viewbtn">
                                                <label class="formlabel">Draft R&R Scheme<span style="color:red">*</span>:</label>
                                                   <asp:HyperLink ID="hy_rr_scheme" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank" >View / Download</asp:HyperLink>
                                                <asp:FileUpload ID="file_rr_scheme" runat="server" CssClass="form-control"   />
                                              
                                            </div>
                                              
                                        </div>
                                                  <div class="col-md-12 mb-1">
                                            <div class="form-group viewbtn">
                                                <label class="formlabel">Gramsabha Resolution<span style="color:red">*</span>:</label>
                                                   <asp:HyperLink ID="hy_gram_Resolution" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank" >View / Download</asp:HyperLink>
                                                <asp:FileUpload ID="file_gramsabha_Resolution" runat="server" CssClass="form-control"   />
                                              
                                            </div>
                                              
                                        </div>
                                                     </asp:Panel>
                                           <div class="col-md-12 mb-1">
                                            <div class="form-group viewbtn">
                                                <label class="formlabel">Scheme Proforma<span style="color:red">*</span>:</label>
                                                   <asp:HyperLink ID="hyScheme_Proforma" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank" >View / Download</asp:HyperLink>
                                              
                                            </div>
                                              
                                        </div>
                                           <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Scheme Tables<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyScheme_Tables" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                               
                                            </div>
                                           </div>
                                           <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-I<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_I" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                              
                                            </div>
                                           </div>
                                         <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-II<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_II" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                              
                                            </div>
                                           </div>
                                                 <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-III<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_III" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                              
                                            </div>
                                           </div>    
                                                    <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-IV<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_IV" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                               
                                            </div>
                                           </div>    
                                                   <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-V<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_V" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                                
                                            </div>
                                           </div>    
                                                  <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-VI<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_VI" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                               
                                            </div>
                                           </div>    
                                                  <div class="col-md-12 mb-1">
                                                  <div class="form-group viewbtn">
                                                <label class="formlabel">Annexure-VII<span style="color:red">*</span>:</label>
                                                      <asp:HyperLink ID="hyAnnexure_VII" runat="server" CssClass="btn btn-primary" Visible="false" Target="_blank">View / Download</asp:HyperLink>
                                               
                                            </div>
                                           </div>    
                                        </div>
                                                 
                                                       
                                                 
                                                  
                                               
                                        </div>
                                    
                                        
                                    </div>
                                             </asp:Panel>   
                                </div>
                                <div class="col-md-6">
                                     <asp:HiddenField ID="hfpnid" runat="server" />
                                       <asp:HiddenField ID="hfuserid" runat="server" />
    <asp:HiddenField ID="hfrole" runat="server" />
    <asp:HiddenField ID="hfregid" runat="server" />
                                    <asp:Panel ID="pnlremarks" runat="server" Visible="false">
                                        <div class="forms1" style="border: 2px solid #2c587e; border-radius: 3px;padding: 10px;height:530px !important">
                                          <asp:LinkButton ID="lnkviewpdf" runat="server"  CssClass="btn-bdr btn text-success fw-bold" OnClick="lnkviewpdf_Click">View Notes <i class="fa fa-book"></i></asp:LinkButton>
                                  
                                             <asp:LinkButton ID="lnkaddnotes" runat="server" CssClass="btn-bdr btn text-primary fw-bold m-r10" OnClick="lnkaddnotes_Click" >Add Notes <i class="fa fa-plus-circle"></i></asp:LinkButton>
                                      
                                     
                                        <div class="col-xs-12 col-sm-12 outerCon" style="margin-top: 5px;">

                                          
                                            <asp:TextBox ID="txtremarks" runat="server"  CssClass="form-control" 
                                                 AutoComplete="off" TextMode="MultiLine" MaxLength="550"  ></asp:TextBox>
                                          <asp:Panel ID="pnlsign" runat="server">
                                                <div style="height:467px;overflow: auto; width: 100%; background-color: #b1f0b1; border-color:#309330; border-style:solid; border-width:thick;position: relative;" >
                                <br />
                       
                                <asp:Literal ID="liremarks" runat="server"></asp:Literal>
                            </div>
                                            </asp:Panel>
                                             
                                        </div>
                                            
                                        
                            </div>
                                    </asp:Panel>
                                    
                        </div>
                                <div class="col-md-12">
                       <div class="row">
                               
                                   
                                      
                                           <div class="col-md-4"> 
                                                  
                                            
                                            </div>
                                          <div class="col-md-8" style="margin-top:10px">
                                              <div>
                                                  
                                                     
                                                      
                                                   
                                                       <div  style="margin-top:8px;float:right;">
                                                            <h5 class="aprov" style="float:left;margin-right:10px;font-weight:400;margin-top:5px ;margin-bottom:12px;" >
                            <asp:Label ID="lblflowstatus" runat="server" ForeColor="white" Visible="false"></asp:Label>

                        </h5> 
                                                        <asp:LinkButton ID="lnkback" runat="server" CssClass="btn btn-danger" Text="Back" style="float:right;"
                                                 OnClick="lnkback_Click"></asp:LinkButton>  
                                              <input id="btnforward" type="button" class="btn btn-success" value="Sign & Forward to Section Superintendent" style="display:none;float:right;margin-right:15px"/>
                                               <input id="btnreturn" type="button" class="btn btn-danger" value="Sign & Return to RRO" style="display:none;float:right;margin-right:15px"/>
                                                           <input id="btnforwardcol" type="button" class="btn btn-success" value="Sign & Forward to Collector" style="display:none;float:right;margin-right:15px"/>
                                             
                                                            <asp:Button ID="btnaccept" runat="server" CssClass="btn btn-success" Text="Forward to JD"
                                                OnClick="btnaccept_Click" Style="display: none;float:right;margin-right:15px"></asp:Button>
                                                             <asp:Button ID="btnforwardtopacol" runat="server" CssClass="btn btn-success" Text="Forward to JD"
                                                OnClick="btnforwardtocol_Click" Style="display: none;float:right;margin-right:15px"></asp:Button>
                                                   <asp:Button ID="btnreject" runat="server" CssClass="btn btn-danger" Text="Clarification Required from Registration Body"
                                                OnClick="btnreject_Click" style="display:none;float:left;margin-right:15px"></asp:Button>
                                                  
                                                           </div>   
                                                      
                                                     <asp:HiddenField ID="hdnstatus" runat="server" />
                                                      <asp:HiddenField ID="hdnregid" runat="server"/>
                                          <asp:HiddenField ID="hdnfilepath" runat="server"/>
                                              <asp:HiddenField ID="hdnflow" runat="server"/>
                                                  </div>
                                          </div>
                                              
                                           
                                     
                                  
                             
                                  </div> 
                                    </div>
                    </div>
                                           </asp:Panel>      
                            
                            
                              
                           <!-- <div class="row">
                                <div class="col-md-4"></div>
                                <div class="col-md-8">
                                    <div style="margin: auto; float: right">
                                        <h5 style="margin-top: 10px; float: left; margin-right: 10px">
                                            <asp:Label ID="lblstatus" runat="server" ForeColor="Green" Visible="false">Approved</asp:Label>

                                        </h5>
                                    </div>
                                </div>
                            </div>-->
            </div>
              <asp:HiddenField ID="hfname" runat="server"/>
               <asp:HiddenField ID="hfdesignation" runat="server"/>
               
    </asp:Panel>
                 
        </ContentTemplate>
        <Triggers>
            
            <asp:PostBackTrigger ControlID="ddlHabitation" />
            <asp:PostBackTrigger ControlID="ddlMandal" />
               <asp:PostBackTrigger ControlID="ddlVillage" />
             <asp:PostBackTrigger ControlID="btnaccept" />
         <asp:PostBackTrigger ControlID="btnreject" />
               <asp:PostBackTrigger ControlID="btnforwardtopacol" />
              <asp:PostBackTrigger ControlID="lnkback" />
            <asp:PostBackTrigger ControlID="lnkviewpdf" />
          <asp:PostBackTrigger ControlID="lnkaddnotes" />
           
        </Triggers>
    </asp:UpdatePanel>
        <div class="modal fade" id="TokenLoomPopUp" tabindex="-1" role="dialog" aria-labelledby="memberModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5>Token Validation</h5>
                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="popup3">
                            <span aria-hidden="true">X</span>
                        </button>
                    </div>
                    <div class="modal-body">
           <div class="form-group" style="display:none" >
            <label for="ddlTokens">Tokens</label>
            <div class="input-group mb-3">
                <select class="form-control" id="ddlTokens">
                   <option >Select Device</option>
                </select>
                <%--<div class="input-group-append">
                    <button class="btn btn-outline-secondary" type="button" runat="server" id="Button2" onclick="callListCHProvider();">Refresh</button>
                </div>--%>
            </div>
        </div>
                     <asp:HiddenField ID="hdntokentype" runat="server" />
                        <asp:HiddenField ID="hdnKeyID" runat="server" />
                        <asp:HiddenField ID="hdnbtntype" runat="server" />
                         <asp:HiddenField ID="hdnpdfsigndata" runat="server" />
  <label id="lblTokenID" style="display:none" ></label>
                        <asp:HiddenField ID="hdntokenID" runat="server" />
        <div class="form-group">
            <label for="tokenPassword">Password</label>
            <input type="password" class="form-control" id="tokenPassword" placeholder="Password">
        </div>
  

         <div id="divdata"  class="form-group" style="display:none">
               
             <input id="btnsignmodel" type="button" class="form-control btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" onclick="callSign();" value="Sign" />
             
        </div>
                        
        <div id="divdatapdf"  class="form-group" style="display:none">
               
             <input id="btnsignmodelpdf" type="button" class="form-control btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" onclick="callpdfSign();" value="Sign" />
             
        </div>
        <div class="form-group" id="sdContainer" style="display: none;">
            <label for="signedData">Signed Data</label>
            <textarea class="form-control" id="signedData"></textarea>
            <asp:HiddenField ID="hdnUserData" runat="server" />
            <button class="form-control btn-dark" onclick="copyFunction('#signedData');">Copy Signed Data</button>
        </div>
        <div class="form-group" id="sdPdfContainer" style="display: none;">
            <label for="signedData">Signed Data</label>
              <asp:HiddenField ID="hdnsignedData" runat="server" />
        </div>
      
                    </div>

                </div>
            </div>
        </div>
    </section>
     <script src="/APRR/assets/bootstrap/jquery.min.js"></script>
    <script>
        $(document).ready(function () {

            $("#ContentPlaceHolder1_ipdf").contents().find(".icon").hide();

        });
        var object = { status: false, ele: null };
        $(function () {


            $("#btnforward").click(function () {
             
         
            if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
            Message('Error', 'Please Enter Remarks', 'error');
            document.getElementById('<%= txtremarks.ClientID %>').focus();
            return false;
            }
               <%--  if (document.getElementById('<%= ddlforwardto.ClientID %>').value == "00") {
                     Message('Error', 'Please Select Forward to', 'error');
            document.getElementById('<%= ddlforwardto.ClientID %>').focus();
            return false;
                 }--%>
               Swal.fire({
                   title: 'Are you sure?',
                   text: 'Do you want ' + $(this).val(),
                   icon: 'warning',
                   showCancelButton: true,
                   confirmButtonColor: '#3085d6',
                   cancelButtonColor: '#d33',
                   confirmButtonText: 'Yes'

               }).then((result) => {
                   if (result.isConfirmed) {
                       object.status = true;
                     
                       $("[id*=btnaccept]").click();
                     
                   }
               })
              
            });

            $("#btnforwardcol").click(function () {
                var file_rr_scheme = document.getElementById('<%= file_rr_scheme.ClientID %>');
                if (file_rr_scheme.value == "" || file_rr_scheme.value == null) {
                    Message('Error', 'Please Upload Draft R&R Scheme Proforma', 'error');
                document.getElementById('<%= file_rr_scheme.ClientID %>').focus();
                e.preventDefault();
                return false;
                }
                else if (file_rr_scheme != null && file_rr_scheme.files != null && file_rr_scheme.files.length > 0 && typeof (file_rr_scheme.files) != undefined) {
                    if (file_rr_scheme.files[0].type != "application/pdf") {
                    Message('Error', 'Please Upload Document file .pdf file only', 'error');
                    e.preventDefault();
                    return false;
                }
                }

                var file_gramsabha_Resolution = document.getElementById('<%= file_gramsabha_Resolution.ClientID %>');
                if (file_gramsabha_Resolution.value == "" || file_gramsabha_Resolution.value == null) {
                    Message('Error', 'Please Upload Gramsabha Resolution', 'error');
                document.getElementById('<%= file_gramsabha_Resolution.ClientID %>').focus();
                e.preventDefault();
                return false;
                }
                else if (file_gramsabha_Resolution != null && file_gramsabha_Resolution.files != null && file_gramsabha_Resolution.files.length > 0 && typeof (file_gramsabha_Resolution.files) != undefined) {
                    if (file_gramsabha_Resolution.files[0].type != "application/pdf") {
                    Message('Error', 'Please Upload Document file .pdf file only', 'error');
                    e.preventDefault();
                    return false;
                }
                }
         
            if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
            Message('Error', 'Please Enter Remarks', 'error');
            document.getElementById('<%= txtremarks.ClientID %>').focus();
            return false;
            }
               <%--  if (document.getElementById('<%= ddlforwardto.ClientID %>').value == "00") {
                     Message('Error', 'Please Select Forward to', 'error');
            document.getElementById('<%= ddlforwardto.ClientID %>').focus();
            return false;
                 }--%>
               Swal.fire({
                   title: 'Are you sure?',
                   text: 'Do you want ' + $(this).val(),
                   icon: 'warning',
                   showCancelButton: true,
                   confirmButtonColor: '#3085d6',
                   cancelButtonColor: '#d33',
                   confirmButtonText: 'Yes'

               }).then((result) => {
                   if (result.isConfirmed) {
                       object.status = true;
                     
                       $("[id*=btnforwardtopacol]").click();
                     
                   }
               })
              
           });
            $("#btnreturn").click(function () {
            if (document.getElementById('<%= txtremarks.ClientID %>').value == "") {
            Message('Error', 'Please Enter Remarks', 'error');
            document.getElementById('<%= txtremarks.ClientID %>').focus();
            return false;
                 }
               Swal.fire({
                   title: 'Are you sure?',
                   text: 'Do you want to '+$(this).val(),
                   icon: 'warning',
                   showCancelButton: true,
                   confirmButtonColor: '#3085d6',
                   cancelButtonColor: '#d33',
                   confirmButtonText: 'Yes'

               }).then((result) => {
                   if (result.isConfirmed) {
                       object.status = true;
                     
                       $("[id*=btnreject]").click();
                     
                   }
               })
              
                  });
                
            });

  
   
     
    </script>
    <script>
        function showhidebutton(status) {
            if (status == "3") {
                $("#btnforward").css("display", "block");
                $("#btnreturn").css("display", "block");
                $("#btnforwardcol").css("display", "none");
               
            }
            else if (status == "5") {
                $("#btnforward").css("display", "none");
                $("#btnreturn").css("display", "none");
                $("#btnforwardcol").css("display", "none");
              
            }
            else if (status == "32") {
                $("#btnforward").css("display", "none");
                $("#btnreturn").css("display", "block");
                $("#btnforwardcol").css("display", "block");

            }
        }
    </script>
</asp:Content>
