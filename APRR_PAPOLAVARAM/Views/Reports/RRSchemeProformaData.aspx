<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RRSchemeProformaData.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Reports.RRSchemeProformaData" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        #ReportViewer1_ct109 {
            height: 94vh !important;
            overflow:visible;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="scrid" runat="server"></asp:ScriptManager>

        <%-- <div class="row" >
                    <div class="table-responsive">
                        <div id="divdt" runat="server" visible="false">
                            <div style="width: 100%;" align="center" class="tablediv">

                                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" 
                                    DocumentMapWidth="100%" Font-Names="Verdana" Font-Size="8pt" PromptAreaCollapsed="True"
                                    BackColor="#dbdbdb" ShowParameterPrompts="true">
                                </rsweb:ReportViewer>
                            </div>
                        </div>
                    </div>
                </div>--%>

        <div class="row">
            <table style="width: 98%">
                <tr>
                    <td>
                        <div id="divdt"  runat="server" visible="false">
                            
                                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%"
                                    DocumentMapWidth="100%" Font-Names="Verdana" Font-Size="8pt" PromptAreaCollapsed="True" SizeToReportContent="true"
                                    BackColor="#dbdbdb" ShowParameterPrompts="true">
                                </rsweb:ReportViewer>
                           
                        </div>
                    </td>
                </tr>
            </table>
        </div>

    </form>
</body>
</html>
