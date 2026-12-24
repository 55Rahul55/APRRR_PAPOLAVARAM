<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Browndatadashboardhabitationwise.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Browndatadashboardhabitationwise" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
      
        <asp:HiddenField ID="hhpname" runat="server" />
        <asp:HiddenField ID="hhpid" runat="server" />
        <asp:HiddenField ID="hdnclusterid" runat="server" />
        <asp:HiddenField ID="hfSignEnable" runat="server" />
        <asp:HiddenField ID="hdntokentype" runat="server" />
        <div class="container-fluid">

            <asp:UpdatePanel ID="up1" runat="server">
                <ContentTemplate>
                    <div class="container">
                        <asp:HiddenField ID="hdnDistrict" runat="server" />
                        <asp:HiddenField ID="hdnProject" runat="server" />
                        <div class="row">
                            <div class="d-md-flex justify-content-between">
                                <h5 class="formmainheading" style="text-align: center;">&nbsp;&nbsp;
                               Brown Data - Add Members                                 
                                </h5>
                            </div>
                        </div>
                        <div class="row mx-1">

                            <div class="col-sm-3">
                                <label>Distict</label>
                                <asp:DropDownList ID="ddlDistrictName" runat="server" CssClass="form-control" Enabled="false">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Mandal</label>
                                <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" Enabled="false">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Habitation</label>
                                <asp:TextBox ID="txtHabitation" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>

                            </div>
                            <div class="col-md-3">
                                <br />
                                <asp:Button ID="btnadd" runat="server" Text="Add New Member" CssClass="btn btn-primary" OnClick="btnadd_Click" />

                                <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info" Style="height: 40px" OnClick="btnback_Click" />

                            </div>
                        </div>
                        <br />

                        <div class="row" style="overflow-x: scroll;">
                            <asp:HiddenField ID="hfuserid" runat="server" />
                            <asp:HiddenField ID="hfcreatedby" runat="server" />
                            <asp:HiddenField ID="hfname" runat="server" />
                            <asp:HiddenField ID="hfdesignation" runat="server" />
                            <asp:HiddenField ID="hfrole" runat="server" />
                            <asp:HiddenField ID="hdnvillage" runat="server" />
                            <asp:HiddenField ID="hdnprojectName" runat="server" />
                            <asp:HiddenField ID="hdnPnId" runat="server" />
                            <asp:HiddenField ID="hdnhabitation" runat="server" />
                            <asp:HiddenField ID="hdnisfinalsubmitcompleted" runat="server" />

                            <asp:GridView ID="grdReqReport" ShowHeaderWhenEmpty="true" runat="server"
                                AutoGenerateColumns="false" class="table table-bordered"
                                HorizontalAlign="Center" OnPreRender="grdReqReport_PreRender" Font-Bold="True" OnRowCommand="grdReqReport_RowCommand"
                               >
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            <asp:HiddenField ID="hdnrowid" runat="server" Value='<%# Eval("RowID") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PDFID" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SESID" ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="housecss">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSESID" runat="server" Text='<%# Eval("SESID") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Benificiary Name" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblName" runat="server" Text='<%# Eval("BenificiaryName") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAadharNo" runat="server" Text='<%# Eval("AadharNo") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Gender" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGENDER" runat="server" Text='<%# Eval("Gender")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Relation" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRelation" runat="server" Text='<%# Eval("Relation") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                            <asp:Label ID="lblnotsubmitted" runat="server" Text='<%# Eval("Remarks") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PDF PAF Updation" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkpdfpaf" runat="server" CommandArgument='<%# Eval("RowID") %>'
                                                CommandName="viewrow" CssClass="btn btn-primary" Text="View">
                                            </asp:LinkButton>

                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>

                        </div>

                        <div class="row" id="divDocs" runat="server">
                            <div class="file-section">

                                <div class="row px-1">

                                    <div class="col-sm-4">
                                        <label>Approved Wide Award No.<span style="color: red">*</span>:</label>
                                        <asp:TextBox ID="txtawrdno" runat="server" AutoComplete="off" CssClass="form-control"></asp:TextBox>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>Award Date<span style="color: red">*</span>:</label>
                                        <asp:TextBox ID="txtAwrddate" runat="server" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>Award <span style="color: red">*</span>:</label>
                                        <asp:FileUpload ID="flDoc" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>
                                    <div class="col-sm-4">
                                        <label>Colony Layout Map<span style="color: red">*</span>:</label>
                                        <asp:FileUpload ID="ColonyLayout" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>Approved PDF List<span style="color: red">*</span>:</label>
                                        <asp:FileUpload ID="PDFList" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>R&R Scheme<span style="color: red">*</span>:</label>
                                        <asp:FileUpload ID="RRSchemedoc" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>Annexures:</label>
                                        <asp:FileUpload ID="Annexuresdoc" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>7 Tables:</label>
                                        <asp:FileUpload ID="SevenTablesschemedoc" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>

                                     <div class="col-sm-4">
                                        <label>Others:</label>
                                        <asp:FileUpload ID="fileothers" runat="server" CssClass="form-control"></asp:FileUpload>
                                    </div>

                                    <div class="col-sm-4">
                                        <label>Specify:</label>
                                        <asp:TextBox ID="txtspecify" runat="server" AutoComplete="off" CssClass="form-control" AutoCompleteType="Disabled"></asp:TextBox>
                             
                                    </div>

                                    <br />
                                    <br />

                                    <div class="col-sm-3 float-end" style="margin: 22px">
                                        <asp:Button ID="btnUpload" runat="server" class="btn btn-primary" Text="Add" OnClick="btnUpload_Click" OnClientClick="return addValidation();" />

                                    </div>
                                </div>
                            </div>
                         <asp:HiddenField ID="hfDocsCount" runat="server" />

                            <asp:GridView ID="gvDocs" runat="server" AutoGenerateColumns="false" class="table table-bordered"
                                Width="104%" OnRowDataBound="gvDocs_RowDataBound" Style="margin-left: -26px;">

                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Award Wide Number" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAwardNo" runat="server" Text='<%#Eval("AwardNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-Width="118" HeaderText="Award Date" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAwardDate" runat="server" Text='<%#Convert.ToDateTime(Eval("AwardDate")).ToString("dd-MM-yyyy") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-Width="333" HeaderText="Upload Award" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">

                                        <ItemTemplate>
                                            <asp:Label ID="lblRRAward_FilePath" Visible="false" runat="server" Text='<%#Eval("RRAward_FilePath") %>'></asp:Label>
                                            <asp:HyperLink ID="Hyawards" Target="_blank" CssClass="btn btn-primary" runat="server">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-Width="333" HeaderText="Upload Colony Layout Map" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUpload_Colony_Map" Visible="false" runat="server" Text='<%#Eval("Upload_Colony_Map") %>'></asp:Label>
                                            <asp:HyperLink ID="hycolonylayout" runat="server" Target="_blank" CssClass="btn btn-primary">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-Width="333" HeaderText="Upload Approved PDF List" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUpload_PDFList" Visible="false" runat="server" Text='<%#Eval("Upload_PDFList") %>'></asp:Label>
                                            <asp:HyperLink ID="HyApprovedPDF" runat="server" Target="_blank" CssClass="btn btn-primary">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-Width="333" HeaderText="Upload R&R Scheme" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRR_Sechema_FilePath" Visible="false" runat="server" Text='<%#Eval("RR_Sechema_FilePath") %>'></asp:Label>
                                            <asp:HyperLink ID="Hyrandrscheme" runat="server" Target="_blank" CssClass="btn btn-primary">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-Width="333" HeaderText="Upload Annexures" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAnnuexurs_FilePath" Visible="false" runat="server" Text='<%#Eval("Annuexurs_FilePath") %>'></asp:Label>
                                            <asp:HyperLink ID="Hyannesures" runat="server" Target="_blank" CssClass="btn btn-primary">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField ItemStyle-Width="333" HeaderText="Upload 7 Tables" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSeven_Tables_FilePath" Visible="false" runat="server" Text='<%#Eval("Seven_Tables_FilePath") %>'></asp:Label>
                                            <asp:HyperLink ID="Hy7tables" runat="server" Target="_blank" CssClass="btn btn-primary">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                      <asp:TemplateField ItemStyle-Width="333" HeaderText="Others" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblOthers" Visible="false" runat="server" Text='<%#Eval("Others_Filepath") %>'></asp:Label>
                                            <asp:HyperLink ID="hyOthers" runat="server" Target="_blank" CssClass="btn btn-primary">View / Download</asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Specify" HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSpecify" runat="server" Text='<%#Eval("Others_Filepath_Name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action"  HeaderStyle-BackColor="#003f6f" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                        <asp:LinkButton ID="lnkRemove" runat="server" 
                                            OnClientClick="return confirm('Do you want to Delete this Document?');" 
                                            OnClick="DeleteDocDetails" CssClass="btn btn-danger deleteBtn"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>

                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                        <br />

                        <div class="row px-1">
                            <div class="col-sm-3">
                                <label>PN cut off date<span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtpncutoffdate" runat="server" AutoComplete="off" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="col-sm-9">
                                <label>Remarks<span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtremarks" runat="server" AutoComplete="off" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row px-1">
                            <div class="text-center">
                                <input id="btnsubmit" type="button" class="btn btn-success" value="Sign & Submit to PA" />
                                <asp:Button ID="btnaccept" runat="server" OnClick="btnaccept_Click" Style="display: none" />
                            </div>
                        </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnadd" />
                    <asp:PostBackTrigger ControlID="btnaccept" />
                    <asp:PostBackTrigger ControlID="btnback" />
                    <asp:PostBackTrigger ControlID="btnUpload" />
                    
                </Triggers>
            </asp:UpdatePanel>

        </div>
    </section>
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
                    <button type="button" class="btn btn-info btn-lg" data-toggle="modal" data-target="#esignModal" style="display: none" id="btnErrorPopup"></button>

                    <div class="form-group" style="display: none">
                        <label for="ddlTokens">Tokens</label>
                        <div class="input-group mb-3">
                            <select class="form-control" id="ddlTokens">
                                <option>Select Device</option>
                            </select>
                        </div>
                    </div>
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                    <asp:HiddenField ID="hdnKeyID" runat="server" />
                    <asp:HiddenField ID="hdnbtntype" runat="server" />
                    <asp:HiddenField ID="hdnpdfsigndata" runat="server" />
                    <label id="lblTokenID" style="display: none"></label>
                    <asp:HiddenField ID="hdntokenID" runat="server" />
                    <div class="form-group">
                        <label for="tokenPassword">Password</label>
                        <input type="password" class="form-control" id="tokenPassword" placeholder="Password" />
                    </div>


                    <div id="divdata" class="form-group" style="display: none">

                        <input id="btnsignmodel" type="button" class="form-control btn btn-primary" style="background: #007bff !important; color: #fff !important;"
                            onclick="callSign();" value="Sign" />

                    </div>

                    <div id="divdatapdf" class="form-group" style="display: none">

                        <input id="btnsignmodelpdf" type="button" class="form-control btn btn-primary" style="background: #007bff !important; color: #fff !important;"
                            onclick="callpdfSign();" value="Sign" />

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
    <div id="esignModal" class="modal fade modal-error" role="dialog">
        <div class="modal-dialog">

            <!-- Modal content-->
            <div class="modal-content inner-popup">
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
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/css/Datepicker.js"></script>
    <script src="customJS/RROEsignbrowndata.js"></script>
    <script>
        $(window).on('load', function () {

            table = $('#ContentPlaceHolder1_grdReqReport').DataTable();
            table.destroy();

            if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_grdReqReport')) {
              //  debugger;
                table = $('#ContentPlaceHolder1_grdReqReport').DataTable({
                    "pageLength": 100,
                    "bAutoWidth": false
                    //"dom": "Bfrtip",
                    //"buttons": [{ extend: 'excelHtml5', footer: true }]
                })
            }

        });
    </script>


    <script>     
        function addValidation() {

            var pdfno = $('#ContentPlaceHolder1_txtawrdno').val();

            if (!pdfno) {
                Message('Error', 'Please Enter Award number', 'error');
                return false;
            }

            var txtAwrddate = $('#ContentPlaceHolder1_txtAwrddate').val();

            if (!txtAwrddate) {
                Message('Error', 'Please Select Award Date', 'error');
                return false;
            }


            var fileawards = document.getElementById('<%= flDoc.ClientID %>');
            if (fileawards.value == "" || fileawards.value == null) {
                Message('Error', 'Please Upload Award Document', 'error');
                document.getElementById('<%= flDoc.ClientID %>').focus();

                return false;
            }
            else if (fileawards != null && fileawards.files != null && fileawards.files.length > 0 && typeof (fileawards.files) != undefined) {
                if (fileawards.files[0].type != "application/pdf") {
                    Message('Error', 'Please Upload Award Document in .pdf file only', 'error');
                    return false;
                }


                var filecolonylayout = document.getElementById('<%= ColonyLayout.ClientID %>');
                if (filecolonylayout.value == "" || filecolonylayout.value == null) {
                    Message('Error', 'Please Upload Colony Layout Map Document', 'error');
                    document.getElementById('<%= ColonyLayout.ClientID %>').focus();

                    return false;
                }
                else if (filecolonylayout != null && filecolonylayout.files != null && filecolonylayout.files.length > 0 && typeof (filecolonylayout.files) != undefined) {
                    if (filecolonylayout.files[0].type != "application/pdf") {
                        Message('Error', 'Please Upload Colony Layout Map Document in .pdf file only', 'error');

                        return false;
                    }
                }
                var filepdflist = document.getElementById('<%= PDFList.ClientID %>');
                if (filepdflist.value == "" || filepdflist.value == null) {
                    Message('Error', 'Please Upload Approved PDF List Document', 'error');
                    document.getElementById('<%= PDFList.ClientID %>').focus();

                    return false;
                }
                else if (filepdflist != null && filepdflist.files != null && filepdflist.files.length > 0 && typeof (filepdflist.files) != undefined) {
                    if (filepdflist.files[0].type != "application/pdf") {
                        Message('Error', 'Please Upload Approved PDF List Document in .pdf file only', 'error');

                        return false;
                    }
                }
                var FileExeemption = document.getElementById('<%= RRSchemedoc.ClientID %>');
                if (FileExeemption.value == "" || FileExeemption.value == null) {
                    Message('Error', 'Please Upload R&R Scheme Document', 'error');
                    document.getElementById('<%= RRSchemedoc.ClientID %>').focus();

                    return false;
                }
                else if (FileExeemption != null && FileExeemption.files != null && FileExeemption.files.length > 0 && typeof (FileExeemption.files) != undefined) {
                    if (FileExeemption.files[0].type != "application/pdf") {
                        Message('Error', 'Please Upload R&R Scheme Document in .pdf file only', 'error');

                        return false;
                    }
                }

               <%-- var fileannesures = document.getElementById('<%= Annexuresdoc.ClientID %>');
                if (fileannesures.value == "" || fileannesures.value == null) {
                    Message('Error', 'Please Upload R&R Scheme Document', 'error');
                    document.getElementById('<%= Annexuresdoc.ClientID %>').focus();

                    return false;
                }
                else if (fileannesures != null && fileannesures.files != null && fileannesures.files.length > 0 && typeof (fileannesures.files) != undefined) {
                    if (fileannesures.files[0].type != "application/pdf") {
                        Message('Error', 'Please Upload R&R Scheme Document in .pdf file only', 'error');

                        return false;
                    }
                }


                var file7tables = document.getElementById('<%= SevenTablesschemedoc.ClientID %>');
                if (file7tables.value == "" || file7tables.value == null) {
                    Message('Error', 'Please Upload 7 table Document', 'error');
                    document.getElementById('<%= SevenTablesschemedoc.ClientID %>').focus();

                    return false;
                }
                else if (file7tables != null && file7tables.files != null && file7tables.files.length > 0 && typeof (file7tables.files) != undefined) {
                    if (file7tables.files[0].type != "application/pdf") {
                        Message('Error', 'Please Upload 7 table Document in .pdf file only', 'error');

                        return false;
                    }
                }--%>


            }
            return true;
        }

    </script>


    
