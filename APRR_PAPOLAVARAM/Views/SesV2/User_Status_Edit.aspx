<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="User_Status_Edit.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.User_Status_Edit" %>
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

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }
        /* .dt-buttons {
            float: right;
            margin-left: 920px;
            margin-top:10px;
        }*/
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">User Status Edit                                          
                    </h5>

                </div>
                <br />
             
           
                 <div class="row">
                 <div class="col-md-3"></div>
                 <div class="col-md-4">
                     <asp:Label ID="lbluserid" runat="server" Text="User ID"  style="text-align: left; font-weight:bold;" ></asp:Label><br />
                     <asp:TextBox ID="txtuserid" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                 
                  <div class="col-md-4">
                     <br /> <asp:Button ID="btnget" runat="server" Text="GET" CssClass="btn btn-success"  />
                </div>
            </div>
                  
                   
                 

                <div class="row" runat="server" id="divnew" style="overflow: scroll;">
                    <asp:GridView runat="server" ID="userstatuseditdatagrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered ">
                        <%--OnPreRender="Polavaramexistingmasterdatagrid_PreRender"--%>
                        <Columns>
                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblhabitname" Text='<%# Eval("HABITATION_NAME")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="Label1" Text="Total" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHouseHold_ID" Text='<%# Eval("HOSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalFamilycnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblName" Text='<%# Eval("Name") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FATHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFatherName" Text='<%# Eval("FATHER_NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="AADHAR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAadhar" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF BIRTH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDOB" Text='<%# Eval("DOB") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="Label3" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CASTE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCaste" Text='<%# Eval("CASTE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="Label5" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SUB CASTE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSub_Caste" Text='<%# Eval("SUB_CASTE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label7" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RELATION" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRelation" Text='<%# Eval("RELATION") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>

                        </Columns>
                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <%-- <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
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

    </section>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

</asp:Content>

