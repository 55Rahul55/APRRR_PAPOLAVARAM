<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintForm.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.PrintForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <br />
        
        <br />
    <div runat="server" id="divprint">
        <h5 class="formmainheading" style="text-align: center;font-family:bold; font-size:large;color:Black">Colony Details
        </h5>
       
    <div class="row">
                    <asp:GridView ID="gvColonydetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" 
                        HorizontalAlign="Center"  >
                        <Columns>
                           
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="District" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistrict" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mandal" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalname" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Village" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillage" Text='<%# Eval("VillageName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Colony Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblconame" Text='<%# Eval("colonyName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           

                            <asp:TemplateField HeaderText="Latitude" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbllatitude" Text='<%# Eval("Latitude") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Longitude" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbllongitude" Text='<%# Eval("Longitude") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="No.of Plots in the Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblnoofplotsinthecolony" Text='<%# Eval("NoofPlotsintheColony") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="No.of Estimated Beneficiary In That Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcolebenf" Text='<%# Eval("EstimatedBenCount") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="totalnoofestimatedbenf" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name of the Executing Agency" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblexecutingagencyName" Text='<%# Eval("ExecutingAgency") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Colony Extent [Acers]" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblearea" Text='<%# Eval("ColonyExtent") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="totaestimatedarea" ItemStyle-Width="120" Font-Bold="true" Style="text-align: right;"></asp:Label>
                                </FooterTemplate>

                            </asp:TemplateField>
                            


                        </Columns>

                        <HeaderStyle BackColor="white" Font-Bold="True" ForeColor="black" />
                        <PagerStyle BackColor="White" ForeColor="black" HorizontalAlign="Left" />
                        <RowStyle ForeColor="black" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

        <br />
        <br />
        <br />
          <h5 class="formmainheading" style="text-align: center;font-family:bold; font-size:large;color:Black">Colony Aminities
        </h5>
        <div class="row">

        <asp:GridView ID="gridtable" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
            HorizontalAlign="Center" >

            <Columns>

                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="R & R Component" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="ComId" Text='<%# Eval("ComponentName") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="Desc" Text='<%# Eval("Desc") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblcost" Text='<%# Eval("Cost") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblremarks" Text='<%# Eval("Remarks") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
            <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />
            <HeaderStyle BackColor="White" Font-Bold="True" ForeColor="black" />
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <RowStyle ForeColor="black" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <SortedAscendingCellStyle BackColor="#F1F1F1" />
            <SortedAscendingHeaderStyle BackColor="#007DBB" />
            <SortedDescendingCellStyle BackColor="#CAC9C9" />
            <SortedDescendingHeaderStyle BackColor="#00547E" />
        </asp:GridView>

    </div>
    </div>
        <br< />
        <br />
         
         <div class="row" runat="server"  style="align-content:center;align-items:center;text-align:center;">
              
                     <asp:Button ID="btnprint" runat="server" Font-Size="Medium" Font-Bold="true" Text="PRINT" Height="35px" Width="100px" BackColor="#0f63ad" ForeColor="White" CssClass="align" 
                          OnClientClick="printDiv('divprint')"  />
                
            </div>
    </form>
</body>
</html>
<script type="text/javascript">
        function printDiv(divName) {
            var printContents = document.getElementById(divName).innerHTML;
            var originalContents = document.body.innerHTML;

            document.body.innerHTML = printContents;

            window.print();

            document.body.innerHTML = originalContents;
        }

    </script>
