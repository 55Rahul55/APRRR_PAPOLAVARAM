<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="RRO_Colony_Map_PDF.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.RRO_Colony_Map_PDF" %>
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
          table.table.table-bordered{
              margin-bottom:0px;
          }
    </style>
    <script>
        function checkAll(objRef) {  
            var GridView = objRef.parentNode.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        //If the header checkbox is checked,check all checkboxes and highlight all rows       
                        inputList[i].checked = true;
                    }
                    else {
                        //If the header checkbox is checked, uncheck all checkboxes and change rowcolor back to original
                        inputList[i].checked = false;
                    }
                }
            }
        }
    </script>
   <script>
       function valid() {
           debugger;
           var count = 0;
           var availableplotscount = parseInt(document.getElementById('ContentPlaceHolder1_hdnavailplots').value);
           var objgridview = document.getElementById('<%= grdPDFReport.ClientID %>');
           /*Get all the controls preent in gridview*/
           for (var i = 0; i < objgridview.getElementsByTagName("input").length; i++) {
               /*Get the input control type*/
               var chknode = objgridview.getElementsByTagName("input")[i];
               /*Check weather checkbox is selected or not*/
               if (chknode != null && chknode.type == "checkbox" && chknode.checked) {
                   count = count + 1;
               }
           }
           /*Alert message if none of the checkboc is selected*/
           if (count == 0) {
               Message('Error', 'Please select atleast one record', 'error');
               return false;
           }
           if (count > availableplotscount) {
               Message('Error', 'Selected PDF Count should not be greater than the Available Plot Count', 'error');
               return false;
           }
       }
   </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="contact-box" style="background: #fff;">
        
        <div class="container" style="text-align: center">
          
            <asp:HiddenField runat="server" ID="hdncolonyid" />
             <asp:HiddenField runat="server" ID="hdnmandalid" />
             <asp:HiddenField runat="server" ID="hdndisid" />
             <asp:HiddenField runat="server" ID="hdnuserid" />
             <asp:HiddenField runat="server" ID="hdnavailplots" />
            
           
           
          
            <div class="card-style1" runat="server" id="divproforma">
                
                <div class="formmainheading1" >
                    <h5 style="text-align: center; color: white">Colony Details
                    </h5>
                </div>
                 <div class="">                
                    <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right"   OnClick="btnback_Click" />
            </div>
                 
                <div class="row mt-2">
                     <div class="col-md-2">
                            <asp:Label runat="server" Text="Colony : " style="font-weight:bold;"></asp:Label>
                    </div>
                    <div class="col-md-4">
                        <asp:DropDownList ID="ddlcolonies" runat="server" CssClass="form-control"  AutoPostBack="true" OnSelectedIndexChanged="ddlcolonies_SelectedIndexChanged"></asp:DropDownList>
                    </div> 
               <div class="col-md-2">
                            <asp:Label runat="server" Text="Habitation : " style="font-weight:bold;"></asp:Label>
                    </div>
                    <div class="col-md-4">
                        <asp:DropDownList ID="habitationddl" runat="server" CssClass="form-control" OnSelectedIndexChanged="habitationddl_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </div>
                      </div>

                <div runat="server" id="divnew" style="overflow: auto;">

                    <asp:GridView ID="grdcolonydetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered "
                        HorizontalAlign="Center" ShowFooter="false" >
                         <Columns>
                           

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="District" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistrict" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mandal" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalname" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Village" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillage" Text='<%# Eval("VillageName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Colony ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="ComId" Text='<%# Eval("ColonyID") %>' ItemStyle-Width="120"></asp:Label>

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
                             <%--   <asp:TemplateField HeaderText="No.of Estimated Beneficiary In That Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcolebenf" Text='<%# Eval("EstimatedBenCount") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>                                
                            </asp:TemplateField>--%>

                             <asp:TemplateField HeaderText="Tagged PDfs to Plots" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbltaggedpdfstoplot" Text='<%# Eval("TaggedPDFCounts") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Available Plots To Accommodate" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAvailablePlotToAccommodate" Text='<%# Eval("AvailablePlots") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Name of the Executing Agency" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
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
                              

                            </asp:TemplateField>                        
                        </Columns>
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
                 <div class="formmainheading1" runat="server" id="pdfgrdheader" Visible="false">
                    <h5 style="text-align: center; color: white">PDF Details
                    </h5>
                   </div> 
                <div  style="overflow: auto;" runat="server"  id="divgrdPDFRpt" visible="false">
                    <asp:GridView ID="grdPDFReport" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered" HorizontalAlign="Center" Font-Bold="True" >

                        <Columns>

                            <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="HHSID" HeaderStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:Label ID="lblHHSID" runat="server" Text='<%# Eval("HHSID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="200px">
                                <ItemTemplate>
                                   
                                    <asp:Label ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PDF Head Name" HeaderStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:Label ID="lblNAME" runat="server" Text='<%# Eval("NAME") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="No.Of Members in PDF" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:Label ID="lblMembers" runat="server" Text='<%# Eval("Members") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="checkAll"  runat="server" onclick="checkAll(this);" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkselect" />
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

<%--                   
                <div class="table-responsive" style="overflow: auto;">
                    <table id="tblPDFReport" class="table table-bordered table-hover tbldatatable d-l-spacing" style="width: 100%">
                        <thead>
                            <tr>
                                <th>S.No</th>
                                <th>HHSID</th>
                                <th>PDF ID</th>
                                <th>PDF Head Name</th>
                                <th>No.Of Members in PDF</th>
                               <th></th>

                            </tr>
                            </thead>
                    </table>
                </div>--%>
                    </div>
               
                  
                <div style="text-align: center">
                    <asp:Button runat="server" ID="btnsavepdfdetails" Text="Map PDF Details" CssClass="btn btn-success pull-center" Font-Bold="true" OnClientClick="return valid()" OnClick="btnsavepdfdetails_Click"/>                
                </div> 
            </div>
        </div>
    </section>
</asp:Content>