<script type="text/javascript">
    function showhidebutton(st) {
        console.log("showhidebutton called with state: " + st);

        if (st === "hide") {
            $("#btnsubmit").prop("disabled", true).val("Habitation Submitted");
        } else {
            $("#btnsubmit").prop("disabled", false).val("Sign & Submit to PA");
        }
    }


    function disableDeleteButton() {
        $(".deleteBtn").each(function () {
            $(this).prop("disabled", true);      
            $(this).addClass("disabled");          
            $(this).removeAttr("href");          
            $(this).removeAttr("onclick");         
            $(this).css("pointer-events", "none"); 
            $(this).css("opacity", "0.6");         
           
        });
    }
</script>

<script type="text/javascript">

    function bindSubmitButton() {
        $("#btnsubmit").off('click').on('click', function () {
            if (document.getElementById('<%= hdnisfinalsubmitcompleted.ClientID %>').value == "N") {
                Message('Error', 'Please Submit all records', 'error');

                return false;
            }
            var docCount = parseInt(document.getElementById('<%= hfDocsCount.ClientID %>').value);

            if (isNaN(docCount) || docCount === 0) {
                Message('Error', 'Please add at least one record in the table', 'error');
                return false;
            }

            if (document.getElementById('<%= txtpncutoffdate.ClientID %>').value === "") {
                Message('Error', 'Please Select PN cut off date', 'error');
                document.getElementById('<%= txtpncutoffdate.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%= txtremarks.ClientID %>').value === "") {
                Message('Error', 'Please Enter Remarks', 'error');
                document.getElementById('<%= txtremarks.ClientID %>').focus();
                return false;
            }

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
                    if (document.getElementById("ContentPlaceHolder1_hfSignEnable").value === "Y") {
                        $('#tokenPassword').val('');
                        callListCHProvider();
                        $("#divdata").css("display", "block");
                        $("#divdatapdf").css("display", "none");
                        document.getElementById("ContentPlaceHolder1_hdnbtntype").value = "F";
                    }

                    if (document.getElementById("ContentPlaceHolder1_hfSignEnable").value === "N") {
                        $("[id*=btnaccept]").click();
                    }
                }
            });
        });
    }

 
    $(document).ready(function () {
        bindSubmitButton();
    });

   
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        bindSubmitButton();
    });
