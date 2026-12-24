<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="RandRSchemes.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.RandRSchemes" %>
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

        .modal {
            --bs-modal-width: 1000px !important;
        }

        .fade:not(.show) {
            opacity: initial !important;
        }


        .fade {
            background-color: rgba(0,0,0,0.5) !important;
        }

        .card-style1 {
            padding: 0px;
        }

        .dataTables_filter label {
            display: flex;
            margin-right: 10px;
            margin-top: 3px;
        }

        .dataTables_length {
            margin-top: 4px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white"> R & R Schemes Report                                          
                    </h5>
                </div>
                <asp:HiddenField ID="hdnuserid" runat="server" />
                <div class=" " runat="server" id="divnew" style="overflow: auto">
                    <asp:GridView runat="server" ID="randrgrid" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered"
                        HorizontalAlign="Center" ShowFooter="false" OnRowCommand="randrgrid_RowCommand" OnRowDataBound="randrgrid_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Name of the Project" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblpetitionid" Text='<%# Eval("ProjectNmae")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                             <asp:TemplateField HeaderText="Distict" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDistict" Text='<%# Eval("Distict") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>  

                            <asp:TemplateField HeaderText="Mandal" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMandal" Text='<%# Eval("Mandal") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>        
                            
                            <asp:TemplateField HeaderText="Village/Habitation" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMandal" Text='<%# Eval("Habitation") %>' ItemStyle-Width="120"></asp:Label>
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
            <!-- MOdal Pop Starts -->
<%--            <div class="modal fade" id="PetitionMembersModal" tabindex="-1">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5>Petition Members </h5>
                            <button type="button" class="close btn btn-danger" data-dismiss="modal" aria-label="Close" id="popup3">
                                <span aria-hidden="true">X</span>
                            </button>
                        </div>
                        <div class="modal-body">

                            <asp:GridView runat="server" ID="PetitionInvitionGrid" HeaderStyle-BackColor="#074A86"
                                HeaderStyle-ForeColor="White"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered ">
                                <Columns>
                                    <asp:TemplateField HeaderText="FAMILY MEMBER NAME">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("FamilyMemberName") %>' ID="lblFamnane"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="FAMILY MEMBER AADHAR">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("FamilyMember_Aadhar") %>' ID="lblFamaadhar"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                  
                                    <asp:TemplateField HeaderText="RELATION">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("Relation_Name") %>' ID="lblHeadRelationText"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="REQUESTED BY">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("Created_By") %>' ID="lblRelationtohead"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="REQUESTED DATE">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("Created_Date") %>' ID="lblRelationtoheadofthefam"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>

                    </div>
                </div>
            </div>--%>
         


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
            var htmlRow = $("#ContentPlaceHolder1_randrgrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_randrgrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    scrollX: true
                });
            }
        });

     </script>


</asp:Content>
