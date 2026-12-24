<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tables.aspx.cs" EnableEventValidation="false" Inherits="APRR_PAPOLAVARAM.Views.SeS.Tables" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>
        table ,th,td{
            border:1px  solid;
            border-collapse:collapse;
            border-color:black;
            font-family:Verdana;
           
        }
    </style>
    
   <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
           <%--   Dynamic delete ki logic
             //GridViewRow row = (sender as LinkButton).NamingContainer as GridViewRow;
            //string Rowid = (row.FindControl("lblrownumber") as Label).Text;
            //DataTable dtDelete = ViewState["RRData"] as DataTable;
            //dtDelete.Rows.RemoveAt(row.RowIndex);
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "Message('Success','Deleted Successfully','success');", true);
            //ViewState["RRData"] = dtDelete;--%>
    <h2 style="text-align:center;">Table 4</h2>
        <table border="1" width="50%" align="center" cellpadding="3" cellspacing="0">
            <thead>
                <tr>
                    <th >S.No.</th>
                    <th >Component </th>
                    <th >Total Area Required (In Acs.) </th>
                    
                </tr>
                <tr>
                    <td>1</td>
                    <td>Housing</td>
                    <td>13.08</td>
                </tr>
                <tr>
                    <td>2</td>
                    <td>Residential basic & Social amenities</td>
                    <td>10.00</td>
                </tr>
                <tr>
                    <td>3</td>
                    <td>Land to Land</td>
                    <td>0.08</td>
                </tr>
                 <tr >
                    <td colspan="2" style="text-align:center"><b>Total</b></td>
                    <td> <b>23.08</b></td>
                </tr>

            </thead>
        </table>
    </div>
       <div>
            <h2 style="text-align:center;">Table 5</h2>
             <table border="1" width="50%" align="center" cellpadding="3" cellspacing="0">
                 <thead>
                     <tr>
                         <th>Sl.No</th>
                         <th>Component</th>
                          <th>Unit</th>
                          <th>Quantity</th>
                          <th>Rate(in Lakhs)</th>
                          <th>Total (4x56)in Lakhs</th>
                          <th>Remarks</th>
                     </tr>
                     <tr >
                         <td>1</td>
                         <td>2</td>
                          <td>3</td>
                          <td>4</td>
                          <td>5</td>
                          <td>6</td>
                          <td>7</td>
                     </tr>
                     <tr>
                         <td>1</td>
                         <td colspan="6">Choice of Annuity</td>
                     </tr>
                      <tr>
                          <td>a.</td>
                         <td>Onetime Payment of Rs.5.00 Lakhs Per family</td>
                         <td>Number</td>
                          <td>558</td>
                          <td>5.00</td>
                          <td>2790.00</td>
                          <td rowspan="3">One of these may be chosen by PDF</td>
                     </tr>
                     <tr>
                          <td>b.</td>
                         <td>Rs.0.02L per family per month for 20 Years</td>
                         <td>Number</td>
                          <td>-</td>
                          <td>-</td>
                          <td>-</td>
                     </tr>
                     <tr>
                          <td>c.</td>
                         <td>Skill Development/ Self Employement</td>
                         <td>Number</td>
                          <td>-</td>
                          <td>-</td>
                          <td>-</td>
                     </tr>
                       <tr>
                          <td>2</td>
                         <td>Subsistence grant for a period of one year</td>
                         <td>per family/month for one year</td>
                          <td>562</td>
                          <td>0.36</td>
                          <td>202.32</td>
                          <td ></td>
                     </tr>
                     <tr>
                          <td>3</td>
                         <td>Cattle shed/Petty Shop</td>
                         <td>Number</td>
                          <td>-</td>
                          <td>-</td>
                          <td>-</td>
                         <td></td>
                     </tr>
                     <tr>
                          <td>4</td>
                         <td>Additional amount for SC/STs</td>
                         <td>Number</td>
                          <td>562</td>
                          <td>0.36</td>
                          <td>281.00</td>
                         <td></td>
                     </tr>
                     <tr>
                          <td>5</td>
                         <td>Transportation Cost</td>
                         <td>Number</td>
                          <td>562</td>
                          <td>0.36</td>
                          <td>281.00</td>
                         <td></td>
                     </tr>
                     <tr>
                          <td>6</td>
                          <td>One Time Resettlement allowance</td>
                         <td>Number</td>
                          <td>562</td>
                          <td>0.36</td>
                          <td>281.00</td>
                         <td></td>
                     </tr>
                     <tr>
                         <td colspan="7" style="text-align:center;" ><b>Total(I)</b></td>
                     </tr>
                     <tr>
                          <td>7</td>
                          <td>Other (if any)(II)</td>
                         <td>Number</td>
                          <td></td>
                          <td></td>
                          <td></td>
                         <td>Specify the Details of the Component</td>
                     </tr>
                     <tr>
                         <td colspan="7" style="text-align:center;" ><b>Grand Total(I+II)</b></td>
                     </tr>
                 </thead>
             </table>
    
       
    </div>
        <div>
            <h2 style="text-align:center;">Table 6</h2>
            <table border="1" width="80%" align="center" cellpadding="3" cellspacing="">
                <thead>
                <tr>
                    <th>S.No.</th>
                    <th>Item of work </th>
                    <th>As per Draft R&R Scheme w.r.t Schedule II & III (In Rs.Lakhs.) </th>
                    <th>Remarks</th>
                </tr>
                <tr>
                    <td>1</td>
                    <td>Construction of Housing (220 BCs PDFs)@ Rs. 3.55 Lakhs</td>
                    <td>781.00</td>
                    <td></td>
                </tr>
                <tr>
                    <td>2</td>
                    <td colspan="3">INFRASTRUCTURE WORKS & PROVISIONS*
                        <br />
                        (All items specified in III Schedule of the RFCT LLAR Act,2013 need to be provided)
                    </td>
                  

                </tr>
                <tr>
                    <td>i</td>
                    <td>jungle Clearance with cutting of Trees</td>
                    <td>4.42</td>
                    <td></td>
                </tr>
                <tr>
                    <td>ii</td>
                    <td>Fixation of demarcation of Stones to the plots,Painting etc.</td>
                    <td>5.29</td>
                    <td></td>
                </tr>
                <tr>
                    <td>iii</td>
                    <td>Land Leveling</td>
                    <td>129.8</td>
                    <td></td>

                </tr>
                <tr>
                    <td>iv</td>
                    <td>CC Side roads</td>
                    <td>432.7</td>
                    <td></td>

                </tr>
                <tr>
                    <td>v</td>
                    <td>CC Drains</td>
                    <td>262</td>
                    <td></td>

                </tr>
                <tr>
                    <td>vi</td>
                    <td>Slab  Culverts</td>
                    <td>65</td>
                    <td></td>
                </tr>
                <tr>
                    <td>vii</td>
                    <td>Seigniorage,GST,Misc.etc.,</td>
                    <td>-</td>
                    <td></td>
                </tr>
                <tr>
                    <td>viii</td>
                    <td>Electrification including individual meters</td>
                    <td>66</td>
                    <td></td>
                </tr>
                <tr>
                    <td>ix</td>
                    <td>Water Facility with internal and External<br />
                        source and pumpsets and distribution</td>
                    <td>110</td>
                    <td></td>
                </tr>
                <tr>
                    <td>x</td>
                    <td>Construction School building with Kitchen
                        <br />Shed,toilet block and provided 9 amenities of Nadu-Nedu
                    </td>
                    <td>160</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xi</td>
                    <td>Construction Anganwadi Center</td>
                    <td>20</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xii</td>
                    <td>Construction of Grama Sachivalayam/Grama Panchayat Building</td>
                    <td>71</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xiii</td>
                    <td>Construction Community Hall</td>
                    <td>23</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xiv</td>
                    <td>Community Hall/ Library/<br />
                        Youth recreation</td>
                    <td>15</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xv</td>
                    <td>Construction Temples</td>
                    <td>32</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xvi</td>
                    <td>Provision for shopping complex in 500 Sft<br />
                        (Provision Store, Fancy store,First Aid center,Tea stall etc.., )</td>
                    <td>39</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xvii</td>
                    <td>Provision for playground, youth center</td>
                    <td>15</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xviii</td>
                    <td>Provision for Burial Ground</td>
                    <td>20</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xix</td>
                    <td>Park and Greenery</td>
                    <td>10</td>
                    <td></td>
                </tr>
                <tr>
                    <td>xx</td>
                    <td>Fencing</td>
                    <td>5</td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td><b>Total Infrastructure</b></td>
                    <td><b>1485.21</b></td>
                    <td></td>
                </tr>
                <tr>
                    <td>3</td>
                    <td><b>Taxes & Provisions</b></td>
                    <td>147.80</td>
                    <td></td>
                </tr>
                <tr>
                    <td></td>
                    <td><b>GRAND TOTAL(1+2+3):</b></td>
                    <td><b>2414.01</b></td>
                    <td></td>
                </tr>
                    </thead>
            </table>
        </div>
        <br />
        <br />
        <div>
            <h2 style="text-align:center;">Table 7</h2>
            <table border="1" width="50%" align="center" cellpadding="3" cellspacing="0">
                 <tr>
                    <th >S.No.</th>
                    <th >Description </th>
                    <th >Amount (In Rs.Lakhs.) </th>
                    
                </tr>
                <tr>
                    <td>1</td>
                    <td>Land Acquistion for development for R&R Colony 23.08 Acres@20 Lakhs per Acre</td>
                    <td>461.60</td>
                </tr>
                <tr>
                    <td>2</td>
                    <td>Housing and Infrastructure Cost as Per Schedule II &III of RFCT LARR ACt,2013(including taxes)</td>
                    <td>1633.01</td>
                </tr>
                <tr>
                    <td>3</td>
                    <td>Payment of Compensation as per Schedule II(Excluding Housing Cost)</td>
                    <td>2181.20</td>
                </tr>
                <tr>
                    <td>4</td>
                    <td>Special grant (One time)if any</td>
                    <td>13.08</td>
                </tr>
                <tr>
                    <td>5</td>
                    <td>Land to Land:220 X 10.50 Lakhs/Acs.</td>
                    <td></td>
                </tr>
                 <tr>
                    <td>a</td>
                    <td>No.of Families opted for land to Land(160 nos.)</td>
                    <td></td>
                </tr>
                 <tr>
                    <td>b</td>
                    <td>Total extent required for providing Land to Land:Acs.220.00 cts</td>
                    <td></td>
                </tr>
                 <tr >
                    <td colspan="2" style="text-align:center"><b>Total</b></td>
                    <td><b>4275.81</b></td>
                </tr>
            </table>
        </div>
          <br />
        <br />
      <div>
          <asp:Label ID="lblselect" runat="server" Text="Select PDF ID" ></asp:Label>
          <asp:DropDownList ID="ddipdfid" runat="server">
              <asp:ListItem Value="0">--Select--</asp:ListItem>
          </asp:DropDownList>
           <br />
        <br />
           <br />
        <br /> <br />
        <br />
          <asp:GridView ID="GDisplay" ShowHeaderWhenEmpty="true" runat="server" EmptyDataText="No Records Found" Width="100%"
              AutoPostBack="true" AutoGenerateColumns="false" class="table table-bordered  tbldatatable" HorizontalAlign="Center">
              <Columns>

                  <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                      ItemStyle-HorizontalAlign="Center">
                      <ItemTemplate>
                          <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                      </ItemTemplate>

                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="PDF ID" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Label ID="lblpdfID" runat="server" Text='<%# Eval("ROWID") %>' />
                      </ItemTemplate>
                  </asp:TemplateField>

                  <asp:TemplateField HeaderText="Name" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Label ID="lblmembernames" runat="server" Text='<%# Eval("Name") %>' />
                         
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Left"></ItemStyle>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Relation" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Label ID="lblrelation" runat="server" Text='<%# Eval("RELATION") %>' />
                         
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Left"></ItemStyle>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Age" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Label ID="lblage" runat="server" Text='<%# Eval("Age") %>' />
                         
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Left"></ItemStyle>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Housing Option" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Label ID="lblhouseoption" runat="server" Text="Null" />
                         
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Left"></ItemStyle>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Annunity" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Label ID="lblannunity" runat="server" Text="Null" />
                         
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Left"></ItemStyle>
                  </asp:TemplateField>

                  <asp:TemplateField HeaderText="Action" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="left">
                      <ItemTemplate>
                          <asp:Button runat="server" CssClass="btn btn-danger" ID="btndelete" Text="Delete" OnClick="btndelete_Click" />
                          
                      </ItemTemplate>
                      <ItemStyle HorizontalAlign="Center"></ItemStyle>
                  </asp:TemplateField>
                 

              </Columns>
          </asp:GridView>

      </div>
        
        
    </form>
</body>
</html>
