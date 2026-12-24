<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Ses_Survey_Ticket_Create_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Ses_Survey_Ticket_Create_V3" %>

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

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }
        /* .dt-buttons {
            float: right;
            margin-left: 920px;
            margin-top:10px;
        }*/
        .card-style1 {
            padding: 0px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white; margin-bottom: 0px;">Ses Survey Ticket Create
                    </h5>
                </div>
                <div class="row mx-1" style="text-align: left; font-weight: bold;">
                    <div class="row mt-2">

                        <div class="col-md-4">
                            <asp:Label ID="lbldropdown" runat="server">Issue Category<span style="color:red">*</span></asp:Label>
                            <asp:DropDownList ID="ddlissuecategory" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <%--<div class="col-md-2">
                              
                           </div>--%>


                        <div class="col-md-4">
                            <asp:Label ID="lblnumber" runat="server">Phone Number<span style="color:red">*</span></asp:Label>
                            <asp:TextBox ID="txtnumber" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                        </div>
                        <%--<div class="col-md-2">
                             
                           </div>--%>

                        <div class="col-md-4">
                            <asp:Label ID="lblUploadDocument" runat="server" Text="Upload Document"></asp:Label>
                            <asp:FileUpload ID="txtUploadDocument" runat="server" CssClass="form-control" />
                        </div>
                        <%--<div class="col-md-2">
                               
                            
                           </div>--%>
                    </div>
                    <div class="row mb-2">
                        <div class="col-md-4">
                            <asp:Label ID="lblIssuedescription" runat="server">Issue Description<span style="color:red">*</span></asp:Label>
                            <asp:TextBox ID="txtIssuedescription" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                        </div>
                        <%--<div class="col-md-4">
                          
                    </div>--%>
                    </div>
                    <div style="text-align: right">
                        <asp:Button ID="btnadd" runat="server" Text="Submit" CssClass="btn btn-success mb-2" OnClick="btnadd_Click1" />
                    </div>
                    <%--<div class="row mx-3">--%>
                        <asp:GridView runat="server" ID="SesSurveyTicketCreatedatagrid" OnRowCommand="SesSurveyTicketCreatedatagrid_RowCommand"
                            ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" class="table table-bordered ">
                            <%--OnPreRender="Polavaramexistingmasterdatagrid_PreRender"--%>
                            <Columns>
                                <asp:TemplateField HeaderText="ISSUE CATEGORY" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                    <ItemTemplate>
                                        <asp:Label ID="lblissuecategoryname" Text='<%# Eval("Issue_CategoryName")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PHONE NUMBER" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                    <ItemTemplate>
                                        <asp:Label ID="lblphonenumber" Text='<%# Eval("Phone_Number")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="ISSUE DESCRIPTION" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                    <ItemTemplate>
                                        <asp:Label ID="lblissuedesc" Text='<%# Eval("Issue_Desc")  %>' runat="server"></asp:Label>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UPLOADED DOCUMENT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <%--<asp:Label runat="server" ID="lbuploaddoc" Text='<%# Eval("Upload_Doc") %>' ItemStyle-Width="120"></asp:Label>--%>
                                        <asp:LinkButton ID="lnkview" runat="server" CommandArgument='<%# Eval("Upload_Doc") %>'
                                            CommandName="viewdet" Style="margin-bottom: 10px;">View/Download</asp:LinkButton>
                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CREATED DATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblcreateddate" Text='<%# Eval("Created_Date") %>' ItemStyle-Width="120"></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="STATUS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblstatus" Text='<%# Eval("Status") %>' ItemStyle-Width="120"></asp:Label>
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
                    <%--</div>--%>
                </div>
        </div>
        </div>
    </section>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>

</asp:Content>
