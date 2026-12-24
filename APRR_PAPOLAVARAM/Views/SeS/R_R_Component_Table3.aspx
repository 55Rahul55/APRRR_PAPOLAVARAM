<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="R_R_Component_Table3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.R_R_Component_Table3" %>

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
            height: 355px;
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
        function validateData(e) {
            var ddlconsta = document.getElementById('<%= ddlcomponent.ClientID %>').value;
            if (ddlconsta == "" || ddlconsta == null) {
                Message('Error', 'Please Select R&R Component ', 'error');
                document.getElementById('<%= ddlcomponent.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            <%-- var ddlDistrict = document.getElementById('<%= ddlcomponent.ClientID %>').value;
            if (ddlDistrict == "" || ddlDistrict == null) {
                alert("Please Select District")
                document.getElementById('<%= ddlcomponent.ClientID %>').focus();
                e.preventDefault();
                return false;
            }--%>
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
            
        }
        function val(e) {
            var txtname= document.getElementById('<%= txtcname.ClientID %>').value;
            if (txtname== "" || txtname == null) {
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
        function validateData1(e) {
             var txtname= document.getElementById('<%= txtcname.ClientID %>').value;
            if (txtname== "" || txtname == null) {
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
                            <h5 class="formmainheading" style="text-align: center">Colony Details</h5>
                            
                            <div class="col-sm-3">
                               <%-- <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                </div>--%>
                            </div>
                        </div>

                <div class="row">
                    <div class="col-sm-4">
                        <label>Colony Name <span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtcname" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>

                    <div class="col-sm-4">
                        <label>No.of Estimated Beneficiary In That Colony <span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtebeneficiary" runat="server" CssClass="form-control decimal clsAll" onkeypress="onlyNum()" AutoComplete="off"></asp:TextBox>
                    </div>
                   
                    <div class="col-sm-4">
                       <br />
                        <asp:Button ID="btncreate" runat="server" Text="Create Colony" CssClass="btn btn-success"
                            OnClientClick="return val(event)" OnClick="btncreate_Click"/>
                        
                    </div>
                    <asp:GridView ID="gvColonydetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable" OnRowCommand="gvColonydetails_RowCommand"
                        HorizontalAlign="Center" OnPreRender="gvColonydetails_PreRender" >
                        <Columns>
                           <%-- OnPreRender="gridtable_PreRender" OnRowDataBound="gridtable_RowDataBound"--%>

                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--/@ColonyID nvarchar(50), @colonyName nvarchar(2000),  @estimatedbenefcount int--%>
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

                            <asp:TemplateField HeaderText="No.of Estimated Beneficiary In That Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcolebenf" Text='<%# Eval("EstimatedBenCount") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="District ID" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldistrictID" Text='<%# Eval("DistrictID ") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mandal ID" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblmandalID" Text='<%# Eval("MandalID ") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Village ID" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblvillageid" Text='<%# Eval("EstimatedBenCount") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Colony Extent" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcolextent" Text='<%# Eval("ColonyExtent") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Latitude" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label1" Text='<%# Eval("Latitude") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Longitude" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label2" Text='<%# Eval("Longitude") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="No.of Plots in the Colony" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label3" Text='<%# Eval("NoofPlotsintheColony") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Executing Agency" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="Label4" Text='<%# Eval("ExecutingAgency") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                          <%--  @ColonyID nvarchar(50), @colonyName nvarchar(2000), @estimatedbenefcount int,   
@DistrictID nvarchar(50), @MandalID nvarchar(50), @VillageID nvarchar(50), @ColonyExtent decimal(18,2), @Latitude nvarchar(50),   
@Longitude nvarchar(50), @NoofPlotsintheColony int, @ExecutingAgency nvarchar(500), @createdby nvarchar(50)--%>
                            <asp:TemplateField HeaderText="Estimated Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblearea" Text="Null" ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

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
                                          CommandName="AddAmi" OnClick="btnadd_Click1" />

                                </ItemTemplate>

                            </asp:TemplateField>


                        </Columns>
                       
                        <HeaderStyle BackColor="#0f63ad"  Font-Bold="True" ForeColor="Black" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>
                <br /><br />
                <asp:Panel runat="server" ID="pcomponent">
                    
                         <h5 class="formmainheading" style="text-align: center">
                            <%--Colony Id<br /> --%>
                            
                            Colony Id:-
                            <asp:Label ID="lblcid" Style="color: sandybrown;" runat="server"></asp:Label>
                              Colony Name:-
                            <asp:Label ID="lblname" Style="color: sandybrown;" runat="server"></asp:Label>

                        </h5>
                     <div class="row">
                            <div class="col-sm-3">
                                <label>R & R Component <span style="color: red">*</span>:</label>
                                <asp:DropDownList ID="ddlcomponent" runat="server" CssClass="form-control">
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
                                <asp:TextBox ID="txtcost" runat="server" CssClass="form-control" MaxLength="2000" AutoComplete="off"></asp:TextBox>
                            </div>
                         <div class="col-sm-3">
                                <label>Remarks <span style="color: red">*</span>:</label>
                                <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control" MaxLength="2000" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <br />
                                <asp:Button ID="btnadd" runat="server" Text="ADD" CssClass="btn btn-success"
                                    OnClientClick="return validateData(event)" OnClick="btnadd_Click"/>

                            </div>
                        </div>
                </asp:Panel>
                       
                        <br />


                        <div class="row" id="gridtabledata" runat="server">
                            <h5 class="formmainheading" style="text-align: center">Table 3: Land required for each Social & Civic Amenities</h5>
                            <p>(* Need to provide details of all the items provided in the Layout. The areas provided for each component should tally with the overall site area)</p>
                            <div class="col-md-12">


                                <asp:GridView ID="gridtable" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                    AutoGenerateColumns="false"  class="table table-bordered  tbldatatable"
                                    HorizontalAlign="Center" ShowFooter="true" OnPreRender="gridtable_PreRender" OnRowDataBound="gridtable_RowDataBound">
                                    <Columns>

                                        <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small"  HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                                <asp:Label ID="lbltotal" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Text="Total"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="R & R Component" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small"  HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="ComId" Text='<%# Eval("R & R Component") %>'  ItemStyle-Width="120" 
                                                   ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                       <asp:TemplateField HeaderText="Description" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small"  HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="Desc" Text='<%# Eval("Description") %>'  ItemStyle-Width="120"
                                                    ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Area" ItemStyle-HorizontalAlign="right" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small"  HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblarea" Text='<%# Eval("Area") %>'  ItemStyle-Width="120"
                                                     ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate  >
                                                <asp:Label runat="server" ID="totalvalue" ItemStyle-Width="120" 
                                                    ></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                            ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                            <ItemTemplate>
                                                <%--<asp:Button  runat="server" ID="btndelete" Text="Delete"/>--%>
                                                <asp:LinkButton runat="server" ID="lnkdelete" CssClass="btn btn-danger"  Text="Delete" OnClick="lnkdelete_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Right" />
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>




                                <br />

                                <div class="row">
                                    <div class="col-sm-3">
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnsave_Click" />
                                    </div>


                                </div>


                            </div>
                        </div>



                        <%-- <div>
                    <div style="height: 500px; overflow: scroll;">

                        <div class="container-fluid">
                            <div class="row">
                                <asp:Gridview id="grdData1" showheaderwhenempty="true" runat="server" emptydatatext="No Records Found" width="100%"
                                    autogeneratecolumns="false" class="table table-bordered  tbldatatable"
                                    horizontalalign="Center" OnPreRender="grdData1_PreRender"  font-bold="True">

                                   RRComponentID	RRComponentName	Is_Active	CreatedDate-

                                    <Columns>
                                        <asp:TemplateField HeaderText="RR Component ID" HeaderStyle-Width="200px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcid" runat="server" Text='<%# Eval("RRComponentID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:TemplateField HeaderText="Description" HeaderStyle-Width="250px">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldesc" runat="server" Text='<%# Eval("RRcomponentDes") %>'/>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Area  required in Sq.M" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblarea" runat="server" Text='<%# Eval("Area") %>'/>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                  <asp:TemplateField HeaderText="R&R Component" HeaderStyle-Width="200px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrrcomponent" runat="server" Text='<%# Eval("RRComponentName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkdelete" runat="server" Text="Delete" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:Gridview>
                                <div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                         <br />--%>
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

</asp:Content>
