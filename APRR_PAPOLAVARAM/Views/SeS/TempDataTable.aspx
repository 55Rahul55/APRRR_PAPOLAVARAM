<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TempDataTable.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.TempDataTable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<script src="../../assets/assets/js/jquery-3.6.0.min.js"></script>
    <link href="../../assets/css/latest-style.css" rel="stylesheet" />
        <script src="../../assets/bootstrap/jquery.min.js"></script>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <br />
    <br />

    <div class="row">
        <div class="col-sm-6">
            <div class="backs">
                <h5 class="formmainheading" style="text-align: center">
                    <label>Is this a Project Affected Family / Project Displaced Family <span style="color: red">*</span>:</label>
                </h5>

            </div>
        </div>
        <div class="col-sm-3">

            <asp:DropDownList ID="ddlpdforpaf" AutoPostBack="true" OnSelectedIndexChanged="ddlpdforpaf_SelectedIndexChanged" runat="server" CssClass="form-control"
                Style="font-size: 18px">

                <asp:ListItem Value="0">--Select--</asp:ListItem>
                <asp:ListItem Value="PAF">Project Affected Family</asp:ListItem>
                <asp:ListItem Value="PDF">Project Displaced Family</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-sm-3">
            <label style="color: red">The Data which was presented in the Red colour is not Approved By PS</label>
        </div>

    </div>

    <div class="container-fluid" id="divsecondgrid" visible="true" runat="server">
        <div class="row" style="margin: 0px;">
            <h5 class="formmainheading" style="text-align: center">Grouped Family Details </h5>
            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                <asp:GridView ID="thirdgrid" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                    AutoPostBack="true" AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                    OnRowDataBound="thirdgrid_RowDataBound"
                    HorizontalAlign="Center" OnPreRender="thirdgrid_PreRender">

                    <Columns>
                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                            <ItemTemplate>
                                <asp:Label ID="lblpdfID" runat="server" Text='<%# Eval("PDFID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="House Id" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="left">
                            <ItemTemplate>

                                <asp:Label ID="lblhouseid" runat="server" Text='<%# Eval("HHSID") %>' />

                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Sub Family Head Row Id" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblsubfamily" runat="server" Text='<%# Eval("SubFamilyheadRowID") %>' />

                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Name & No.of Family Members" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                            <ItemTemplate>
                                <asp:Label ID="lblmembernames" runat="server" Text='<%# Eval("MembersNames") %>' />
                                <br />
                                <i class="fa-solid fa-users"></i>
                                No. of Members (
                                                    <asp:Label ID="lblfmember" runat="server" Text='<%# Eval("Nooffamilymembers") %>' />)
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left" Visible="false">
                            <ItemTemplate>
                              <%--  <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete"
                                    OnClick="btndelete_Click1" />--%>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Annuity Option" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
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
        </div>
    </div>

    
    <div class="alert alert-primary p-1" style="margin: 0px; border-radius: 0px; background-color: #bccce5;">
        <div class="col-md-4 d-flex justify-content-center align-items-center">
            <label style="width: 40%; font-weight: bold;">Colony Name <span style="color: red">*</span>:</label>
            <asp:HiddenField ID="hdncolID" runat="server" />
            <asp:DropDownList ID="ddlcolonyId" runat="server" CssClass="form-control"
                OnSelectedIndexChanged="ddlcolonyId_SelectedIndexChanged" AutoPostBack="true" Style="margin: 0px; width: 75%;">
            </asp:DropDownList>
        </div>
    </div>
    <div runat="server" id="dname">
         <h5 class="formmainheading" style="text-align: center;font-family:bold; font-size:large">Colony Details
        </h5>
    </div>
    <div runat="server" id="divprint">
      <div class="row">
                    <asp:GridView ID="gvColonydetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" 
                        HorizontalAlign="Center"  >
                        <Columns>
                           
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="District" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistrict" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mandal" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalname" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Village" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillage" Text='<%# Eval("VillageName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Colony Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblconame" Text='<%# Eval("colonyName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           

                            <asp:TemplateField HeaderText="Latitude" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbllatitude" Text='<%# Eval("Latitude") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Longitude" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbllongitude" Text='<%# Eval("Longitude") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="No.of Plots in the Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblnoofplotsinthecolony" Text='<%# Eval("NoofPlotsintheColony") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="No.of Estimated Beneficiary In That Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcolebenf" Text='<%# Eval("EstimatedBenCount") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="totalnoofestimatedbenf" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name of the Executing Agency" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblexecutingagencyName" Text='<%# Eval("ExecutingAgency") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Colony Extent [Acers]" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblearea" Text='<%# Eval("ColonyExtent") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="totaestimatedarea" ItemStyle-Width="120" Font-Bold="true" Style="text-align: right;"></asp:Label>
                                </FooterTemplate>

                            </asp:TemplateField>
                            


                        </Columns>

                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

      <br />

    <div runat="server" id="dheading" style="vertical-align:middle;">
         <h5 class="formmainheading" style="text-align: center;font-family:bold; font-size:large">Colony Aminities
        </h5>
       
    </div>

    <div class="row">

        <asp:GridView ID="gridtable" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
            HorizontalAlign="Center" OnPreRender="gridtable_PreRender">

            <Columns>

                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="R & R Component" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="ComId" Text='<%# Eval("ComponentName") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="Desc" Text='<%# Eval("Desc") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblcost" Text='<%# Eval("Cost") %>' ItemStyle-Width="120"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblremarks" Text='<%# Eval("Remarks") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
            <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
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
        <div class="row" runat="server"> <%--class="float-right" style="text-align:center"--%>
                            <div style="text-align:center">
                        <asp:Button ID="btnprint" runat="server" Text="Download"  CssClass="btn btn-primary" 
                       OnClick="btnprint_Click"/>
                    </div>
                </div>
     <br />
     <br />
     <br />
     <br /> 
    
  
</asp:Content>

