<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Hourly_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Hourly_Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        th,td{
            border-right:1px solid #aaa;
        }


        table tbody tr td input {
            width: auto !important;
        }

        .buttons {
            float: inherit;
        }

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }

       
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">PYS Submitted Report                                       
                    </h5>
                </div>
                <br />
                <br />
                <div runat="server" id="divnew" style="overflow: scroll">
                    <asp:GridView runat="server" ID="pyshourlygrid" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered "
                        HorizontalAlign="Center" ShowFooter="false">
                        <%--OnPreRender="pyshourlygrid_PreRender"--%>
                        <Columns>
                            <asp:TemplateField HeaderText="PS USER ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblpsuserid" Text='<%# Eval("PS_USER_ID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS CONFIRMED DATE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblconfirmeddate" Text='<%# Eval("PS_CONFIRMED_DATE","{0:dd-MM-yyyy}")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="0th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr0" Text='<%# Eval("0") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="1st HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr1" Text='<%# Eval("1") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="2nd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr2" Text='<%# Eval("2") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="3rd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr3" Text='<%# Eval("3") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="4th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr4" Text='<%# Eval("4") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="5th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr5" Text='<%# Eval("5") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="6th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr6" Text='<%# Eval("6") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="7th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr7" Text='<%# Eval("7") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="8th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr8" Text='<%# Eval("8") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="9th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr9" Text='<%# Eval("9") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="10th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr10" Text='<%# Eval("10") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="11th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr11" Text='<%# Eval("11") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="12th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr12" Text='<%# Eval("12") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="13th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr13" Text='<%# Eval("13") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="14th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr14" Text='<%# Eval("14") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="15th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr15" Text='<%# Eval("15") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="16th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr16" Text='<%# Eval("16") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="17th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr17" Text='<%# Eval("17") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="18th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr18" Text='<%# Eval("18") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="19th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr19" Text='<%# Eval("19") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="20th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr20" Text='<%# Eval("20") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="21st HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr21" Text='<%# Eval("21") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="22nd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr22" Text='<%# Eval("22") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="23rd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr23" Text='<%# Eval("23") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="24th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr24" Text='<%# Eval("24") %>' ItemStyle-Width="120"></asp:Label>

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

                <br />
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">MRO Submitted Report                                         
                    </h5>
                </div>
                <br />
                <br />
                <div runat="server" id="div1" style="overflow: scroll">
                    <asp:GridView runat="server" ID="Mrohourlygrid" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                        HorizontalAlign="Center" ShowFooter="false" OnPreRender="Mrohourlygrid_PreRender" CssClass="ContentPlaceHolder1_Mrohourlygridd" >
                        <%--OnPreRender="Mrohourlygrid_PreRender"--%>
                        <Columns>
                            <asp:TemplateField HeaderText="MRO USER ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblmrouserid" Text='<%# Eval("MRO_UserID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MRO CONFIRMATION DATE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblmroconfirmeddata" Text='<%# Eval("MRO_Confirmation_Date","{0:dd-MM-yyyy}")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="0th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr0" Text='<%# Eval("0") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="1st HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr1" Text='<%# Eval("1") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="2nd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr2" Text='<%# Eval("2") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="3rd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr3" Text='<%# Eval("3") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="4th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr4" Text='<%# Eval("4") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="5th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr5" Text='<%# Eval("5") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="6th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr6" Text='<%# Eval("6") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="7th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr7" Text='<%# Eval("7") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="8th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr8" Text='<%# Eval("8") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="9th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr9" Text='<%# Eval("9") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="10th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr10" Text='<%# Eval("10") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="11th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr11" Text='<%# Eval("11") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="12th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr12" Text='<%# Eval("12") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="13th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr13" Text='<%# Eval("13") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="14th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr14" Text='<%# Eval("14") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="15th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr15" Text='<%# Eval("15") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="16th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr16" Text='<%# Eval("16") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="17th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr17" Text='<%# Eval("17") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="18th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr18" Text='<%# Eval("18") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="19th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr19" Text='<%# Eval("19") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="20th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr20" Text='<%# Eval("20") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="21st HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr21" Text='<%# Eval("21") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="22nd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr22" Text='<%# Eval("22") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="23rd HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr23" Text='<%# Eval("23") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="24th HOUR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhr24" Text='<%# Eval("24") %>' ItemStyle-Width="120"></asp:Label>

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
                <br />

            </div>
        </div>

    </section>
    <%--<script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>--%>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
    <script>
        $(document).ready(function () {
            $("#ContentPlaceHolder1_pyshourlygrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                scrollX: true
            }); 
            });
    </script>
  <script>
        $(window).on('load', function () {

            table = $('#ContentPlaceHolder1_Mrohourlygrid').DataTable();
            table.destroy();

            if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_Mrohourlygrid')) {
                debugger;
                table = $('#ContentPlaceHolder1_Mrohourlygrid').DataTable({
                    "pageLength": 10,
                    scrollX: true
                   
                })
            }
              });
    </script>
   
</asp:Content>
