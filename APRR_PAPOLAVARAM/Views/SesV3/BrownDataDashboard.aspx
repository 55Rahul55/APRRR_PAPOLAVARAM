<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="BrownDataDashboard.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.BrownDataDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


    <style>
        .content-box {
            padding: 35px 0px 60px 0px;
        }

        .card-style1 {
            background: #fff;
            box-shadow: 0px 9px 19px #a39f9f;
        }

        .formmainheading1 {
            background: #ff6a00;
            color: #fff;
            padding: 5px;
            text-align: center;
            margin: 10px 0px;
        }

        .formmainheading {
            display: inline-block !important;
            width: auto !important;
            margin-top: 10px;
            margin: 0px 0px 0px 18px;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>

    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <asp:HiddenField runat="server" ID="hdnmandalid" />
            <asp:HiddenField runat="server" ID="hdndisid" />
            <asp:HiddenField runat="server" ID="hdnuserid" />
            <div class="content-box">
                <div class="container">
                    <div class="container-fluid ">
                        <div class="card-style1">
                            <br />
                            <div class="">
                                <h5 class="formmainheading">Brown Data Dashboard</h5>

                            </div>
                            <div class="row mx-1">                               

                                <div class="col-sm-3">
                                    <label>Distict</label>
                                    <asp:DropDownList ID="ddlDistrictName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDistrictName_SelectedIndexChanged" Enabled="false">
                                    </asp:DropDownList>
                                </div>

                                <div class="col-sm-3">
                                    <label>Mandal</label>
                                    <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" AutoPostBack="true"  Enabled="false">
                                    </asp:DropDownList>
                                </div>
                                   <div class="col-sm-3">
                                    <label>Project Name</label>
                                    <asp:DropDownList ID="ddlProjectName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label>Habitation</label>
                                    <asp:DropDownList ID="ddlHabitation" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">                                  
                                    <asp:Button ID="btnadd" runat="server" Text="Add New" CssClass="btn btn-primary" OnClientClick="return validatedata()" OnClick="btnadd_Click" />
                                </div>
                               
                            </div>
                             <br />
                        </div>
                       
                        <div class=" " runat="server" id="div2" style="overflow: auto;">
                        
                            <asp:GridView ID="Habitationgrid" runat="server" ShowHeaderWhenEmpty="true"
                                Width="100%" AutoGenerateColumns="false" ShowFooter="true"
                                class="table table-bordered mt-0"
                                OnRowCommand="Habitationgrid_RowCommand">

                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                            <asp:HiddenField ID="hdndistname" runat="server" Value='<%# Eval("DistName") %>' />
                                            <asp:HiddenField ID="hdnmandal" runat="server" Value='<%# Eval("MandalName") %>' />

                                        </ItemTemplate>

                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Habitation Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblhabitationname" runat="server" Text='<%# Eval("HabitationName") %>' />

                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotal" Text="Total" runat="server" Style="font-weight: bold;"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PN Cut Off Date" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPN_CutOfDate" runat="server" Text='<%# Eval("PN_CutOfDate") %>' />

                                        </ItemTemplate>

                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Total Pending" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="lbltotalnothous" runat="server" CssClass="pending-count" Text='<%# Eval("NotSubmited") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblPending" CssClass="pending-total" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total Submitted" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="right">
                                        <ItemTemplate>
                                            <asp:Label ID="lbltotalhous" runat="server" CssClass="submitted-count" Text='<%# Eval("Submited") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblCompleted" CssClass="submitted-total" Text="" runat="server" Style="font-weight: bold;"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                   
                                    <asp:TemplateField HeaderText="Remarks" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblremarks" runat="server" Text='<%# Eval("PA_Remarks") %>' />
                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-Width="120">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkview" runat="server"
                                                CommandName="viewdet" CssClass="btn btn-primary" Text="View" Style="margin-bottom: 10px;"></asp:LinkButton>
                                        </ItemTemplate>

                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <div>NO RECORDS FOUND</div>
                                </EmptyDataTemplate>


                                <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                                <FooterStyle BackColor="#074a86" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
                                <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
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
                </div>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ddlDistrictName" />
            <asp:PostBackTrigger ControlID="ddlMandal" />
            <asp:PostBackTrigger ControlID="btnadd" />
            <asp:PostBackTrigger ControlID="Habitationgrid" />
        </Triggers>
    </asp:UpdatePanel>

    <script>
        function validatedata() {
            if (document.getElementById('<%= ddlDistrictName.ClientID %>').value == "00") {
                Message('Error', 'Please select district', 'error');
                document.getElementById('<%= ddlDistrictName.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlMandal.ClientID %>').value == "00") {
                Message('Error', 'Please select mandal', 'error');
                document.getElementById('<%= ddlMandal.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%= ddlHabitation.ClientID %>').value == "00") {
                Message('Error', 'Please select habitation', 'error');
                document.getElementById('<%= ddlHabitation.ClientID %>').focus();
                return false;
            }
            return true;
        }
    </script>

    <script>
        window.onload = function () {
            calculateGridTotals();
        };

        function calculateGridTotals() {
            let pendingTotal = 0;
            let submittedTotal = 0;

           
            document.querySelectorAll(".pending-count").forEach(label => {
                const val = parseInt(label.innerText || "0");
                if (!isNaN(val)) {
                    pendingTotal += val;
                }
            });

           
            document.querySelectorAll(".submitted-count").forEach(label => {
                const val = parseInt(label.innerText || "0");
                if (!isNaN(val)) {
                    submittedTotal += val;
                }
            });

         
            const pendingLabel = document.querySelector(".pending-total");
            const submittedLabel = document.querySelector(".submitted-total");

            if (pendingLabel) pendingLabel.innerText = pendingTotal;
            if (submittedLabel) submittedLabel.innerText = submittedTotal;
        }
    </script>


</asp:Content>