</script>



    <script type="text/javascript">

        var jq = jQuery.noConflict();

        function txtpncutoffdateDate() {

            var MarriageDatecadre = jq('#ContentPlaceHolder1_txtpncutoffdate').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy',
                endDate: new Date(),
                todayHighlight: true,
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var disabled = date > today;

                    if (disabled) {
                        return {
                            enabled: false,
                            classes: 'disabled-future-date',
                            tooltip: 'Future dates are not selectable'
                        };
                    }
                    return true;
                }
            }).on('changeDate', function (selected) {

            });

            jq('#ContentPlaceHolder1_txtpncutoffdate').prop('readonly', true);
        }

        jq(document).ready(function () {

            txtpncutoffdateDate();


            if (typeof (Sys) !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    txtpncutoffdateDate();
                });
            }
        });
    </script>


    <script type="text/javascript">

        var jq = jQuery.noConflict();


        function MarriageDate() {

            var MarriageDatecadre = jq('#ContentPlaceHolder1_txtAwrddate').datepicker({
                autoclose: true,
                format: 'dd/mm/yyyy',
                endDate: new Date(),
                todayHighlight: true,
                beforeShowDay: function (date) {
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var disabled = date > today;

                    if (disabled) {
                        return {
                            enabled: false,
                            classes: 'disabled-future-date',
                            tooltip: 'Future dates are not selectable'
                        };
                    }
                    return true;
                }
            }).on('changeDate', function (selected) {

            });

            jq('#ContentPlaceHolder1_txtAwrddate').prop('readonly', true);
        }

        jq(document).ready(function () {

            MarriageDate();


            if (typeof (Sys) !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    MarriageDate();
                });
            }
        });
    </script>


    <style>
        .file-section {
            border: 2px solid #ccc;
            padding: 15px;
            margin-bottom: 20px;
            border-radius: 8px;
            background-color: #f9f9f9;
        }
    </style>
</asp:Content>
