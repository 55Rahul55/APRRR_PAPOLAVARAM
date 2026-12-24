<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="UploadRandRSchemes.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.UploadRandRSchemes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="../assets/bootstrap.min.js"></script>  
    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/css/Datepicker.js"></script>
    <script src="customJS/RROEsignbrowndata.js"></script>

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

        .buttons {
            float: inherit;
        }

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }



        .card-style1 {
            padding: 15px !important;
        }

        .dataTables_filter label {
            display: flex;
            margin-right: 10px;
            margin-top: 3px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>
    <section class="contact-box">

        <div class="container-fluid">

            <asp:UpdatePanel ID="up1" runat="server">
                <ContentTemplate>
                    <div class="container">
                        <asp:HiddenField ID="hdnhabitation" runat="server" />
                        <asp:HiddenField ID="hdnuserid" runat="server" />
                        <div class="row">
                            <div class="d-md-flex justify-content-between">
                                <h5 class="formmainheading" style="text-align: center;">&nbsp;&nbsp;
                               R&R Scheme                                 
                                </h5>

                            </div>
                        </div>
                        <div class="row mx-1">

                            <div class="col-sm-3" runat="server">
                                <label id="lblProjectName" runat="server">Project Name</label><span style="color: red">*</span>
                                <asp:TextBox ID="txtProjectName" runat="server" CssClass="form-control" Text="Polavaram Irrigation Project"></asp:TextBox>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label runat="server">Distict </label>
                                <span style="color: red">*</span>
                                <asp:DropDownList ID="ddlDistict" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddldistricts_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <label runat="server">Mandal</label><span style="color: red">*</span>
                                <asp:DropDownList ID="ddlMandal" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMandal_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label>Habitation</label><span style="color: red">*</span>
                                <asp:DropDownList ID="ddlHabitation" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>

                            <div class="col-sm-3">
                                <label>Upload R and R Scheme:</label><span style="color: red">*</span>
                                <asp:FileUpload ID="Upload_FilePath" runat="server" CssClass="form-control"  />
                            </div>

                              <div class="col-sm-3" runat="server">
                                <label id="lblsubject" runat="server">Description</label><span style="color: red">*</span>
                                <asp:TextBox ID="txtSubject" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="600" ></asp:TextBox>
                                
                            </div>

                            <div class="col-sm-3 text-center">
                                <asp:Button ID="btnDetails" runat="server" Text="Upload R&R Scheme"
                                    CssClass="btn btn-success mt-4"
                                    OnClientClick="return Validations();"                                   
                                    OnClick="btnDetails_Click" />

                            </div>
                        </div>
                        <br />

                    </div>
                    <asp:GridView runat="server" ID="randrgrid" ShowHeaderWhenEmpty="true" DataKeyNames="RowID" OnRowCommand="randrgrid_RowCommand"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered"
                        HorizontalAlign="Center" ShowFooter="false" OnPreRender="randrgrid_PreRender">
                        <Columns>
                            <asp:TemplateField HeaderText="S.NO" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="70">

                                <ItemTemplate>
                                    <asp:Label ID="lblsno" Text='<%# Container.DataItemIndex + 1  %>' runat="server"></asp:Label>
                                    <asp:HiddenField ID="hdnrowid" runat="server" Value='<%# Eval("RowID") %>' />
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Name of the Project" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblprojectName" Text='<%# Eval("ProjectName")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Distict" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDistict" Text='<%# Eval("DistName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Mandal" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMandal" Text='<%# Eval("MandalName") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Village/Habitation" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblHabitation" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                               <asp:TemplateField HeaderText="Subject" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblSubject" Text='<%# Eval("Subject")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="R & R Scheme" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hyrndrcheme" Target="_blank" CssClass="btn btn-primary" runat="server" NavigateUrl='<%# Eval("Upload_FilePath") %>'>View</asp:HyperLink>

                                </ItemTemplate>
                            </asp:TemplateField>

                           


                            <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkdelete" runat="server" CommandArgument='<%# Eval("RowID") %>'
                                        CommandName="DeleteRow"
                                        CssClass="btn btn-danger btn-sm"
                                        OnClientClick="return confirm('Are you sure you want to delete this record?');"
                                        Text="Delete">
                                    </asp:LinkButton>
                                </ItemTemplate>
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
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="ddlDistict" />
                     <asp:PostBackTrigger ControlID="ddlMandal" />
                     <asp:PostBackTrigger ControlID="ddlMandal" />
                    <asp:PostBackTrigger ControlID="btnDetails" />
                       <asp:PostBackTrigger ControlID="randrgrid" />
                 <%--   <asp:PostBackTrigger ControlID="btnDetails" />--%>
                 <%--   <asp:PostBackTrigger ControlID="randrgrid" />--%>
                </Triggers>
            </asp:UpdatePanel>
        </div>

    </section>

    <script>
        function Validations() {

            var txtProjectName = $('#ContentPlaceHolder1_txtProjectName').val();

            if (!txtProjectName || txtProjectName == undefined || txtProjectName == null || txtProjectName== "") {
                Message('Error', 'Please Enter Project Name', 'error');
                return false;
            }

            var ddlDistict = $('#ContentPlaceHolder1_ddlDistict').val();
            if (!ddlDistict || ddlDistict == undefined || ddlDistict == null || ddlDistict == "00") {
                Message('Error', 'Please select Distict', 'error');
                return false;
            }

            var ddlMandal = $('#ContentPlaceHolder1_ddlMandal').val();
            if (!ddlMandal || ddlMandal == null || ddlMandal == undefined || ddlMandal =="00") {
                Message('Error', 'Please select Mandal.', 'error');
                return false;
            }

            var ddlHabitation = $('#ContentPlaceHolder1_ddlHabitation').val();
            if (!ddlHabitation || ddlHabitation == "" || ddlHabitation == null || ddlHabitation == "00") {
                Message('Error', 'Please select Habitation.', 'error');
                return false;
            }

            var Upload_FilePath = $('#ContentPlaceHolder1_Upload_FilePath').val();

            if (!Upload_FilePath || Upload_FilePath == "" || Upload_FilePath == null || Upload_FilePath == undefined) {
                Message('Error', 'Please upload the File.', 'error');
                return false;
            }

            var Upload_FilePathdoc = $("#ContentPlaceHolder1_Upload_FilePath")[0];
            var Upload_FilePathcv = Upload_FilePathdoc.files[0];
            var Upload_FilePathtype = Upload_FilePathcv.type;
            var Upload_FilePathSize = Upload_FilePathcv.size;

            var allowdtypes = ["application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"];
            var allowextention = /(\.pdf|\.doc|\.docx)$/i;

            if (!allowdtypes.includes(Upload_FilePathtype) || !allowextention.exec(Upload_FilePath)) {
                Message('Error', 'Only PDF,doc,docx files are accepted!', 'error');
                return false;
            }

            if (Upload_FilePathSize < 1024 * 1024) {
                Message('Error', 'File size should be at least 1MB', 'error');
                return false;
            }
            //txtSubject

            var txtSubject = $('#ContentPlaceHolder1_txtSubject').val();

            if (!txtSubject || txtSubject == undefined || txtSubject == null || txtSubject == "") {
                Message('Error', 'Please Enter Subject', 'error');
                return false;
            }
            else if (txtSubject.length > 600) {
                Message('Error', 'The Subject Length should be in 600 characters only', 'error');
                return false;
            }

            return true;

        }
    </script>

    <script type="text/javascript">

        $(document).ready(function () {

            var htmlRow = $("#ContentPlaceHolder1_randrgrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_randrgrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    pageLength: 100,
                    autowidth: true,
                  //  dom: 'Blfrtip',
                    responsive: true,

                    //buttons: [
                    //    {
                    //        extend: 'excel',
                    //        filename: 'User_LoginId'
                    //    }
                    //]


                });
            }

        });

    </script>

</asp:Content>


