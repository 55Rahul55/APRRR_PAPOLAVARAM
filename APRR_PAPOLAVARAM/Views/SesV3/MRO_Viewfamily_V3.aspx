<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="MRO_Viewfamily_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.MRO_Viewfamily_V3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   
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
         .modal {
            --bs-modal-width: 1000px !important;
        }
     
        .fade:not(.show){
            opacity:initial !important;
        }
         

        .fade{
            background-color:rgba(0,0,0,0.5) !important;
        }
       
         /*#ContentPlaceHolder1_txtremarksbefore {
            background-color:aquamarine;
        }*/
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

     <!-- E-Sign Popup Start -->
        <div class="modal fade" id="TokenLoomPopUp" tabindex="-1" role="dialog" aria-labelledby="memberModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5>Token Validated</h5>
                        <button type="button" class="btn btn-danger" data-bs-dismiss="modal" aria-label="Close" id="popup3">
                            <span aria-hidden="true">X</span>
                        </button>
                    </div>
                    <div class="modal-body  ">
                        <!-- Inner Modal start-->
                        <button type="button" class="btn btn-info btn-lg" data-toggle="modal" data-target="#esignModal" style="display: none" id="btnErrorPopup"></button>


                        <!-- Inner Modal End-->
                        <div class="form-group" style="display: none">
                            <label for="ddlTokens">Tokens</label>
                            <div class="input-group mb-3">
                                <select class="form-control" id="ddlTokens">
                                    <option>Select Device</option>
                                </select>
                                <%--<div class="input-group-append">
                    <button class="btn btn-outline-secondary" type="button" runat="server" id="Button2" onclick="callListCHProvider();">Refresh</button>
                </div>--%>
                            </div>
                        </div>
                        <asp:HiddenField ID="hdnwhichbutton" runat="server" />
                               <asp:HiddenField ID="hdnesignsucces" runat="server" />
                        <asp:HiddenField ID="hdnKeyID" runat="server" />
                        <asp:HiddenField ID="hdnbtntype" runat="server" />
                        <asp:HiddenField ID="HiddenField5" runat="server" />
                        <input type="hidden" id="hdntokenstatus" />
                        <label id="lblTokenID" style="display: none"></label>
                        <asp:HiddenField ID="hdntokenID" runat="server" />
                        <div class="form-group">
                            <label for="tokenPassword">Password</label>
                            <input type="password" class="form-control" id="tokenPassword" placeholder="Password" />
                        </div>

                        <%--<div id="dataSigningContainer">
                            <div class="form-group">
                                <label for="dataToSign">Remarks of Officer</label>
                                <textarea class="form-control" id="dataToSign" placeholder="Remarks of Officer"></textarea>
                            </div>

                        </div>--%>


                        <div class="form-group">

                            <input id="btnsignmodel" type="button" class="form-control btn btn-primary" style="background: #007bff !important; color: #fff !important;"
                                onclick="callSign();" value="Sign" />

                            <%--<a onclick="closemodel()" class="btn btn-default">Close</a>--%>
                            <%--<asp:Button ID="btnSign" CssClass="btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" runat="server" OnClientClick="return callSign();" OnClick="btnSign_Click" Text="Sign" />--%>

                            <%--            <input type="button" class="form-control btn btn-primary" style=" background:#007bff !important;
         color:#fff !important;" onclick="callSign();" value="Sign" />--%>
                        </div>
                        <div class="form-group" id="sdContainer" style="display: none;">
                            <label for="signedData">Signed Data</label>
                            <textarea class="form-control" id="signedData"></textarea>
                            <asp:HiddenField ID="hdnUserData" runat="server" />
                            <button class="form-control btn-dark" onclick="copyFunction('#signedData');">Copy Signed Data</button>
                        </div>
                        <div class="form-group" id="sdPdfContainer" style="display: none;">
                            <label for="signedData">Signed Data</label>
                            <asp:HiddenField ID="hdnsignedData" runat="server" />
                        </div>
                        <div id="divLoading">
                        </div>
                    </div>

                </div>
            </div>
        </div>
        <!-- E-Sign Popup End -->
        <!-- Esign Error start -->
        <div id="esignModal" class="modal fade modal-error" role="dialog">
            <div class="modal-dialog">

                <!-- Modal content-->
                <div class="modal-content inner-popup">
                    <div class="modal-header" id="errorHeader">
                        <h5 class="modal-title" id="errorTitle"><i class="fas fa-exclamation-triangle"></i>Error</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close" id="closeError" onclick='return getSetFocus();setGetFocus();'>
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-sm-1">
                            </div>
                            <div class="col-sm-10">
                                <span id="errorMessage"></span>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
        <!-- Esign Error start -->
       <asp:HiddenField ID="hfuserid" runat="server" />
        <asp:HiddenField ID="hdntokentype" runat="server" />
    <%-- <asp:UpdatePanel runat="server" ID="upfamily">
        <ContentTemplate>--%>
            <section class="contact-box">
                <div class="container">
                    <div class="card-style1" style="padding: 0px !important;">
                        <div class="row mb-1  m-0">
                            <div class="float-end">
                                <asp:Label ID="lblex" runat="server"></asp:Label>
                                <asp:LinkButton ID="lnkbtnHistory" runat="server" CssClass="btn btn-info" OnClick="pdfremarksLink_Click" Text="Remarks History"></asp:LinkButton>
                                 <asp:Button ID="btnedit" runat="server" Text="Edit PDF Head Details" CssClass="btn btn-info" OnClick="btnedit_Click"/>
                                  <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info" OnClick="btnback_Click" />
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
                                                <asp:TemplateField HeaderText="PDF Head Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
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
                                                            CommandArgument='<%# Eval("RowID") %>' CommandName="viewpaf"></asp:LinkButton>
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
                                                    <asp:Button runat="server" ID="btnrejectPaf" Text="Push Back" OnClick="btnrejectPaf_Click" CssClass="btn btn-danger pull-Center"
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
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable" AutoPostBack="true"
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
                                                        <asp:HiddenField ID="hdnrro_status" Value='<%# Eval("RRO_Status") %>' runat="server" />
                                                        <asp:HiddenField ID="hdnRelationtoPDFHead" Value='<%# Eval("RelationtoPDFHead") %>' runat="server" />

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HHS ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhhsid" runat="server" Text='<%# Eval("HHSID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName" runat="server" Text='<%# Eval("NAME") %>' />
                                                       <asp:HiddenField ID="hdnPDFHead" Value='<%# Eval("PDF_HeadFlag") %>' runat="server" />
                                                        <asp:Label ID="lblPDFHead" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               <%-- <asp:TemplateField HeaderText="Family Member Names" HeaderStyle-Width="220px"  ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                            <asp:Label ID="lblfamilymemberName" runat="server" Text='<%# Eval("MemberNames") %>' />

                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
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
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Age as on PNDate" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblagePNDate" runat="server" Text='<%# Eval("As On PNDate") %>' />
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

                                               
                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center"  HeaderStyle-Width="300px" >
                                                    <ItemTemplate>
                                                       
                                                        <asp:LinkButton runat="server" ID="lblaction" Visible="false" CssClass="btn btn-warning" Text="Delete"
                                                            CommandArgument='<%# Eval("PDFID") %>' CommandName="rid" OnClick="lblaction_Click"></asp:LinkButton>
                                                        &nbsp;<br /> <br /> 
                                                          <asp:LinkButton runat="server" ID="lnkview" CssClass="btn btn-success" Text="View"
                                                              CommandArgument='<%# Eval("RowID") %>' CommandName="view"></asp:LinkButton>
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
                                       <%-- <div class="row">
                                            <div class="col-md-6">
                                                <asp:Label runat="server"  Text="PDF REMARKS  :" Font-Bold="true"></asp:Label>
                                              
                                                <asp:LinkButton ID="pdfremarksLink" runat="server" CssClass="btn btn-info" OnClick="pdfremarksLink_Click"></asp:LinkButton>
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
                                        <div class="row"  runat="server" id="divRROApproval" visible="false">
                                            <div class="col-sm-8">
                                                 <asp:Label runat="server"  Text="RRO Status  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblRROStatus"  Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server"  Text=" RRO Remarks  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblRRORemarks" Text="Remarks"  Font-Bold="true"></asp:Label>
                                                <br />
                                                <asp:Label runat="server"  Text="RRO Addressed Date  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblRROAddressedDate" Text=""  Font-Bold="true"></asp:Label>
                                               

                                            </div>
                                            <div class="col-sm-3" runat="server" id="div6">
                                                
                                            </div>
                                            <div class="col-sm-1" runat="server" id="div11">
                                                
                                            </div>
                                        </div>
                                        <br />
                                         <div class="row"  runat="server" id="afterapproval" visible="false">
                                            <div class="col-sm-8">
                                                 <asp:Label runat="server"  Text="Tahsildar Status  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblststus"  Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server"  Text=" Tahsildar Remarks  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lblremarks1" Text="Remarks"  Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server"  Text="Tahsildar Addressed Date  :" Font-Bold="true"></asp:Label>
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




                                        <br />
                                        <div class="row">
                                            <div class="col-sm-8" >
                                                 <asp:Label runat="server"  Text="Panchayat Sec Remarks  :" Font-Bold="true"></asp:Label>
                                                <asp:Label runat="server" ID="lbl_PYSStatus"  Font-Bold="true"></asp:Label>
                                            </div>
                                            <div class="col-sm-6">
                                                <asp:Label runat="server" ID="lblremarks" Text="Remarks" Font-Bold="true"></asp:Label>
                                                &nbsp;&nbsp;&nbsp;
                                                <asp:Label runat="server" ID="lbldatetime"  Font-Bold="true"></asp:Label>
                                                <br />
                                                <asp:TextBox runat="server" ID="txtremarks" CssClass="form-control" AutoComplete="off"></asp:TextBox>

                                            </div>
                                             <%--<div class="col-sm-3" runat="server" id="divapprove_frwd" visible="false">--%>
                                            <div class="col-sm-2" runat="server" id="divapprove_frwd"  >
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnapprove" Text="Approve and Forward to R&R Officer" OnClientClick="return ApprovePDFPAF();"    OnClick="btnapprove_Click" CssClass="btn btn-success pull-Center"
                                                        Font-Bold="true" />
                                                     <asp:Button runat="server" ID="btnapprovemain" Text="Approve and Forward to R&R Officer" style="display:none"   OnClick="btnapprovemain_Click" CssClass="btn btn-success pull-Center"
                                                        Font-Bold="true" />
                                                </div>
                                            </div>
                                            <%--<div class="col-sm-1" runat="server" id="divreject" visible="false">--%>
                                            <div class="col-sm-2" runat="server" id="divreject" style="margin-left:30px !important;" >
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnreject" Text="Reject" OnClientClick="return RejectPDF();"  OnClick="btnreject_Click" CssClass="btn btn-danger pull-Center" 
                                                        Font-Bold="true" />
                                                     <asp:Button runat="server" ID="btnrejectmain" Text="Reject" OnClick="btnrejectmain_Click" style="display:none" CssClass="btn btn-danger pull-Center" 
                                                        Font-Bold="true" />
                                                </div>
                                                
                                            </div>
                                            <div class="col-sm-1" runat="server" id="divhold"  >
                                                <div style="text-align: right;">
                                                    <br />
                                                    <asp:Button runat="server" ID="btnhold" Text="InEligible" CssClass="btn btn-warning pull-Center" 
                                                        Font-Bold="true" OnClientClick="return InEligiblePDF();" OnClick="btnhold_Click" />
                                                       <asp:Button runat="server" ID="btnineligiblemain" Text="InEligible" CssClass="btn btn-warning pull-Center" style="display:none;" 
                                                        Font-Bold="true"  onclick="btnineligiblemain_Click" />
                                        </div>
                                                </div>
                                       
                                        
                                        
                                        <%--<asp:Button runat="server" ID="btnlanddetailsadd" Text="Add"   CssClass="btn btn-success pull-Center" OnClientClick="return ApprovePDFPAF(event);"
                                                Font-Bold="true" />--%>
                                    </div>
                                </div>
                            </div>
                        </div>
                        </div>
                                           
                    </div>
                </div>
                 
            </section>
     <!-- MOdal Pop Starts -->
            <div class="modal fade" id="pdfwisemodal"  tabindex="-1" >
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5>PDF Wise Officer Remarks </h5>
                            <button type="button" class="close btn btn-danger" data-dismiss="modal" aria-label="Close" id="popup4">
                                <span aria-hidden="true">X</span>
                            </button>
                        </div>
                        <div class="modal-body" >

                            <asp:GridView runat="server" ID="grdpdfwiseofficerremarks" HeaderStyle-BackColor="#074A86"
                               HeaderStyle-ForeColor="White"
                                ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered " >
                                <Columns>
                                    <asp:TemplateField HeaderText="PDF ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("PDFID") %>' ID="lblpdfid"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="OFFICER ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("OfficerID") %>' ID="lblofficerid"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                 
                                    <asp:TemplateField HeaderText="OFFICER STATUS">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("OfficerStatus") %>' ID="lblofficerstatus"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="OFFICER REMARKS">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("OfficerRemarks") %>' ID="lblofficerremarks"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="CREATED BY">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("CreatedBy") %>' ID="lblcreatedby"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="CREATED DATE">
                                        <ItemTemplate>
                                            <asp:Label runat="server" Text='<%#Eval("CreatedDate") %>' ID="lblcreateddate"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>

                    </div>
                </div>
                
            </div>
            <!-- Modal Pop Ends -->
            <%--<script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
            <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>--%>

    <script src="../../assets/js/jquery.3.6.0.min.js"></script>
     <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
      <script src="../CustomJS/AjaxFunctions.js"></script>
    <script src="customJS/Ajaxfunctions.js"></script>
     <script src="customJS/MroEsign.js"></script>
    <script src="customJS/MRO_Viewfamily_V3.js"></script>
      <%--  </ContentTemplate>

    </asp:UpdatePanel>--%>

     <script type="text/javascript">
         //  btnapprovePaf btnrejectPaf btnreject
       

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
