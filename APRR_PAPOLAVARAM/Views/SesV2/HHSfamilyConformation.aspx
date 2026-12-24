<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="HHSfamilyConformation.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.HHSfamilyConformation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <asp:UpdatePanel runat="server" ID="upfamily">
        <ContentTemplate>

            <section class="contact-box">
                <div class="container-fluid">
                    <div class="card-style1">
                        <div class="row">
                            <div class="col-sm-8">
                                <h5 class="formmainheading" style="text-align: center">
                                    <%--Family Details <br /> --%>
                            Family Head Name :-
                            <asp:Label ID="lblFamilyheadname" Style="color: sandybrown;" runat="server"></asp:Label>
                                    Family HHS ID:-
                            <asp:Label ID="lblhhsid" Style="color: sandybrown;" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hhId" runat="server" />
                                    <asp:HiddenField ID="hhpname" runat="server" />
                                    <asp:HiddenField ID="hhpid" runat="server" />

                                    <asp:HiddenField ID="hdnrowcount" runat="server" />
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
                                    <h5 class="formmainheading" style="text-align: center">House Hold Details </h5>
                                    <div class="row">
                                        <div class="col-md-9">                                            
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Button ID="btnfamilyedit" runat="server" Text="Edit Family Relations Details" CssClass="btn btn-info pull-right" Style="padding: 5px; width: 98%; margin-bottom: 10px;" OnClick="btnfamilyedit_Click" />

                                        </div>

                                    </div>
                                    <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">

                                        <asp:GridView ID="grddisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable" AutoPostBack="true"
                                            HorizontalAlign="Center" OnPreRender="grddisplay_PreRender" OnRowCommand="grddisplay_RowCommand"
                                            OnRowDataBound="grddisplay_RowDataBound1">
                                            <%----%>
                                            <Columns>
                                                <%-- ROWID	HOSEHOLD_ID	Name	DATE_OF_BIRTH	GENDER	RELATION	AADHAR--%>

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
                                                        Yrs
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
                                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="lblaction" CssClass="btn btn-warning" Text="Edit"
                                                            CommandArgument='<%# Eval("ROWID") %>' CommandName="rid"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>


                                    </div>

                                </div>
                                <br />
                                <br />
                                <div class="row" runat="server" id="divpdfpaf">
                                    <div class="col-sm-6">
                                        <div class="backs">
                                            <h5 class="formmainheading" style="text-align: center">
                                                <label>Is this a Project Affected Family / Project Displaced Family <span style="color: red">*</span>:</label>
                                            </h5>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">

                                        <asp:DropDownList ID="ddlpdforpaf" AutoPostBack="true" OnSelectedIndexChanged="ddlpdforpaf_SelectedIndexChanged" runat="server" CssClass="form-control"
                                            Style="font-size: 18px">

                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="PAF">Project Affected Family</asp:ListItem>
                                            <asp:ListItem Value="PDF">Project Displaced Family</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <%-- <label style="color: red">The Data which was presented in the Red colour is not Approved By PS</label>--%>
                                    </div>

                                </div>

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

                                    <%--  <div class="col-sm-3 pull-right" id="divmakefamily" runat="server">
                                        <div style="text-align: right;">
                                            <asp:Button runat="server" Visible="false" ID="btngroup" Text="Make a Family" CssClass="btn btn-success pull-Center"
                                                Font-Bold="true" OnClick="btngroup_Click" />
                                        </div>
                                    </div>--%>
                                </div>

                                <div class="container-fluid" id="divsecondgrid" visible="true" runat="server">
                                    <div class="row" style="margin: 0px;">
                                        <h5 class="formmainheading" style="text-align: center">Grouped Family Details </h5>

                                        <%-- <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">--%>
                                        <asp:GridView ID="secondgrid" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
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

                                                <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete"
                                                            OnClick="btndelete_Click1" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Provision For Housing Option" HeaderStyle-Width="290px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:DropDownList runat="server" ID="ddloption"
                                                            CssClass="form-control">
                                                            <%-- OnSelectedIndexChanged="ddloption_SelectedIndexChanged"--%>
                                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                        </asp:DropDownList>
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
                                        <%-- </div>--%>
                                    </div>
                                </div>
                                <br />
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
                                    <%--  </div>--%>
                                </div>
                                <br />
                                <br />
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
            </section>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnsave" />
            <%-- <asp:AsyncPostBackTrigger ControlID="btnsave" />--%>
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">
        function validateAncillary(e) {
            if (document.getElementById('<%= ddlpdforpaf.ClientID %>').value == "0") {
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
            }

        }
        //function chechbox(chselect) {
        //    if (chselect.checked == false) {
        //        alert("Plz make group")
        //    }
        //    else {

        //    }
        //}

    </script>





</asp:Content>
