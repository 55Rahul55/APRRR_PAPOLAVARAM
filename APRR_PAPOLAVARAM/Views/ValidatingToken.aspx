<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="ValidatingToken.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.ValidatingToken" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <script src="CustomJS/jquery-3.4.1.js"></script>
    <script src="CustomJS/ValidatingToken.js"></script>
    
    <style>
         .modal-dialog {
            max-width: 1000px;
            margin: 1.75rem auto;
            padding-top: 70px;
        }
         
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
                     
   
    <div>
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
           <div class="form-group" >
            <label for="ddlTokens">Tokens</label>
            <div class="input-group mb-3">
                <select class="form-control" id="ddlTokens">
                   <option >Select Device</option>
                </select>
                <div class="input-group-append">
                    <button class="btn btn-outline-secondary" type="button" runat="server" id="Button2" onclick="callListCHProvider();">Refresh</button>
                </div>
            </div>
        </div>
  <label id="lblTokenID" style="display:none" ></label>
                        <asp:HiddenField ID="hdntokenID" runat="server" />
                         <asp:HiddenField ID="hdnUserID" runat="server" />
                        <asp:HiddenField ID="hdnKeyID" runat="server" />
        <div class="form-group">
            <label for="tokenPassword">Password</label>
            <input type="password" class="form-control" id="tokenPassword" placeholder="Password">
        </div>
        
        <div id="dataSigningContainer">
            <div class="form-group">
                <label for="dataToSign">Data To Sign</label>
                <textarea class="form-control" id="dataToSign" placeholder="Data To Sign"></textarea>
            </div>
            
        </div>
        

        <div class="form-group">

             <asp:Button ID="btnSign" CssClass="btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" runat="server" OnClientClick="return callSign();" OnClick="btnSign_Click" Text="Sign" />
           <%-- <input type="button" class="form-control btn btn-primary"  onclick="callSign();" value="Sign" />
           --%>
        </div>
        <div class="form-group" id="sdContainer" style="display: none;">
            <label for="signedData">Signed Data</label>
            <textarea class="form-control" id="signedData"></textarea>
            <button class="form-control btn-dark" onclick="copyFunction('#signedData');">Copy Signed Data</button>
        </div>
        <div class="form-group" id="sdPdfContainer" style="display: none;">
            <label for="signedData">Signed Data</label>
            <asp:HiddenField ID="hdnsignedData" runat="server" />
        </div>
        <div id="divLoading">
        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

    <br />
     <asp:Button ID="btnSave" CssClass="btn btn-primary ms-5 mt-5 " runat="server" OnClientClick="return openTokenModal();" Text="Save" />
    <script type='text/javascript'>
                function openTokenModal() {
                    $('[id*=TokenLoomPopUp]').modal('show');
                    return false;
                }


            </script>
</asp:Content>
