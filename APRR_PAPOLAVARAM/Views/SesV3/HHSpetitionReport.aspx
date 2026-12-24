<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HHSpetitionReport.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.HHSpetitionReport" %>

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
                    <h5 style="text-align: center; color: white">SES Petition Report                                          
                    </h5>
                </div>
                <asp:HiddenField ID="hdnuserid" runat="server" />
                <div class=" " runat="server" id="divnew" style="overflow: auto">
                    <asp:GridView runat="server" ID="sespetitiongrid" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered  "
                        HorizontalAlign="Center" ShowFooter="false" OnRowCommand="sespetitiongrid_RowCommand" OnRowDataBound="sespetitiongrid_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="PETITION ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblpetitionid" Text='<%# Eval("PetitionID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhabitname" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PETITION HHSID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Underline="true"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" Text='<%# Eval("Petition_HHSID") %>' CommandArgument='<%# Eval("Petition_HHSID") %>' CommandName="GetHeadDetails" ID="lblpetitionhhsid" />

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PETITION AADHAR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblpetaadhar" Text='<%# Eval("Petition_Aadhar") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PETITION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblpetname" Text='<%# Eval("Petition_Name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PETITION REMARKS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblpetremarks" Text='<%# Eval("Petition_Remarks") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PETITION SUPPORTING DOCUMENT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Underline="true"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <%--  <asp:Label runat="server" ID="lblpetsupport" Text='<%# Eval("Petition_Supporting_Document") %>' ItemStyle-Width="120"></asp:Label>--%>
                                    <asp:LinkButton runat="server" Text="View Attachment" href='<%# Eval("Petition_Supporting_Document") %>' ItemStyle-Width="120" Target="_blank" />
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="REQUESTED BY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcreate" Text='<%# Eval("Created_By") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TAH Status" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbltahstatus" Text='<%# Eval("TAH_Status") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RRO Status" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblrrostatus" Text='<%# Eval("RRO_Status") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ACTION" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="120" Visible="false">

                                <ItemTemplate>



                                    <asp:LinkButton runat="server" ID="lnkview" CssClass="btn btn-primary" Text="View" CommandArgument="<%# Container.DataItemIndex %>" CommandName="viewdet"></asp:LinkButton>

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
            <div class="modal fade" id="PetitionMembersModal" tabindex="-1">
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
                                    <%-- <asp:TemplateField HeaderText="FAMILY MEMBER RELATION TO HEAD">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("FamilyMemberRelationtoHead") %>' ID="lblFamrelation"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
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
            </div>
            <!-- Modal Pop Ends -->


        </div>
    </section>
    <%--<script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>--%>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            var htmlRow = $("#ContentPlaceHolder1_sespetitiongrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_sespetitiongrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    scrollX: true
                });
            }


        });

    </script>

</asp:Content>
