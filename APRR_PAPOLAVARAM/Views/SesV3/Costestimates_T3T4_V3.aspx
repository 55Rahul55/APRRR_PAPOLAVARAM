<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Costestimates_T3T4_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Costestimates_T3T4_V3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>--%>
    
    <style>
        .footright {
            text-align: right;
        }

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

        .form-control {
            margin-bottom: 0px !important;
        }

        .card-style1 {
            padding: 0px !important;
        }

        table.table.table-bordered {
            margin-bottom: 0px;
        }

        #ContentPlaceHolder1_GridRRComponents tbody tr td:last-child {
            text-align: center;
        }

        .rrtbl tr td:first-child {
            width: 17%;
        }

        #ContentPlaceHolder1_gvColonydetails tfoot tr td {
            text-align: right !important;
        }

            #ContentPlaceHolder1_gvColonydetails tfoot tr td:nth-child(2) {
                text-align: center !important;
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
            debugger;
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
            var fileLM = document.getElementById('<%= filelayoutmap.ClientID %>').value;
            if (fileLM == "" || fileLM == null) {
                Message('Error', 'Please upload LayoutMap', 'error');
                document.getElementById('<%= filelayoutmap.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var fileDPR = document.getElementById('<%= filedpr.ClientID %>').value;
            if (fileDPR == "" || fileDPR == null) {
                Message('Error', 'Please upload DPR', 'error');
                document.getElementById('<%= filedpr.ClientID %>').focus();
                e.preventDefault();
                return false;
            }


           <%-- var txtebeneficiary = document.getElementById('<%= txtebeneficiary.ClientID %>').value;
            if (txtebeneficiary == "" || txtebeneficiary == null) {
                Message('Error', 'Please Enter Approx. No of Benef. Accommodating in the Colony', 'error');
                document.getElementById('<%= txtebeneficiary.ClientID %>').focus();
                e.preventDefault();
                return false;
            }--%>


        }

        function Preventfirst(txt) {
            var txtbx = txt;
            var extent = document.getElementById('' + txtbx + '').value;
            if (extent.charAt(0) == '.') {
                document.getElementById('' + txtbx + '').value = null;
                return false;
            }
        }
        function AddCompVal(e) {
            var ddlrrcomp = document.getElementById('<%= ddlrrcomp.ClientID %>').value;
            if (ddlrrcomp == "00" || ddlrrcomp == null) {
                Message('Error', 'Please Select R & R Component Name', 'error')
                document.getElementById('<%= ddlrrcomp.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var txtdescription = document.getElementById('<%= txtdescription.ClientID %>').value;
            if (txtdescription == "" || txtdescription == null) {
                Message('Error', 'Please Enter Sub Component', 'error');
                document.getElementById('<%= txtdescription.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtarea = document.getElementById('<%= txtarea.ClientID %>').value;
            if (txtarea == "" || txtarea == null) {
                Message('Error', 'Please Enter Area(in sq mts) ', 'error');
                document.getElementById('<%= txtarea.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            var txtcost = document.getElementById('<%= txtcost.ClientID %>').value;
            if (txtcost == "" || txtcost == null) {
                Message('Error', 'Please Enter Cost(in Lakhs) ', 'error');
                document.getElementById('<%= txtcost.ClientID %>').focus();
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


          <%--  var txtebeneficiary = document.getElementById('<%= txtebeneficiary.ClientID %>').value;
            if (txtebeneficiary == "" || txtebeneficiary == null) {
                Message('Error', 'Please Enter No.of Estimated Beneficiary In That Colony', 'error');
                document.getElementById('<%= txtebeneficiary.ClientID %>').focus();
                e.preventDefault();
                return false;
            }--%>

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
        function onlyAlphanumeric() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /^[A-Za-z0-9 ]/; ///[a-zA-Z]/;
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
                <%--<asp:UpdatePanel ID="up1" runat="server">
                    <ContentTemplate>--%>


                <div class=" ">
                    <h5 class="formmainheading" style="width: 100%; text-align: center; font-size: large">Colony Details</h5>

                    <div class="col-sm-3">
                        <%-- <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                </div>--%>
                    </div>
                </div>

                <asp:HiddenField ID="hdncolID" runat="server" />
                <asp:HiddenField ID="hdnhabitationid" runat="server" />
                <div class="row px-1">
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

                <div class="row px-1">
                    <div class="col-sm-3">
                        <label>Colony Extent [Acers]<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtextent" runat="server" MaxLength="7" CssClass="form-control decimal clsAll" AutoComplete="off"
                            onkeyup="Preventfirst(this.id)"></asp:TextBox>
                    </div>

                    <div class="col-sm-3">
                        <label>Latitude<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtlatitude" runat="server" MaxLength="7" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label>Longitude<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtlongitude" runat="server" MaxLength="7" CssClass="form-control decimal clsAll" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label>No. of Housing Plots Proposed in the Colony<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtnoofplots" runat="server" MaxLength="7" CssClass="form-control" onkeypress="onlyNum()" AutoComplete="off"></asp:TextBox>

                    </div>
                </div>

                <div class="row px-1">
                    <div class="col-sm-3">
                        <label>Name of the Executing Agency<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtexecagency" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-3">
                        <label>Layout Map<span style="color:red">*</span>:</label>
                        <asp:FileUpload ID="filelayoutmap" runat="server"  class="form-control" />
                    </div>
                     <div class="col-sm-3">
                        <label>DPR<span style="color:red">*</span>:</label>
                         <asp:FileUpload ID="filedpr" runat="server"  class="form-control" />
                    </div>
                    <div class="col-sm-3">
                        <br />
                        <asp:Button ID="btncreate" runat="server" Text="Create Colony" CssClass="btn btn-success"
                            OnClientClick="return val(event)" OnClick="btncreate_Click" />
                    </div>
                </div>


                <br />
                <div class="" style="overflow: auto; width: 100%">
                    <asp:GridView ID="gvColonydetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered tbldatatable" OnRowCommand="gvColonydetails_RowCommand"
                        HorizontalAlign="Center" ShowFooter="true" OnRowDataBound="gvColonydetails_RowDataBound" OnPreRender="gvColonydetails_PreRender">
                        <%-- OnPreRender="gvColonydetails_PreRender" --%>
                        <Columns>

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                            <%--/@ColonyID nvarchar(50), @colonyName nvarchar(2000),  @estimatedbenefcount int--%>


                            <asp:TemplateField HeaderText="District" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistrict" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="center" />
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
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="lblplotsincolony" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                </FooterTemplate>

                            </asp:TemplateField>
                            <%--  By RRR--%>
                            <asp:TemplateField HeaderText="Available Plots to Accommodate" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAvailablePlotToAccommodate" Text='<%# Eval("AvailablePlots") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="lblavailableplots" ItemStyle-Width="120" CssClass="footright" Font-Bold="true"></asp:Label>
                                </FooterTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Tagged PDFs to Plots" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbltaggedpdfstoplot" Text='<%# Eval("TaggedPDFCounts") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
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
                                        CommandName="AddAmi" />

                                </ItemTemplate>

                            </asp:TemplateField>
                            <%--  By RRR--%>
                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="mappdfsbtn" runat="server"
                                        CommandName="mappdfscmd" CssClass="btn btn-success" Text="Map&nbsp;PDFs"></asp:LinkButton>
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



                <asp:Panel runat="server" ID="pcomponent">

                    <h5 class="formmainheading" style="text-align: center">
                        <%--Colony Id<br /> --%>
                          
                            Colony Id:-
                            <asp:Label ID="lblcid" Style="color: sandybrown;" runat="server"></asp:Label>
                        Colony Name:-
                            <asp:Label ID="lblname" Style="color: sandybrown;" runat="server"></asp:Label>

                    </h5>
                    <div>
                        <br />

                        <div>

                            <table class="table table-bordered  rrtbl">
                                <tr>

                                    <td style="width: 200px">
                                        <asp:Label ID="lblrrcomp" runat="server" Style="font-weight: bold; font-size: 15px;">R & R Component Name <span style="color: red">*</span>:</asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:DropDownList ID="ddlrrcomp" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbldescription" runat="server" Style="font-weight: bold; font-size: 15px;">Sub Component <span style="color: red">*</span>:</asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtdescription" runat="server" CssClass="form-control" onkeypress="onlyAlphanumeric()"></asp:TextBox>
                                    </td>

                                    <td style="width: 150px">
                                        <asp:Label ID="lblarea" runat="server" Style="font-weight: bold; font-size: 15px;">Area(in  sq mts) <span style="color: red">*</span>:</asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtarea" runat="server" CssClass="form-control decimal" MaxLength="7" onkeyup="Preventfirst(this.id)"></asp:TextBox>
                                    </td>
                                </tr>

                                <tr>
                                    <td>
                                        <asp:Label ID="lblcost" runat="server" Style="font-weight: bold; font-size: 15px;">Cost (in Lakhs) <span style="color: red">*</span>:</asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtcost" runat="server" CssClass="form-control decimal" MaxLength="7" onkeyup="Preventfirst(this.id)"></asp:TextBox>
                                    </td>

                                    <td>
                                        <asp:Label ID="lblremarks" runat="server" Text="Remarks" Style="font-weight: bold; font-size: 15px;"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtremark" runat="server" CssClass="form-control" onkeypress="onlyAlphanumeric()"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>

                            <br />
                            <div class="row" runat="server" id="div2">


                                <div class="col-md-10">
                                </div>
                                <div class="col-md-2">
                                    <asp:Button ID="btnaddcomponent" runat="server" Text="Add Component" CssClass="btn btn-success"
                                        OnClick="btnaddcomponent_Click1" OnClientClick="return AddCompVal(event)" />
                                </div>
                            </div>
                            <%--RRComponentName	subcomponent ComponentName Desc	Area	Cost	Remarks --%>

                            <asp:HiddenField ID="hiddenselectedvalue" runat="server" />
                            <div class="table-responsive">


                                <asp:GridView ID="GridRRComponents" runat="server" Width="100%" OnRowDataBound="GridRRComponents_RowDataBound" ShowHeaderWhenEmpty="true" EmptyDataText="No records found"
                                    AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true" HorizontalAlign="Center">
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
                                        <asp:TemplateField HeaderText="R & R Component Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("ComponentName") %>' ID="lblcomponentname"></asp:Label>
                                                <asp:HiddenField runat="server" ID="hdncomponentvalue" Value='<%#Eval("ComponentID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sub Component">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("Desc") %>' ID="lbldescriptionname"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Area(in  sq mts)" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("Area") %>' ID="lblAreaName"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" ID="tarea" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                            <FooterStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cost (in Lakhs)" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("Cost") %>' ID="lblCostName"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" ID="tcost" ItemStyle-Width="120" Font-Bold="true"></asp:Label>
                                            </FooterTemplate>
                                            <FooterStyle HorizontalAlign="Right" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("Remarks") %>' ID="lblRemarksName"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action">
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

                        <br />

                        <div class="row" runat="server">

                            <div class="col-sm-10">
                            </div>
                            <div class="col-sm-2">
                                <%--  By RRR--%>
                                <asp:Button ID="btnsavecomponents" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnsavecomponents_Click" Visible="false" />
                                <%-- OnClientClick=" this.disabled=true;this.value='Saving..'"  UseSubmitBehavior="false"OnClientClick="return Gridvalidations();"--%>
                                <%--        <asp:Button ID="btnupdate" runat="server" Text=" Save " Visible="false" CssClass="btn btn-success" OnClick="btnupdate_Click" OnClientClick="return valid();" />--%>
                            </div>
                            <div class="col-sm-3">
                                <%-- OnClientClick=" this.disabled=true;this.value='Saving..'"  UseSubmitBehavior="false"OnClientClick="return Gridvalidations();"--%>
                            </div>
                        </div>


                    </div>

                </asp:Panel>

                <%--</ContentTemplate>
                    
                </asp:UpdatePanel>--%>
            </div>
        </div>
    </section>

<script src="../../assets/bootstrap/jquery.min.js"></script>
    <script src="../../assets/DataTables/datatables.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>    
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

    <script type="text/javascript">
        $(document).ready(function () {

            //var htmlRow = $("#ContentPlaceHolder1_gvColonydetails").find('tr')[1];
            //var text = $(htmlRow).text();
            //var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            //if (!IsNoRecords) {
            //    $("#ContentPlaceHolder1_gvColonydetails").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
            //        pageLength: 100,
            //        autowidth: true,

            //        scrollX: true,
            //        responsive: true

            //    });
            //}

        });


    </script>



    <script type="text/javascript">

      

        function Tyakhil() {
            debugger;
            $('#ContentPlaceHolder1_GridRRComponents').prepend($("<thead></thead>").append($('#ContentPlaceHolder1_GridRRComponents').find("tr:first"))).dataTable();
        }
    </script>

    <%--<script>
        function valid() {
              debugger;
              var count = 0;
              var objgridview = document.getElementById('<%= GridComponents.ClientID %>');
              for (var i = 0; i < objgridview.getElementsByTagName("input").length; i++) {
                  /*Get the input control type*/
                  var Text = objgridview.getElementsByTagName("input")[i];

                  /*Check weather text box contain null or empty*/
                  if (Text.value != null && Text.value != "") {
                      count = count + 1;
                  }
              }
              /*Alert message if none of the text boxes are entered*/
              if (count == 0) {
                  Message('Error', 'Please Enter atleast one record', 'error');
                  return false;
              }
          }

      </script>--%>

    


</asp:Content>
 
