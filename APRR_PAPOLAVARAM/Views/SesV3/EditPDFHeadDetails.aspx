<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="EditPDFHeadDetails.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.EditPDFHeadDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        table tbody tr td input {
            width: auto !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box" style="background: #fff;">

        <div class="container" style="text-align: center">
            <%--<br />--%>
            <div class="row">
                <div class="col-sm-12">
                    <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" Style="height: 40px; margin-top: 25px;" OnClick="btnback_Click" />
                </div>
            </div>
            <br />
            <div class="card-style1" runat="server" id="divproforma">

                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">PDF HEAD DETAILS
                    </h5>
                </div>
                <br />
                <asp:HiddenField ID="hdnpdfid" runat="server" />
                <asp:HiddenField ID="hdnuserid" runat="server" />
                <asp:HiddenField ID="hdnrowid" runat="server" />
                <div class="" runat="server" id="divnew" style="overflow: scroll;">
                    <asp:GridView ID="grdpdfdetails" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered "
                        HorizontalAlign="Center" OnRowDataBound="grdpdfdetails_RowDataBound">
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
                            <asp:TemplateField HeaderText="Age" HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                    <asp:Label ID="lblage" runat="server" Text='<%# Eval("Age") %>' />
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
                        </Columns>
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
                <div class="row">
                    <div class="col-md-2">
                        <asp:Label runat="server" Text="PDF HEAD : " Style="font-weight: bold;"></asp:Label>
                    </div>
                    <div class="col-md-4">
                        <asp:DropDownList ID="pdfheadddl" runat="server" CssClass="form-control" OnChange="return onpdfheadddl(this.options[this.selectedIndex].getAttribute('age'))"></asp:DropDownList>
                    </div>
                </div>
                <br />
                <div style="text-align: center">
                    <asp:Button runat="server" ID="btnsubmit" Text="Submit" CssClass="btn btn-success pull-center" Font-Bold="true" OnClick="btnsubmit_Click" />
                </div>
                <br />
            </div>


        </div>
    </section>
    <script type="text/javascript">

        function onpdfheadddl(e) {

            //age = parseInt(age);

            //if (age < 17) {
            //    alert("You are under 17 years old")
            //} else {
            //    alert("You are under 17 years old or older")
            //}
            //alert(e.substring(0,2));
            var age = e.substring(0, 2);
            age = parseInt(age);


            if (age <= 17) {
                // alert(e.substring(0, 2));
                $('#ContentPlaceHolder1_pdfheadddl').val('00');
                Message("Selected Person is Minor.Please Select Another Person")

                //if (dropdown.value === "00") {
                //    alert("Please select an option");
                //}
            }
            return false;

        }
        //document.addEventListener("DOMContentLoaded", function () {
        //    const dropdown = document.getElementById("#ContentPlaceHolder1_pdfheadddl");
        //    const submitButton = document.getElementById("btnsubmit");
        //    submitButton.addEventListener("click", function () {




    </script>
</asp:Content>
