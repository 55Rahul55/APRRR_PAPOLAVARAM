<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="LAO_TreeStructures_Abstract_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.LAO_TreeStructures_Abstract_Report" %>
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
                    <h5 style="text-align: center; color: white">LAO TreeStructure Abstract Report                                          
                    </h5>
                </div>
                <br />
                <br />
                 <asp:HiddenField ID="hdnuserid" runat="server" />
                <div class="row" runat="server" id="divnew" style="overflow: scroll">
                    <asp:GridView runat="server" ID="grdlaotreewisestruct" ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                        HorizontalAlign="Center" ShowFooter="false" OnPreRender="grdlaotreewisestruct_PreRender"  >
                        <Columns>
                            <asp:TemplateField HeaderText="S.NO" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                 ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblsno" Text='<%# Eval("Sno")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>    
                            <asp:TemplateField HeaderText="DISTRICT ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistid" Text='<%# Eval("DistId") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DISTRICT NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" 
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                  
                                      <asp:Label runat="server" ID="lbldistname" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="MANDAL ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalid" Text='<%# Eval("MandalID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MANDAL NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalname" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="VILLAGE ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillageid" Text='<%# Eval("VillageID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                          
                            <asp:TemplateField HeaderText="VILLAGE NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillagename" Text='<%# Eval("VillageName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="NO.OF PARCELS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblnoofparcels" Text='<%# Eval("Noof_Parcels") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="TOTAL EXTENT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbltotalextent" Text='<%# Eval("Total_Extent") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="NO.OF PARCELS ENUMERATED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblnoofparcelsenumerated" Text='<%# Eval("NoOf_Parcels_Enumerated") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="EXTENT ENUMERATED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblextentenumerated" Text='<%# Eval("Extent_Enumerated") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                            
                             <asp:TemplateField HeaderText="NUMBER OF PARCELS BALANCE TO BE ENUMERATED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblnoofparcelsbaltoenum" Text='<%# Eval("Nofo_parcels_Balance_To_be_Enumerated") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                        
                             <asp:TemplateField HeaderText="EXTENT BALANCE TO BE ENUMERATED" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblextentbalancetobeenum" Text='<%# Eval("Extent_Balance_To_be_Enumerated") %>' ItemStyle-Width="120"></asp:Label>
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
</asp:Content>
