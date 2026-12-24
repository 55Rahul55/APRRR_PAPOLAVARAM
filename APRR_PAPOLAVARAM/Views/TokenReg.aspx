<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TokenReg.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.TokenReg" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script src="CustomJS/jquery-3.4.1.js"></script>
    <script src="CustomJS/EsignRR.js"></script>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div style="padding: 5%">


        <button type="button" class="btn btn-info btn-lg" data-toggle="modal" data-target="#esignModal" style="display: none" id="btnErrorPopup"></button>
        <div id="esignModal" class="modal fade modal-error" role="dialog">
            <div class="modal-dialog">

                <!-- Modal content-->
                <div class="modal-content">
                    <div class="modal-header" id="errorHeader">
                        <h5 class="modal-title" id="errorTitle"><i class="fas fa-exclamation-triangle"></i>Error</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close" id="closeError" onclick='return getSetFocus();setGetFocus();'>
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-sm-1">
                            </div>
                            <div class="col-sm-10">
                                <span id="errorMessage"></span>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>

        <div class="form-group">
            <label for="ddlTokens">Tokens</label>
            <div class="input-group mb-3">
                <select class="form-control" id="ddlTokens">
                    <option selected>Select Device</option>
                </select>
                <div class="input-group-append">
                    <button class="btn btn-outline-secondary" type="button" runat="server" id="btnRefreshtoken" onclick="callListCHProvider();">Refresh</button>
                </div>
            </div>
        </div>

        https://uat-apcrda.aptonline.in:8443/APRR_PAPOLAVARAM_WebApi/APRR_PAPOLAVARAMPackages
        <div class="form-group">
            <label for="ddlCert">Certificates  </label>
            <select class="form-control" id="ddlCert">
                <option selected>Select Certificate</option>
            </select>
        </div>
        <div class="form-group">
            <label for="tokenPassword">Password</label>
            <input type="password" class="form-control" id="tokenPassword" placeholder="Password">
        </div>
        <div id="dataSigningContainer">
            <div class="form-group">
                <label for="ddlDataType">Data Type</label>
                <select class="form-control" id="ddlDataType">
                    <option value="TextPKCS7">TextPKCS7</option>

                </select>
            </div>
        </div>

        <div class="form-group">
            <input type="button" class="form-control btn btn-primary" onclick="callSign();" value="Sign" />
        </div>

        <div class="form-group" id="sdContainer" style="display: none;">
            <label for="signedData">Signed Data</label>
            <textarea class="form-control" id="signedData"></textarea>
        </div>

        <div id="divLoading">
        </div>
        <br />
       <%-- <div class="form-group">
             <label for="ID">Token ID </label>
            <asp:textbox cssclass="form-control" id="txttokenid" runat="server" 
                autocomplete="off" >
           </asp:textbox>
        </div>--%>
        <div class="table-responsive">
                                <table class="table table-bordered  table-alternative">
                                    <tr>
                                        <td>
                                            <label>Token ID: </label></td>
                                        <td>
                                            <asp:label id="lblTokenID" runat="server" ></asp:label>
                                            <input type="Hidden" id="hdnTokenID" value="" clientidnode="Static" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>Issuer Name: </label></td>
                                        <td>
                                            <label id="lblIssuerName" ></label>
                                        </td>
                                    </tr>
                                     <tr>
                                        <td>
                                            <label>Serial Number: </label></td>
                                        <td>
                                            <label id="lblSerialNo" ></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>Org name: </label></td>
                                        <td>
                                            <label id="lblOrgName" ></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>Address: </label></td>
                                        <td >
                                            <label id="lblAddress" ></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>Label No: </label></td>
                                        <td >
                                            <label id="lblNum" ></label>
                                        </td>
                                    </tr>


                                    <tr>
                                        <td>
                                            <label>Valid From: </label></td>
                                        <td>
                                            <label id="lblValidFrom" ></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <label>Valid To : </label></td>
                                        <td>
                                            <label id="lblValidTo" ></label>
                                        </td>
                                    </tr>
                                     <%--<tr>
                                    <td><label >User ID: </label></td>
                                    <td>123456</td>
                                </tr>
                                <tr>
                                    <td><label >User ID: </label></td>
                                    <td>India</td>
                                </tr>
                                <tr>
                                    <td><label >User ID: </label></td>
                                    <td>01-01-2020</td>
                                </tr>
                                --%>
                                </table>
                                    </div>

        <div class="form-group" style="text-align: center">
            <asp:button id="btnSave" cssclass="btn btn-primary " runat="server" text="Submit" />
        </div>

    </div>
    </form>
</body>
</html>
