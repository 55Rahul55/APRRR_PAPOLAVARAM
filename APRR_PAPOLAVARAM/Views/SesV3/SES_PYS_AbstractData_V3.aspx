<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_PYS_AbstractData_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_PYS_AbstractData" %>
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
         .buttons{
            float:inherit;
        }
       
        .card-style1
        {
            padding:0px !important;
        }
        #ContentPlaceHolder1_pysabsdatagrid tbody tr td:last-child{
            width:100% !important;
            display:flex;
            gap:12px;
        }
         #ContentPlaceHolder1_pysabsdatagrid tbody tr td:last-child a{
             margin-bottom:0px !important;
         }
         @media (min-width:1200px){
             .dt-buttons{
                 position:absolute;
                 right:0px;
             }
         }
         
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="contact-box" style="background: #fff;">
         <div class="container" style="text-align: center">
              <div class="card-style1" runat="server" id="divproforma">
                   <div class="formmainheading1">
                      <h5 style="text-align: center; color: white">PYS Wise Progress                                     
                      </h5>                      
                </div>
                  <asp:HiddenField ID="hdnusrid" runat="server" />
                         <div class="" runat="server" id="div2" style="overflow: auto;">
                             <asp:GridView ID="pysabsdatagrid" runat="server" ShowHeaderWhenEmpty="true"
                             Width="100%" AutoGenerateColumns="false" ShowFooter="true"
                        class="table table-bordered mt-0" Style="margin-top:0px !important" OnRowCommand="pysabsdatagrid_RowCommand" OnRowDataBound="pysabsdatagrid_RowDataBound">

                                 <Columns>
                                     <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                         ItemStyle-HorizontalAlign="Center">
                                         <ItemTemplate>
                                             <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                             <asp:Label ID="lblsnofooter" Text="" runat="server"></asp:Label>
                                         </FooterTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Secreteriat Id" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right" >
                                         <ItemTemplate>
                                             <asp:Label ID="lblSecID" runat="server" Text='<%# Eval("Secreteriat_ID") %>' />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                             <asp:Label ID="lblsecidfooter" Text="" runat="server"></asp:Label>
                                         </FooterTemplate>
                                     </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Habitation ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false" >
                                         <ItemTemplate>
                                             <asp:Label ID="lblhabitationID" runat="server" Text='<%# Eval("HabitationID") %>' />
                                         </ItemTemplate>
                                          <FooterTemplate>
                                              <asp:Label ID="lblhabitationfooter" Text="" runat="server"></asp:Label>
                                          </FooterTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Habitation Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" >
                                         <ItemTemplate>
                                             <asp:Label ID="lblhabitationname" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                             <asp:Label ID="lblhabitnamefooter" Text="Total" runat="server" style="font-weight:bold;"></asp:Label>
                                         </FooterTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Cluster ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right" >
                                         <ItemTemplate>
                                             <asp:Label ID="lblclusterID" runat="server" Text='<%# Eval("CLUSTER_ID") %>' />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                    <asp:Label ID="lblclusidfooter" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Total" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                         <ItemTemplate>
                                             <asp:Label ID="lbltotalhous" runat="server" Text='<%# Eval("Total_HouseHoldID") %>' />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                    <asp:Label ID="lblTotalHouseCnt" Text="" runat="server" style="font-weight:bold;"></asp:Label>
                                </FooterTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Completed"  HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                         <ItemTemplate>
                                             <asp:Label ID="lblcomplete" runat="server" Text='<%# Eval("Completed_HouseHoldID") %>' />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                    <asp:Label ID="lblTotalcompletecnt" Text="" runat="server" style="font-weight:bold;"></asp:Label>
                                </FooterTemplate>
                                     </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Pending" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right" >
                                         <ItemTemplate>
                                             <asp:Label ID="lblpending" runat="server" Text='<%# Eval("Pending_HouseHoldID") %>' />
                                         </ItemTemplate>
                                         <FooterTemplate>
                                    <asp:Label ID="lblpendingcnt" Text="" runat="server" style="font-weight:bold;"></asp:Label>
                                </FooterTemplate>
                                     </asp:TemplateField>                              
                                     <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                         ItemStyle-Width="120">
                                         <ItemTemplate>
                                             <asp:LinkButton ID="lnkview" runat="server"
                                                 CommandName="viewdet" CssClass="btn btn-primary" Text="View" style="margin-bottom:10px;"></asp:LinkButton>
                                               <asp:LinkButton ID="Viewfamilybtn" runat="server"
                                        CommandName="viewfamilycmd" CssClass="btn btn-primary" Text="View&nbsp;PDFs&nbsp;Family"></asp:LinkButton>
                                         </ItemTemplate>
                                         <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                                     </asp:TemplateField>
                                      
                                 </Columns>
                                 <EmptyDataTemplate>
                                     <div>NO RECORDS FOUND</div>
                                 </EmptyDataTemplate>
                            
                             
                              <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                                  <FooterStyle BackColor="#074a86" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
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
     <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
     <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
      

    
    </asp:Content>         
  
