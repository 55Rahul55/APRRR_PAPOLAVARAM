<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SaveAminities.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.SaveAminities" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
               <%-- <asp:Panel runat="server" ID="pcomponent">

                    <h5 class="formmainheading" style="text-align: center">
                        <%--Colony Id<br /> --%>
                          
                       <%--     Colony Id:-
                            <asp:Label ID="lblcid" Style="color: sandybrown;" runat="server"></asp:Label>
                        Colony Name:-
                            <asp:Label ID="lblname" Style="color: sandybrown;" runat="server"></asp:Label>

                    </h5>

                    <div class="row">
                        <div class="col-sm-3">
                            <label>R & R Component <span style="color: red">*</span>:</label>
                            <asp:DropDownList ID="ddlcomponent" runat="server" CssClass="form-control personalSelectClass select2">
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-3">
                            <label>Description <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtdescription" runat="server" CssClass="form-control" MaxLength="2000" AutoComplete="off"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label>Area required in Sq.M <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtarearequired" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label>Cost (in Lakhs) <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtcost" runat="server" CssClass="form-control decimal clsAll" MaxLength="200" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3" style="">
                            <label>Remarks :</label>
                            <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control" MaxLength="2000" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <br />
                            <asp:Button ID="btnadd" runat="server" Text="ADD" CssClass="btn btn-success" />

                        </div>
                    </div>
                </asp:Panel>--%>

                <div>
                    <asp:GridView ID="gridtable" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                            HorizontalAlign="Center" ShowFooter="true" OnPreRender="gridtable_PreRender" OnRowDataBound="gridtable_RowDataBound">
                            <Columns>

                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="2%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                        <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                             
                                  <asp:TemplateField HeaderText="R & R Component Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="ComId" Text='<%# Eval("ComponentName") %>' ></asp:Label>
                                        <asp:HiddenField runat="server" ID="colonyId" />
                                        <asp:HiddenField runat="server" Value='<%# Eval("ComponentID") %>' ID="hdncomponentid" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="Desc" Text='<%# Eval("Desc") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" ID="totalarea" ItemStyle-Width="120" Font-Bold="true" ItemStyle-HorizontalAlign="right"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblcost" Text='<%# Eval("Cost") %>' ></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" ID="totalcost" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblremarks" Text='<%# Eval("Remarks") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                               <%-- <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="8%">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="lnkdelete" CssClass="btn btn-danger" Text="Delete" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                            </Columns>
                             
                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                             <FooterStyle  BackColor="#006699" ForeColor="White"/>
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>
                </div>
                   <br />

              

            </div>
        </div>
                </section>
  
                    
</asp:Content>
