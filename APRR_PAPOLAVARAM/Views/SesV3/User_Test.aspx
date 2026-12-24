<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="User_Test.aspx.cs" Inherits="APRR_PAPOLAVARAM.obj.Release.Package.PackageTmp.Views.SesV3.User_Test" %>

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

        .dataTables_filter label {
            display: flex;
        }

        .dataTables_filter {
            margin-right: 100px;
        }

        @media (min-width:1200px) {
            .dt-buttons {
                position: absolute;
                right: 0px;
            }
        }
         #ContentPlaceHolder1_SecVillageListGrid thead tr:first-child {
            display: none;
         }

        
        
        

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="contact-box" style="background: #fff;">

        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Secretariat Village List                                   
                    </h5>
                </div>

                <div class="table-responsive">
                    <asp:GridView ID="SecVillageListGrid" runat="server" Style="width: 100%" ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found"
                        AutoGenerateColumns="false" class="table table-bordered "   ShowFooter="true">

                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <tr>
                                          <th></th>
                                         <th style="display: none"></th>
                                        <th>District Name</th>
                                        <th>Mandal Name</th>
                                        <th>Sec Code</th>
                                        <th>Sec Name</th>
                                        <th>Village Name</th>
                                    </tr>
                                </HeaderTemplate>

                                <ItemTemplate>

                                    <td>
                                        <asp:Label ID="lbldistname" runat="server" Text='<%# Eval("DistName") %>'></asp:Label>

                                    </td>
                                    <td style="text-align: center">
                                        <asp:Label ID="lblaasamiSub" runat="server" Text='<%# Bind("MandalName") %>'></asp:Label>
                                    </td>
                                    <td style="text-align: center">
                                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Sec_Code") %>'></asp:Label>
                                    </td>
                                    <td style="text-align: center">
                                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("Sec_Name") %>'></asp:Label>
                                    </td>
                                    <td style="text-align: center">
                                        <asp:Label ID="Label3" runat="server" Text='<%# Bind("VillageName") %>'></asp:Label>
                                    </td>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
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
