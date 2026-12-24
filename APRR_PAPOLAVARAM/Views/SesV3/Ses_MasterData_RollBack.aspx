<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Ses_MasterData_RollBack.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Ses_MasterData_RollBack" %>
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

        .buttons {
            float: inherit;
        }

        .dt-buttons {S
            float: right;
            text-align: right;
            margin-left: 900px;
        }
  
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     <section class="contact-box" style="background: #fff;">
        <div class="container">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Polavaram Data By HHSID</h5>
                </div>
                <br />
                <br />
                <div class="row">
                    <div class="col-md-3"></div>
                    <div class="col-md-4">
                        <asp:Label ID="Label1" runat="server" Text="HHSID" Style="text-align: left; font-weight: bold;"></asp:Label><br />
                        <asp:TextBox ID="txthhsid" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="col-md-5">
                        <br />
                        <asp:Button ID="btnget" runat="server" Text="GET" CssClass="btn btn-success" OnClick="btnget_Click"  />
                    </div>
                </div>
                <div runat="server" id="divnew" style="overflow: scroll;">
                    <asp:GridView runat="server" ID="sespolavaramdatagrid"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%" CssClass="ContentPlaceHolder1_sespolavaramdatagrid"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowDataBound="sespolavaramdatagrid_RowDataBound" OnRowCommand="sespolavaramdatagrid_RowCommand">
                        <%--OnPreRender="polavaramdatagrid_PreRender"--%>
                        <Columns>
                            <asp:TemplateField HeaderText="HOUSEHOLD ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblhouseholdid" Text='<%# Eval("HOUSEHOLD_ID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblname" Text='<%# Eval("NAME") %>' ItemStyle-Width="120"></asp:Label>
                                     <asp:HiddenField runat="server" ID="lblFamilyMemberID" Value='<%# Eval("FamilymemberID") %>' />
                                </ItemTemplate>

                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="FATHER NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfathername" Text='<%# Eval("FATHER_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF BIRTH" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldob" Text='<%# Eval("DATEOFBIRTH") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IS PS CONFIRM" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblispsconfirm" Text='<%# Eval("IS_PS_CONFIRM") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS CONFIRMED DATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblconfirmeddate" Text='<%# Eval("PS_CONFIRMED_DATE") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PS USER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblusername" Text='<%# Eval("PS_USER_ID") %>' ItemStyle-Width="120"></asp:Label>
                                   <%-- <asp:HiddenField runat="server" ID="lblFamilyMemberID" Value='<%# Eval("Family_Member_ID") %>' />--%>
                                </ItemTemplate>

                            </asp:TemplateField>
                             

                            <asp:TemplateField HeaderText="ACTION" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="120">

                                <ItemTemplate>

                                   

                                    <asp:LinkButton runat="server" ID="lnkRollBack" CssClass="btn btn-success" Text="RollBack"
                                        OnClientClick="return confirm('Are you sure you want to Roll-Back this Member ?')"
                                   CommandName="RollBack"  CommandArgument="<%# Container.DataItemIndex %>"></asp:LinkButton>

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

  

    <script type="text/javascript">
        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_sespolavaramdatagrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_sespolavaramdatagrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable();
            }

        });

    </script>
</asp:Content>
