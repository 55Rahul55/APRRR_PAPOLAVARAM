<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="eSignConcept_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.eSignConcept_V3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="icon" href="/APRR_PAPOLAVARAM/assets/images/favicon.png" sizes="72x58" type="image/png" />
    <title>Land Acquisition and R&R Management</title>
    <link href="/APRR_PAPOLAVARAM/assets/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="../../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <style type="text/css">
        
      .hero-image{
          background-image: url("Images/signverified.png");
          padding:0px;
          background-position:center right;
          background-repeat:no-repeat;
          background-size:contain;
          position:relative;
          height: 100px;
      }
        .green {
             font-weight: bold;
            color: green;

        }
        #lblsetoneremarks > p,
        p.heading {
            margin: 12px !important;
            font-weight: bold;
            color: green;
        }
        .hero-image1 p {
            text-align: right;
            text-transform: uppercase;
            font-size: 12px;
            font-weight: 500;
        }
        .hero-image1 {
          background-image: url("Images/signverified.png");
          padding:0px;
          background-position:center right;
          background-repeat:no-repeat;
          background-size:contain;
          position:relative;
          height: 100px;
      }
        .hero-image1 img {
            width: 50%;
            float: right;
        }
            .hero-image1 p:first-child {
                padding-top: 30px;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <%--  <div class="container">
                <div class="row">
                    <div class="col">one</div>
                    <div class="col">two</div>
                </div>
            </div>--%>



            <div class="container-fluid">
                <div class="card-style1">

                    <div class="row">
                        <div class="col-sm-6">
                            
                            <div style="min-height: 300px; width: 100%; background-color: #b1f0b1; border-color:#309330; border-style:solid; border-width:thick;position: relative;" >
                                <br />
                                <%-- New dynamic code starts --%>
                                <div style="position: absolute;right: 0px;top: 7px;">
                                    <img src="Images/esigntop.png" style="width: 70%;float: right;"/>
                                </div>
                                <%-- New dynamic code ends --%>
                                <asp:Label ID="lblsetoneremarks" runat="server"></asp:Label>
                            </div>
                            
                        </div>
                        <div class="col-sm-6">
                            
                            <div style="min-height: 300px; width: 100%; background-color: #b1f0b1; border-color:#309330; border-style:solid; border-width:thick;" >
                                Two
                            </div>
                            <asp:Label ID="lblsettworemarks" runat="server"></asp:Label>
                        </div>

                    </div>
                </div>
            </div>

             


        </div>
    </form>
</body>
</html>
