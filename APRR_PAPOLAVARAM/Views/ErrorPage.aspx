<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ErrorPage.aspx.cs" Inherits="APRR.Views.ErrorPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link href="../assets/bootstrap/font-awesome.min.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700&display=swap" rel="stylesheet"/>
    <style>
        * {
            background-color: #e9ebe6;
            font-family:poppins;
        }
        .goback input {
            background:linear-gradient(136deg, #2e3232, #6a6969);
            padding:10px;
            border-radius:0px 10px 0px 10px;  
           border:none;
           width:25%;
           color:white;
           font-size:16px;
           font-weight:500;      
        }
            .goback1 input {
            background:linear-gradient(136deg, #2e3232, #6a6969);
            padding:10px;
            border-radius:0px 10px 0px 10px;  
           border:none;
           width:25%;
           color:white;
           font-size:16px;
           font-weight:500;      
        }
        .goback input:hover {
            background: linear-gradient(-67deg, #2e3232, #6a6969); 
        }
         .goback1 input:hover {
            background: linear-gradient(-67deg, #2e3232, #6a6969); 
        }
        .goback {
            text-align:end;
            margin:0px 20px;
        }
        .goback1 {
            text-align:start;
            margin:0px 20px;
        }
        .tabbuttons {
          display:grid;
         grid-template-columns:1fr 1fr;
        }
        p i {
           padding:0px 8px;
        }
        p a {
            text-decoration:none; 
        }
         
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div style="text-align:center;margin-top:30px"> 
        <img src="../assets/images/errorpage.png" />
         <%-- <p><a href="#"><i class="fa fa-long-arrow-left" aria-hidden="true"></i> Go to Home Page</a></p>
         <p><a href="#"><i class="fa fa-long-arrow-left" aria-hidden="true"></i> Go to Login Page</a></p>--%>
      <div class="tabbuttons">
         <div class="goback">
         <a href="#"><input type="button" value="Home"/></a>
        </div>
             <div class="goback1">
             <a href="#"><input type="button" value="Login"/></a>
            </div>
        </div>
      </div>
    </form>
     <script src="../Styles/Datatables/vfs_fonts.js"></script>

</body>
</html>
