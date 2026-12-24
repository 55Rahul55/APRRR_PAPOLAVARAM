<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="SES_PYS_RemarksEdit.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.SES_PYS_RemarksEdit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }
        .remarks{
            width:98%;
            border-style:inset;
            border-width:5px;
            height:100px;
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
                 
                
                 <div class="formmainheading1">
                     <h5 style="text-align: center; color: white">HHS Family Member Wise Remarks </h5>
                 </div>
                 <br />
               
               
                <asp:HiddenField runat="server" ID="hnduserid" />
                 
                          
                   <div class="row">
                       <asp:GridView runat="server" ID="familygrid" 
                        ShowHeaderWhenEmpty="true" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " OnRowCommand="familygrid_RowCommand"   >
                       <Columns>
                          <asp:TemplateField HeaderText="HHSID" >
                               <ItemTemplate>
                                   <asp:Label runat="server" Text='<%#Eval("HOUSEHOLD_ID") %>' ID="lblhhsid" ></asp:Label>
                                 <%--  <asp:HiddenField runat="server" ID="hdnheadofthefamily" Value='<%#Eval("headoffamilyValue") %>'  />--%>
                                    <asp:HiddenField runat="server" ID="lblfamilymemberid" Value='<%# Eval("FamilymemberID") %>' />
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField HeaderText=" MEMBER NAME" ItemStyle-HorizontalAlign="left" >
                               <ItemTemplate>                         
                                     <asp:Label runat="server" Text='<%#Eval("Name") %>' ID="lblname" ></asp:Label>
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField HeaderText="MEMBER FATHER NAME" ItemStyle-HorizontalAlign="left" >
                               <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("FATHER_NAME") %>' ID="lblfathername" ></asp:Label>
                                  
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="DATE OF BIRTH" >
                               <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("DATEOFBIRTH") %>' ID="lbldob" ></asp:Label>
                                  
                               </ItemTemplate>
                           </asp:TemplateField>
                          <%--  <asp:TemplateField HeaderText="FAMILY MEMBER ID" >
                               <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("FamilymemberID") %>' ID="lblfamilymemberid" ></asp:Label>
                                  
                               </ItemTemplate>
                           </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="ROWID" Visible="false" >
                               <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("ROWID") %>' ID="lblrowid" ></asp:Label>
                                  
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="AADHAR" >
                               <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("AADHAR") %>' ID="lblaadhar" ></asp:Label>
                                  
                               </ItemTemplate>
                           </asp:TemplateField>
                            <asp:TemplateField HeaderText="INDIVIDUAL FAMILY REMARKS" >
                               <ItemTemplate>
                                    <asp:Label runat="server" Text='<%#Eval("FAMILY_REMARKS") %>' ID="lblremarks"  Visible="true"></asp:Label>
                                   <asp:TextBox runat="server" Text='<%#Eval("FAMILY_REMARKS") %>' ID="txtremarks" CssClass="remarks" Visible="false" TextMode="MultiLine"></asp:TextBox>
                               </ItemTemplate>
                               
                           </asp:TemplateField>
                          <asp:TemplateField HeaderText="ACTION" ItemStyle-HorizontalAlign="center" HeaderStyle-HorizontalAlign="Center"
                                ControlStyle-Font-Size="Small" HeaderStyle-Font-Size="Small" ItemStyle-Width="120">
                                <ItemTemplate>
                                    <asp:Button runat="server" ID="btnedit" CssClass="btn btn-primary" Text="Edit" CommandArgument="<%#Container.DataItemIndex %>"
                                        CommandName="EditRemarks" Visible="true" />
                                    <asp:Button runat="server" ID="btnsubmit" CssClass="btn btn-success" Text="Submit" CommandArgument="<%#Container.DataItemIndex %>"
                                        CommandName="SubmitRemarks" Visible="false"  />
                                    <br />
                                    <asp:Button runat="server" ID="btncancel" CssClass="btn btn-danger" Text="Cancel" CommandArgument="<%#Container.DataItemIndex %>"
                                        CommandName="CancelRemarks" Visible="false"  />

                                </ItemTemplate>

                            </asp:TemplateField>
                            
                           <%-- <asp:ButtonField ButtonType="Button"  CommandName="AddRow" Text="Add" ControlStyle-CssClass="btn btn-success" HeaderText="Action" />        
                                  
                           <asp:ButtonField ButtonType="Button"  CommandName="Deletehead" Text="Delete" ControlStyle-CssClass="btn btn-danger" HeaderText="Action" />         --%>
                                               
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
                    </div>
                 <br />
                                        
                 
             </div>
         </div>
         </section>
      <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script type="text/javascript" src="/APRRPACK/assets/bootstrap.min.js"></script>
    <link rel="stylesheet" href="/APRRPACK/assets/css/buttons.dataTables.min.css" />
    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
      <script type="text/javascript">
        $(document).ready(function () {
            var htmlRow = $("#ContentPlaceHolder1_familygrid").find('tr')[1];
            var text = $(htmlRow).text();
            var IsNoRecords = text.indexOf("No Records") > 0 ? true : false;
            if (!IsNoRecords) {
                $("#ContentPlaceHolder1_familygrid").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable({
                    scrollX: true
                });
            }
                      

        });

      </script>
</asp:Content>
