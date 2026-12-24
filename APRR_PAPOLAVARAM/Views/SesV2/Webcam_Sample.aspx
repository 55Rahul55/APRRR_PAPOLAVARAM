<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="Webcam_Sample.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.Webcam_Sample" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        table tr{
            border:1px solid black
        }
        table tr td{
            border:1px solid black
        }
        table tr th{
            border:1px solid black
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row" style="margin-top:150px;">
        <div>
            <table style="border:1px solid black;">
                <tr style="border:1px solid black;">
                    <th>Live Capture</th>
                    <th>Captured Image</th>
                </tr>
                <tr>
                    <td>
                        <div id="webcam"></div>
                    </td>
                    <td>
                       <img id="capturedDiv" src="" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <button id="btnCapture">Capture</button></td>
                    <td></td>
                </tr>
            </table>
        </div>
    </div>

    
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="../../assets/js/webcam.min.js"></script>
    <script type="text/javascript">
        
        Webcam.set({
            width: 320,
            height: 240,
            image_format: 'jpeg',
            jpeg_quality: 90
        });
        debugger;
        Webcam.attach('#webcam');

        $('#btnCapture').click(function () {
            alert('Capture clicked');
            debugger;
            Webcam.snap(function (data_uri) {
                $('#capturedDiv')[0].src = data_uri;
            });
            alert('Capture Showed');
            return false;
        })

    </script>

</asp:Content>
