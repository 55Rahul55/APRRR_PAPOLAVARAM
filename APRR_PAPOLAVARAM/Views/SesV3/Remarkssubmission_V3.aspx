<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Remarkssubmission_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Remarkssubmission_V3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

        #ContentPlaceHolder1_divheading {
            text-align: center;
        }

        .formmainheading {
            padding: 15px;
            width: 9%;
            font-size: 16px;
        }
    </style>
    <script type="text/javascript">
        function validateData(e) {


            var txtremarks = document.getElementById('<%= txtremarks.ClientID %>').value;
              if (txtremarks == "" || txtremarks == null) {
                  Message('Error', 'Please Enter Remarks', 'error');
                  document.getElementById('<%= txtremarks.ClientID %>').focus();
                  e.preventDefault();
                  return false;
              }


              var txtofficername = document.getElementById('<%= txtofficername.ClientID %>').value;
              if (txtofficername == "" || txtofficername == null) {
                  Message('Error', 'Please Enter Officer Name', 'error');
                  document.getElementById('<%= txtofficername.ClientID %>').focus();
                  e.preventDefault();
                  return false;
              }

              var txtofficerdesignation = document.getElementById('<%= txtofficerdesignation.ClientID %>').value;
              if (txtofficerdesignation == "" || txtofficerdesignation == null) {
                  Message('Error', 'Please Enter Officer Designation', 'error');
                  document.getElementById('<%= txtofficerdesignation.ClientID %>').focus();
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">

                <div class="row">
                    <div class="col-sm-4">
                        <label>Enter Remarks <span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control" MaxLength="2000" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>

                    <div class="col-sm-4">
                        <label>Officer Name<span style="color: red">*</span>:</label>
                        <br />
                        <asp:TextBox ID="txtofficername" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>
                    <div class="col-sm-4">
                        <label>Officer Designation<span style="color: red">*</span>:</label>
                        <asp:TextBox ID="txtofficerdesignation" runat="server" CssClass="form-control" MaxLength="50" onkeypress="validateAlphabets()" AutoComplete="off"></asp:TextBox>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-4">
                    </div>
                    <div class="col-sm-4" style="vertical-align: middle; text-align: center">
                        <br />
                        <asp:Button ID="btnsubmit" runat="server" Text="Submit" CssClass="btn btn-success" OnClick="btnsubmit_Click" OnClientClick="return validateData(event)" />

                    </div>
                </div>
                <br />
                <br />
                <%--  <div  runat="server" id="divheading">
                    <h5 class="formmainheading">Remarks</h5>

                    <div class="col-sm-3">
                        
                    </div>
                </div>--%>

                <div class="row">
                    <asp:GridView ID="Gvremarks" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered  tbldatatable"
                        HorizontalAlign="Center" OnPreRender="Gvremarks_PreRender">
                        <Columns>

                            <%--  @Remarks,@OfficerName,@OfficerDesignation,@CreatedDate--%>
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblrownumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remarks" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblremarks" Text='<%# Eval("Remarks") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Officer Name" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblofficername" Text='<%# Eval("OfficerName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Officer Designation" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblofficerdesignation" Text='<%# Eval("OfficerDesignation") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Date Of Submission" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Medium" HeaderStyle-Font-Size="Medium" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbldate" Text='<%# Eval("CreatedDate") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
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
                <br />
            </div>
        </div>
    </section>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
</asp:Content>
