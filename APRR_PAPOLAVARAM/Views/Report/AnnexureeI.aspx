<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AnnexureeI.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.Report.AnnexureeI" %>


 <%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
        Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server" ID="sm1"></asp:ScriptManager>
        <div>
            <div class="row">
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
                </div>
        </div>
    </form>
</body>
</html>
