<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="AmenitiesCostEstimate_TableVI.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SeS.AmenitiesCostEstimate_TableVI" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        table ,th,td{
            border:1px  solid;
            border-collapse:collapse;
            border-color:black;
            font-family:Verdana;
           
        }
        th{
            padding-bottom:12px;
            padding-top:12px;
            background-color:#0f63ad;
            color:white;
            text-align:center;
        }

        
        #table6 tr:nth-child(even){background-color:#f2f2f2;}

        #table6 tr:hover {background-color:#ddd;}

      
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div>
            <h2 style="text-align:center;">Table 6</h2>
            <table id="table6" border="1" width="90%" align="center" cellpadding="3" cellspacing="0"  runat="server" >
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
                    <td>
                        
                        <asp:TextBox runat="server" ID="TextBox1" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  <asp:TextBox runat="server" ID="TextBox2" CssClass="form-control" style="width:50%;"></asp:TextBox></td>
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
                    <td>
                          <asp:TextBox runat="server" ID="TextBox3" CssClass="form-control" style="width:50%;"></asp:TextBox>

                    </td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox4" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>ii</td>
                    <td>Fixation of demarcation of Stones to the plots,Painting etc.</td>
                    <td>
                         <asp:TextBox runat="server" ID="TextBox5" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  
                        <asp:TextBox runat="server" ID="TextBox6" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>iii</td>
                    <td>Land Leveling</td>
                    <td>
                       <asp:TextBox runat="server" ID="TextBox7" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  
                       <asp:TextBox runat="server" ID="TextBox8" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    <td>iv</td>
                    <td>CC Side roads</td>
                    <td>
                         <asp:TextBox runat="server" ID="TextBox9" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                         <asp:TextBox runat="server" ID="TextBox10" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    <td>v</td>
                    <td>CC Drains</td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox11" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  
                        <asp:TextBox runat="server" ID="TextBox12" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    <td>vi</td>
                    <td>Slab  Culverts</td>
                    <td>  
                        <asp:TextBox runat="server" ID="TextBox13" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  
                        <asp:TextBox runat="server" ID="TextBox14" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>vii</td>
                    <td>Seigniorage,GST,Misc.etc.,</td>
                    <td> 
                         <asp:TextBox runat="server" ID="TextBox15" CssClass="form-control" style="width:50%;"></asp:TextBox>

                    </td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox16" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>viii</td>
                    <td>Electrification including individual meters</td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox17" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  
                        <asp:TextBox runat="server" ID="TextBox18" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>ix</td>
                    <td>Water Facility with internal and External<br />
                        source and pumpsets and distribution</td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox19" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox20" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>x</td>
                    <td>Construction School building with Kitchen
                        <br />Shed,toilet block and provided 9 amenities of Nadu-Nedu
                    </td>
                    <td> 
                        <asp:TextBox runat="server" ID="TextBox21" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>  
                        <asp:TextBox runat="server" ID="TextBox22" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xi</td>
                    <td>Construction Anganwadi Center</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox23" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox24" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xii</td>
                    <td>Construction of Grama Sachivalayam/Grama Panchayat Building</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox25" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox26" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xiii</td>
                    <td>Construction Community Hall</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox27" CssClass="form-control" style="width:50%;"></asp:TextBox>

                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox28" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xiv</td>
                    <td>Community Hall/ Library/<br />
                        Youth recreation</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox29" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox30" CssClass="form-control" style="width:50%;"></asp:TextBox>
                        </td>
                </tr>
                <tr>
                    <td>xv</td>
                    <td>Construction Temples</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox31" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox32" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xvi</td>
                    <td>Provision for shopping complex in 500 Sft<br />
                        (Provision Store, Fancy store,First Aid center,Tea stall etc.., )</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox33" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox34" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xvii</td>
                    <td>Provision for playground, youth center</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox35" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox36" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xviii</td>
                    <td>Provision for Burial Ground</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox37" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox38" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xix</td>
                    <td>Park and Greenery</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox39" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox40" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>xx</td>
                    <td>Fencing</td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox41" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox42" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td><b>Total Infrastructure</b></td>
                    <td>
                        <asp:Label runat="server" ID="lbltotal" ></asp:Label>

                    </td>
                    <td>
                      <asp:TextBox runat="server" ID="TextBox43" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>3</td>
                    <td><b>Taxes & Provisions</b></td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox44" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="TextBox45" CssClass="form-control" style="width:50%;"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td><b>GRAND TOTAL(1+2+3):</b></td>
                    <td><b><asp:Label runat="server" ID="lblgrandtotal" ></asp:Label></b></td>
                    <td><asp:TextBox runat="server" ID="txtgrandremarks" CssClass="form-control" style="width:50%;"></asp:TextBox></td>
                </tr>
                    </thead>
            </table>
         <br /><br /> <br /><br />
        </div>
</asp:Content>
