<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_TAH_AbstractData_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_TAH_AbstractData_V3" %>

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
    .fade:not(.show){
              opacity : 1;
              background:#00000040 !important
          }
         .modal#exampleModal .modal-dialog{
             min-width:650px;
         }
         .modal-body h5{
             margin-left:16px;
         }
                .card-style1 {
            padding:0px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Modal -->
    
      <div class="modal fade" id="exampleModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered">
    <div class="modal-content"  >
      <div class="modal-header" style="padding:8px 10px; background:#ff4900" >
        <h1 class="modal-title fs-5" id="exampleModalLabel" style="color:white;">Warning!!!</h1>
        <%--<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>--%>
      </div>
      <div class="modal-body" style="padding:8px 10px">
         <h5>Your Digital Token password is about to expire on <asp:label id="lblTokenID"  runat="server"></asp:label></h5>
           <div class="text-center">
          <asp:Button class="btn btn-primary" id="btnValidity" runat="server" Text="Ok" OnClick="btnValidity_Click" />
      </div> 
          </div>
    </div>
  </div>
</div>

    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Habitation  Wise SeS Details                                  
                    </h5>
                </div> 
                <asp:HiddenField ID="hdnusrid" runat="server" /> 
                <div class="" runat="server" id="div2" style="overflow: auto;">
                    <asp:GridView ID="Tahabsdatagrid" runat="server" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" ShowFooter="true"
                        class="table table-bordered mt-0" OnRowDataBound="Tahabsdatagrid_RowDataBound"
                        OnRowCommand="Tahabsdatagrid_RowCommand"> 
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
                            <asp:TemplateField HeaderText="Secreteriat Id" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblSecID" runat="server" Text='<%# Eval("Secreteriat_ID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblsecidfooter" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Habitation ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblhabitationID" runat="server" Text='<%# Eval("HabitationID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblhabitationfooter" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Habitation Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblhabitationname" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblhabitnamefooter" Text="Total" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total HouseHolds" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lbltotalhous" runat="server" Text='<%# Eval("Total_HouseHoldID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lbltotalhous" Text="" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS. Submitted HouseHolds" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblPSSub" runat="server" Text='<%# Eval("PSSubmited_HouseHoldID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblPSSubcnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total PDFs Generated" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblTahTotal" runat="server" Text='<%# Eval("TahTotal_HouseHoldID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTahTotalcnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PDFs Approved by Tahsildar" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblcomplete" runat="server" Text='<%# Eval("TahCompleted_HouseHoldID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotalcompletecnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="TahHold HouseHoldID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblholdID" runat="server" Text='<%# Eval("TahHold_HouseHoldID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblholdcnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PDFs Pending by Tahsildar" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                <ItemTemplate>
                                    <asp:Label ID="lblpending" runat="server" Text='<%# Eval("Pending_HouseHoldID") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblpendingcnt" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkview" runat="server" style="margin-bottom:10px;"
                                        CommandName="viewdet" CssClass="btn btn-primary" Text="View"></asp:LinkButton>
                               
                                   <%-- <asp:LinkButton ID="lnkviewfamily" runat="server"
                                        CommandName="viewfamily" CssClass="btn btn-primary" Text="View&nbsp;Family"></asp:LinkButton>--%>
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
