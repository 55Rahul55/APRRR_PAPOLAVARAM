<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="AbstractofhabitationsocialstatusLatest.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.AbstractofhabitationsocialstatusLatest" %>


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
           .card-style1 {
 padding: 0px !important;
}
          table.table.table-bordered{
              margin-bottom:0px;
          }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">

        <div class="container" style="text-align: center">

            <br />

            <div class="card-style1" runat="server" id="divproforma" visible="false">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">R&R Officer - Scheme Details - Modification</h5>
                </div>
                <br />
                <div class="formmainheading1">
                    <b>DD No : </b>
                    <label id="lblddNo" runat="server">DD12356</label>
                    &nbsp; &nbsp; &nbsp; &nbsp;
                    <b>DD Date : </b>
                    <label id="lblddDate" runat="server">09/05/2023</label>
                </div>

                <br />
                <div class="row" runat="server" id="divnew" style="overflow: scroll; max-height: 700px;">

                    <asp:GridView ID="grdschemeproforma" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowDataBound="grdschemeproforma_RowDataBound"
                        HorizontalAlign="Center" ShowFooter="false" OnPreRender="grdschemeproforma_PreRender">
                        <%----%>

                        <Columns>

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                    <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%--<asp:Label runat="server" Text="Total"></asp:Label>--%>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Habitation" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                  ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHabitation" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>
                                    
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PDFID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                  ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="PDFID" Text='<%# Eval("PDFID") %>' ItemStyle-Width="120"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hdnHHSID" Value='<%# Eval("HHSID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Benificiary Name" HeaderStyle-HorizontalAlign="Center">

                                <ItemTemplate>
                                    <asp:Label ID="lblname" runat="server" Text='<%#Eval("Name")%>'></asp:Label>
                                    <%--<asp:LinkButton ID="lnkbtnBenificaryName" runat="server" Text='<%#Eval("Name")%>' CommandName="VIEWHHS" CommandArgument='<%#Eval("ROWID")%>' style="color:blue;font:bold"></asp:LinkButton>--%>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Caste" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="30px">

                                <ItemTemplate>

                                    <asp:Label ID="lblcaste" runat="server" Text='<%#Eval("Caste")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtcaste" Text='<%#Eval("Caste")%>' CssClass="form-control" Width="100%"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SubCaste" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="50px">

                                <ItemTemplate>

                                    <asp:Label ID="lblsubsubcaste" runat="server" Text='<%#Eval("subcaste")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtsubcaste" Text='<%#Eval("subcaste")%>' CssClass="form-control"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Ration Card Number" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">

                                <ItemTemplate>

                                    <asp:Label ID="lblrationcard" runat="server" Text='<%#Eval("Ration_Card")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtrationcard" Text='<%#Eval("Ration_Card")%>' CssClass="form-control"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name of the Bank" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>

                                    <asp:Label ID="lblbankname" runat="server" Text='<%#Eval("NameOfTheBank")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtbankname" Text='<%#Eval("NameOfTheBank")%>' CssClass="form-control"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Account No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>

                                    <asp:Label ID="lblbankaccount" runat="server" Text='<%#Eval("BANK_ACCOUNT")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtbankaccount" Text='<%#Eval("BANK_ACCOUNT")%>' CssClass="form-control"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IFSC No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>

                                    <asp:Label ID="lblifsc" runat="server" Text='<%#Eval("IFSC")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtifsc" Text='<%#Eval("IFSC")%>' CssClass="form-control"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Aadhaar No." HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>
                                    <asp:Label ID="lblaadhaar" runat="server" Text='<%#Eval("AADHAR")%>'></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Is PDF or PAF" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left">

                                <ItemTemplate>

                                    <asp:Label ID="lblpdforpaf" runat="server" Text='<%#Eval("IS_pdf_Paf")%>'></asp:Label>
                                    <%--<asp:TextBox runat="server" ID="txtpdforpaf" Text='<%#Eval("IS_pdf_Paf")%>' CssClass="form-control"></asp:TextBox>--%>

                                </ItemTemplate>

                            </asp:TemplateField>                            

                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%--<asp:LinkButton ID="lnkhabitantView" runat="server" CommandArgument='<%# Eval("HHSID") %>'
                                        CommandName="View" CssClass="btn btn-primary" Text="View"></asp:LinkButton>--%>
                                    <asp:LinkButton runat="server" ID="lnkdelete" CssClass="btn btn-primary" Text="View" OnClick="lnkView_Click"></asp:LinkButton>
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
              <%--  <div class="row" runat="server">
                    <div style="text-align: center">
                        <asp:Button ID="btnview" runat="server" Text="View/ Download" CssClass="btn btn-primary" OnClick="btnview_Click" />
                    </div>
                </div>--%>
            </div>
        </div>

    </section>

    <script type="text/javascript" src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>

</asp:Content>
