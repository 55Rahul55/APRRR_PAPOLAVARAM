<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_MasterData_ByHHSID_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_MasterData_ByHHSID_V3" %>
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
          .card-style1 {
            padding:0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white; margin-bottom:0px">SES Master Data By HHSID</h5>
                </div> 
             <div class="row">
                 <div class="col-md-3"></div>
                 <div class="col-md-4">
                     <asp:Label ID="Label1" runat="server" Text="HHSID"  style="text-align: left; font-weight:bold;" ></asp:Label><br />
                     <asp:TextBox ID="txthhsid" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                 
                  <div class="col-md-5">
                     <br /> <asp:Button ID="btnget" runat="server" Text="GET" CssClass="btn btn-success" OnClick="btnget_Click"  />
                </div>
            </div>
                 <div class="" runat="server" id="divnew" style="overflow: auto;">
                       <asp:GridView runat="server" id="Sesdatagrid" 
                           ShowHeaderWhenEmpty="true"  EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " >
                         <%--CssClass="ContentPlaceHolder1_Sesdatagrid" --%> <%--OnPreRender="Sesdatagrid_PreRender" --%> <Columns>
                            <asp:TemplateField HeaderText="SACHIVALAYAM CODE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                             
                                <ItemTemplate>
                                    <asp:Label ID="lblsachivalayamcode" Text='<%# Eval("SACHIVALAYAM_CODE")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                               
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="SACHIVALAYAM NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsachicode" Text='<%# Eval("SACHIVALAYAM_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="CLUSTER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclusterid" Text='<%# Eval("CLUSTER_ID") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>
                                <%-- <asp:TemplateField HeaderText="CLUSTER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblclustername" Text='<%# Eval("CLUSTER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhouseholdid" Text='<%# Eval("HOSEHOLD_ID") %>' ItemStyle-Width="120"></asp:Label>                                  	
                                </ItemTemplate>
                                
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblname" Text='<%# Eval("name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GENDER " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblgender" Text='<%# Eval("GENDER") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                              
                            </asp:TemplateField>                              
                                 <asp:TemplateField HeaderText="AADHAR " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblaadhar" Text='<%# Eval("AADHAR") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                               
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="DATE OF BIRTH " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldob" Text='<%# Eval("DOB") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                             
                            </asp:TemplateField>
                                 <asp:TemplateField HeaderText="SES SURVEY COMPLETED STATUS " ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblsessurveystatus" Text='<%# Eval("Is_Ses_Survey_Completed") %>' ItemStyle-Width="120"></asp:Label>
                                     		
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
                <div class="row">
                    <div class="col" style="text-align: center">
                        <asp:Button ID="btnstatus" runat="server" Text="Change Cluster" CssClass="btn btn-primary" Visible="false" OnClick="btnstatus_Click"/>
                    </div>
                </div>
                <div id="ddllist"  Visible="false" runat="server">
                    <div class="row">
                        <div class="col-md-4">
                             <asp:Label ID="Label2" runat="server" Text="Sachivalayam"  style=" font-weight:bold;" ></asp:Label>
                            <asp:DropDownList ID="sachivalddl" runat="server" CssClass="form-control" OnSelectedIndexChanged="sachivalddl_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                             <asp:Label ID="Label3" runat="server" Text="Cluster"  style=" font-weight:bold;" ></asp:Label><br />
                            <asp:DropDownList ID="clustersddl" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                       
                        <div class="col-md-4">
                             <br />
                            <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnsave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
   
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
   
    <script type="text/javascript">
        $(document).ready(function () {
            var htmlRow = $("#ContentPlaceHolder1_Sesdatagrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_Sesdatagrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    scrollX: true
                });
            }


        });

    </script>
</asp:Content>
