<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="PYS_FAMILY_MEMBERS_DETAILS_EDIT.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.PYS_FAMILY_MEMBERS_DETAILS_EDIT" %>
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
          }
         .buttons{
            float:inherit;
        }
        .dt-buttons {
            float: right;
            text-align:right;
            margin-left: 900px;
        }
       
     
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <section class="contact-box" style="background: #fff;">
         <div class="container" style="text-align: center">
             <div class="card-style1" runat="server" id="divproforma">
                 <div class="row">
                     <div class="col-md-5">
                         <h5 class="formmainheading" style="text-align: center">Family HHS ID
                            <asp:Label ID="lblhhsid" Style="color: sandybrown;" runat="server"></asp:Label>
                         </h5>
                     </div>
                     <div class="col-md-6"></div>
                     <div class="col-sm-1">
                         <asp:Button ID="btnback" runat="server" Text="Back" CssClass="btn btn-info pull-right" Style="padding: 5px; width: 98%;" OnClick="btnback_Click" />
                     </div>
                 </div>
                 <asp:HiddenField runat="server" ID="hdnHHSID" />
                 <asp:HiddenField runat="server" ID="hdnHeadList" />
                  <asp:HiddenField runat="server" ID="hdnMarriedStatus"/>
                  <asp:HiddenField runat="server" ID="hdnisself"/>
                 <div class="formmainheading1">
                     <h5 style="text-align: center; color: white">Family  Member Details  </h5>
                 </div>
                 <br />
                 <div class="col-md-5">
                <asp:Label ID="lblheaddropdown" runat="server" Text="Head of the Family" style="font-weight:bold"></asp:Label>
                 <asp:DropDownList ID="ddlhead" runat="server" CssClass="form-control" ></asp:DropDownList></div>  
                 <br />
                  <asp:Button ID="btnheadsave" runat="server" Text="Add" CssClass="btn btn-success" OnClick="btnheadsave_Click" /><br /><br />
                       <asp:GridView runat="server" ID="headsavegrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " OnRowDataBound="headsavegrid_RowDataBound" OnRowCommand="headsavegrid_RowCommand" >
                       <Columns>
                          <asp:TemplateField HeaderText="Head of the Family" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("headoffamily") %>' ID="lblheadoffamily" ></asp:Label>
                                   <asp:HiddenField runat="server" ID="hdnheadofthefamily" Value='<%#Eval("headoffamilyValue") %>'  />
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField HeaderText="Relation" >
                               <ItemTemplate>                         
                                     <asp:DropDownList ID="ddlRelation"  runat="server" CssClass="form-control"></asp:DropDownList>
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField HeaderText="Relation to Member" >
                               <ItemTemplate>
                                   
                                   <asp:DropDownList ID="ddlrelationmember" runat="server" CssClass="form-control"></asp:DropDownList>
                               </ItemTemplate>
                           </asp:TemplateField>
                          
                            <asp:ButtonField ButtonType="Button"  CommandName="AddRow" Text="Add" ControlStyle-CssClass="btn btn-success" HeaderText="Action" />        
                                  
                           <asp:ButtonField ButtonType="Button"  CommandName="Deletehead" Text="Delete" ControlStyle-CssClass="btn btn-danger" HeaderText="Action" />         
                                               
                       </Columns>
                       <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066"  />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                 <br />
                                          
                 <br />
                   <asp:GridView runat="server" ID="familydeteditgrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " OnRowCommand="familydeteditgrid_RowCommand1"  >
                       <Columns>
                           
                          <asp:TemplateField HeaderText="Family Member" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("FamilyMember") %>' ID="lblFamilyMemberText" ></asp:Label>
                                   <asp:HiddenField runat="server" ID="hdnFamilyMember" Value='<%#Eval("FamilyMemberValue") %>'  />
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="Relation" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("Relation") %>' ID="lblRelationText" ></asp:Label>
                                   <asp:HiddenField runat="server" ID="hdnRelation" Value='<%#Eval("RelationValue") %>'  />
                               </ItemTemplate>
                           </asp:TemplateField>   
                           <asp:TemplateField HeaderText="Relation to Member" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("RelationtoFamilyMember") %>' ID="lblRelationtoMemberText" ></asp:Label>
                                   <asp:HiddenField runat="server" ID="hdnRelationtoMember" Value='<%#Eval("RelationtoFamilyMemberValue") %>'  />
                                   
                               </ItemTemplate>
                           </asp:TemplateField>

                           <asp:ButtonField ButtonType="Button"  CommandName="DeleteRow" Text="Delete" ControlStyle-CssClass="btn btn-danger" HeaderText="Action"/>                           
                       </Columns>
                       <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066"  />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                 <br />
                
                 <br />
                 <div class="col-md-12" runat="server" id="divSave">
                     <asp:Button ID="btnsave" runat="server" Text="Save" Style="text-align: center" CssClass="btn btn-success" OnClick="btnsave_Click"/>
                 </div>
                 <br />
             </div>
         </div>
         </section>

   <%--  <script type="text/javascript">

         function onddlhead(e) {

             //age = parseInt(age);

             //if (age < 17) {
             //    alert("You are under 17 years old")
             //} else {
             //    alert("You are under 17 years old or older")
             //}
             alert(e.substring(0,2));
         }
     </script>--%>
     
</asp:Content>
