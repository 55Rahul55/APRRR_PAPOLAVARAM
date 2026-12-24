<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="AbstractofhabitationsocialstatusNew_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.AbstractofhabitationsocialstatusNew_V3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        /*th, td {
            border-right: 1px solid #aaa;
        }*/
        /*radio button desgin start*/
        .aspNetDisabled input{
            margin-right:2px;

        }
        .aspNetDisabled{
            opacity:1;
            background:#ededed;
        }
        .table tbody tr td:nth-child(3) table tbody tr td span,
        .table tbody tr td:nth-child(4) table tbody tr td span{
            padding:5px 10px;
        }
        .table tbody tr td:nth-child(3) table tbody tr td span input,
        .table tbody tr td:nth-child(4) table tbody tr td span input{
            margin-right:2px;
        }
        .table tbody tr td:nth-child(3) table,
        .table tbody tr td:nth-child(4) table{
            border-collapse:initial;
            padding:2px 5px;
        }
        /*radio button desgin end*/
        table tbody tr td input {
            width: auto !important;
        }  

        .buttons {
            float: inherit;
        }
       
      
        #ContentPlaceHolder1_rblIsHabitationScheduledArea tbody {
            display: flex;
            margin-top: 10px;
        }

            #ContentPlaceHolder1_rblIsHabitationScheduledArea tbody tr {
                margin-left: 10px;
            }

                #ContentPlaceHolder1_rblIsHabitationScheduledArea tbody tr:nth-child(2) {
                    background: none !important;
                }

        #ContentPlaceHolder1_rblIsEntireRelocation tbody {
            display: flex;
            margin-top: 10px;
        }

        #ContentPlaceHolder1_rblIsEntireRelocation tbody tr {
                margin-left: 10px;
         }

       #ContentPlaceHolder1_rblIsEntireRelocation tbody tr:nth-child(2) {
                    background: none !important;
         }
        .gvAltRow td:first-child {
            display: none;
        }
          .gvHeader table thead th:first-child {
            display: none;
        }
           #ContentPlaceHolder1_grdhabitationnew tbody tr:first-child{
              display:none;
          }
             #ContentPlaceHolder1_grdhabitationnew tbody tr:nth-child(odd){
              display:none;
          }
               #ContentPlaceHolder1_grdhabitationnew tbody tr td tbody tr{
              display:block !important;
          }
              .card-style1 {
 padding: 0px !important;
}
          table.table.table-bordered{
              margin-bottom:0px;
          }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%-- <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>

    <section class="contact-box" style="background: #fff;">
        <div class="container" style="text-align: center">
            <div class="card-style1" runat="server" id="div1">
                <div class="formmainheading1">
                    <h5 style="text-align: center; color: white;margin-bottom:0px;">Habitation - Scheme Generation                                    
                    </h5>
                </div> 
                <asp:HiddenField runat="server" ID="hnduserid" />
                <asp:HiddenField runat="server" ID="hdndistrictID" />
                <asp:HiddenField runat="server" ID="hdnmandalID" />
                 
                <div class="" runat="server" id="div2" style="overflow: auto">
                   <asp:GridView ID="grdhabitationnew" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
                        AutoGenerateColumns="false" class="table table-bordered " 
                        HorizontalAlign="Center" ShowFooter="true"    OnRowDataBound="grdhabitationnew_RowDataBound" OnRowCommand="grdhabitationnew_RowCommand" >
                        <%-- <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                        <Columns>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    <thead>
                                        <tr>
                                          
                                            <th style="display: none"></th>
                                            <th rowspan="2">S.No</th>
                                             <th rowspan="2">Habitation</th>
                                     <th rowspan="2">Is this habitation Scheduled Area?</th>
                                    <th rowspan="2">Household allotment within the District</th>
                                    <th colspan="3">PDFs</th>
                                    <th rowspan="2">Action</th>
                                        </tr>
                                        <tr>
                                              <th >Others</th>
                                             <th >SC</th>
                                             <th >ST</th>
                                        </tr>
                                   
</thead>
                                </HeaderTemplate>
                                <ItemTemplate>


