<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" 
    CodeBehind="MRO_Viewfamily.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.MRO_Viewfamily" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../CustomJS/OwneSign.js"></script>
      <link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />
    <style>
        .table th {
            background:#245076;
            color:#fff;
            font-size:12px;
        }
        .table .dataTable tbody tr {
            border:1px solid gray!important;
        }
         #ContentPlaceHolder1_GridPaf thead th {
            border:1px solid gray!important;
        }
        .table-bordered {
              border:1px solid gray!important;
        }
         /*#ContentPlaceHolder1_txtremarksbefore {
            background-color:aquamarine;
        }*/
        </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel runat="server" ID="upfamily">
        <ContentTemplate>
            <section class="contact-box">
                <div class="container">
                    <div class="card-style1" style="padding: 0px !important;">
                        <div class="row mb-1  m-0">
                            <div class="float-end">
                                <asp:Label ID="lblex" runat="server"></asp:Label>
                                    <br />   <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info" OnClick="btnback_Click" />
                            </div>
                           
                        </div>
                        
                        <div runat="server" id="DivPAF" visible="false" >
                            <%--   PAF start--%>
                                <div class="row m-0">
                            <div class="col-sm-6">
                                <div class="alert alert-primary" style="padding: 5px 10px;">
                                    <p class="m-1"><b>HHS Family Head Name :-</b>   <asp:Label ID="lblhhname"  runat="server"></asp:Label><br />
                                    <b>Family HHS ID:-</b>   <asp:Label ID="lblhhid"  runat="server"></asp:Label></p>
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                     <asp:HiddenField ID="HiddenField2" runat="server" />
                                    <asp:HiddenField ID="HiddenField3" runat="server" />
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="alert alert-success" style="padding: 5px 10px;">
                                    <div class="m-1 d-flex justify-content-between align-items-center">
                                        <b>Choose a Project Affected Family :-</b>
                                        <asp:DropDownList ID="ddlpaflist" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlpaflist_SelectedIndexChanged"
                                              CssClass="form-control"
                                    Style="margin: 0px !important">
                                </asp:DropDownList></div>
                                </div>
                            </div>
                        </div>
                           <%-- PAF End--%>
                            <div class="row">
                            <div class=""  >
                                <div class="row" style="margin: 0px;">
                                    <h5>PAF Details </h5>
                                    <div>

                                       <asp:GridView ID="GridPaf" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered tbldatatable" AutoPostBack="true"
                                            HorizontalAlign="Center" OnRowCommand="GridPaf_RowCommand" OnPreRender="GridPaf_PreRender">
                                            <Columns>


                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>

                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPAFID" runat="server" Text='<%# Eval("PDFID") %>' />
                                                        <asp:HiddenField ID="hdnrowid" Value='<%# Eval("ROWID") %>' runat="server" />
                                                        <asp:HiddenField ID="hdnMRO_Status" Value='<%# Eval("MRO_Status") %>' runat="server" />
                                                        <asp:HiddenField ID="hdnRelationtoPDFHead" Value='<%# Eval("RelationtoPDFHead") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhhsid1" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName1" runat="server" Text='<%# Eval("NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Family Member Names" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblfamilymemberName1" runat="server" Text='<%# Eval("MemberNames") %>' />

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Relation to PAF Head" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:DropDownList runat="server" ID="ddlrelation1" CssClass="form-control">
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Age" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblage1" runat="server" Text='<%# Eval("Age") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="MRO Status" HeaderStyle-Width="90px" Visible="false" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatus1" runat="server" Text='<%# Eval("MRO_Status") %>' />

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Residing Since" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrsince1" runat="server" Text='<%# Eval("ResidingSince") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                   <asp:TemplateField HeaderText="Housing Option" HeaderStyle-Width="310px" Visible="false" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbloptiontype1" runat="server" Text='<%# Eval("OptionType") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Annuity Option" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblannuityoption1" runat="server" Text='<%# Eval("AnnuityOptionDesc") %>' />

                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="lblaction" Visible="false" CssClass="btn btn-warning" Text="Delete"
                                                            CommandArgument='<%# Eval("PDFID") %>' CommandName="rid" OnClick="lblaction_Click"></asp:LinkButton>
                                                        &nbsp;<br />
                                                        <br />
                                                        <asp:LinkButton runat="server" ID="lnkview1" CssClass="btn btn-success" Text="View"
                                                            CommandArgument='<%# Eval("ROWID") %>' CommandName="viewpaf"></asp:LinkButton>
                                                        <%--OnClick="lnkview_Click"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                       
                            <%--            <div class="row">
                                            <div class="col-sm-3">
                                                <asp:Label runat="server" Text="Any Land" Font-Bold="true"> </asp:Label>
                                                <asp:DropDownList runat="server" ID="ddlanyland" OnSelectedIndexChanged="ddlanyland_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="2">No</asp:ListItem>
                                                </asp:DropDownList>

                                            </div>
                                        </div>--%>

                                        <div runat="server" id="div4" visible="false" >
                                            <h5 class="formmainheading">Land Details </h5>
                                        <div class="row" runat="server" id="div5">
                                            <div class="col-sm-4">
                                                
                                                <asp:Label runat="server" ID="Label1" Text="Survey Number" Font-Bold="true"></asp:Label>
                                                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" MaxLength="50" AutoComplete="off"></asp:TextBox>
                                            </div>

                                            <div class="col-sm-4">
                                                <asp:Label runat="server" ID="Label2" Text="Area [Sq. Yrd]" Font-Bold="true"></asp:Label>

                                                <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                                            </div>

                                            <div class="col-sm-4">
                                                <br />
                                                <asp:Button ID="Button1" runat="server" Text="ADD" CssClass="btn btn-success" Font-Bold="true" OnClick="btnadd_Click" />

                                            </div>
                                        </div>


                                        <asp:GridView ID="GridView2" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnPreRender="Grdlanddetails_PreRender"
                                            HorizontalAlign="Center">
                                            <Columns>
                                                <%-- OnPreRender="gridtable_PreRender" ShowHeaderWhenEmpty="true" OnRowDataBound="gridtable_RowDataBound"--%>

                                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--/@ColonyID nvarchar(50), @colonyName nvarchar(2000),  @estimatedbenefcount int--%>
                                                <asp:TemplateField HeaderText="Survey Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsnum" Text='<%# Eval("Survey Number") %>' ItemStyle-Width="120"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ItemStyle-Width="120"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Button runat="server" ID="btndelete" CssClass="btn btn-success" Text="Delete" OnClick="btndelete_Click" />

                                                    </ItemTemplate>

                                                </asp:TemplateField>


                                            </Columns>

                                            <HeaderStyle BackColor="#0f63ad" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#0f63ad" ForeColor="#000066" HorizontalAlign="Left" />
                                            <RowStyle ForeColor="#000066" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        </asp:GridView>
                                        </div>
                                         <div class="row"  runat="server" id="afterapprovalpaf">
                                            <div class="col-sm-8">
                                                 <asp:Label runat="server"  Text="Status  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblstatuspaf"  Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server"  Text="Remarks  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblremarkspaf" Text="Remarks"  Font-Bold="true"></asp:Label>
                                              <br />
                                                  <br />
                                                <asp:Label runat="server"  Text="Date  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lbldatepaf" Text=""  Font-Bold="true"></asp:Label>
                                               

                                            </div>
                                            <div class="col-sm-3" runat="server" id="div7">
                                                
                                            </div>
                                            <div class="col-sm-1" runat="server" id="div8">
                                               
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-8">
                                                <asp:Label runat="server" ID="lblremarkspafbefore" Text="Remarks" Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server" ID="lbldatepafbefore"  Font-Bold="true"></asp:Label>
                                                <br />
                                                <asp:TextBox runat="server" ID="txtremarksbefore" CssClass="form-control" AutoComplete="off"></asp:TextBox>

                                            </div>
                                            <div class="col-sm-3" runat="server" id="div9">
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnapprovePaf" Text="Approve and Forward to R&R Officer" OnClick="btnapprovePaf_Click" CssClass="btn btn-success pull-Center"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-sm-1" runat="server" id="div10">
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnrejectPaf" Text="Reject" OnClick="btnrejectPaf_Click" CssClass="btn btn-danger pull-Center"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>
                                        </div>


                                        <%--<asp:Button runat="server" ID="btnlanddetailsadd" Text="Add" CssClass="btn btn-success pull-Center"
                                                Font-Bold="true" />--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                        </div>
                    
                           <br /> 
                        <div id="divgrid" visible="false" runat="server">
                         <%--   PDF start--%>
                                <div class="row m-0">
                            <div class="col-sm-6">
                                <div class="alert alert-primary" style="padding: 5px 10px;">
                                    <p class="m-1"><b>HHS Family Head Name :-</b>   <asp:Label ID="lblFamilyheadname" runat="server"></asp:Label><br />
                                    <b>Family HHS ID:-</b>   <asp:Label ID="lblhhsid" runat="server"></asp:Label></p>
                                    <asp:HiddenField ID="hhId" runat="server" />
                                     <asp:HiddenField ID="hpdfid" runat="server" />
                                    <asp:HiddenField ID="hpafid" runat="server" />
                                    <asp:HiddenField ID="hrbvalue" runat="server" />
                                    <asp:HiddenField ID="hdnrowcount" runat="server" />
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="alert alert-success" style="padding: 5px 10px;">
                                    <div class="m-1 d-flex justify-content-between align-items-center">
                                        <b>Choose a Project Displacement Family :-</b>
                                        <asp:DropDownList ID="ddlpdflist" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlpdflist_SelectedIndexChanged"
                                              CssClass="form-control"
                                    Style="margin: 0px !important">
                                </asp:DropDownList></div>
                                </div>
                            </div>
                        </div>
                           <%-- PDF End--%>
 
                        <div class="row">
                            <div class="" >
                                <div class="row" style="margin: 0px;">
                                    <h5>PDF Details </h5>
                                    <div>

                                        <asp:GridView ID="grddisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered table-hover tbldatatable" AutoPostBack="true"
                                            HorizontalAlign="Center" OnRowDataBound="grddisplay_RowDataBound" OnPreRender="grddisplay_PreRender" OnRowCommand="grddisplay_RowCommand">
                                            <Columns>


                                                <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                    ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                    </ItemTemplate>

                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPDFID" runat="server" Text='<%# Eval("PDFID") %>' />
                                                        <asp:HiddenField ID="hdnrowid" Value='<%# Eval("ROWID") %>' runat="server" />
                                                        <asp:HiddenField ID="hdnMRO_Status" Value='<%# Eval("MRO_Status") %>' runat="server" />
                                                        <asp:HiddenField ID="hdnRelationtoPDFHead" Value='<%# Eval("RelationtoPDFHead") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhhsid" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName" runat="server" Text='<%# Eval("NAME") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Family Member Names" HeaderStyle-Width="220px"  ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                            <asp:Label ID="lblfamilymemberName" runat="server" Text='<%# Eval("MemberNames") %>' />

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Relation to PDF Head" HeaderStyle-Width="220px" Visible="false" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                       <%--  <asp:Label ID="lblrelation" runat="server" Text='<%# Eval("RELATION") %>' />--%>
                                                        <asp:DropDownList runat="server" ID="ddlrelation" CssClass="form-control">
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Age" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblage" runat="server" Text='<%# Eval("Age") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="MRO Status" HeaderStyle-Width="90px" Visible="false" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstatus" runat="server" Text='<%# Eval("MRO_Status") %>' />
                                                      
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Residing Since" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrsince" runat="server" Text='<%# Eval("ResidingSince") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Housing Option" HeaderStyle-Width="310px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbloptiontype" runat="server" Text='<%# Eval("OptionType") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Annuity Option" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblannuityoption" runat="server" Text='<%# Eval("AnnuityOptionDesc") %>' />

                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                </asp:TemplateField>

                                               
                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="lblaction" Visible="false" CssClass="btn btn-warning" Text="Delete"
                                                            CommandArgument='<%# Eval("PDFID") %>' CommandName="rid" OnClick="lblaction_Click"></asp:LinkButton>
                                                        &nbsp;<br /> <br /> 
                                                          <asp:LinkButton runat="server" ID="lnkview" CssClass="btn btn-success" Text="View"
                                                              CommandArgument='<%# Eval("ROWID") %>' CommandName="view"></asp:LinkButton>
                                                        <%--OnClick="lnkview_Click"--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                       
                            <%--            <div class="row">
                                            <div class="col-sm-3">
                                                <asp:Label runat="server" Text="Any Land" Font-Bold="true"> </asp:Label>
                                                <asp:DropDownList runat="server" ID="ddlanyland" OnSelectedIndexChanged="ddlanyland_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="2">No</asp:ListItem>
                                                </asp:DropDownList>

                                            </div>
                                        </div>--%>

                                        <div runat="server" id="divlandetailsentry" visible="false" >
                                            <h5 class="formmainheading">Land Details </h5>
                                        <div class="row" runat="server" id="divlanddetails">
                                            <div class="col-sm-4">
                                                
                                                <asp:Label runat="server" ID="lblsurveynumber" Text="Survey Number" Font-Bold="true"></asp:Label>
                                                <asp:TextBox ID="txtsurveynumber" runat="server" CssClass="form-control" MaxLength="50" AutoComplete="off"></asp:TextBox>
                                            </div>

                                            <div class="col-sm-4">
                                                <asp:Label runat="server" ID="lblarea" Text="Area [Sq. Yrd]" Font-Bold="true"></asp:Label>

                                                <asp:TextBox ID="txtarea" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                                            </div>

                                            <div class="col-sm-4">
                                                <br />
                                                <asp:Button ID="btnadd" runat="server" Text="ADD" CssClass="btn btn-success" Font-Bold="true" OnClick="btnadd_Click" />

                                            </div>
                                        </div>


                                        <asp:GridView ID="Grdlanddetails" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnPreRender="Grdlanddetails_PreRender"
                                            HorizontalAlign="Center">
                                            <Columns>
                                                <%-- OnPreRender="gridtable_PreRender" ShowHeaderWhenEmpty="true" OnRowDataBound="gridtable_RowDataBound"--%>

                                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--/@ColonyID nvarchar(50), @colonyName nvarchar(2000),  @estimatedbenefcount int--%>
                                                <asp:TemplateField HeaderText="Survey Number" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblsnum" Text='<%# Eval("Survey Number") %>' ItemStyle-Width="120"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>' ItemStyle-Width="120"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Large" ItemStyle-Width="120">
                                                    <ItemTemplate>
                                                        <asp:Button runat="server" ID="btndelete" CssClass="btn btn-success" Text="Delete" OnClick="btndelete_Click" />

                                                    </ItemTemplate>

                                                </asp:TemplateField>


                                            </Columns>

                                            <HeaderStyle BackColor="#0f63ad" Font-Bold="True" ForeColor="White" />
                                            <PagerStyle BackColor="#0f63ad" ForeColor="#000066" HorizontalAlign="Left" />
                                            <RowStyle ForeColor="#000066" />
                                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                                        </asp:GridView>
                                        </div>
                                         <div class="row"  runat="server" id="afterapproval">
                                            <div class="col-sm-8">
                                                 <asp:Label runat="server"  Text="Status  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblststus"  Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server"  Text="Remarks  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblremarks1" Text="Remarks"  Font-Bold="true"></asp:Label>
                                              <br />
                                                  <br />
                                                <asp:Label runat="server"  Text="Date  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lbldate" Text=""  Font-Bold="true"></asp:Label>
                                               

                                            </div>
                                            <div class="col-sm-3" runat="server" id="div1">
                                                
                                            </div>
                                            <div class="col-sm-1" runat="server" id="div2">
                                                
                                            </div>
                                        </div>

                                       <%--  <div class="row"  runat="server" id="reject">
                                            <div class="col-sm-8">
                                                 <asp:Label runat="server"  Text="Status  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="Label3"  Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server"  Text="Remarks  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="Label4" Text="Remarks"  Font-Bold="true"></asp:Label>
                                              <br />
                                                  <br />
                                                <asp:Label runat="server"  Text="Date  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="Label5" Text=""  Font-Bold="true"></asp:Label>
                                               

                                            </div>
                                            <div class="col-sm-3" runat="server" id="div6">
                                                
                                            </div>
                                            <div class="col-sm-1" runat="server" id="div11">
                                                
                                            </div>
                                        </div>--%>





                                        <div class="row">
                                            <div class="col-sm-8">
                                                <asp:Label runat="server" ID="lblremarks" Text="Remarks" Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server" ID="lbldatetime"  Font-Bold="true"></asp:Label>
                                                <br />
                                                <asp:TextBox runat="server" ID="txtremarks" CssClass="form-control" AutoComplete="off"></asp:TextBox>

                                            </div>
                                            <div class="col-sm-3" runat="server" id="divapprove_frwd">
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnapprove" Text="Approve and Forward to R&R Officer" OnClick="btnapprove_Click" CssClass="btn btn-success pull-Center"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-sm-1" runat="server" id="divreject">
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnreject" Text="Reject" OnClick="btnreject_Click" CssClass="btn btn-danger pull-Center"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>
                                        </div>


                                        <%--<asp:Button runat="server" ID="btnlanddetailsadd" Text="Add" CssClass="btn btn-success pull-Center"
                                                Font-Bold="true" />--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                        </div>
                                           
                    </div>
                </div>
            </section>
            <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
            <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
        </ContentTemplate>

    </asp:UpdatePanel>

    <script type="text/javascript">
        function validateAncillary(e) {
            if (document.getElementById('<%= ddlpdflist.ClientID %>').value == "0") {
                Message('Error', 'Please select Family Type', 'error');
                document.getElementById('<%= ddlpdflist.ClientID %>').focus();
              return false;
          }
          debugger;
          var flag = true;
          var dropdowns = new Array(); //Create array to hold all the dropdown lists.



      }
      //function chechbox(chselect) {
      //    if (chselect.checked == false) {
      //        alert("Plz make group")
      //    }
      //    else {

      //    }
      //}

    </script>




    <style>
        .formmainheading {
            display: inline-block;
            border-radius: 20px;
            font-size: 12px;
            padding: 8px 14px;
        }
        
    </style>
</asp:Content>


