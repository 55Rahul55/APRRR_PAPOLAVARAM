<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="RRPackageDOC.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.RRPackageDOC" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">



    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>


    <link href="../../Plugins/Bootstrap-table/bootstrap-table.css" rel="stylesheet" />
    <link href="../../Plugins/Bootstrap-table/bootstrap-dialog.min.css" rel="stylesheet" />
    <link href="../../assets/css/Datepicker.css" rel="stylesheet" />
    <script src="../../assets/css/Datepicker.js"></script>

    <%--  <style>
.accordion {
  background-color: #eee;
  color: #444;
  cursor: pointer;
  padding: 18px;
  width: 100%;
  border: none;
  text-align: left;
  outline: none;
  font-size: 15px;
  transition: 0.4s;
}

.active, .accordion:hover {
  background-color: #ccc;
}

.accordion:after {
  content: '\002B';
  color: #777;
  font-weight: bold;
  float: right;
  margin-left: 5px;
}

.active:after {
  content: "\2212";
}

.panel {
  padding: 0 18px;
  background-color: white;
  max-height: 0;
  overflow: hidden;
  transition: max-height 0.2s ease-out;
}
</style>--%>
    <style>
        .formmainheading1 {
            background: #074a86;
            color: #fff;
            padding: 5px;
            text-align: center;
        }

        .gvHeader table thead th:first-child {
            display: none;
        }

        .gvRow td:first-child {
            display: none;
        }

        .gvAltRow td:first-child {
            display: none;
        }

        table tr th {
            border: 1px solid Black !important; /*#fff*/
            padding: 5px;
        }

        table tbody tr td {
            border: 1px solid grey;
            padding: 5px 0px;
            font-size: larger;
        }
        /*table tbody tr td:nth-child(3) {
             text-align:left;
            }
             table tbody tr td:nth-child(2) {
             text-align:center;
            }*/
        tr.gvHeader {
            display: none;
        }
    </style>

    <%--   <script>
var acc = document.getElementsByClassName("accordion");
var i;

