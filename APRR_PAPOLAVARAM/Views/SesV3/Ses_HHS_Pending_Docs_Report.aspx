<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Ses_HHS_Pending_Docs_Report.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.Ses_HHS_Pending_Docs_Report" %>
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
          
        .buttons {
            float: inherit;
        }

        .dt-buttons {
            float: right;
            text-align: right;
            margin-left: 900px;
        }

       .upload {
            font-weight: bold !important;
            text-decoration: none !important;
        }
      
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="divproforma">
                <div>
                    <asp:Button runat="server" Text="Back" ID="btnback" CssClass="btn btn-info pull-right" OnClick="btnback_Click" />
                </div>
                 <br />
                <br />
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">SES HHS Pending Documents Report                                          
                    </h5>
                </div>
                <br />
                <br />
                <asp:HiddenField ID="hdnhabitationid" runat="server" />
                <div class="row">
                    <div class="col-md-6" style="text-align:left">
                        <label style="font-weight:bold;">Cluster:</label>
                        <asp:DropDownList ID="clusterddl" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="clusterddl_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <br />
              
                <div class="row" runat="server" id="divnew" style="overflow: scroll">
                    <asp:GridView runat="server" ID="grdpendingdocs" ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered "
                        HorizontalAlign="Center" ShowFooter="false"  
                        OnRowDataBound="grdpendingdocs_RowDataBound"  >
                        <Columns>
                             <asp:TemplateField HeaderText="SNO" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                   <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                 ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label ID="lblhouseid" Text='<%# Eval("HABITATION_NAME")  %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>    
                            <asp:TemplateField HeaderText="NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblfamimemid" Text='<%# Eval("NAME") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CLUSTER ID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center" 
                                ItemStyle-Width="120" Visible="false">
                                <ItemTemplate>
                                  
                                      <asp:Label runat="server" ID="lblclusterid" Text='<%# Eval("ClusterID") %>' ItemStyle-Width="120"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="KITCHEN FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                     <b>
                                        <asp:LinkButton runat="server" CssClass="upload" Text="View File" href='<%# Eval("KITCHEN_FILE") %>' ItemStyle-Width="120"
                                            Target="_blank" Visible="false" ID="kitchenfilelink" />
                                        <asp:Label runat="server" ID="lblkitchenfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>                              
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TOILETS FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("TOILETS_FILE") %>'  CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="toiletsfilelink" />
                                        <asp:Label runat="server" ID="lbltoiletsfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                  
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TREES FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("TREES_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="treesfilelink" />
                                        <asp:Label runat="server" ID="lbltreesfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>                          
                            <asp:TemplateField HeaderText="HOUSE FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("HOUSE_FILE") %>'  CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="housefilelink" />
                                        <asp:Label runat="server" ID="lblhousefile" Text="No File uploaded" ItemStyle-Width="120"></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="PETTY KIRANA FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("PETTY_KIRANA_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="kiranafilelink" />
                                        <asp:Label runat="server" ID="lblkiranafile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                  
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="CATTLE SHED FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("CATTLESHED_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="cattlefilelink" />
                                        <asp:Label runat="server" ID="lblcattlefile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                 
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="ANOTHER ASSETS FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("ANYOTHER_ASSETS_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="anotassetsfilelink" />
                                        <asp:Label runat="server" ID="lblanotassetsfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="HOUSE TAX ASSESSMENT NUMBER FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("HOUSE_TAX_ASSESSMENT_NOFILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="housetaxfilelink" />
                                        <asp:Label runat="server" ID="lblhousetaxfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="ELECTRICITY CONSUMER NUMBER FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("ELECTRICITY_CONSUMER_NOFILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="electricfilelink" />
                                        <asp:Label runat="server" ID="lblelectricfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                  
                                </ItemTemplate>
                            </asp:TemplateField>                            
                             <asp:TemplateField HeaderText="AADHAR IMAGE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("AADHAR_IMAGE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="aadharfilelink" />
                                        <asp:Label runat="server" ID="lblaadharfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                 
                                </ItemTemplate>
                            </asp:TemplateField>                        
                             <asp:TemplateField HeaderText="MARRIAGE CERTIFICATE IMAGE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("MARRIAGE_CERTIFICATEIMG") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="marriageimglink" />
                                        <asp:Label runat="server" ID="lblmarriageimg" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="PASSPORT FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("PASSPORT_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="passportfilelink" />
                                        <asp:Label runat="server" ID="lblpassportfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                 
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="VOTER ID FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("VOTERID_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="voteridfilelink" />
                                        <asp:Label runat="server" ID="lblvoteridfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="DRIVING LICENCE FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("DRIVINGLICENCE_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="drivinglicencelink" />
                                        <asp:Label runat="server" ID="lbldrivinglicence" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                 
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="SCHOOL TC FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("SCHOOL_TC_FILE") %>'  CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="schooltcfilelink" />
                                        <asp:Label runat="server" ID="lblschooltcfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                  
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="SCHOOL MARKS LIST" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("SCHOOL_MARKLIST") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="schoolmarksfilelink" />
                                        <asp:Label runat="server" ID="lblschoolmarksfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PERSON DISABILITY FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("PERSON_DESIBLITY_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="persondisabilityfilelink" />
                                        <asp:Label runat="server" ID="lblpersondisabilityfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PAN CARD FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("PANCARD_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="panfilelink" />
                                        <asp:Label runat="server" ID="lblpanfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                  
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CASTE CERTIFICATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("CASTE_CERTIFICATE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="castefilelink" />
                                        <asp:Label runat="server" ID="lblcastefile" Text="No File uploaded" ItemStyle-Width="120"></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RATION CARD FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("RATION_CARD_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="rationcardfilelink" />
                                        <asp:Label runat="server" ID="lblrationcardfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DIVORCE CERTIFICATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("DIVORCE_CERTIFICATE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="divorcefilelink" />
                                        <asp:Label runat="server" ID="lbldivorcefile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BANK DETAILS FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("BANK_DETAILS_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="bankdetailslink" />
                                        <asp:Label runat="server" ID="lblbankdetails" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                    
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="OTHER STUDY CERTIFICATE FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("OTHER_STUDY_CERTIFICATE_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="othercertlink" />
                                        <asp:Label runat="server" ID="lblothercert" Text="No File uploaded" ItemStyle-Width="120"></asp:Label>
                                    </b>  
                                  
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DEATH CERTIFICATE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("DEATH_CERTIFICATE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="deathlink" />
                                        <asp:Label runat="server" ID="lbldeathfile" Text="No File uploaded" ItemStyle-Width="120" ></asp:Label>
                                    </b>  
                                   
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="BACK RATION CARD FILE" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <b>
                                        <asp:LinkButton runat="server" Text="View File" href='<%# Eval("BACK_RATION_CARD_FILE") %>' CssClass="upload" ItemStyle-Width="120" Target="_blank" Visible="false" ID="backrationfilelink" />
                                        <asp:Label runat="server" ID="lblbackrationfile" Text="No File uploaded" ItemStyle-Width="120"></asp:Label>
                                    </b>  
                                  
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
                </div>
            </div>
            </div>
        </section>
      <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="../../Plugins/select2/select2.min.js"></script>
    <link href="../../Plugins/select2/select2.min.css" rel="stylesheet" />
     <script type="text/javascript">
         $(document).ready(function () {
             var htmlRow = $("#ContentPlaceHolder1_grdpendingdocs").find('tr')[1];
             var text = $(htmlRow).text();
             var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
             if (!IsNoRecords) {
                 $("#ContentPlaceHolder1_grdpendingdocs").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                     scrollX: true,
                 });
             }

         });

     </script>
</asp:Content>
