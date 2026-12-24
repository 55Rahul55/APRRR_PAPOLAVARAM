<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Polavaram_HHSID_InterRelationship_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Polavaram_HHSID_InterRelationship_V3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }
        .card-style1 {
            padding:0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Members Inter change from One HHS ID to another HHS ID</h5>
                </div>
                <div class="row">
                    <div class="col-md-3"></div>
                    <div class="col-md-4">
                        <asp:Label ID="Label1" runat="server" Text="HHSID" Style="text-align: left; font-weight: bold;"></asp:Label><br />
                        <asp:TextBox ID="txthhsid" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-5">
                        <asp:Button ID="btnget" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnget_Click"  Style="margin-top:21px"/>
                    </div>
                    <div class=" " runat="server" id="divnew" style="overflow: auto;">
                        <asp:GridView runat="server" ID="polavaramdatagrid"
                            ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable" CssClass="ContentPlaceHolder1_polavaramdatagrid">
                            <Columns>
                                <asp:TemplateField HeaderText="Select" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="70" ItemStyle-HorizontalAlign="center">
                                    <%--<EditItemTemplate>
                                        <asp:CheckBox ID="CheckBox1" runat="server" />
                                    </EditItemTemplate>--%>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkitems" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblhouseholdid" Text='<%# Eval("HOSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>


                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FAMILY MEMBER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblfamilyid" Text='<%# Eval("Family_Member_ID") %>' ItemStyle-Width="120"></asp:Label>


                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="AADHAR " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblaadhar" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblname" Text='<%# Eval("name") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FATHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblfathername" Text='<%# Eval("FATHER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="DATE OF BIRTH " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lbldob" Text='<%# Eval("DOB") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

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
                <div class="row" id="updatehhsid" runat="server" visible="false">
                    <div class="col-md-3"></div>
                    <div class="col-md-4">
                        <asp:Label ID="LblID" runat="server" Text="HHSID" Style="text-align: left; font-weight: bold;"></asp:Label><br />
                        <asp:TextBox ID="txthhsidnew" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-5">
                        <br />
                        <asp:Button ID="btnupdate" runat="server" Text="Update" CssClass="btn btn-success" OnClick="btnupdate_Click" />
                    </div>
                    <asp:Label runat="server" ID="lblselectedtxt"></asp:Label>
                </div>

            </div>
        </div>
    </section>


    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_polavaramdatagrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_polavaramdatagrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable();
            }

        });

    </script>
</asp:Content>
