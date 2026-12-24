<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="TAH_PetitionReport_Approve.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.TAH_PetitionReport_Approve" %>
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

            .card-style1 {
            padding:0px !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
                
            <div class="card-style1" runat="server" id="divproforma">
               <div class="row">
                   <div class="col-md-8"></div>
                   <div class="col-md-4">
                      <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" Style="height: 40px" OnClick="btnback_Click"/>
                       </div>
                </div>
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Petition Head Details</h5>
                </div>
                
                 <asp:HiddenField ID="hdnuserid" runat="server" />
                <asp:HiddenField ID="hdnPetitionHabitationID" runat="server" />
                <div class="" runat="server" id="divnew" style="overflow: auto">
                    <asp:GridView runat="server" ID="tahpetitionreportgrid1" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered "
                        HorizontalAlign="Center" ShowFooter="false" >
                        <Columns>
                            <asp:TemplateField HeaderText="PETITION ID" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">

                                <ItemTemplate>
                                    <asp:Label ID="lblpetitionid" Text='<%# Eval("PetitionID")  %>' runat="server"></asp:Label>
                                </ItemTemplate>

                            </asp:TemplateField>
                         

                            <asp:TemplateField HeaderText="HABITATION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblhabitname" Text='<%# Eval("HABITATION_NAME") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PETITION HHSID" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                     <asp:Label runat="server" ID="lblpetitionhhsid" Text='<%# Eval("Petition_HHSID") %>'   CommandArgument='<%# Eval("Petition_HHSID") %>' CommandName="GetHeadDetails" ItemStyle-Width="120"></asp:Label>
                              

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PETITION AADHAR" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblpetaadhar" Text='<%# Eval("Petition_Aadhar") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PETITION NAME" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblpetname" Text='<%# Eval("Petition_Name") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PETITION REMARKS" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblpetremarks" Text='<%# Eval("Petition_Remarks") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PETITION SUPPORTING DOCUMENT" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                
                                     <asp:LinkButton runat="server" Text="View Attachment" href='<%# Eval("Petition_Supporting_Document") %>' ItemStyle-Width="120" Target="_blank" />
                                </ItemTemplate>

                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="REQUESTED BY" ItemStyle-HorizontalAlign="left" HeaderStyle-HorizontalAlign="Center"
                                ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblcreate" Text='<%# Eval("Created_By") %>' ItemStyle-Width="120"></asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>
                             
                        </Columns>
                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <%-- <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <%--<FooterStyle BackColor="#074a86" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />--%>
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
                 <div class="formmainheading1">
                    <h5 style="text-align: center; color: white">Petition Member Details                    
                    </h5>
                </div>
                 <asp:HiddenField ID="hdnpetitionid" runat="server" />
                 <asp:HiddenField ID="hdnpetitionhhsid" runat="server" />
                <div class=" " runat="server" id="div1">
                    <asp:GridView runat="server" ID="tahpetitionreportgrid2" ShowHeaderWhenEmpty="true"
                        Width="100%" AutoGenerateColumns="false" class="table table-bordered"
                        HorizontalAlign="Center" ShowFooter="false">
                        <Columns>
                            <asp:TemplateField HeaderText="FAMILY MEMBER NAME">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("FamilyMemberName") %>' ID="lblFamnane"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="FAMILY MEMBER AADHAR">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("FamilyMember_Aadhar") %>' ID="lblFamaadhar"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="RELATION">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("Relation_Name") %>' ID="lblHeadRelationText"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="REQUESTED BY">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("Created_By") %>' ID="lblRelationtohead"></asp:Label>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="REQUESTED DATE">
                                <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("Created_Date") %>' ID="lblRelationtoheadofthefam"></asp:Label>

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
                <div class="row" runat="server" id="EnteringDetailsdiv">                   
                     <asp:Label ID="lblremarks" Enabled="true" runat="server" style="font-weight: bold;text-align:left"> Remarks </asp:Label>
                    <div class="col-sm-10">                                           
                        <asp:TextBox ID="txtremarks" runat="server" TextMode="MultiLine" Height="50%" CssClass="form-control" MaxLength="5000" oninput="updatecharcount()" ></asp:TextBox>
                        <asp:Label ID="lblcount" runat="server"></asp:Label>
                    </div>
                    <div class="col-sm-1" runat="server" id="divapprove_frwd">
                        <div style="text-align: right;">                           
                            <asp:Button runat="server" ID="btnapprove" Text="Approve" CssClass="btn btn-success pull-Center"
                                Font-Bold="true" OnClick="btnapprove_Click" />
                        </div>
                    </div>
                    <div class="col-sm-1" runat="server" id="divreject">
                        <div style="text-align: right;">                          
                            <asp:Button runat="server" ID="btnreject" Text="Reject" CssClass="btn btn-danger pull-Center"
                                Font-Bold="true" OnClick="btnreject_Click" />
                        </div>
                    </div>
                  </div>
                <div class="row" runat="server" id="displaystatus" visible="false">
                    <div class="col-md-4">
                         <asp:label id="status" runat="server" text="Tahsildar status" font-bold="true"></asp:label>
                         <asp:label id="lblstatus" runat="server" ></asp:label>
                    </div>
                      <div class="col-md-4">
                         <asp:label id="remarks" runat="server" text="Tahsildar Remarks"  font-bold="true"></asp:label>
                           <asp:label id="lbelremarks" runat="server"></asp:label>
                    </div>
                      <div class="col-md-4">
                         <asp:label id="createddate" runat="server" text="Date" font-bold="true"></asp:label>
                           <asp:label id="lblcreateddate" runat="server"></asp:label>
                    </div>
                   
                </div>
                 <div class="row" runat="server" id="displayRROstatus" visible="false">
                    <div class="col-md-4">
                         <asp:label id="RROstatus" runat="server" text="RRO Status" font-bold="true"></asp:label>
                         <asp:label id="lblRROstatus" runat="server" ></asp:label>
                    </div>
                      <div class="col-md-4">
                         <asp:label id="RROremarks" runat="server" text="RRO Remarks"  font-bold="true"></asp:label>
                           <asp:label id="lblRROremarks" runat="server"></asp:label>
                    </div>
                      <div class="col-md-4">
                         <asp:label id="RROcreateddate" runat="server" text="Date" font-bold="true"></asp:label>
                           <asp:label id="lblRROcreateddate" runat="server"></asp:label>
                    </div>
                   
                </div>

                </div>
           
            </div>
            
          

        
    </section>  
 
       <script type="text/javascript">
        function updatecharcount() {
            var textbox = document.getElementById('<%=txtremarks.ClientID%>');
            var charcount = textbox.value.length;
            var remaining = 5000 - charcount;
            var label = document.getElementById('<%=lblcount.ClientID%>');
            label.innerText = remaining + " Characters Remaining";
       }
        </script> 
</asp:Content>