<tr>

     <td style="text-align: center">
        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" ItemStyle-HorizontalAlign="Center" />
      </td>
   
    <td style="text-align: left">
        <asp:Label ID="lblhabitation" Text='<%# Eval("HABITATION_NAME")  %>' runat="server"></asp:Label>
                                    <asp:HiddenField runat="server" ID="hdnHabitationID" Value='<%# Eval("HABITATION_ID")  %>'  />

    </td>
    <td>
 <asp:RadioButtonList runat="server" ID="rblIsHabitationScheduledArea" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Y" Text="Yes" style="font-weight: bold">Yes</asp:ListItem>
                                        <asp:ListItem Value="N" Text="No" style="font-weight: bold">No</asp:ListItem>
                                    </asp:RadioButtonList>
    </td>
    <td>
         <asp:RadioButtonList runat="server" ID="rblIsEntireRelocation" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1" Text="Yes" style="font-weight: bold">Yes</asp:ListItem>
                                        <asp:ListItem Value="0" Text="No" style="font-weight: bold">No</asp:ListItem>
                                    </asp:RadioButtonList>
    </td>
    <td style="text-align: right">
          <asp:Label runat="server" ID="lblothercaste" Text='<%# Eval("Oth_PDFs") %>' ItemStyle-Width="120"></asp:Label>
    </td>
    <td style="text-align: right">
          <asp:Label runat="server" ID="lblsccaste" Text='<%# Eval("SC_PDFs") %>' ItemStyle-Width="120"></asp:Label>
    </td>
    <td style="text-align: right">
          <asp:Label runat="server" ID="lblstcaste" Text='<%# Eval("ST_PDFs") %>' ItemStyle-Width="120"></asp:Label>
    </td>
    <td>
          <asp:Button runat="server" ID="btngenerate" CssClass="btn btn-success" Text="View Scheme" CommandArgument="<%#Container.DataItemIndex %>"
                                    CommandName="viewscheme"/>
    </td>
</tr>



                                </ItemTemplate>
                                <FooterTemplate>
<tr style="background: #003f6f; color: #fff; text-align: center;">
  
    <th rowspan="1" class="text-center">
    </th>
  
    <th>
         <asp:Label ID="lblhabittotalcnt" Text="Total" runat="server"></asp:Label>
    </th
    <th></th>
    <th></th>
     <th></th>
    <th style="text-align: right">
         <asp:Label ID="lblothercastecnt" Text="" runat="server"></asp:Label>
    </th>
    <th style="text-align: right">
         <asp:Label ID="lblsccastecnt" Text="" runat="server"></asp:Label>
    </th>
    <th style="text-align: right">
         <asp:Label ID="lblstcastecnt" Text="" runat="server"></asp:Label>
    </th>
    <th></th>
</tr>


                                </FooterTemplate>
                            </asp:TemplateField>
                           


                        </Columns>
                        
                      
                        <%-- <FooterStyle BackColor="White" ForeColor="#000066" HorizontalAlign="right" VerticalAlign="Middle" />--%>
                        <FooterStyle BackColor="#006699" ForeColor="White" HorizontalAlign="right" VerticalAlign="Middle" />
                        <HeaderStyle BackColor="#074a86" Font-Bold="True" ForeColor="White"  CssClass="gvHeader" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView> 

                </div>
           <%--<button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#exampleModal"> Modal</button>--%>
                <!-- Button trigger modal --> 
<!-- Modal -->
<div class="modal fade" id="exampleModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog">
    <div class="modal-content">
      <div class="modal-header" style="padding:8px 10px; background:#ff7880" >
        <h1 class="modal-title fs-5" id="exampleModalLabel">Warning!!!</h1>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
      </div>
      <div class="modal-body" style="padding:8px 10px">
         <h5>Your Digital Token password is about to expire.</h5>
      </div> 
    </div>
  </div>
</div>
            </div>
        </div>

    </section>

    <script type="text/javascript" src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRRPACK/assets/bootstrap/jquery.min.js"></script>

    <script src="/APRRPACK/assets/DataTables/datatables.min.js"></script>
    <script src="../../Styles/Datatables/jquery.table2excel.min.js"></script>

    <script src="/APRRPACK/Styles/Datatables/dataTables.buttons.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/jszip.min.js"></script>
    <script src="/APRRPACK/Styles/Datatables/buttons.html5.min.js"></script>
   
</asp:Content>
