<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Reports.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
     .tablediv {
            display: block !important;
          /*  width: 100% !important;*/
            margin: 0 auto !important;
            text-align: center;
        }
          .card-style1 {
 padding: 0px !important;
}
          .tablediv{
              margin-bottom:20px;
          }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
        Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
         <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="row">
            <table style="width: 98%">
                <tr>
                    <td>
                        <div id="divdt"  runat="server" visible="false">
                <%--<div class="table-responsive">
                    <div id="divdt" runat="server" visible="false">
                        <div  align="center" class="tablediv">--%>
                            
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%"
                                DocumentMapWidth="100%" Font-Names="Verdana" Font-Size="8pt" PromptAreaCollapsed="True" SizeToReportContent="true"
                                BackColor="#dbdbdb" ShowParameterPrompts="true">
                            </rsweb:ReportViewer>
                        <%--</div>
                    </div>
                </div>--%>

            </div>
                         </td>
                </tr>
            </table>
            </div>
    </form>
</body>
</html>
