<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="OldAminities_V3.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV3.OldAminities_V3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   
     <script type="text/javascript">
        //allow only alphabets
        function validateAlphabets() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[A-Za-z ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }
        }
        //allow only numbers
        function onlyNum() {
            var ch = String.fromCharCode(event.keyCode);
            var filter = /[0-9 ]/;
            if (!filter.test(ch)) {
                event.returnValue = false;
            }

        }

    </script>
      <script type="text/javascript">
        function validateData(e) {
            var ddlconsta = document.getElementById('<%= ddlcomponent1.ClientID %>').value;
            if (ddlconsta == "" || ddlconsta == null) {
                Message('Error', 'Please Select R&R Component ', 'error');
                document.getElementById('<%= ddlcomponent1.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var txtnameofthework = document.getElementById('<%= txtdescription.ClientID %>').value;
            if (txtnameofthework == "" || txtnameofthework == null) {
                Message('Error', 'Please Enter Description', 'error');
                document.getElementById('<%= txtdescription.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

             
            var txtnameofthework = document.getElementById('<%= txtarearequired.ClientID %>').value;
            if (txtnameofthework == "" || txtnameofthework == null) {
                Message('Error', 'Please Enter Area in Sq.M', 'error');
                document.getElementById('<%= txtarearequired.ClientID %>').focus();
                e.preventDefault();
                return false;
            }

            var txtcost = document.getElementById('<%= txtcost.ClientID %>').value;
            if (txtcost == "" || txtcost == null) {
                Message('Error', 'Please Enter Cost (in Lakhs)', 'error');
                document.getElementById('<%= txtcost.ClientID %>').focus();
                e.preventDefault();
                return false;
            }
            

           

          <%--  var txtremarks = document.getElementById('<%= txtremarks.ClientID %>').value;
            if (txtremarks == "" || txtremarks == null) {
                Message('Error', 'Please Enter Remarks', 'error');
                document.getElementById('<%= txtremarks.ClientID %>').focus();
                e.preventDefault();
                return false;
            }--%>
        }
       


      </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <section class="contact-box">
        <div class="container-fluid">
            <div class="card-style1">
                <asp:Panel runat="server" ID="pcomponent">

                    <h3 class="formmainheading"  style="text-align: center;"> Old Aminities</h3>
                    <%--<h5 class="formmainheading" style="text-align: center">
                    
                        Colony Id:-
                            <asp:Label ID="lblcid" Style="color: sandybrown;" runat="server"></asp:Label>
                        Colony Name:-
                            <asp:Label ID="lblname" Style="color: sandybrown;" runat="server"></asp:Label>

                    </h5>--%>

                    <div class="row">
                        <div class="col-sm-3">
                            <label>R & R Component <span style="color: red">*</span>:</label>
                            <asp:DropDownList ID="ddlcomponent1" runat="server" CssClass="form-control personalSelectClass select2" onkeypress="validateAlphabets()">
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-3">
                            <label>Description <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtdescription" runat="server" CssClass="form-control" onkeypress="validateAlphabets()" MaxLength="2000"  AutoComplete="off"></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label>Area in Sq.M <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtarearequired" runat="server" CssClass="form-control decimal clsAll" AutoComplete="off" ></asp:TextBox>
                        </div>

                        <div class="col-sm-3">
                            <label>Cost (in Lakhs) <span style="color: red">*</span>:</label>
                            <asp:TextBox ID="txtcost" runat="server" CssClass="form-control decimal clsAll" MaxLength="200"   AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3" style="">
                            <label>Remarks :</label>
                            <asp:TextBox ID="txtremarks" runat="server" CssClass="form-control" MaxLength="2000" AutoComplete="off"></asp:TextBox>
                        </div>
                        <div class="col-sm-3">
                            <br />
                            <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-success" OnClientClick="return validateData(event)" OnClick="btnsave_Click"/>

                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </section>
    <script src="/APRR_PAPOLAVARAM/assets/bootstrap/jquery.min.js"></script>
    <script src="/APRR_PAPOLAVARAM/assets/DataTables/datatables.min.js"></script>
       <script type="text/javascript">

           //only allow decimal values code
           $('.decimal').keypress(function (event) {
               var $this = $(this);
               if ((event.which != 46 || $this.val().indexOf('.') != -1) &&
                   ((event.which < 48 || event.which > 57) &&
                       (event.which != 0 && event.which != 8))) {
                   event.preventDefault();
               }

               var text = $(this).val();
               if ((event.which == 46) && (text.indexOf('.') == -1)) {
                   setTimeout(function () {
                       if ($this.val().substring($this.val().indexOf('.')).length > 3) {
                           $this.val($this.val().substring(0, $this.val().indexOf('.') + 3));
                       }
                   }, 1);
               }

               if ((text.indexOf('.') != -1) &&
                   (text.substring(text.indexOf('.')).length > 2) &&
                   (event.which != 0 && event.which != 8) &&
                   ($(this)[0].selectionStart >= text.length - 2)) {
                   event.preventDefault();
               }
           });
       </script>
</asp:Content>
