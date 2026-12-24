<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_PYS_FAMILY_MEMBERS_DETAILS_EDIT.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_PYS_FAMILY_MEMBERS_DETAILS_EDIT" %>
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
                   <asp:HiddenField runat="server" ID="hdnHHSID"/>
                 <asp:HiddenField runat="server" ID="hdnDOB"/>
                 <asp:HiddenField runat="server" ID="hdnMarriedStatus"/>
                  <asp:HiddenField runat="server" ID="hdnisself"/>
             
                
                   <div class="formmainheading1">
                     <h5 style="text-align: center; color: white">Family  Member Details                              
                     </h5>
                 </div><br />
                  <asp:GridView runat="server" ID="gdvFamilyDetails" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered "  >
                       <Columns>
                          <asp:TemplateField HeaderText="HOUSEHOLD ID">
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("HouseHold_ID") %>' ID="lblHouseholdID" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="NAME" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("NAME") %>' ID="lblName" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>   
                           <asp:TemplateField HeaderText="FATHER NAME" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("Father_Name") %>' ID="lblFatherName" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField HeaderText="DATE OF BIRTH" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("DATEOFBIRTH") %>' ID="lblDob" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="GENDER" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("GENDER") %>' ID="lblGender" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="MARRIED STATUS" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("MARRIED_STATUS") %>' ID="lblMarriedStatus" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="AADHAR" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("AADHAR") %>' ID="lblAadhar" ></asp:Label> 
                               </ItemTemplate>
                           </asp:TemplateField>
                           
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
                 <table class="table table-bordered" >
                     <thead class="thead-dark" >
                         <tr >
                             <th>
                      <asp:Label ID="lblfamilydropdown" runat="server" Text="Family Member" style="font-weight:bold;font-size:15px;"></asp:Label>
                             </th>
                             <th>
                    <asp:Label ID="lblreldropdown" runat="server" Text="Relation" style="font-weight:bold;font-size:15px;" ></asp:Label>
                             </th>
                             <th>
                   <asp:Label ID="lblrelationdropdown" runat="server" Text="Relation to member" style="font-weight:bold;font-size:15px;"></asp:Label>
                             </th>
                             <th>
                                   <asp:Label ID="lblaction" runat="server" Text="Action" style="font-weight:bold;font-size:15px;"></asp:Label>
                             </th>
                         </tr>
                     </thead>
                     <tbody>
                         <tr>
                              <td>
                       <asp:DropDownList ID="ddlFam" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlFam_SelectedIndexChanged"></asp:DropDownList>
                             </td>
                              <td>
                       <asp:DropDownList ID="ddlRel" runat="server" CssClass="form-control"></asp:DropDownList>
                             </td>
                             <td>
                       <asp:DropDownList ID="ddlrelationtomember" runat="server" CssClass="form-control"></asp:DropDownList>
                             </td>
                             <td>
                             <asp:Button ID="btnadd" runat="server" Text="Add" CssClass="btn btn-success" OnClick="btnadd_Click" />
                             </td>
                         </tr>
                     </tbody>
                 </table>                             
                 <br />
                   <asp:GridView runat="server" ID="familydeteditgrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " OnRowCommand="familydeteditgrid_RowCommand"  >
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
                                   <asp:HiddenField runat="server" ID="hdnselfstatus" Value='<%#Eval("ISSelf") %>'  />
                               </ItemTemplate>
                           </asp:TemplateField>

                           <asp:ButtonField ButtonType="Button" CommandName="DeleteRow" Text="Delete" ControlStyle-CssClass="btn btn-danger" HeaderText="Action"/>                           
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
                 <div class="col-md-12">
                     <asp:Button ID="btnsave" runat="server" Text="Save" Style="text-align: center" CssClass="btn btn-success" OnClick="btnsave_Click" />
                   
                 </div>
                 <br />
             </div>
         </div>
         </section>
 

</asp:Content>


      

      

      

     