<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TestFamilyConfirmation.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.TestFamilyConfirmation" %>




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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

 &nbsp;<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel runat="server" ID="upfamily">
        <ContentTemplate>

            <section class="contact-box">


                <div class="container-fluid">

                    <div class="card-style1">
                        <div class="row">
                            <div class="col-sm-11">
                                <h5 class="formmainheading" style="text-align: center">
                                    <%--Family Details <br /> --%>
                            Family Head Name :-
                            <asp:Label ID="lblFamilyheadname" Style="color: sandybrown;" runat="server"></asp:Label>
                                    Family HHS ID:-
                            <asp:Label ID="lblhhsid" Style="color: sandybrown;" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hhId" runat="server" />
                                    <asp:HiddenField ID="hdnrowcount" runat="server" />
                                </h5>
                            </div>
                            <div class="col-sm-1">
                                <asp:Label ID="lblex" runat="server"></asp:Label>
                                <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" OnClick="btnback_Click" Style="padding: 5px; width: 98%;" />
                            </div>
                        </div>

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

                                <asp:DropDownList ID="ddlpdforpaf" runat="server" CssClass="form-control"
                                    Style="font-size: 18px">

                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="PAF">Project Affected Family</asp:ListItem>
                                    <asp:ListItem Value="PDF">Project Displaced Family</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label style="color: red">The Data which was present in the yellow colour is not Approved By PS</label>
                            </div>

                        </div>



                        <div class="row">

                            <div class="container-fluid" id="divgrid" runat="server">
                                <div class="row" style="margin: 0px;">
                                    <h5 class="formmainheading" style="text-align: center">House Hold Details </h5>
                                    <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">

                                        <asp:GridView ID="grddisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                            AutoGenerateColumns="false" class="table table-bordered  tbldatatable" AutoPostBack="true"
                                            HorizontalAlign="Center" OnPreRender="grddisplay_PreRender" OnRowCommand="grddisplay_RowCommand"
                                            OnRowDataBound="grddisplay_RowDataBound1">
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
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Age as on PN Date" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbllblageasonpndate" runat="server" Text='<%# Eval("Ageasonpndate") %>' />
                                                        Yrs
                                                    </ItemTemplate>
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



                                                <asp:TemplateField HeaderText="Residing in Same Location Since[Yrs]" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblresidence" runat="server" Text='<%# Eval("Residingsince") %>' />
                                                        Yrs
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- <asp:TemplateField HeaderText="Action" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lbtnedit" Text=" Edit" ></asp:LinkButton>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                            </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="Select family members to group" ItemStyle-HorizontalAlign="center" HeaderStyle-Width="300px">
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chselect" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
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
                                            <asp:Button runat="server" ID="btngroup" Text="Make a Family" CssClass="btn btn-success pull-Center"
                                                Font-Bold="true" OnClick="btngroup_Click" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="container-fluid" id="divsecondgrid" visible="false" runat="server">
                                    <div class="row" style="margin: 0px;">
                                        <h5 class="formmainheading" style="text-align: center">Grouped Family Details </h5>
                                        <div style="width: 100%; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding: 10px">
                                            <asp:GridView ID="secondgrid" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                                                AutoPostBack="true" AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                                                OnRowDataBound="secondgrid_RowDataBound"
                                                HorizontalAlign="Center" OnPreRender="secondgrid_PreRender">
                                                <%--- OnRowDataBound="secondgrid_RowDataBound"--%>
                                                <Columns>

                                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                        ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                                        </ItemTemplate>

                                                    </asp:TemplateField>
                                                    <%--  // IDk	ProjectName	DistrictName	Name	PresentWorkDesignation	PhoneNo	Conform_PhoneNO	E_Mail	Conform_E_Mail	//////CreatedBy	CreatedDate	UpdatedBy	UpdatedDate	SyatemIP--%>

                                                    <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblpdfID" runat="server" Text='<%# Eval("PDFID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Name & No.of Family Members" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblmembernames" runat="server" Text='<%# Eval("MembersNames") %>' />(
                                                    <asp:Label ID="lblfmember" runat="server" Text='<%# Eval("Nooffamilymembers") %>' />)
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                                                        <ItemTemplate>
                                                            <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete"
                                                                OnClick="btndelete_Click1" />
                                                            <%--OnClick="btndelete_Click" --%>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Provision For Houseing Option" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                                                        <ItemTemplate>
                                                            <asp:DropDownList runat="server" ID="ddloption"
                                                                CssClass="form-control">
                                                                <%-- OnSelectedIndexChanged="ddloption_SelectedIndexChanged"--%>
                                                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Annuity Option" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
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
                                <br />
                                <br />


                                <br />
                                <br />
                            </div>





                        </div>

                    </div>


                    <div style="text-align: center">
                        <asp:Button runat="server" ID="btnsave" Text="Save & Forward to MRO" CssClass="btn btn-success pull-center" Font-Bold="true" OnClick="btnsave_Click"
                            OnClientClick="return validateAncillary(event);" />
                        <%--OnClientClick="return validatedata();"--%>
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
            var flag = true;
            var dropdowns = new Array(); //Create array to hold all the dropdown lists.
            var gridview = document.getElementById('<%=secondgrid.ClientID %>'); //GridView1 is the id of ur gridview.
          dropdowns = gridview.getElementsByTagName('select'); //Get all dropdown lists contained in GridView1.
          for (var i = 0; i < dropdowns.length; i++) {

              if (i === 0) {
                  if (dropdowns.item(i).value == '0') {
                      Message('Error', 'Please Select Provision For Houseing Option ', 'error');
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
                      Message('Error', 'Please Select Provision For Houseing Option ', 'error');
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
                      Message('Error', 'Please Select Provision For Houseing Option ', 'error');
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
                      Message('Error', 'Please Select Provision For Houseing Option', 'error');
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
      //function chechbox(chselect) {
      //    if (chselect.checked == false) {
      //        alert("Plz make group")
      //    }
      //    else {

      //    }
      //}

    </script>


</asp:Content>
