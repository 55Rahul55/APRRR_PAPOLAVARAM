<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="UsrHome.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.UsrHome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../assets/js/jquery.3.6.0.min.js"></script>
    <script src="../assets/js/jquery.min.js"></script>
    <script type="text/javascript">

       /* $(document).ready(function () {
            if (+localStorage.tabCount > 0)
                alert("Already Open");
            else
                localStorage.tabCount = 0;

            localStorage.tabCount = +localStorage.tabCount + 1;
            window.onunload = function () {
                localStorage.tabCount = +localStorage.tabCount - 1;
            }
          
        });*/
        
        //function pageLoad() {
        //    //alert("PageLoad");
        //    debugger;
        //    sessionStorage.setItem('status', 'loggedIn');
        //}

        //$(window).on("blur focus", function (e) {
        //    debugger;
        //    //  alert("Ready");
        //    if (sessionStorage.getItem('status') != null) {
        //        window.location.href = "/APRR_PAPOLAVARAM/Views/Login.aspx";
        //        return false;
        //    }
        //    else {

        //    }
        //});



    </script>
    <style>
         .fade:not(.show){
              opacity : 1;
              background:#00000040 !important
          }
         .modal#exampleModal .modal-dialog{
             min-width:650px;
         }
         .modal-body h5{
             margin-left:16px;
         }
    </style>
    

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" onload="return pageLoad();">

   <!-- Modal -->
    
      <div class="modal fade" id="exampleModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered">
    <div class="modal-content"  >
      <div class="modal-header" style="padding:8px 10px; background:#ff4900" >
        <h1 class="modal-title fs-5" id="exampleModalLabel" style="color:white;">Warning!!!</h1>
        <%--<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>--%>
      </div>
      <div class="modal-body" style="padding:8px 10px">
         <h5>Your Digital Token password is about to expire on <asp:label id="lblTokenID"  runat="server"></asp:label></h5>
           <div class="text-center">
          <asp:Button class="btn btn-primary" id="btnValidity" runat="server" Text="Ok" OnClick="btnValidity_Click" />
      </div> 
          </div>
    </div>
  </div>
</div>

    <section class="contact-box" style="">
        <div class="container">
            <div class="d-flex justify-content-center aligin-items-center">
                <div class="text-center">
                    <img src="../assets/images/hands.png" />
                    <h1><b>Welcome</b></h1>
                </div>
            </div>
            <div class="row" style="display: none;">
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
                <p>asdfjaa;skdjf;ksdjf</p>
            </div>
        </div>        
    </section>
    <%--<div class="d-flex justify-content-center aligin-items-center">
            <img src="../assets/images/hands.png" />
        </div>--%>
</asp:Content>
