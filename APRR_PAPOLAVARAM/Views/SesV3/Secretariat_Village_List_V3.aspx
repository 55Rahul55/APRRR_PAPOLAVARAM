<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Secretariat_Village_List_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Secretariat_Village_List_V3" %>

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

        .tableFixHead {
            table-layout: fixed;
            border-collapse: collapse;
        }

            .tableFixHead tbody {
                overflow: auto;
            }

        th {
            /*background: cornflowerblue !important;*/
            background: #074a86 !important;
            color: white !important;
            position: sticky !important;
            top: 0;
            box-shadow: 0 2px 2px -1px rgba(0,0,0,0.4);
        }

        th, td {
            padding: 0.25rem;
        }

        #ContentPlaceHolder1_SecretariatVillageListGrid thead th:first-child{
            width:100px !important;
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
                <div class="tableFixHead " runat="server" id="divnew" style="overflow: auto; height: 400px; margin: 8px 0px; margin-left:10px;">
                    <asp:GridView runat="server" ID="SecretariatVillageListGrid"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered ">

                        <%--OnPreRender="Polavaramexistingmasterdatagrid_PreRender"  --%>
                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DISTRICT NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lbldistname" Text='<%# Eval("DistName")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="Label1" Text="Total" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                               
                            </asp:TemplateField>

                            <%--   <asp:TemplateField HeaderText="DISTRICT ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDistID" Text='<%# Eval("DistID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalFamilycnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                            <%--   <asp:TemplateField HeaderText="MANDAL ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMandalID" Text='<%# Eval("MandalID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="MANDAL NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMandalName" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SEC CODE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSecCode" Text='<%# Eval("Sec_Code") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SEC NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSecName" Text='<%# Eval("Sec_Name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%-- <FooterTemplate>
                                    <asp:Label ID="Label3" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <%--    <asp:TemplateField HeaderText="VILLAGE ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVillageID" Text='<%# Eval("VillageID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="Label5" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="VILLAGE NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblVillageName" Text='<%# Eval("VillageName") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label7" Text="" runat="server"></asp:Label>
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
    <style>
        .buttons {
            float: inherit;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_SecretariatVillageListGrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_SecretariatVillageListGrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    pageLength: 100,
                    autowidth: true,
                    dom: 'Blfrtip',
                    responsive: true,

                    buttons: [
                        {
                            extend: 'excel',
                            filename: 'Secretariat_Village_List'
                        }
                    ]


                });
            }

        });

    </script>


</asp:Content>
