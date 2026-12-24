<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TimerDetails.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.TimerDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        &nbsp;<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div>
            <asp:TextBox runat="server" ID="txtHHSID"></asp:TextBox>
            <br />
            <asp:Button runat="server" ID="btnTimer" OnClientClick="Validate()" OnClick="btnTimer_Click" Text="Start Timer" CssClass="btn btn-primary" />
        </div>
        <div id="divtimer" runat="server">
            <asp:Timer runat="server" ID="timer" OnTick="timer_Tick" Interval="1000"></asp:Timer>
            <asp:UpdatePanel runat="server" ID="pnlTimer">
                <ContentTemplate>
                    <asp:Label ID="lblTimer" runat="server" Text=""></asp:Label>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="timer" EventName="Tick" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </form>

    <script src="/APRRPACK/assets/js/jquery.min.js"></script>

    <script>
        function Validate() {
            if ($('#txtHHSID').val() == '') {
                alert('Please enter the HHSID');
                return false;
            } else {
                return false;
            }
           
        }
    </script>
</body>
</html>
