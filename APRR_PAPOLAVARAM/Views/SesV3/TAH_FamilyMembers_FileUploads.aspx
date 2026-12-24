<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TAH_FamilyMembers_FileUploads.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.TAH_FamilyMembers_FileUploads" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        .upload {
            font-weight: bold !important;
            text-decoration: none !important;
        }
        .card-style1{
            padding:0px !important;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="contact-box" style="background: #fff;">

        <div class="container">
            <div class="card-style1 ">
                <div>
                    <asp:Button runat="server" Text="Report" ID="btnreport" CssClass="btn btn-success pull-right" OnClick="btnreport_Click" />
                </div>
                <br />
                <br />
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Family Member File Upload</h5>
                </div> 
                <asp:HiddenField runat="server" ID="hdnRowID" /> 
                <div class="row mx-1 pb-2">
                    <div class="col-md-5">
                        <asp:Label ID="lblSelectHouseHold" runat="server" Text="Select HouseHold ID" Style="font-weight: bold;"></asp:Label>
                        <asp:DropDownList ID="ddlHHSIDList" runat="server" AutoPostBack="true" CssClass="form-control select2" OnSelectedIndexChanged="ddlHHSIDList_SelectedIndexChanged">
                            <%--<asp:ListItem Text="-- Select --" Value="0"></asp:ListItem>
                            <asp:ListItem Text="HHSID 1" Value="1"></asp:ListItem>
                            <asp:ListItem Text="HHSID 2" Value="2"></asp:ListItem>--%>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-5">
                        <asp:Label ID="lblSelectMember" runat="server" Text="Select Family Member" Style="font-weight: bold;"></asp:Label>
                        <asp:DropDownList ID="ddlMembersList" runat="server" CssClass="form-control select2">
                            <%-- <asp:ListItem Text="-- Select --" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Member 1" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Member 2" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Member 3" Value="3"></asp:ListItem>--%>
                        </asp:DropDownList>
                    </div>


                    <div class="col-md-2"> 
                        <asp:Button ID="btnget" runat="server" Text="GET" CssClass="btn btn-success mt-3" OnClick="btnget_Click" />
                    </div>
                </div>

                <!-- gridview -->
                <div class="" runat="server" id="divnew" style="overflow: auto;">
                    <asp:GridView runat="server" ID="gdvDocuments"
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered "
                        OnPreRender="gdvDocuments_PreRender" OnRowCommand="gdvDocuments_RowCommand" OnRowDataBound="gdvDocuments_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="File Name" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblColumnName" Text='<%# Eval("ColumnName")  %>' runat="server"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hdnColumnID" Value='<%# Eval("ColumnID")  %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="IS AVAILABLE FILE" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Underline="true"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("Filepath") %>' ItemStyle-Width="120" Target="_blank" Visible="false" ID="filepathlink" />
                                        <asp:Label runat="server" ID="lblFilePath" Text="No File uploaded" ItemStyle-Width="120" CssClass="upload"></asp:Label>
                                    </b>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CREATED DATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCreatedDate" Text='<%# Eval("CreatedDate","{0:dd-MM-yyyy}") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>
                                        <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:FileUpload runat="server" ID="fuDocumentFile" />
                                </ItemTemplate>
                                <%--<FooterTemplate>
                                    <asp:Label ID="lblTotalfamilymemcnt" Text="" runat="server"></asp:Label>
                                </FooterTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Button runat="server" ID="btnUpload" CssClass="btn btn-success" Text="Upload" CommandArgument="<%#Container.DataItemIndex %>"
                                        CommandName="Upload" />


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

    <!-- JQUERY -->
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="../../Plugins/select2/select2.min.js"></script>
    <link href="../../Plugins/select2/select2.min.css" rel="stylesheet" />

    <script type="text/javascript">
        $(document).ready(function () {

            $('#ContentPlaceHolder1_ddlHHSIDList').select2({
                placeholder: "select an option"
            });
            $('#ContentPlaceHolder1_ddlMembersList').select2();


            var htmlRow = $("#ContentPlaceHolder1_gdvDocuments").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_gdvDocuments").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    scrollX: true,
                    pageLength: 100
                });
            }

        });

    </script>

</asp:Content>
