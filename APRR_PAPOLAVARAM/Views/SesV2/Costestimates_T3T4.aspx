<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Costestimates_T3T4.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.Costestimates_T3T4" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>--%>
    <style>
        .outerCon {
            overflow: hidden;
        }

            .outerCon iframe {
                width: inherit;
                height: inherit;
                overflow-x: hidden;
                overflow-y: scroll;
            }

                .outerCon iframe::-webkit-scrollbar {
                    display: none;
                }

        .icon {
            display: none;
        }
        /*.aspNetDisabled {
            background: #a4c1ed !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #a4c1ed !important;
        }*/

        /*#ContentPlaceHolder1_hlDocumentView {
            color: blue !important;
        }*/

        .aspNetDisabled {
            background: #829bb1 !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #829bb1 !important;
        }

        #ContentPlaceHolder1_txtremarks {
            height: 45px;
            box-shadow: 0px 0px 10px #918c8c;
        }

        #ContentPlaceHolder1_pnlform {
            width: 100% !important;
        }

        .registrationform {
            margin-top: 10px !important;
            padding: 20px;
        }

        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/
        tbody tr:nth-child(even) {
            background: #f1f1f1 !important;
        }

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }
    </style>
    <script type="text/javascript">
        function Gridvalidations() {

            var desc = $("#ContentPlaceHolder1_txtdesc1").val();
            if (desc == "" || desc == undefined || desc == null) {
                Message('Error', 'Please Select Date Of Birth', 'error');
                $("#ContentPlaceHolder1_txtdesc1").val("");
                $("#ContentPlaceHolder1_txtdesc1").focus();
                return false;
            }

        }
        function validateData(e) {
            <%--var ddlconsta = document.getElementById('<%= ddlcomponent.ClientID %>').value;
            if (ddlconsta == "" || ddlconsta == null) {
                Message('Error', 'Please Select R&R Component ', 'error');
                document.getElementById('<%= ddlcomponent.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var txtnameofthework = document.getElementById('<%= txtdescription.ClientID %>').value;
            if (txtnameofthework == "" || txtnameofthework == null) {
                Message('Error', 'Please Enter Description', 'error');
                document.getElementById('<%= txtdescription.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

             
            var txtnameofthework = document.getElementById('<%= txtarearequired.ClientID %>').value;
            if (txtnameofthework == "" || txtnameofthework == null) {
                Message('Error', 'Please Enter Area in Sq.M', 'error');
                document.getElementById('<%= txtarearequired.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var txtcost = document.getElementById('<%= txtcost.ClientID %>').value;
            if (txtcost == "" || txtcost == null) {
                Message('Error', 'Please Enter Cost (in Lakhs)', 'error');
                document.getElementById('<%= txtcost.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            --%>

           

          <%--  var txtremarks = document.getElementById('<%= txtremarks.ClientID %>').value;
            if (txtremarks == "" || txtremarks == null) {
                Message('Error', 'Please Enter Remarks', 'error');
                document.getElementById('<%= txtremarks.ClientID %>').focus();
                e.preventDefault();
                return false;
            }--%>
        }
        function val(e) {
            var txtname = document.getElementById('<%= txtcname.ClientID %>').value;
            if (txtname == "" || txtname == null) {
                Message('Error', 'Please Enter Colony Name ', 'error');
                document.getElementById('<%= txtcname.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddldistricts = document.getElementById('<%= ddldistricts.ClientID %>').value;
            if (ddldistricts == "" || ddldistricts == null) {
                Message('Error', 'Please Select District', 'error')
                document.getElementById('<%= ddldistricts.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlmandal = document.getElementById('<%= ddlmandal.ClientID %>').value;
            if (ddlmandal == "" || ddlmandal == null) {
                Message('Error', 'Please Select Mandal', 'error')
                document.getElementById('<%= ddlmandal.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var ddlhabitation = document.getElementById('<%= ddlhabitation.ClientID %>').value;
            if (ddlhabitation == "" || ddlhabitation == null) {
                Message('Error', 'Please Select Village', 'error')
                document.getElementById('<%= ddldistricts.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtextent = document.getElementById('<%= txtextent.ClientID %>').value;
            if (txtextent == "" || txtextent == null) {
                Message('Error', 'Please Enter Colony Extent In Acres  ', 'error');
                document.getElementById('<%= txtextent.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtlatitude = document.getElementById('<%= txtlatitude.ClientID %>').value;
            if (txtlatitude == "" || txtlatitude == null) {
                Message('Error', 'Please Enter Latitude', 'error');
                document.getElementById('<%= txtlatitude.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtlongitude = document.getElementById('<%= txtlongitude.ClientID %>').value;
            if (txtlongitude == "" || txtlongitude == null) {
                Message('Error', 'Please Enter Longitude', 'error');
                document.getElementById('<%= txtlongitude.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtnoofplots = document.getElementById('<%= txtnoofplots.ClientID %>').value;
            if (txtnoofplots == "" || txtnoofplots == null) {
                Message('Error', 'Please Enter No. of Housing Plots Proposed in the Colony', 'error');
                document.getElementById('<%= txtnoofplots.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtexecagency = document.getElementById('<%= txtexecagency.ClientID %>').value;
            if (txtexecagency == "" || txtexecagency == null) {
                Message('Error', 'Please Enter Name of the Executing Agency', 'error');
                document.getElementById('<%= txtexecagency.ClientID %>').focus();
                e.preventDefault();
                return false;
            }


            var txtebeneficiary = document.getElementById('<%= txtebeneficiary.ClientID %>').value;
            if (txtebeneficiary == "" || txtebeneficiary == null) {
                Message('Error', 'Please Enter Approx. No of Benef. Accommodating in the Colony', 'error');
                document.getElementById('<%= txtebeneficiary.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
        }


    </script>
    <script type="text/javascript">
        function validateData1(e) {
            var txtname = document.getElementById('<%= txtcname.ClientID %>').value;
            if (txtname == "" || txtname == null) {
                Message('Error', 'Please Enter Colony Name', 'error');
                document.getElementById('<%= txtcname.ClientID %>').focus();
                e.preventDefault();
                return false;
            }


            var txtebeneficiary = document.getElementById('<%= txtebeneficiary.ClientID %>').value;
            if (txtebeneficiary == "" || txtebeneficiary == null) {
                Message('Error', 'Please Enter No.of Estimated Beneficiary In That Colony', 'error');
                document.getElementById('<%= txtebeneficiary.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

        }
    </script>
    <script type="text/javascript">
        //allow only alphabets
        function validateAlphabets() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Za-z ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }
        }
        //allow only numbers
        function onlyNum() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[0-9 ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <%-- <asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>--%>


                <div class="row">
                    <h5 class="formmainheading" style="text-align: center; font-size: large">Colony Details</h5>

                    <div class="col-sm-3">
                        <%-- <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                </div>--%>
                    </div>
                </div>

                <asp:HiddenField ID="hdncolID" runat="server" />
                <div class="row">
                    <div class="col-sm-3">
                        <label>Name of the R & R Colony<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtcname" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>

                    <div class="col-sm-3">
                        <label>District <span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddldistricts" AutoPostBack="true" OnSelectedIndexChanged="ddldistricts_SelectedIndexChanged" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <label>Mandal<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlmandal" AutoPostBack="true" OnSelectedIndexChanged="ddlmandal_SelectedIndexChanged" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-sm-3">
                        <label>Habitation/Village<span style="color: red">*</span>:</label>
                        <asp:DropDownList ID="ddlhabitation" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="row">
                    <div class="col-sm-3">
                        <label>Colony Extent [Acers]<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtextent" runat="server" CssClass="form-control decimal clsAll" MaxLength="6" AutoComplete="off"></asp:TextBox>
                    </div>

                    <div class="col-sm-3">
                        <label>Latitude<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtlatitude" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label>Longitude<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtlongitude" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label>No. of Housing Plots Proposed in the Colony<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtnoofplots" runat="server" CssClass="form-control" onkeypress="onlyNum()" AutoComplete="off"></asp:TextBox>

                    </div>
                </div>

                <div class="row">
                    <div class="col-sm-3">
                        <label>Name of the Executing Agency<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtexecagency" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-4">
                        <label>Approx. No of Benef. Accommodating in the Colony<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtebeneficiary" runat="server" CssClass="form-control decimal clsAll" onkeypress="onlyNum()" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-2">
                    </div>
                    <div class="col-sm-3">
                        <br />
                        <asp:Button ID="btncreate" runat="server" Text="Create Colony" CssClass="btn btn-success"
                            OnClientClick="return val(event)" OnClick="btncreate_Click" />
                    </div>
                </div>



                <br />
                <div class="row">
                    <asp:GridView ID="gvColonydetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered table-h over tbldatatable" OnRowCommand="gvColonydetails_RowCommand"
                        HorizontalAlign="Center" ShowFooter="true" OnPreRender="gvColonydetails_PreRender" OnRowDataBound="gvColonydetails_RowDataBound">
                        <Columns>
                            <%-- OnPreRender="gridtable_PreRender" OnRowDataBound="gridtable_RowDataBound"--%>

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <%--/@ColonyID nvarchar(50), @colonyName nvarchar(2000),  @estimatedbenefcount int--%>


                            <asp:TemplateField HeaderText="District" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistrict" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mandal" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalname" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Village" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillage" Text='<%# Eval("VillageName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Colony ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="ComId" Text='<%# Eval("ColonyID") %>' ItemStyle-Width="120"></asp:Label>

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
                            <asp:TemplateField HeaderText="Name of the Executing Agency" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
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
                                    <asp:Label runat="server" ID="totaestimatedarea" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                </FooterTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Button runat="server" ID="btnDelete" OnClick="btnDelete_Click"
                                        OnClientClick="return confirm('Are you sure you want to Delete this Record ?')"
                                        CssClass="btn btn-danger" Text="Delete" />

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Button runat="server" ID="btnadd" CssClass="btn btn-success" Text="Add Amenities" CommandArgument="<%#Container.DataItemIndex %>"
                                        CommandName="AddAmi" OnClick="btnaddAmenities_Click1" />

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
                <br />
                <br />

                <asp:Panel runat="server" ID="pcomponent">

                    <h5 class="formmainheading" style="text-align: center">
                        <%--Colony Id<br /> --%>
                          
                            Colony Id:-
                            <asp:Label ID="lblcid" Style="color: sandybrown;" runat="server"></asp:Label>
                        Colony Name:-
                            <asp:Label ID="lblname" Style="color: sandybrown;" runat="server"></asp:Label>

                    </h5>
                    <div>

                        <div runat="server">
                            <asp:GridView ID="GridComponents" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                AutoGenerateColumns="false" class="table table-bordered tbldatatable"
                                HorizontalAlign="Center">
                                <Columns>

                                    <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="2%">
                                        <ItemTemplate>
                                            <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                            <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="R & R Component ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblrrcompid" Text='<%# Eval("RRComponentID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="R & R Component Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblrrcomName" Text='<%# Eval("RRComponentName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   <%-- [Desc],Area,Cost,Remarks--%>
                                    <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtdesc1"  CssClass="form-control" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtarea1"  CssClass="form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtcost1"  CssClass="form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                        ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="20%">
                                        <ItemTemplate>
                                            <asp:TextBox runat="server" ID="txtremarks1"  CssClass="form-control" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                </Columns>

                                <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                <RowStyle ForeColor="#000066" />
                                <FooterStyle BackColor="#006699" ForeColor="White" />
                                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#00547E" />
                            </asp:GridView>
                        </div>
                        <br />

                        <div class="row" runat="server" id="div1">
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                                <asp:Button ID="btnsavecomponents" runat="server" Text=" Save " CssClass="btn btn-success" OnClick="btnsavecomponents_Click" OnClientClick="return valid();"   /> <%-- OnClientClick=" this.disabled=true;this.value='Saving..'"  UseSubmitBehavior="false"OnClientClick="return Gridvalidations();"--%>
                               <asp:Button ID="btnupdate" runat="server" Text=" Save " Visible="false" CssClass="btn btn-success" OnClick="btnupdate_Click"  OnClientClick="return valid();"   />
                                 </div>
                            <div class="col-sm-3">
                                <%-- OnClientClick=" this.disabled=true;this.value='Saving..'"  UseSubmitBehavior="false"OnClientClick="return Gridvalidations();"--%>
                            </div>
                        </div>
                        <br />
                           <div>
                               <asp:GridView ID="GridAminities" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                            HorizontalAlign="Center" ShowFooter="true" >
                            <Columns>
                                <%--   ComponentName	Desc	Area	Cost	Remarks--%>
                                <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="2%">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrownumber1" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                        <asp:Label ID="lbltotal1" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                               
                                <asp:TemplateField HeaderText="R & R Component Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="ComId1" Text='<%# Eval("ComponentName") %>'></asp:Label>
                                        <asp:HiddenField runat="server" ID="colonyId" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="Desc1" Text='<%# Eval("Desc") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblarea1" Text='<%# Eval("Area") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" ID="totalarea1" ItemStyle-Width="120" Font-Bold="true" ItemStyle-HorizontalAlign="right"></asp:Label>
                                    </FooterTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblcost1" Text='<%# Eval("Cost") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" ID="totalcost1" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblremarks1" Text='<%# Eval("Remarks") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                            <FooterStyle BackColor="#006699" ForeColor="White" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>
                        </div>

                    </div>

                    <%--        <div class="row">
                        <div class="col-sm-3">
                            <label> R&R Component <span style="color: red">*</span>:</label>
                            <asp:DropDownList ID="ddlcomponentRR" runat="server" CssClass="form-control personalSelectClass select2">
                               <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                 <asp:ListItem Value="99" Text="Others"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-3">
                            <label>Description <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtdescription" runat="server" CssClass="form-control" MaxLength="2000" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label>Area required in Sq.M <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtarearequired" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label>Cost (in Lakhs) <span style="color: red">*</span>:</label> 
                            <asp:TextBox ID="txtcost" runat="server"  CssClass="form-control decimal clsAll" MaxLength="200" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3" style="">
                            <label>Remarks :</label>
                            <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control" MaxLength="2000" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <br />
                            <asp:Button ID="btnadd" runat="server" Text="ADD" CssClass="btn btn-success"
                                OnClientClick="return validateData(event)" OnClick="btnadd_Click" />

                        </div>
                    </div>--%>
                </asp:Panel>

                <br />


                <div class="row" id="gridtabledata" runat="server">

                    <h5 class="formmainheading" style="text-align: center; font-size: large">Table 3: Land required for each Social & Civic Amenities</h5>
                    <p>(* Need to provide details of all the items provided in the Layout. The areas provided for each component should tally with the overall site area)</p>
                    <div runat="server" id="divcIdCname" visible="false">
                        <h5 class="formmainheading" style="text-align: center">
                            <%--Colony Id<br /> --%>
                          
                            Colony Id:-
                            <asp:Label ID="lblCID1" Style="color: sandybrown;" runat="server"></asp:Label>
                            Colony Name:-
                            <asp:Label ID="lblCName" Style="color: sandybrown;" runat="server"></asp:Label>

                        </h5>

                    </div>

                    <div class="col-md-12">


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
                                <%--<asp:TemplateField HeaderText="Colony ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" Visible="true">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="ColId" Text='<%# Eval("Colony_ID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                                <%-- //ColonyID ComponentID Desc Area    Cost Remarks--%>


                                <asp:TemplateField HeaderText="R & R Component Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="ComId" Text='<%# Eval("ComponentName") %>'></asp:Label>
                                        <asp:HiddenField runat="server" ID="colonyId" />
                                        <%-- <asp:HiddenField runat="server" Value='<%# Eval("ComponentID") %>' ID="hdncomponentid" />--%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="30%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="Desc" Text='<%# Eval("Desc") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label runat="server" ID="totalarea" ItemStyle-Width="120" Font-Bold="true" ItemStyle-HorizontalAlign="right"></asp:Label>
                                    </FooterTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="10%">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblcost" Text='<%# Eval("Cost") %>'></asp:Label>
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

                                <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                    ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="8%">
                                    <ItemTemplate>
                                        <%--<asp:Button  runat="server" ID="btndelete" Text="Delete"/ OnClick="lnkdelete_Click">--%>
                                        <asp:LinkButton runat="server" ID="lnkdelete" CssClass="btn btn-danger" Text="Delete" OnClick="lnkdelete_Click1"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                            <RowStyle ForeColor="#000066" />
                            <FooterStyle BackColor="#006699" ForeColor="White" />
                            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                            <SortedAscendingHeaderStyle BackColor="#007DBB" />
                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                            <SortedDescendingHeaderStyle BackColor="#00547E" />
                        </asp:GridView>

                        <br />


                        <div class="row" runat="server" id="divsavebtn">
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                            </div>
                            <div class="col-sm-3">
                                <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-success"    /><%--OnClick="btnsave_Click" --%>
                            </div>

                        </div>
                     
                    </div>
                </div>


                <%--  </ContentTemplate>

                    <Triggers>
                        
                    </Triggers>
                </asp:UpdatePanel>--%>
            </div>
        </div>
    </section>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
    <%-- <script src="../dashboard/assets/libs/jquery/jquery.min.js"></script>

    <script src="../Plugins/bootstrap/bootstrap.min.js"></script>--%>
    <script type="text/javascript">

        //only allow decimal values code
        $('.decimal').keypress(function (event) {
            var $this = $(this);
            if ((event.which != 46 || $this.val().indexOf('.') != -1) &&
               ((event.which < 48 || event.which > 57) &&
                (event.which != 0 && event.which != 8))) {
                event.preventDefault();
            }

            var text = $(this).val();
            if ((event.which == 46) && (text.indexOf('.') == -1)) {
                setTimeout(function () {
                    if ($this.val().substring($this.val().indexOf('.')).length > 3) {
                        $this.val($this.val().substring(0, $this.val().indexOf('.') + 3));
                    }
                }, 1);
            }

            if ((text.indexOf('.') != -1) &&
               (text.substring(text.indexOf('.')).length > 2) &&
               (event.which != 0 && event.which != 8) &&
               ($(this)[0].selectionStart >= text.length - 2)) {
                event.preventDefault();
            }
        });
    </script>

      <script>
          function valid() {
              debugger;
              var count = 0;
              var objgridview = document.getElementById('<%= GridComponents.ClientID %>');
              for (var i = 0; i < objgridview.getElementsByTagName("input").length; i++)
              {
                /*Get the input control type*/
                  var Text = objgridview.getElementsByTagName("input")[i];

                /*Check weather text box contain null or empty*/
                if (Text.value != null && Text.value != "")
                {
                    count = count + 1;
                }
              }
            /*Alert message if none of the text boxes are entered*/
              if (count == 0) {
                Message('Error', 'Please Enter atleast one record', 'error');
                return false;
            }
        }

    </script>

  
</asp:Content>