for (i = 0; i < acc.length; i++) {
  acc[i].addEventListener("click", function() {
    this.classList.toggle("active");
    var panel = this.nextElementSibling;
    if (panel.style.maxHeight) {
      panel.style.maxHeight = null;
    } else {
      panel.style.maxHeight = panel.scrollHeight + "px";
    } 
  });
}
</script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">



    <section class="contact-box" style="background: #fff;">
        <div class="container-fluid">

            <div class="formmainheading1">
                <h5 style="text-align: center; color: white">Rehabilitation & Resettlement Plan </h5>
            </div>
            <br />

           <asp:TextBox ID="txtsign" runat="server" Width="50%" class="form-control"></asp:TextBox>
             <asp:Button ID="btnprint" runat="server" Text="Print" style="margin-top:5px;" CssClass="btn btn-primary pull-right" OnClick="btnprint_Click" />
            <div class="card-style1">
               
                <div class="accordion" id="accordionPanelsStayOpenExample">
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingOne">
                            <button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseOne" aria-expanded="true" aria-controls="panelsStayOpen-collapseOne">
                                <b>Table 1</b>: List Of Villages Under Project
                            </button>
                        </h2>
                        <div id="panelsStayOpen-collapseOne" class="accordion-collapse collapse show" aria-labelledby="panelsStayOpen-headingOne">
                            <div class="accordion-body">
                                <asp:GridView ID="gvhabitationSS" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="gvhabitationSS_RowDataBound"
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                                    AlternatingRowStyle-CssClass="gvAltRow">

                                    <%-- <AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>

                                                <thead style="background-color: white !important; color: black; font-weight: bold;">

                                                    <tr>

                                                        <th rowspan="2">S.No</th>
                                                        <th rowspan="2">Habitation Name</th>
                                                        <%--<th rowspan="2"  >Caste</th>--%>

                                                        <th colspan="3">PDF</th>
                                                        <th colspan="3">PAF</th>
                                                    </tr>
                                                    <tr>

                                                        <th>SC</th>
                                                        <th>ST</th>
                                                        <th>Others</th>

                                                        <th>SC</th>
                                                        <th>ST</th>
                                                        <th>Others</th>
                                                    </tr>
                                                </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--    Sno	HABITATION_NAME	Caste	PDF_SC	PDF_St	PDF_OTHERPDF	PAF_SC	PAF_St	PAF_OTHERPAF--%>


                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>

                                                    <td style="text-align: center">
                                                        <asp:Label ID="lblsno" runat="server" Text='<%#Eval("Sno")%>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblhabitationname" runat="server" Text='<%#Eval("HABITATION_NAME")%>'></asp:Label>
                                                    </td>
                                                    <%-- <td   >
                                        <asp:Label ID="lblcaste" runat="server"  Text='<%#Eval("Caste")%>'></asp:Label>
                                    </td>--%>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblpdfsc" runat="server" CssClass="text-center" Text='<%#Eval("PDF_SC")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblpdfst" runat="server" Text='<%#Eval("PDF_St")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblpdfothers" runat="server" Text='<%#Eval("PDF_OTHERPDF")%>'></asp:Label>
                                                    </td>

                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblpafsc" runat="server" Text='<%#Eval("PAF_SC")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblpafst" runat="server" Text='<%#Eval("PAF_St")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right">
                                                        <asp:Label ID="lblpafothers" runat="server" Text='<%#Eval("PAF_OTHERPAF")%>'></asp:Label>
                                                    </td>
                                                </tr>


                                            </ItemTemplate>

                                            <FooterTemplate>

                                                <tr style="background-color: white !important; color: black; font-weight: bold; border: 1px solid Black !important; padding: 5px;">
                                                    <th rowspan="2"></th>
                                                    <th rowspan="2" class="text-center">TOTAL
                                                    </th>
                                                    <%--  <th   rowspan="2"  >
                                              
                                            </th>--%>

                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpdfsc" runat="server"></asp:Label>
                                                    </th>
                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpdfst" runat="server"></asp:Label>
                                                    </th>
                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpdfothers" runat="server"></asp:Label>
                                                    </th>

                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpafsc" runat="server"></asp:Label>
                                                    </th>
                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpafst" runat="server"></asp:Label>
                                                    </th>
                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpafothers" runat="server"></asp:Label>
                                                    </th>

                                                </tr>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingTwo">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseTwo" aria-expanded="false" aria-controls="panelsStayOpen-collapseTwo">
                                <b>Table 2</b>: Layout Map Of R & R Colony
                            </button>
                        </h2>
                        <div id="panelsStayOpen-collapseTwo" class="accordion-collapse collapse" aria-labelledby="panelsStayOpen-headingTwo">
                            <div class="accordion-body">
                                <strong>Layout map comes here</strong>
                            </div>
                        </div>
                    </div>
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingThree">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseThree" aria-expanded="false" aria-controls="panelsStayOpen-collapseThree">
                                <b>Table 3</b>: Land Required for social & Civic Amenities
                            </button>
                        </h2>
                        <div id="panelsStayOpen-collapseThree" class="accordion-collapse collapse" aria-labelledby="panelsStayOpen-headingThree">
                            <div class="accordion-body">
                                <asp:GridView ID="gvtable3" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="gvtable3_RowDataBound"
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                                    AlternatingRowStyle-CssClass="gvAltRow">

                                    <%--<AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>

                                                <thead style="background-color: white !important; color: black; font-weight: bold;">

                                                    <tr>
                                                        <th rowspan="2">S.No</th>
                                                        <th rowspan="2">R & R Component</th>
                                                        <th rowspan="2">Description</th>
                                                        <th rowspan="2">Area Required in Sq.M</th>
                                                    </tr>

                                                </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--   ComponentID	RRComponentName	Desc	Area	Cost--%>


                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>

                                                    <td style="text-align: center">
                                                        <asp:Label ID="lblsno" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblhabitationname" runat="server" Text='<%#Eval("RRComponentName")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblpafothers" runat="server" Style="padding-right: 10px" Text='<%#Eval("Desc")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblarea" runat="server" Style="padding-right: 10px" Text='<%#Eval("Area")%>'></asp:Label>
                                                    </td>
                                                </tr>


                                            </ItemTemplate>

                                            <FooterTemplate>

                                                <tr style="background-color: white !important; color: black; font-weight: bold; border: 1px solid black !important; padding: 5px;">
                                                    <th rowspan="2"></th>
                                                    <th rowspan="2" class="text-center">TOTAL
                                                    </th>
                                                    <%--  <th   rowspan="2"  >
                                              
                                            </th>--%>
                                                    <th style="text-align: right"></th>

                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotarea" runat="server"></asp:Label>
                                                    </th>


                                                </tr>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>


                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingFour">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseFour" aria-expanded="false" aria-controls="panelsStayOpen-collapseFour">
                                <b>Table 4</b>: Total Land Required for 'Housing','Land to Land' & 'Social & Civic Amenities' 
                            </button>
                        </h2>
                        <div id="panelsStayOpen-collapseFour" class="accordion-collapse collapse" aria-labelledby="panelsStayOpen-headingFour">
                            <div class="accordion-body">
                                <asp:GridView ID="grdtbl4" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="grdtbl4_RowDataBound"
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                                    AlternatingRowStyle-CssClass="gvAltRow">

                                    <%--<AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>

                                                <thead style="background-color: white !important; color: black; font-weight: bold;">

                                                    <tr>
                                                        <th rowspan="2">S.No</th>
                                                        <th rowspan="2">Component</th>
                                                        <th rowspan="2">Total Area Required(Acs.)</th>
                                                    </tr>

                                                </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--   ComponentID	RRComponentName	Desc	Area	Cost--%>


                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>

                                                    <td style="text-align: center">
                                                        <asp:Label ID="lblsno" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                    </td>

                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblpafothers" runat="server" Style="padding-right: 10px" Text='<%#Eval("Desc")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblcost" runat="server" Style="padding-right: 10px" Text='<%#Eval("AreaReq")%>'></asp:Label>
                                                    </td>
                                                </tr>


                                            </ItemTemplate>

                                            <FooterTemplate>

                                                <tr style="background-color: white !important; color: black; font-weight: bold; border: 1px solid black !important; padding: 5px;">
                                                    <th rowspan="2"></th>
                                                    <th rowspan="2" class="text-center">TOTAL
                                                    </th>
                                                    <%--  <th   rowspan="2"  >
                                              
                                            </th>--%>


                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalareainacs" runat="server"></asp:Label>
                                                    </th>


                                                </tr>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingFive">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseFive" aria-expanded="false" aria-controls="panelsStayOpen-collapseFive">
                          <b>Table 5</b>: Estimated Cost of R & R Components
                           </button>
                        </h2>
                        <div id="panelsStayOpen-collapseFive" class="accordion-collapse collapse" aria-labelledby="panelsStayOpen-headingFive">
                            <div class="accordion-body">
                                <asp:GridView ID="grdtbl5" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="grdtbl5_RowDataBound"
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                                    AlternatingRowStyle-CssClass="gvAltRow">

                                    <%--<AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>

                                                <thead style="background-color: white !important; color: black; font-weight: bold;">

                                                    <tr>
                                                        <th rowspan="2">S.No</th>
                                                        <th rowspan="2">Description</th>
                                                        <th rowspan="2">No. of PDFs</th>
                                                        <th rowspan="2">Rate</th>
                                                        <th rowspan="2">Total Cost</th>
                                                    </tr>

                                                </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--   Description	NoofPdfs	Rate	TotalCost--%>


                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>

                                                    <td style="text-align: center">
                                                        <asp:Label ID="lblsno" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                    </td>

                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblpafothers" runat="server" Style="padding-right: 10px" Text='<%#Eval("Description")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblcost" runat="server" Style="padding-right: 10px" Text='<%#Eval("NoofPdfs")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="Label2" runat="server" Style="padding-right: 10px" Text='<%#Eval("Rate")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="Label3" runat="server" Style="padding-right: 10px" Text='<%#Eval("TotalCost")%>'></asp:Label>
                                                    </td>
                                                </tr>


                                            </ItemTemplate>

                                            <FooterTemplate>

                                                <tr style="background-color: white !important; color: black; font-weight: bold; border: 1px solid black !important; padding: 5px;">
                                                    <th rowspan="2"></th>
                                                    <th rowspan="2" class="text-center">TOTAL
                                                    </th>
                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalpdfs" runat="server"></asp:Label>
                                                    </th>
                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalrategrd5" runat="server"></asp:Label>
                                                    </th>

                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalcostgrd5" runat="server"></asp:Label>
                                                    </th>


                                                </tr>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingSix">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseSix" aria-expanded="false" aria-controls="panelsStayOpen-collapseSix">
                                <b>Table 6</b>: Detailed estimate of Housing & Social and Civic Amenities
                            </button>
                        </h2>
                        <div id="panelsStayOpen-collapseSix" class="accordion-collapse collapse" aria-labelledby="panelsStayOpen-headingSix">
                            <div class="accordion-body">
                                <asp:GridView ID="grdtbl6" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="grdtbl6_RowDataBound"
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                                    AlternatingRowStyle-CssClass="gvAltRow">

                                    <%--<AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>

                                                <thead style="background-color: white !important; color: black; font-weight: bold;">

                                                    <tr>
                                                        <th rowspan="2">S.No</th>
                                                        <th rowspan="2">R & R Component</th>
                                                        <th rowspan="2">Description</th>
                                                        <th rowspan="2">As Per Draft R & R Scheme w.r.t Schedule II & III in Lakhs</th>
                                                    </tr>

                                                </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--   ComponentID	RRComponentName	Desc	Area	Cost--%>


                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>

                                                    <td style="text-align: center">
                                                        <asp:Label ID="lblsno" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblhabitationname" runat="server" Text='<%#Eval("RRComponentName")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lblpafothers" runat="server" Style="padding-right: 10px" Text='<%#Eval("Desc")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblcost" runat="server" Style="padding-right: 10px" Text='<%#Eval("Cost")%>'></asp:Label>
                                                    </td>
                                                </tr>


                                            </ItemTemplate>

                                            <FooterTemplate>

                                                <tr style="background-color: white !important; color: black; font-weight: bold; border: 1px solid black !important; padding: 5px;">
                                                    <th rowspan="2"></th>
                                                    <th rowspan="2" class="text-center">TOTAL
                                                    </th>
                                                    <%--  <th   rowspan="2"  >
                                              
                                            </th>--%>
                                                    <th style="text-align: right"></th>

                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalcost" runat="server"></asp:Label>
                                                    </th>


                                                </tr>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <div class="accordion-item">
                        <h2 class="accordion-header" id="panelsStayOpen-headingSeven">
                            <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#panelsStayOpen-collapseSeven" aria-expanded="false" aria-controls="panelsStayOpen-collapseSeven">
                                <b>Table 7</b>: Total Budget Required for R & R
                            </button>
                        </h2>
                        <div id="panelsStayOpen-collapseSeven" class="accordion-collapse collapse" aria-labelledby="panelsStayOpen-headingSeven">
                            <div class="accordion-body">
                                 <asp:GridView ID="grdtbl7" runat="server" class="table table-bordered" Style="width: 100%" OnRowDataBound="grdtbl7_RowDataBound"
                                    AutoGenerateColumns="false" HeaderStyle-CssClass="gvHeader" CssClass="gvRow" ShowFooter="true"
                                    AlternatingRowStyle-CssClass="gvAltRow">

                                    <%--<AlternatingRowStyle CssClass="gvAltRow"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>

                                                <thead style="background-color: white !important; color: black; font-weight: bold;">

                                                    <tr>
                                                        <th rowspan="2">S.No</th>
                                                      
                                                        <th rowspan="2">Description</th>
                                                        <th rowspan="2">Amount</th>
                                                    </tr>

                                                </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%--   ComponentID	RRComponentName	Desc	Area	Cost--%>


                                                <tr>
                                                    <td>
                                                        <asp:Label ID="Label1" runat="server"></asp:Label>
                                                    </td>

                                                    <td style="text-align: center">
                                                        <asp:Label ID="lblsno" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                    </td>
                                                   
                                                    <td style="text-align: left;">
                                                        <asp:Label ID="lbldescription" runat="server" Style="padding-right: 10px" Text='<%#Eval("Desc")%>'></asp:Label>
                                                    </td>
                                                    <td style="text-align: right;">
                                                        <asp:Label ID="lblamountcost" runat="server" Style="padding-right: 10px" Text='<%#Eval("Amount")%>'></asp:Label>
                                                    </td>
                                                </tr>


                                            </ItemTemplate>

                                            <FooterTemplate>

                                                <tr style="background-color: white !important; color: black; font-weight: bold; border: 1px solid black !important; padding: 5px;">
                                                    <th rowspan="2"></th>
                                                    <th rowspan="2" class="text-center">TOTAL
                                                    </th>
                                                
                                                   

                                                    <th style="text-align: right">
                                                        <asp:Label ID="lbltotalamountcost" runat="server"></asp:Label>
                                                    </th>


                                                </tr>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                    <HeaderStyle CssClass="gvHeader" Font-Bold="True"></HeaderStyle>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>


                </div>





            </div>
        </div>
    </section>

</asp:Content>

	

