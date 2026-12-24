<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="PYS_Approve_NotForwardedReport.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PYS_Approve_NotForwardedReport" %>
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
                  .card-style1 {
            padding:0px;
        }
                  table thead{
                      font-size:12px;
                      font-weight:100;
                  }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">PYS Approve Not Forwarded Report                                     
                    </h5> 
                </div> 
                <asp:HiddenField ID="hdnhabitationid" runat="server" /> 
                <div class=" " runat="server" id="divnew" style="overflow: auto;">
                    <asp:GridView runat="server" ID="notforwardedreportgrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " OnPreRender="notforwardedreportgrid_PreRender">
                       
                        <Columns>
                            <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblHouseHold_ID" Text='<%# Eval("HOUSEHOLD_ID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblname" Text='<%# Eval("Name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclusterid" Text='<%# Eval("ClusterID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                              
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS DIGITALLY CONFIRM" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblIsPsConfirm" Text='<%# Eval("IS_PS_CONFIRM") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS USER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPsUserID" Text='<%# Eval("PS_USER_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                              
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS DIGITALLY CONFIRMED DATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPsConfirmedDate" Text='<%# Eval("PS_CONFIRMED_DATE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATION ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120" Visible="false">
                                <ItemTemplate>
                                   <%-- <asp:Label runat="server" ID="lblHabitation" Text='<%# Eval("HABITATION_ID") %>' ItemStyle-Width="120"></asp:Label>--%>
                                 <asp:HiddenField runat="server" ID="lblFamilyMemberID" Value='<%# Eval("HABITATION_ID") %>' />
                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhabitationname" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>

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
    <style>
        .buttons {
            float: inherit;
        }
    </style>
   
    <script type="text/javascript">
        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_notforwardedreportgrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_notforwardedreportgrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    pageLength: 100,
                    autowidth: true,
                    //added by RRR
                    dom: 'Blfrtip',
                    responsive: true,
                    buttons: [
                        {
                            extend: 'excel',
                            filename: 'PYS_Approve_NotForwardedReport' 
                        }
                    ]
                });
            }

        });

    </script>
</asp:Content>
