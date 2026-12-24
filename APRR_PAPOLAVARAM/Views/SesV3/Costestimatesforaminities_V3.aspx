<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Costestimatesforaminities_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Costestimatesforaminities_V3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .card-style1 {
            padding: 0px !important;
        }
    </style>

    <script type="text/javascript">
        function val(e) {

            var ddlcolonyID = document.getElementById('<%= ddlcolonyId.ClientID %>').value;
            if (ddlcolonyID == 0 || ddlcolonyID == null) {
                Message('Error', 'Please Select Colony Name', 'error')
                document.getElementById('<%= ddlcolonyId.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="contact-box">
        <div class="container">
            <div class="card-style1" style="padding-top: 15px !important;">
                <div runat="server" id="Dprint">
                    <div>
                        <h5 class="formmainheading" style="text-align: center">Colony Details
                        </h5>


                    </div>
                    <div class="alert alert-primary p-1" style="margin: 0px; border-radius: 0px; background-color: #bccce5;">
                        <div class="col-md-4 d-flex justify-content-center align-items-center">
                            <label style="width: 40%; font-weight: bold;">Colony Name <span style="color: red">*</span>:</label><asp:HiddenField ID="hdncolID" runat="server" />
                            <asp:DropDownList ID="ddlcolonyId" runat="server" CssClass="form-control"
                                OnSelectedIndexChanged="ddlcolonyId_SelectedIndexChanged" AutoPostBack="true" Style="margin: 0px; width: 75%;">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row" style="margin: 0px; background-color: #cddef9; padding: 20px 0px; border-radius: 0px;">
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Colony Name :</label>
                            <asp:Label ID="lblColonyName" runat="server"></asp:Label>
                        </div>
                        <%--<div class="col-sm-4">
                            <label style="font-weight: bold">No.of Estimated Beneficiary In That Colony :</label>
                                <asp:Label ID="lblNoBenf" runat="server"></asp:Label>
                        </div>--%>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">District :</label>
                            <asp:Label ID="lblDistName" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Mandal :</label>
                            <asp:Label ID="lblMandName" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Village :</label>
                            <asp:Label ID="lblVillName" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Latitude :</label>
                            <asp:Label ID="lblLatitudeName" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Longitude :</label>
                            <asp:Label ID="lblLongitudeName" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">No.of Plots in the Colony :</label>
                            <asp:Label ID="lblNoPlots" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Name of the Executing Agency :</label>
                            <asp:Label ID="lblagencyName" runat="server"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <label style="font-weight: bold">Colony Extent [Acers] :</label>
                            <asp:Label ID="lblColExtent" runat="server"></asp:Label>
                        </div>
                    </div>
                    <br />
                    <div class="table-responsive">
                        <div runat="server" id="divgrid">
                            <asp:GridView ID="gridtable" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowDataBound="gridtable_RowDataBound"
                                HorizontalAlign="Center" ShowFooter="true" OnPreRender="gridtable_PreRender">
                                <%----%>

                                <Columns>

                                    <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label runat="server" Text="Total"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="R & R Component" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="ComId" Text='<%# Eval("ComponentName") %>' ItemStyle-Width="120"></asp:Label>
                                            <asp:HiddenField runat="server" ID="colonyId" />
                                            <%-- ComponentName ComponentID --%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="Desc" Text='<%# Eval("Desc") %>' ItemStyle-Width="120"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ItemStyle-Width="120"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label runat="server" ID="totalarea" ItemStyle-Width="120" ItemStyle-HorizontalAlign="Center"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblcost" Text='<%# Eval("Cost") %>' ItemStyle-Width="120"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label runat="server" ID="totalcost" ItemStyle-Width="120"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblremarks" Text='<%# Eval("Remarks") %>'></asp:Label>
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
                    </div>
                </div>

                <div class="row" runat="server" id="divviewordownoad" visible="false">
                    <%--class="float-right" style="text-align:center"--%>
                    <div style="text-align: center">
                        <asp:Button ID="btnprint" runat="server" Text="View/ Download" target="_blank" CssClass="btn btn-primary" OnClientClick="return val(event)"
                            OnClick="btnprint_Click" />
                    </div>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript" src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
</asp:Content>
