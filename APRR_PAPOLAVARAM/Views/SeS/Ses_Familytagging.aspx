<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Ses_Familytagging.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.Ses_Familytagging" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    &nbsp;<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="contact-box">


        <div class="container-fluid">

            <div class="card-style1">
                <div class="row">
                    <div class="col-sm-11">
                        <h5 class="formmainheading" style="text-align: center">Family Head Name :-
                            <asp:Label ID="lblFamilyheadname" Style="color: sandybrown;" runat="server"></asp:Label>
                            Family HHS ID:-
                            <asp:Label ID="lblhhsid" Style="color: sandybrown;" runat="server"></asp:Label>

                        </h5>
                    </div>
                    <div class="col-sm-1">
                        <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-warning pull-right" OnClick="btnback_Click" Style="padding: 5px; width: 98%;" />
                    </div>
                </div>

                <br />
                <br />







                <div class="row">

                    <div class="container-fluid" id="divgrid" runat="server">
                        <div class="row" style="margin: 0px;">
                            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                <asp:GridView ID="grddisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" OnPreRender="grddisplay_PreRender" OnRowCommand="grddisplay_RowCommand">
                                    <Columns>
                                        <%-- ROWID	HOSEHOLD_ID	Name	DATE_OF_BIRTH	GENDER	RELATION	AADHAR--%>

                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsno"  Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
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
                                        

                                        <asp:TemplateField HeaderText="Select family members to group" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="chselect"/>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lblaction" CssClass="btn btn-primary" Text="Edit" CommandArgument='<%# Eval("ROWID") %>' CommandName="rid"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                        </div>
                        <br />

                        <br />
                        <div style="text-align: right">
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                                <div>
                                </div>
                            </div>

                            <div class="col-sm-3 pull-right">
                                <div style="text-align: right;">
                                    <asp:Button runat="server" ID="btngroup" Text="Group" CssClass="btn btn-success pull-Center" Font-Bold="true"  />
                                </div>
                            </div>
                        </div>
                        <br />

                        <br />
                        <br />

                        <div style="text-align: center">
                            <asp:Button runat="server" ID="btnsave" Text="Save & Forward to MRO" CssClass="btn btn-success pull-center" Font-Bold="true" />
                        </div>
                        <br />
                        <br />
                    </div>





                </div>
            </div>


            <br />
            <br />

            <br />
            <br />
            <br />

        </div>
    </section>





</asp:Content>

