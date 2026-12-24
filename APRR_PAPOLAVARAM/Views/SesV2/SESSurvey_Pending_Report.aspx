<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SESSurvey_Pending_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.PSWiseStatusReport" %>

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
            text-align:right;
            margin-left: 900px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">SES Survey Status                                           
                    </h5>
                </div>
                <br />

                <asp:HiddenField ID="hdnDist" runat="server" />
                <asp:HiddenField ID="hdnMandal" runat="server" />
                <asp:HiddenField ID="hdnVillage" runat="server" />
                <br />
                <div class="row">
                    <div class="col-md-4">
                        <asp:Label runat="server" Text="Sachivalayam"></asp:Label>
                        <asp:DropDownList ID="sachivalayamddl" runat="server" CssClass="form-control" OnSelectedIndexChanged="sachivalayamddl_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <asp:Label runat="server" Text="Cluster"></asp:Label>
                        <asp:DropDownList ID="clusterddl" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="col-md-4">
                        <asp:Button runat="server" ID="getbtn" Text="GET" CssClass="btn btn-primary" OnClick="getbtn_Click" Style="float: left; margin-top: 20px;" />
                    </div>
                </div>

                <div class="row" runat="server" id="divnew" style="overflow: scroll;">
                    <asp:GridView runat="server" ID="sespendinggrid" OnPreRender="sespendinggrid_PreRender" CssClass="ContentPlaceHolder1_sespendinggrid"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable">
                        <Columns>
                            <asp:TemplateField HeaderText="SNO" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblhabitname" Text='<%# Eval("Sno")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATION_NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblhabitname" Text='<%# Eval("HABITATION_NAME")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sachivalayam Code" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsachicode" Text='<%# Eval("SACHIVALAYAM_CODE") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cluster ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclusterid" Text='<%# Eval("CLUSTER_ID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cluster Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclustername" Text='<%# Eval("CLUSTER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HouseHold ID " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhoseholdid" Text='<%# Eval("HOSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Family Member ID " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfammemid" Text='<%# Eval("Family_Member_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label4" Text='<%# Eval("Name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Aadhar " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label6" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Ses Survey Completed Status " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label8" Text='<%# Eval("Is_Ses_Survey_Completed") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Ses Survey Completed Date " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label10" Text='<%# Eval("Is_Ses_Survey_Completed_Date") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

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
      
    <%--<script type="text/javascript">     
        $(window).on('load', function () {
            var table = $('#ContentPlaceHolder1_sespendinggrid').DataTable();
            table.destroy();
            if (!$.fn.dataTable.isDataTable('#ContentPlaceHolder1_sespendinggrid')) {
                /* debugger;*/

                table = $('#ContentPlaceHolder1_sespendinggrid').DataTable({
                    pageLength: 100,
                    autowidth: true,
                    dom: 'Blfrtip',
                    responsive: true,

                    buttons: [
                        {
                            extend: 'excel',
                            filename: 'SesSurvey_Pending_Report_' + $('#ContentPlaceHolder1_sachivalayamddl').val() + "_" + $('#ContentPlaceHolder1_clusterddl').val()
                        }
                    ]


                })
            }
        });
    </script>--%>
      <script type="text/javascript">
          $(document).ready(function () {

              var htmlRow = $("#ContentPlaceHolder1_sespendinggrid").find('tr')[1];
              var text = $(htmlRow).text();
              var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
              if (!IsNoRecords) {
                  $("#ContentPlaceHolder1_sespendinggrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                      pageLength: 100,
                      autowidth: true,
                      dom: 'Blfrtip',
                      responsive: true,

                      buttons: [
                          {
                              extend: 'excel',
                              filename: 'SesSurvey_Pending_Report_' + $('#ContentPlaceHolder1_sachivalayamddl').val() + "_" + $('#ContentPlaceHolder1_clusterddl').val()
                          }
                      ]


                  });
              }

          });
      </script>
</asp:Content>
