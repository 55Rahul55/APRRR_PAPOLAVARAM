<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintWebform.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.PrintWebform" EnableEventValidation="false"%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
   
<head runat="server">
    <title>
        
    </title>
    <script src="../../assets/assets/js/jquery-3.6.0.min.js"></script>
    <link href="../../assets/css/latest-style.css" rel="stylesheet" />
        <script src="../../assets/bootstrap/jquery.min.js"></script>
    <style type="text/css">
        .align
        {
            font-weight:bold;
            padding-top:10px;
            padding-bottom:10px;
        }
        .auto-style1 {
            width: 406px;
        }
    </style>

</head>

<body>
    <form id="form1" runat="server">
      
    <div id="divprint" runat="server">
    <h2 style="text-align:center;">Rehabilitation and Resettlement- Colony Details</h2>
        <h2>
             
</h2>
        <br />
        <div class="row">
            <div class="col-md-6">
        <table border="1" width="80%" align="center" cellpadding="3" cellspacing="0">
            <thead>
                <tr>
                   <td class="auto-style1"><label style="font-weight: bold" class="formlabel st">Colony Name :</label></td>
                    <td><%--<label  cssclass="md-3" runat="server" id="lblname"></label>--%>
                        <asp:Label runat="server" ID="lblname"></asp:Label>
                    </td>
                </tr>
                <tr>
                 <td class="auto-style1"><label style="font-weight: bold" class="formlabel st">No.of Estimated Beneficiary In That Colony :</label></td>
                    <td><%--<label  runat="server" cssclass="md-3" id="lblnoofestimatedbenf"></label>--%>
                        <asp:Label runat="server" ID="lblnoofestimatedbenf"></asp:Label>
                    </td>
                </tr>
                <tr>
                     <td class="auto-style1"><label style="font-weight: bold" class="formlabel st">District :</label></td>
                    <td><%--<label runat="server" cssclass="md-3" id="lbldistrict"></label>--%>
                         <asp:Label runat="server" ID="lbldistrict"></asp:Label>
                    </td>
                
                </tr>
                <tr>
                  <td class="auto-style1"><label style="font-weight: bold">Mandal :</label></td>
                    <td><%--<label  runat="server" id="lblmandal"></label>--%>
                        <asp:Label runat="server" ID="lblmandal"></asp:Label>
                    </td>
                </tr>
                 <tr>
                    <td class="auto-style1"> <label style="font-weight: bold">Village :</label></td>
                    <td> <%--<label  runat="server" cssclass="md-3" id="lblvillage"></label>--%>
                        <asp:Label runat="server" ID="lblvillage"></asp:Label>
                    </td>
                    
                </tr>
                 <tr>
                   
                    <td class="auto-style1"> <label style="font-weight: bold">Latitude :</label></td>
                    <td><%-- <label runat="server" cssclass="md-3" id="lbllatitude"></label>--%>
                        <asp:Label runat="server" ID="lbllatitude"></asp:Label>
                    </td>
                </tr>
                <tr>

                    <td class="auto-style1"><label style="font-weight: bold">Longitude :</label></td>
                    <td> <%--<label  runat="server" cssclass="md-3" id="lbllongitude"></label>--%>
                         <asp:Label runat="server" ID="lbllongitude"></asp:Label>
                    </td>
                </tr>
                  <tr>
                    <td class="auto-style1"><label style="font-weight: bold">No.Of Plots :</label></td>
                    <td> <%--<label  runat="server" cssclass="md-3" id="lblnoplots"></label>--%>
                        <asp:Label runat="server" ID="lblnoplots"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1"><label style="font-weight: bold">Name of the Executive Agency :</label></td>
                    <td> <%--<label runat="server" cssclass="md-3" id="lblnameofagency"></label>--%>
                        <asp:Label runat="server" ID="lblnameofagency"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1"> <label style="font-weight: bold">Colony Extent [Acers] :</label></td>
                    <td><%--<label runat="server" cssclass="md-3" id="lblcolonyextent"></label>--%>
                        <asp:Label runat="server" ID="lblcolonyextent"></asp:Label>
                    </td>
              
                </tr>

            </thead>
        </table>
    </div>
            
        </div>
      
 <br />
        <br />
                <div>
                    <asp:GridView ID="gridtable" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="80%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowDataBound="gridtable_RowDataBound"
                        HorizontalAlign="Center" ShowFooter="true">
                        <Columns>

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="50">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                    <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="R & R Component" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="ComId" Text='<%# Eval("ComponentName") %>' ItemStyle-Width="120"></asp:Label>
                                    <asp:HiddenField runat="server" ID="colonyId" />
                                      <%-- ComponentName ComponentID --%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Desc" Text='<%# Eval("Desc") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Right"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="totalarea" ItemStyle-Width="120" Font-Bold="true" ItemStyle-HorizontalAlign="right"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Right"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcost" Text='<%# Eval("Cost") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="totalcost" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblremarks" Text='<%# Eval("Remarks") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <FooterStyle BackColor="White" ForeColor="Black" HorizontalAlign="center" VerticalAlign="Middle" />
                       <%-- <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />--%>
                       <%-- <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />--%>
                      <%--  <RowStyle ForeColor="#000066" />--%>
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
       
        <div class="row" runat="server" style="align-content: center; align-items: center; text-align: center;">

            <asp:Button ID="btnprint" runat="server" Font-Bold="true" Text="PRINT" Width="100px" BackColor="Green" ForeColor="White" CssClass="align"
                OnClientClick="printDiv('divprint')" />

             <asp:Button ID="btnback" runat="server" Font-Bold="true" Text="Back" Width="100px" BackColor="#0f63ad" ForeColor="White" CssClass="align"
               OnClick="btnback_Click" />

        </div>
         
         <div  runat="server" style="align-content: center; align-items: center; text-align: center;">

           
        </div>

     <br /><br />
            
    </form>
</body>
</html>
<%--<script type="text/javascript" src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>--%>
 <script type="text/javascript">
        function printDiv(divName) {
            var printContents = document.getElementById(divName).innerHTML;
            var originalContents = document.body.innerHTML;

            document.body.innerHTML = printContents;

            window.print();

            document.body.innerHTML = originalContents;
        }

    </script>
   
       