<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Sample.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.Sample" %>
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
        .dt-buttons{
           float:right;
            margin-left:500px;
      }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <section class="contact-box" style="background: #fff;">
         <div class="container" style="text-align: center">
              <div class="card-style1" runat="server" id="divproforma">
                   <div class="formmainheading1">
                      <h5 style="text-align: center; color: white">GSWS Master Data                                        
                      </h5>                      
                </div>
                  <br />
                <asp:HiddenField ID="hdnDist" runat="server" />
                <asp:HiddenField ID="hdnMandal" runat="server" />
                <asp:HiddenField ID="hdnVillage" runat="server" />
                  <div class="row">
                 <div class="col-md-4">
                     <asp:Label runat="server" Text="Sachivalayam"></asp:Label>
                     <asp:DropDownList id="ddlSachivalayam" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSachivalayam_SelectedIndexChanged"></asp:DropDownList>
                 </div>
                 <div class="col-md-4">
                     <asp:Label runat="server" Text="Cluster"></asp:Label>
                     <asp:DropDownList id="ddlCluster" runat="server" CssClass="form-control"></asp:DropDownList>
                 </div>
                 <div class="col-md-4">
                     <asp:Button runat="server" id="getbtn" Text="GET" CssClass="btn btn-primary" OnClick="getbtn_Click" style="float:left;margin-top:20px;"/>
                 </div>
             </div>

                         <div class="row" runat="server" id="divnew" style="overflow: scroll;">
                     <asp:GridView runat="server" id="GSWSMaterDataGrid" CssClass="ContentPlaceHolder1_GSWSMaterDataGrid"
                           ShowHeaderWhenEmpty="true"  EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered table-hover tbldatatable" >
                            <Columns>
                            <asp:TemplateField HeaderText="SECRETARIATCODE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                               
                                <ItemTemplate>
                                    <asp:Label ID="lblsecretariatcode" Text='<%# Eval("SECRETARIAT_CODE")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                               <%-- <FooterTemplate>
                                    <asp:Label ID="Label1" Text="Total" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SECRETARIAT NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsecretariatname" Text='<%# Eval("SECRETARIAT_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalFamilycnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclusterid" Text='<%# Eval("CLUSTER_ID") %>' ItemStyle-Width="120"></asp:Label>                                  	
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclustername" Text='<%# Eval("CLUSTER_NAME") %>' ItemStyle-Width="120"></asp:Label>                                  	
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CITIZEN NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcitizenname" Text='<%# Eval("CITIZEN_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               <%-- <FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnthhscomp" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>                              
                                 <asp:TemplateField HeaderText="UID NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbluidnum" Text='<%# Eval("UID_NUM") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               <%-- <FooterTemplate>
                                    <asp:Label ID="Label3" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="HHSID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhhsid" Text='<%# Eval("HHSID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               <%-- <FooterTemplate>
                                    <asp:Label ID="Label5" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="IS HOFFAMILY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfam" Text='<%# Eval("IS_HOFFAMILY") %>' ItemStyle-Width="120"></asp:Label>
                                     		
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label7" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="DOOR NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldoor" Text='<%# Eval("DOOR_NO") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="DATE OF BIRTH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDOB" Text='<%# Eval("DOB_DT") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="GENDER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblgender" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="CASTE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcaste" Text='<%# Eval("CASTE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                  <asp:TemplateField HeaderText="SUBCASTE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsubcaste" Text='<%# Eval("SUBCASTE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                  <asp:TemplateField HeaderText="MOBILE NUMBER" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmbl" Text='<%# Eval("MOBILE_NUMBER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                  <asp:TemplateField HeaderText="RICE CARD NO" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblrice" Text='<%# Eval("RICE_CARD_NO") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="Label9" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                                 
                        </Columns>
                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                       <%-- <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />--%>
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
      <script type="text/javascript">
          $(document).ready(function () {
              var grid = $("#ContentPlaceHolder1_GSWSMaterDataGrid");
              if (grid.find("tbody tr").length > 0) {
                  $("#ContentPlaceHolder1_GSWSMaterDataGrid").prepend($("<thead></thead>").append($(this)./*find("tr:first")*/)).dataTable({
                      pageLength: 100,
                      autowidth: true,
                      dom: 'Blfrtip',
                      responsive: true,

                      buttons: [
                          {
                              extend: 'excel',
                              filename: 'GSWS_Master_Data_' + $('#ContentPlaceHolder1_ddlSachivalayam').val() + "_" + $('#ContentPlaceHolder1_ddlCluster').val()
                          }
                      ]


                  });
              }
          });


      </script>
    <%--<script type="text/javascript">     
       
            $(window).on('load', function () {
                table = $('#ContentPlaceHolder1_GSWSMaterDataGrid').DataTable();
                table.destroy();
                if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_GSWSMaterDataGrid')) {
                    /* debugger;*/

                    table = $('#ContentPlaceHolder1_GSWSMaterDataGrid').DataTable({
                        pageLength: 100,
                        autowidth: true,
                        dom: 'Blfrtip',
                        responsive: true,
                        
                        buttons: [
                            {
                                extend: 'excel',
                                filename: 'GSWS_Master_Data_' + $('#ContentPlaceHolder1_ddlSachivalayam').val() + "_" + $('#ContentPlaceHolder1_ddlCluster').val()
                            }
                        ]


                    })
                }
            });
        
    </script>--%>
     <script type="text/javascript">
         $(document).ready(function () {

             var htmlRow = $("#ContentPlaceHolder1_GSWSMaterDataGrid").find('tr')[1];
             var text = $(htmlRow).text();
             var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
             if (!IsNoRecords) {
                 $("#ContentPlaceHolder1_GSWSMaterDataGrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                     pageLength: 100,
                     autowidth: true,
                     dom: 'Blfrtip',
                     responsive: true,

                     buttons: [
                         {
                             extend: 'excel',
                             filename: 'GSWS_Master_Data_' + $('#ContentPlaceHolder1_ddlSachivalayam').val() + "_" + $('#ContentPlaceHolder1_ddlCluster').val()
                         }
                     ]


                 });
             }

         });

     </script>
</asp:Content>
