<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HabitationClusterWiseReport.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.HabitationClusterWiseReport" %>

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box" style="background: #fff;">

        <div class="container" style="text-align: center">

            <br />

            <div class="card-style1" runat="server" id="divproforma">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Habitation Clusters SES Survey Status - Received
                        in web portal as on 
                        <br />
                        <asp:Label ID="datelbl" runat="server" Text="Label"></asp:Label>
                    </h5>
                </div>
                <br />
                <div style="margin-left: 80% !important;">
                    <%--<asp:Button runat="server" ID="btnExcel" OnClientClick="Download()" Text="Export to Excel" CssClass="btn btn-success" />--%>
                    <button class="btn btn-success" id="btnDownload">Export to Excel</button>
                </div>
                <br />
                <div runat="server" id="divnew" style="overflow: scroll;">

                    <asp:GridView ID="grdhabitationreport" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered"
                        HorizontalAlign="Center" ShowFooter="true" OnPreRender="grdhabitationreport_PreRender" OnRowDataBound="grdhabitationreport_RowDataBound">
                        <Columns>

                            <asp:TemplateField HeaderText="HABITATION_NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblhabitname" Text='<%# Eval("HABITATION_NAME")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblhabitname" Text="Total" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CLUSTER_ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblClusterID" Text='<%# Eval("CLUSTER_ID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalCLusterID" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CLUSTER_NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblClusterName" Text='<%# Eval("CLUSTER_NAME")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalCLusterName" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="No.of Families" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfamilycnt" Text='<%# Eval("Total_HHSID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalFamilycnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total No.of Family Members" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfamilymemcnt" Text='<%# Eval("Total_Family_Members") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="No.of Families HHS Completed" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfamilycnthhscomp" Text='<%# Eval("All_Family_Members_Completed_HHSID_Cnt") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilycnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="No.of Family Members HHS Completed " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfamilymemcnthhscomp" Text='<%# Eval("Ses_Survey_Completed_Members") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="% of Completed " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPercomp" Text="" ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               <%-- <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>


                        </Columns>
                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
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
                <br />
                <br />
            </div>
        </div>

    </section>

    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>

    <script src="/APRRPACK/Styles/Datatables/dataTables.buttons.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>

    <script type="text/javascript">
        //$(document).ready(function () {
        //    $('#ContentPlaceHolder1_grdhabitationreport').dataTable({
        //        "PageLength": 100
        //    });
        //});

        $(window).on('load', function () {

            table = $('#ContentPlaceHolder1_grdhabitationreport').DataTable();
            table.destroy();

            if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_grdhabitationreport')) {
                debugger;
                table = $('#ContentPlaceHolder1_grdhabitationreport').DataTable({
                    "pageLength": 100
                    //"dom": "Bfrtip",
                    //"buttons": [{ extend: 'excelHtml5', footer: true }]
                })
            }

        });


        $('#btnDownload').click(function () {
            //alert('Export Button CLicked');
            var cuDate = new Date();
            //alert(cuDate.toLocaleTimeString());
            $('#ContentPlaceHolder1_grdhabitationreport').table2excel({
                name: "Table2Excel",
                filename: "habitation_Cluster_Report_" + cuDate.toLocaleTimeString(),
                extn: "xlsx"
            });
            return false;
        });

    </script>

</asp:Content>
