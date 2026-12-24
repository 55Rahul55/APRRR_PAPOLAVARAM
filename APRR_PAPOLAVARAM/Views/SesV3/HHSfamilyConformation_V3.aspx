<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HHSfamilyConformation_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.HHSfamilyConformation_V3" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .modal {
            --bs-modal-width: 1000px !important;
        }
     
        .fade:not(.show){
            opacity:initial !important;
        }
         

        .fade{
            background-color:rgba(0,0,0,0.5) !important;
        }
    </style>
    <script type="text/javascript">
        <%-- function validatedata() {
             if (document.getElementById('<%= ddlpdforpaf.ClientID %>').value == "0") {
                 Message('Error', 'Please select Family Type', 'error');
                 document.getElementById('<%= ddlpdforpaf.ClientID %>').focus();
                 return false;
             }
         }--%>

    </script>

    <link href="../../assets/font-awesome/font-awesome.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    &nbsp;<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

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
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                    <asp:HiddenField ID="hdnKeyID" runat="server" />
                    <asp:HiddenField ID="hdnbtntype" runat="server" />
                    <asp:HiddenField ID="HiddenField2" runat="server" />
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
    <%-- <asp:UpdatePanel runat="server" ID="upfamily">
        <ContentTemplate>--%>

    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <div class="row mb-1">
                    <div class="col-sm-8">
                        <h5 class="formmainheading" style="text-align: center">
                            <%--Family Details <br /> --%>
                            Family Head Name :-
                            <asp:Label ID="lblFamilyheadname" Style="color: sandybrown;" runat="server"></asp:Label>
                            Family HHS ID:-
                            <asp:Label ID="lblhhsid" Style="color: sandybrown;" runat="server"></asp:Label>
                            <br />
                            PN Date:-
                            <asp:Label ID="lblPnDate" Style="color: sandybrown;" runat="server"></asp:Label>
                            <br />
                            <asp:HiddenField ID="hhId" runat="server" />
                            <asp:HiddenField ID="hhpname" runat="server" />
                            <asp:HiddenField ID="hhpid" runat="server" />
                            <asp:HiddenField ID="hfuserid" runat="server" />
                            <asp:HiddenField ID="hdntokentype" runat="server" />
                            <asp:HiddenField ID="hdnrowcount" runat="server" />
                            <asp:HiddenField ID="hdnrowid" runat="server" />
                        </h5>
                    </div>
                    <div class="col-sm-3">
                        <label style="color: red">The Data which was presented in the Red colour is not attended or rejected By PS</label>
                    </div>
                    <div class="col-sm-1">
                        <asp:Label ID="lblex" runat="server"></asp:Label>
                        <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" OnClick="btnback_Click" Style="padding: 5px; width: 98%;" />
                    </div>
                </div>


                <div class="row">

                    <div class="container-fluid" id="divgrid" runat="server">
                        <div class="row" style="margin: 0px;">
                            <h5 class="formmainheading mb-1" style="text-align: center">House Hold Details </h5>
                            <div class="row">
                                <div class="col-md-3">
                                    <asp:LinkButton ID="remarkshistoryLink" CssClass="btn btn-info" runat="server"  Text="REMARKS HISTORY" Style="padding: 5px; width: 98%; margin-bottom: 10px;" OnClick="remarkshistoryLink_Click"></asp:LinkButton>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btneditremarks" runat="server" Text="Edit Remarks" CssClass="btn btn-info pull-right" Style="padding: 5px; width: 98%; margin-bottom: 10px;" OnClick="btneditremarks_Click" />
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btncattlentrees" runat="server" Text="Edit Cattle" CssClass="btn btn-info pull-right" Style="padding: 5px; width: 98%; margin-bottom: 10px;" OnClick="btncattlentrees_Click" />
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnfamilyedit" runat="server" Text="Edit Family Relations Details" CssClass="btn btn-info pull-right" Style="padding: 5px; width: 98%; margin-bottom: 10px;" OnClick="btnfamilyedit_Click" />

                                </div>

                                

                            </div>
                            <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">

                                <asp:GridView ID="grddisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false" class="table table-bordered  tbldatatable" AutoPostBack="true"
                                    HorizontalAlign="Center" OnPreRender="grddisplay_PreRender" OnRowCommand="grddisplay_RowCommand"
                                    OnRowDataBound="grddisplay_RowDataBound1" >
                                    <%----%>
                                    <Columns>
                                        <%-- ROWID	HOSEHOLD_ID	Name	DATE_OF_BIRTH	GENDER	RELATION	AADHAR Is_PetitionRecord--%>

                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Row ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrowID" runat="server" Text='<%# Eval("ROWID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="IS_PS_Confirm" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstatusflag" runat="server" Text='<%# Eval("PS_CONFIRMEDSTATUS") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Village Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblvlgname" runat="server" Text='<%# Eval("HABITATION_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblname" runat="server" Text='<%# Eval("Name") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Date Of Birth " HeaderStyle-Width="270px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldob" runat="server" Text='<%# Eval("DATE_OF_BIRTH") %>' />
                                                <%--(
                                                    <asp:Label ID="lblage" runat="server" Text='<%# Eval("Age") %>'  (Age)/>
                                                )--%>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Age as on Today" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblage" runat="server" Text='<%# Eval("Age") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Age as on PN Date" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbllblageasonpndate" runat="server" Text='<%# Eval("Ageasonpndate") %>' />
                                                <br />
                                                <asp:HiddenField ID="hndIsMajorMinor" runat="server" Value='<%# Eval("IsMajorMinor") %>' />
                                                <asp:Label runat="server" ID="lblIsMajorMinor"></asp:Label>
                                                <%-- <asp:Button runat="server" ID="btnIsMajorMinor" type="button" class="btn btn-danger btn-xs">
                                                    <asp:Label runat="server" ID="lblIsMajorMinor"></asp:Label>
                                                </asp:Button>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%--   <asp:TemplateField HeaderText="Gender" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblgender" runat="server" Text='<%# Eval("GENDER") %>' />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                </asp:TemplateField>--%>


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



                                        <asp:TemplateField HeaderText="Residing in Same Location Since[Yrs]" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblresidence" runat="server" Text='<%# Eval("Residingsince") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PS Confirmation" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpsconfirm" runat="server" Text='<%# Eval("PS_Flag") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%-- <asp:TemplateField HeaderText="Action" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lbtnedit" Text=" Edit" ></asp:LinkButton>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:TemplateField>--%>

                                        <%-- <asp:TemplateField HeaderText="Select family members to group" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chselect" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>



                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px"   >
                                            <ItemTemplate>
                                                <div class="d-flex align-items-center gap-3">
                                                <asp:LinkButton runat="server" ID="lblaction" CssClass="btn btn-warning" Text="Edit"
                                                    CommandArgument='<%# Eval("ROWID") %>' CommandName="rid"></asp:LinkButton>
                                                <asp:HiddenField ID="hdnPetitionRecord" runat="server" Value='<%# Eval("Is_PetitionRecord") %>' />
                                                <asp:HiddenField ID="hdnGsRecord" runat="server" Value='<%# Eval("Is_GS_Record") %>' />

                                                <asp:LinkButton runat="server" ID="lnkbtnUpdate" CssClass="btn btn-warning" Text="Update"
                                                    CommandArgument='<%# Eval("ROWID") %>' CommandName="Update"></asp:LinkButton>
                                                </div>
                                            </ItemTemplate>                                            
                                        </asp:TemplateField>
                                        
                                    </Columns>
                                </asp:GridView>


                            </div>

                        </div>
                        
                        <div class="row" runat="server" id="divpdfpaf" style="display: none;">
                            <div class="col-sm-6">
                                <div class="backs">
                                    <h5 class="formmainheading" style="text-align: center">
                                        <label style="display: none;">Is this a Project Affected Family / Project Displaced Family </label>
                                    </h5>

                                </div>
                            </div>
                            <div class="col-sm-4">

                                <asp:DropDownList ID="ddlpdforpaf" AutoPostBack="true" OnSelectedIndexChanged="ddlpdforpaf_SelectedIndexChanged" runat="server" CssClass="form-control"
                                    Style="font-size: 18px" Visible="false">

                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="PAF">Project Affected Family</asp:ListItem>
                                    <asp:ListItem Value="PDF">Project Displaced Family</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <%-- <label style="color: red">The Data which was presented in the Red colour is not Approved By PS</label>--%>
                            </div>

                        </div>
                         
                        <div style="text-align: right">
                        </div> 
                        <div class="row">
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                                <div>
                                </div>
                            </div>

                            <%--  <div class="col-sm-3 pull-right" id="divmakefamily" runat="server">
                                        <div style="text-align: right;">
                                            <asp:Button runat="server" Visible="false" ID="btngroup" Text="Make a Family" CssClass="btn btn-success pull-Center"
                                                Font-Bold="true" OnClick="btngroup_Click" />
                                        </div>
                                    </div>--%>
                        </div>
                        <br />
                        <div class="container-fluid" id="divsecondgrid" visible="true" runat="server">
                            <div class="row" style="margin: 0px;">
                                <h5 class="formmainheading" style="text-align: center">Grouped Family Details </h5>

                                <%-- <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">--%>
                                <asp:GridView ID="secondgrid" ShowHeaderWhenEmpty="true" runat="server" Width="100%"
                                    AutoPostBack="true" AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                    OnRowDataBound="secondgrid_RowDataBound" Visible="false"
                                    HorizontalAlign="Center" OnPreRender="secondgrid_PreRender">
                                    <%--- OnRowDataBound="secondgrid_RowDataBound"--%>
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            </ItemTemplate>
                                            <%--   PDFID	HHSID	SubFamilyheadRowID	nooffamilymembers--%>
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
                                                <asp:Label ID="lblsubfamilypdf" runat="server" Text='<%# Eval("SubFamilyheadRowID") %>' />

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                        </asp:TemplateField>

                                        <%-- <asp:TemplateField HeaderText="No of Family Members" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblnooffamily" runat="server" Text='<%# Eval("nooffamilymembers") %>' />
                                                   
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                    </asp:TemplateField>--%>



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

                                        <asp:TemplateField HeaderText="Head Of The Family" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" ID="ddlheadofthefamily"
                                                    CssClass="form-control" AutoPostBack="true"
                                                    OnSelectedIndexChanged="SelectedIndexChanged">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete"
                                                    OnClick="btndelete_Click1" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Provision For Housing" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" ID="ddloption"
                                                    CssClass="form-control">
                                                    <%-- OnSelectedIndexChanged="ddloption_SelectedIndexChanged"--%>
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Annuity" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:DropDownList runat="server" CssClass="form-control" ID="ddlannuityoption">
                                                    <%--<asp:ListItem Value="0">--Select--</asp:ListItem>--%>
                                                </asp:DropDownList>
                                                <asp:HiddenField runat="server" ID="hdnIsGovEmployee" Value="N" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                                <%-- </div>--%>
                            </div>
                        </div>
                        <br /> 
                        <div>
                            <%--<div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">--%>
                            <asp:GridView ID="thirdgrid" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                AutoPostBack="true" AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                OnRowDataBound="thirdgrid_RowDataBound"
                                HorizontalAlign="Center" OnPreRender="thirdgrid_PreRender">

                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpafRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PAF ID" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpafID" runat="server" Text='<%# Eval("PDFID") %>' />


                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="House Id" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>

                                            <asp:Label ID="lblpafhouseid" runat="server" Text='<%# Eval("HHSID") %>' />

                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sub Family Head Row Id" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpafsubfamily" runat="server" Text='<%# Eval("SubFamilyheadRowID") %>' />

                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Name & No.of Family Members" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblpafmembernames" runat="server" Text='<%# Eval("MembersNames") %>' />
                                            <br />
                                            <i class="fa-solid fa-users"></i>
                                            No. of Members (
                                                    <asp:Label ID="lblpaffmember" runat="server" Text='<%# Eval("Nooffamilymembers") %>' />)
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left" Visible="false">
                                        <ItemTemplate>
                                            <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete"
                                                OnClick="btndelete_Click1" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Annuity" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:DropDownList runat="server" CssClass="form-control" ID="ddlannuityoption">
                                                <%--<asp:ListItem Value="0">--Select--</asp:ListItem>--%>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                            <%--  </div>--%>
                        </div>

                        <%--  fileupload--%>
                        <div class="row" runat="server" id="divbeforeApproval">

                            <div class="row">
                                <div class="col-md-2">
                                    <asp:Label ID="lblfileupload" runat="server" Style="font-weight: bold"> Supporting Document </asp:Label>
                                </div>
                                <div class="col-md-4">
                                    <asp:FileUpload ID="fileremark" Enabled="true" CssClass="form-control" runat="server" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2">
                                    <asp:Label ID="lblremarks" Enabled="true" runat="server" Style="font-weight: bold"> Remarks <span style="color: red">*</span> &nbsp;  </asp:Label>
                                </div>
                                <div class="col-md-4">
                                    <asp:TextBox ID="txtremarks" runat="server" TextMode="MultiLine" Height="60%" CssClass="form-control" MaxLength="5000" oninput="updatecharcount()"></asp:TextBox>
                                    <asp:Label ID="lblcount" runat="server"></asp:Label>
                                </div>
                            </div>

                        </div>

                          <div class="row"  runat="server" id="divafterapproval" visible="false">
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

                    </div>



                </div>
                <div id="divsave_and_frwd" runat="server">
                <div style="text-align: center">
                    <asp:Button runat="server" ID="btnsave" Text="Save & Forward to MRO" CssClass="btn btn-success pull-center" Font-Bold="true" OnClick="btnsave1_Click"
                        OnClientClick="return validateAncillary(event);" />
                    <%--OnClientClick="return validatedata();"--%>
                </div>
            </div>
            </div>

            
        </div>
    </section>

     <!-- MOdal Pop Starts -->
            <div class="modal fade" id="remarks"  tabindex="-1" >
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5> Remarks History </h5>
                            <button type="button" class="close btn btn-danger" data-dismiss="modal" aria-label="Close" id="popup4">
                                <span aria-hidden="true">X</span>
                            </button>
                        </div>
                        <div class="modal-body" >

                            <asp:GridView runat="server" ID="grdremarks" HeaderStyle-BackColor="#074A86"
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

    <%-- </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnsave" />
            <asp:AsyncPostBackTrigger ControlID="btnsave" />
        </Triggers>
    </asp:UpdatePanel>--%>

    <script type="text/javascript">
        function validateAncillary(e) {
             // commented the code due to using of only PDF , validation not firing -- Uday
           <%-- if (document.getElementById('<%= ddlpdforpaf.ClientID %>').value == "0") {
                Message('Error', 'Please select Family Type', 'error');
                document.getElementById('<%= ddlpdforpaf.ClientID %>').focus();
                return false;
            }
            debugger;
            if (document.getElementById('<%= ddlpdforpaf.ClientID %>').value == "PDF") {
                var flag = true;
                var dropdowns = new Array(); //Create array to hold all the dropdown lists.
                var gridview = document.getElementById('<%=secondgrid.ClientID %>'); //GridView1 is the id of ur gridview.
                dropdowns = gridview.getElementsByTagName('select'); //Get all dropdown lists contained in GridView1.
                for (var i = 0; i < dropdowns.length; i++) {

                    if (i === 0) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Provision For Housing Option ', 'error');
                            return false;

                        }

                    }
                    if (i === 1) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (i === 2) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Provision For Housing Option ', 'error');
                            return false;

                        }

                    }
                    if (i === 3) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (i === 4) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Provision For Housing Option ', 'error');
                            return false;

                        }

                    }
                    if (i === 5) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', ' Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (i === 6) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Provision For Housing Option', 'error');
                            return false;

                        }

                    } if (i === 7) {
                        if (dropdowns.item(i).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }


                }
            }
            debugger;
            if (document.getElementById('<%= ddlpdforpaf.ClientID %>').value == "PAF") {
                var flag = true;
                var dropdowns1 = new Array();
                var gridview1 = document.getElementById('<%=thirdgrid.ClientID %>'); //GridView1 is the id of ur gridview.
                dropdowns1 = gridview1.getElementsByTagName('select'); //Get all dropdown lists contained in GridView1.
                for (var k = 0; k < dropdowns1.length; k++) {

                    if (k === 0) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option  ', 'error');
                            return false;

                        }

                    }
                    if (k === 1) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (k === 2) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option  ', 'error');
                            return false;

                        }

                    }
                    if (k === 3) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (k === 4) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option  ', 'error');
                            return false;

                        }

                    }
                    if (k === 5) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', ' Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (k === 6) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }
                    if (k === 7) {
                        if (dropdowns1.item(k).value == '0') {
                            Message('Error', 'Please Select Annuity Option ', 'error');
                            return false;

                        }

                    }


                }
            }--%>

            var flag = true;
            var dropdowns = new Array(); //Create array to hold all the dropdown lists.
            var gridview = document.getElementById('<%=secondgrid.ClientID %>'); //GridView1 is the id of ur gridview.
            dropdowns = gridview.getElementsByTagName('select'); //Get all dropdown lists contained in GridView1.
            var isGovJobHolder = new Array();
            isGovJobHolder = gridview.getElementsByTagName('input');
            debugger;
            for (var i = 0; i < dropdowns.length; i++) {

                if (i === 0) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Head of the Family ', 'error');
                        return false;

                    }

                }

                if (i === 1) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Provision For Housing Option ', 'error');
                        return false;

                    }

                }
                if (i === 2) {
                    console.log('Is Head Gov Employee:- ' + isGovJobHolder[i - 2].value);
                    if (isGovJobHolder[i - 2].value == 'N' && dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Annuity Option ', 'error');
                        return false;

                    }

                }
                if (i === 3) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Head of the Family  ', 'error');
                        return false;

                    }

                }
                if (i === 4) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Provision For Housing Option ', 'error');
                        return false;

                    }

                }
                if (i === 5) {
                    console.log('Is Head Gov Employee:- ' + isGovJobHolder[i - 4].value);
                    if (isGovJobHolder[i - 4].value == 'N' && dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Annuity Option ', 'error');
                        return false;

                    }

                }
                if (i === 6) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', ' Please Select Head of the Family ', 'error');
                        return false;

                    }

                }
                if (i === 7) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Provision For Housing Option', 'error');
                        return false;

                    }

                } if (i === 8) {
                    console.log('Is Head Gov Employee:- ' + isGovJobHolder[i - 6].value);
                    if (isGovJobHolder[i - 6].value == 'N' && dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Annuity Option ', 'error');
                        return false;

                    }

                }
                if (i === 9) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', ' Please Select Head of the Family ', 'error');
                        return false;

                    }

                }
                if (i === 10) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Provision For Housing Option', 'error');
                        return false;

                    }

                } if (i === 11) {
                    if (isGovJobHolder[i - 8].value == 'N' && dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Annuity Option ', 'error');
                        return false;

                    }

                }
                if (i === 12) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', ' Please Select Head of the Family ', 'error');
                        return false;

                    }

                }
                if (i === 13) {
                    if (dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Provision For Housing Option', 'error');
                        return false;

                    }

                } if (i === 14) {
                    if (isGovJobHolder[i - 10].value == 'N' && dropdowns.item(i).value == '0') {
                        Message('Error', 'Please Select Annuity Option ', 'error');
                        return false;

                    }

                }


            }

            var remfileupload = document.getElementById('<%= fileremark.ClientID %>');
            if (remfileupload == "") {
                Message('Error', 'Please Upload Remarks File ', 'error');
                return false;
            }
            var fileexp = /^.*\.(pdf | PDF)$/;
            if (remfileupload != "") {
                if (!remfileupload.match(fileexp)) {
                    Message('Error', 'Please Upload File in PDF Format', 'error');
                    return false;
                }
            }
            var remfileupload = document.getElementById('<%= txtremarks.ClientID %>').value;
            if (remfileupload == "") {
                Message('Error', 'Please Enter the Remarks', 'error');
                return false;
            }
        }
        //function chechbox(chselect) {
        //    if (chselect.checked == false) {
        //        alert("Plz make group")
        //    }
        //    else {

        //    }
        //}

        callListCHProvider();

    </script>
    
        <script src="../../assets/js/jquery.3.6.0.min.js"></script>

      <script src="../CustomJS/AjaxFunctions.js"></script>
    <script src="customJS/Ajaxfunctions.js"></script>
     <script src="../../assets/js/jquery.3.6.0.min.js"></script>
     <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
      <script src="../CustomJS/AjaxFunctions.js"></script>
    <script src="customJS/Ajaxfunctions.js"></script>
    <script type="text/javascript">
        function updatecharcount() {
            var textbox = document.getElementById('<%=txtremarks.ClientID%>');
            var charcount = textbox.value.length;
            var remaining = 5000 - charcount;
            var label = document.getElementById('<%=lblcount.ClientID%>');
            label.innerText = remaining + " Characters Remaining";
        }
    </script>





</asp:Content>
