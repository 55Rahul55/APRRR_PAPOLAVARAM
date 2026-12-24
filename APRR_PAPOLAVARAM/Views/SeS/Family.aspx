<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Family.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.Family" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="grddisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                HorizontalAlign="Center" OnPreRender="grddisplay_PreRender" OnRowCommand="grddisplay_RowCommand">
                <Columns>
                    <%-- ROWID	HOSEHOLD_ID	Name	DATE_OF_BIRTH	GENDER	RELATION	AADHAR--%>

                    <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                        ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                        </ItemTemplate>

                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Row ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblrowID" runat="server" Text='<%# Eval("ROWID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblname" runat="server" Text='<%# Eval("Name") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Date Of Birth (Age)" HeaderStyle-Width="270px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lbldob" runat="server" Text='<%# Eval("DATE_OF_BIRTH") %>' />
                            (
                                                    <asp:Label ID="lblage" runat="server" Text='<%# Eval("Age") %>' />
                            )
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblgender" runat="server" Text='<%# Eval("GENDER") %>' />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </asp:TemplateField>


                    <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblRelation" runat="server" Text='<%# Eval("RELATION") %>' />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Aadhar" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblAadhar" runat="server" Text='<%# Eval("AADHAR") %>' />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </asp:TemplateField>
                    <%-- <asp:TemplateField HeaderText="Action" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lbtnedit" Text=" Edit" ></asp:LinkButton>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:TemplateField>--%>

                    <asp:TemplateField HeaderText="Select family members to group" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="chselect" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" ID="lblaction" CssClass="btn btn-warning" Text="Edit" CommandArgument='<%# Eval("ROWID") %>' 
                                CommandName="rid"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>



            <br />
            <br />

            <asp:Button runat="server" ID="btngroup" Text="Make a Family" CssClass="btn btn-success pull-Center" Font-Bold="true" OnClick="btngroup_Click1" />

            <br />
            <br />

            <asp:GridView ID="secondgrid" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                AutoPostBack="true" AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowDataBound="secondgrid_RowDataBound"
                HorizontalAlign="Center" OnPreRender="secondgrid_PreRender">
                <Columns>

                    <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                        ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                        </ItemTemplate>

                    </asp:TemplateField>
                    <%--  // IDk	ProjectName	DistrictName	Name	PresentWorkDesignation	PhoneNo	Conform_PhoneNO	E_Mail	Conform_E_Mail	//////CreatedBy	CreatedDate	UpdatedBy	UpdatedDate	SyatemIP--%>
                    <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblpdfID" runat="server" Text='<%# Eval("PDFID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Name & No.of Family Members" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Label ID="lblmembernames" runat="server" Text='<%# Eval("MembersNames") %>' />(
                                                    <asp:Label ID="lblfmember" runat="server" Text='<%# Eval("Nooffamilymembers") %>' />)
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete"
                                CommandName="YES" OnClick="btndelete_Click1" />
                            <%--OnClick="btndelete_Click" --%>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Construction Option" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:DropDownList runat="server" ID="ddloption" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddloption_SelectedIndexChanged">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sub Option" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:DropDownList runat="server" CssClass="form-control" ID="ddlannuityoption">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>

        </div>

          
    </form>
</body>
</html>
