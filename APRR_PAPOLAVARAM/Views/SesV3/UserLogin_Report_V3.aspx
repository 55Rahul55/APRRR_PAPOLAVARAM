<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="UserLogin_Report_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.UserLogin_Report_V3" %>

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
                    <h5 style="text-align: center; color: white">User Login Report                                         
                    </h5>

                </div>
                <br />
               
                <div class="row" runat="server" id="divnew" style="overflow: scroll;">
                    <asp:GridView runat="server" ID="userloginreportgrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered ">
                        <%--OnPreRender="Polavaramexistingmasterdatagrid_PreRender"--%>
                        <Columns>
                            <asp:TemplateField HeaderText="S.NO" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="70">

                                <ItemTemplate>
                                    <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                               
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="USER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lbluserid" Text='<%# Eval("UserID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                               
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="LAST LOGIN DATE AND TIME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbllastlogindateandtime" Text='<%# Eval("LastLoginDateAndTime") %>' ItemStyle-Width="120"></asp:Label>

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

    <!-- Scripts -->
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

            var htmlRow = $("#ContentPlaceHolder1_userloginreportgrids").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_userloginreportgrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    pageLength: 100,
                    autowidth: true,
                    dom: 'Blfrtip',
                    responsive: true,

                    buttons: [
                        {
                            extend: 'excel',
                            filename: 'User_LoginId'
                        }
                    ]


                });
            }

        });

    </script>

</asp:Content>
