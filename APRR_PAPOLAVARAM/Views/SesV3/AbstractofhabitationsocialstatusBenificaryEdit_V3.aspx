<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="AbstractofhabitationsocialstatusBenificaryEdit_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.AbstractofhabitationsocialstatusBenificaryEdit_V3" %>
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

        #ContentPlaceHolder1_txtPdfRemarks {
            background: #cbffef !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box" style="background: #fff;">

        <div class="container" style="text-align: center">

            <div class="card-style1" runat="server" id="divMain">

                <!-- Heading -->
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">R&R Officer - PDF /PAF Family Edit</h5>
                </div>
                <div class="row mb-1  m-0">
                    <div class="float-end">
                        <asp:HiddenField runat="server" ID="hdnHHSID" />
                        <asp:HiddenField runat="server" ID="hdnAdhar" />
                        <asp:HiddenField runat="server" ID="hdnPDFID" />
                        <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-warning pull-right" OnClick="btnback_Click" Style="margin-top: 5px" />
                    </div>
                </div>


                <br />
                <!-- Basic Family Details -->
                <div class="row" runat="server" id="divFamilyDetails" style="overflow: scroll; max-height: 700px;">

                    <asp:GridView ID="grdPDFDetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowDataBound="grdPDFDetails_RowDataBound"
                        HorizontalAlign="Center" ShowFooter="true" OnPreRender="grdPDFDetails_PreRender">
                        <%----%>

                        <Columns>

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%--<asp:Label runat="server" Text="Total"></asp:Label>--%>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PDF ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="PDFId" Text='<%# Eval("PDFID") %>' ItemStyle-Width="120"></asp:Label>
                                    <asp:HiddenField runat="server" ID="FamilyMemberID" Value='<%# Eval("FamilymemberID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Head Name" HeaderStyle-HorizontalAlign="Center">

                                <ItemTemplate>
                                    <asp:Label ID="lblHeadname" runat="server" Text='<%#Eval("PDF_Head_Name")%>'></asp:Label>
                                    <%--<asp:LinkButton ID="lnkbtnBenificaryName" runat="server" Text='<%#Eval("Name")%>' CommandName="VIEWHHS" CommandArgument='<%#Eval("ROWID")%>' style="color:blue;font:bold"></asp:LinkButton>--%>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Member Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="30px">

                                <ItemTemplate>

                                    <asp:Label ID="lblmembername" runat="server" Text='<%#Eval("NAME")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtcaste" Text='<%#Eval("Caste")%>' CssClass="form-control" Width="100%"></asp:TextBox>--%>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Relation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px">

                                <ItemTemplate>

                                    <asp:Label ID="lblrelation" runat="server" Text='<%#Eval("RelationDesc")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtsubcaste" Text='<%#Eval("subcaste")%>' CssClass="form-control"></asp:TextBox>--%>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">

                                <ItemTemplate>

                                    <asp:LinkButton runat="server" ID="lnkdelete" CssClass="btn btn-danger" Text="Remove"
                                        OnClientClick="return confirm('Are you sure you want to Remove this Member ?')" OnClick="lnkdelete_Click"></asp:LinkButton>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txtRemarks" Text='<%#Eval("Remarks")%>' CssClass="form-control"></asp:TextBox>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>
                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>

                </div>
                <br />
                <br />
                <!-- Bank details -->
                <div>
                    <div class="formmainheading1">
                        <h6 style="text-align: center; color: white">Bank Details</h6>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Account No<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtAccoutNo" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>Bank Name<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>Branch Name<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtBranchName" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>IFSC<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtIFSC" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>

                        <%--<table>
                            <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                        </table>--%>
                    </div>
                </div>
                <br />
                <br />
                <!-- Plot allocation Details -->
                <div>
                    <div class="formmainheading1">
                        <h6 style="text-align: center; color: white">Plot Allocation Details</h6>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Plot Id<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtPLotID" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-9">
                            <label>Colony Name<span style="color: red">*</span>:</label>
                            <%-- <asp:TextBox ID="txtColonyName" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                            <asp:HiddenField ID="hdColonyID" runat="server" />--%>
                            <asp:DropDownList ID="ddlColonyDetails" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <br />
                <br />
                <div>
                    <div class="formmainheading1">
                        <h6 style="text-align: center; color: white">Adjacent Plot Details</h6>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label>East<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtEast" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>West<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtWest" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>North<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtNorth" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>South<span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtSouth" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <br />
                <br />
                <!-- Other Benefits -->
                <div>
                    <div class="formmainheading1">
                        <h6 style="text-align: center; color: white">Other Benefits</h6>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Cattle & Petty Shops<span style="color: red">*</span>:</label>&nbsp; &nbsp; 
                            <i id="delcattlepayment" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsCattle','txtCattlePayment')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdnIsCattle" Value="1" />
                            <asp:TextBox ID="txtCattlePayment" runat="server" CssClass="form-control" MaxLength="50"
                                 Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>One Time Assistance<span style="color: red">*</span>:</label>&nbsp; &nbsp; 
                            <i id="delassitanceallowance" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsAssitance','txtonetimeAllowance')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdnIsAssitance" Value="1" />
                            <asp:TextBox ID="txtonetimeAllowance" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>Transportation<span style="color: red">*</span>:</label>&nbsp; &nbsp; 
                            <i id="deltransportallowance" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsTransport','txtTransportAllowance')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdnIsTransport" Value="1" />
                            <asp:TextBox ID="txtTransportAllowance" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>One Time Resettlement<span style="color: red">*</span>:</label>&nbsp; &nbsp; 
                            <i id="delonetimeresettlement" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsResettlement','txtorResettlement')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdnIsResettlement" Value="1" />
                            <asp:TextBox ID="txtorResettlement" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                            <label>Choice of Annuity<span style="color: red">*</span>:</label>&nbsp; &nbsp; 
                            <i id="delChoiceofAnnuity" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsAnnuity','txtAnnuity')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdnIsAnnuity" Value="1" />
                            <asp:TextBox ID="txtAnnuity" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>Special Provision for SC/ST<span style="color: red">*</span>:</label>
                            &nbsp; &nbsp; <i id="delIsprovisionforscst" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsdelprovisionforscst','txtScstAllowance')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdndelprovisionforscst" Value="1" />
                            <asp:TextBox ID="txtScstAllowance" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <label>Artisans & Small Traders<span style="color: red">*</span>:</label>
                            &nbsp; &nbsp; <i id="deltraderamount" class='fas fa-trash' style="color: red;" onclick="OtherBenefitUpdate('hdnIsTraderAmount','txtTraderAmount')"></i>&nbsp; &nbsp;
                            <asp:HiddenField runat="server" ID="hdnIsTraderAmount" Value="1" />
                            <asp:TextBox ID="txtTraderAmount" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                         <div class="col-sm-3">
                            <label>Total Amount<span style="color: red">*</span>:</label>
                             <asp:HiddenField runat="server" ID="hdnTotalAmount" Value="1" />
                            <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" MaxLength="50"
                                onkeypress="validateAlphabets()" AutoComplete="off" Enabled="false"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <br />
                <br />
                <!-- textarea and buttons -->
                <div class="row">
                    <div class="col-sm-6">
                        <label>Remarks :</label>
                        <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" Height="80%" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-sm-6">
                        <div class="row" style="margin-top:50px;">
                            <div class="col-sm-4" runat="server" id="divRROApprove" style="display:grid;">
                                <asp:Button runat="server" ID="btnRROapprove" Text="Approve" CssClass="btn btn-success pull-Center"
                                    Font-Bold="true" OnClick="btnRROapprove_Click" />
                            </div>
                            <div class="col-sm-4" runat="server" id="divRROReject" style="display:grid;">
                                <asp:Button runat="server" ID="btnRROreject" Text="Reject" CssClass="btn btn-danger pull-Center"
                                    Font-Bold="true" />
                            </div>
                            <div class="col-sm-4" runat="server" id="divGenerateFormX" style="display:grid;">
                                <asp:Button runat="server" ID="btnGenerateFormX" Text="Generate Form X" CssClass="btn btn-primary pull-Center"
                                    Font-Bold="true" OnClick="btnGenerateFormX_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <br /><br />
            </div>

        </div>

    </section>

 <script type="text/javascript" src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>

    <script type="text/javascript">
        $(window).on('load', function () {

            table = $('#ContentPlaceHolder1_grdPDFDetails').DataTable();
            table.destroy();

            if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_grdPDFDetails')) {
                //debugger;
                table = $('#ContentPlaceHolder1_grdPDFDetails').DataTable({
                    paging: false
                })
            }

        });

        function Validate() {
            debugger;
            // Bank Details Validation  txtPLotID
            //if ($('#ContentPlaceHolder1_txtAccoutNo').val() == "") {
            //    Message('Error', 'Please enter the Bank AccountNo', 'error');
            //    console.log("out document ready");
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtBankName').val() == "") {
            //    Message('Error', 'Please enter the Bank Name', 'error');
            //    console.log("out document ready");
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtBranchName').val() == "") {
            //    Message('Error', 'Please enter the Branch Name', 'error');
            //    console.log("out document ready");
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtIFSC').val() == "") {
            //    Message('Error', 'Please enter the Bank IFSC', 'error');
            //    return false;
            //}
            //// Plot Details Vaildation
            //else if ($('#ContentPlaceHolder1_txtPLotID').val() == "") {
            //    Message('Error', 'Please enter the Plot ID', 'error');
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtEast').val() == "") {
            //    Message('Error', 'Please enter the Plot Adjacent East details', 'error');
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtWest').val() == "") {
            //    Message('Error', 'Please enter the Plot Adjacent West details', 'error');
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtNorth').val() == "") {
            //    Message('Error', 'Please enter the Plot Adjacent North details', 'error');
            //    return false;
            //} else if ($('#ContentPlaceHolder1_txtSouth').val() == "") {
            //    Message('Error', 'Please enter the Plot Adjacent South details', 'error');
            //    return false;
            //} txtRemarks

            if ($('#ContentPlaceHolder1_txtRemarks').val() == "") {
                Message('Error', 'Please enter the Remarks', 'error');
                return false;
            }
        }

        function OtherBenefitUpdate(hiddenID, controlID) {
            console.log(controlID);
            var currentvalue = $('#ContentPlaceHolder1_' + controlID + '').val();
            var totalAmount = $('#ContentPlaceHolder1_txtTotalAmount').val();
            totalAmount = totalAmount - currentvalue;
            $('#ContentPlaceHolder1_' + controlID + '').val('0');
            $('#ContentPlaceHolder1_txtTotalAmount').val(totalAmount);
            $('#ContentPlaceHolder1_hdnTotalAmount').val(totalAmount);
            $('#ContentPlaceHolder1_' + hiddenID + '').val('0');
            Message('Success', 'Details Updated Successfully', 'success');
        }
</script>
</asp:Content>
