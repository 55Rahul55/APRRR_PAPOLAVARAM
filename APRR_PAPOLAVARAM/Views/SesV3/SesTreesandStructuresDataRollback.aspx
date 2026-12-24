<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SesTreesandStructuresDataRollback.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SesTreesandStructuresDataRollback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../../assets/js/jquery.min.js"></script>
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }


        table tbody tr td input {
        }

        .buttons {
            float: inherit;
        }

        .card-style1 {
            padding: 0px !important;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Trees and Structures                               
                    </h5>
                </div>
                <asp:UpdatePanel ID="UP1" runat="server">
                    <ContentTemplate>
                        <div runat="server" id="divFamily">
                            <div class="row mx-1" style="text-align: left; font-weight: bold;">
                                <div class="col-md-3">
                                    <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
                                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="col-md-3">
                                    <asp:Label ID="Label2" runat="server" Text="RSR Number"></asp:Label>
                                    <asp:TextBox ID="txtRsrno" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="col-md-4" style="margin-top: 20px;">
                                    <asp:Button ID="btnGet" runat="server" Text="Get Details" OnClick="btnGet_Click" Style="text-align: center" CssClass="btn btn-success" />
                                </div>
                            </div>
                        </div>

                        <div runat="server" id="divStructures" visible="false">
                            <h5 style="text-align: center; color: #006699">Structures                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOStructure" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">

                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUnique" Text='<%# Eval("Unique_Rowid") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" OnClick="lnkDelete_Click" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div runat="server" id="divAggriculture" visible="false">
                            <h5 style="text-align: center; color: #006699">Aggriculture                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOAggriculture" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAggriUnique" Text='<%# Eval("Unique_Rowid") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAggriname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAggriRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAggriSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAggriAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAggriExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" OnClick="lnkDelete_Click1" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div runat="server" id="divHorticulture" visible="false">
                            <h5 style="text-align: center; color: #006699">Horticulture                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOHorticulture" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblHortiUnique" Text='<%# Eval("Unique_Rowid") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblHortiname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblHortiRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblHortiSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblHortiAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblHortiExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" OnClick="lnkDelete_Click2" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div runat="server" id="divForest" visible="false">
                            <h5 style="text-align: center; color: #006699">Forest                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOForest" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblForestUnique" Text='<%# Eval("Unique_Rowid") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblForestname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblForestRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblForestSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblForestAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblForestExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" OnClick="lnkDelete_Click3" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div runat="server" id="divBoreWells" visible="false">
                            <h5 style="text-align: center; color: #006699">BoreWells                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOBoreWells" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div runat="server" id="divElectricals" visible="false">
                            <h5 style="text-align: center; color: #006699">Electricals                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOElectricals" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div runat="server" id="divOthers" visible="false">
                            <h5 style="text-align: center; color: #006699">Others                               
                            </h5>
                            <div class="" style="overflow: auto; width: 100%">
                                <asp:GridView ID="GridLAOOthers" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered   tbldatatable" HorizontalAlign="Center" ShowFooter="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%--Unique_Rowid,	NameOfPattadhar,	RSR_SurveyNo,	RSR_SubDivision,	AadharNo,	Extent--%>
                                        <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblname" Text='<%# Eval("NameOfPattadhar") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SurveyNo" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblRSRSurveyNo" Text='<%# Eval("RSR_SurveyNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RSR SubDivision" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSubdiv" Text='<%# Eval("RSR_SubDivision") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Aadhar Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAadhar" Text='<%# Eval("AadharNo") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Extent" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExtent" Text='<%# Eval("Extent") %>' ItemStyle-Width="120"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CssClass="fa fa-trash-o" Style="color: red; font-size: 30px;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <FooterStyle BackColor="#006699" ForeColor="White" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </section>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            var mytext = $("#lbl").html();
            mytext = mytext.replace(/['\\/]+/g, ' ');
            var newtxt = mytext;
        })
    </script>
</asp:Content>
