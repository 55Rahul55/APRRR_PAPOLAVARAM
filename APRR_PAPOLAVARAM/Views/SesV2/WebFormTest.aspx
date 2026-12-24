<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="WebFormTest.aspx.cs" Inherits="APRR_PAPOLAVARAM.Views.SesV2.WebFormTest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
       <style>
        .outerCon {
            overflow: hidden;
        }

            .outerCon iframe {
                width: inherit;
                height: inherit;
                overflow-x: hidden;
                overflow-y: scroll;
            }

                .outerCon iframe::-webkit-scrollbar {
                    display: none;
                }

        .icon {
            display: none;
        }
        /*.aspNetDisabled {
            background: #a4c1ed !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #a4c1ed !important;
        }*/

        /*#ContentPlaceHolder1_hlDocumentView {
            color: blue !important;
        }*/

        .aspNetDisabled {
            background: #829bb1 !important;
            cursor: default !important;
            pointer-events: none !important;
            border: 1px solid #829bb1 !important;
        }

        #ContentPlaceHolder1_txtremarks {
            height: 45px;
            box-shadow: 0px 0px 10px #918c8c;
        }

        #ContentPlaceHolder1_pnlform {
            width: 100% !important;
        }

        .registrationform {
            margin-top: 10px !important;
            padding: 20px;
        }

        #ContentPlaceHolder1_grd1 thead th {
            padding: 15px !important;
        }

        .hl {
            color: #fff !important;
            font-weight: bold !important;
            background: #ff7600;
            border-color: #ff7600;
            background-color: #ff7600 !important;
        }

        .justify-content-between.boxes a {
            width: 250px !important;
        }

        .normaltable {
            background-color: #2c587e !important;
            color: white !important;
            text-align: center !important;
        }

        #ContentPlaceHolder1_grdstatus tbody tr:first-child,
        #ContentPlaceHolder1_grdstatus tbody tr:first-child:hover th {
            background: #2c587e !important;
            color: #fff;
        }
        /*#ContentPlaceHolder1_grdstatus tbody tr:nth-child(even),
        #ContentPlaceHolder1_grdstatus tbody tr:nth-child(even):hover th {
            background: #f9f9f9 !important;
        }*/
        tbody tr:nth-child(even) {
            background: #f1f1f1 !important;
        }

        #ContentPlaceHolder1_ddlforwardto {
            float: left;
            width: 70%;
        }

        .btn-primary {
            background: #245076 !important;
            border-color: #245076 !important;
        }

        .btn-success {
            background: #309330 !important;
            border-color: #309330 !important;
        }

        #ContentPlaceHolder1_grdstatus a {
            color: blue !important;
            font-size: 20px;
        }

        .outerCon textarea {
            background: #cbffe7;
        }

            .outerCon textarea:focus {
                background: #cbffe7 !important;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:scriptmanager id="ScriptManager1" runat="server"></asp:scriptmanager>
    <section class="contact-box" style="background: #e5e5e5;">
        <div class="container-fluid">
            <div class="card-style1">
                <div class="row">
                    <div class="col-sm-3">
                        <label>Name of the R & R Colony<span style="color: red">*</span>:</label>
                        <asp:textbox id="txtcname" runat="server" cssclass="form-control" maxlength="50"  autocomplete="off"></asp:textbox>
                    </div>

                    <div class="col-sm-3">
                        <label>District <span style="color: red">*</span>:</label>
                        <asp:dropdownlist id="ddldistricts" autopostback="true" runat="server" cssclass="form-control">
                        </asp:dropdownlist>
                    </div>
                    <div class="col-sm-3">
                        <label>Mandal<span style="color: red">*</span>:</label>
                        <asp:dropdownlist id="ddlmandal" autopostback="true"  runat="server" cssclass="form-control">
                        </asp:dropdownlist>
                    </div>
                    <div class="col-sm-3">
                        <label>Habitation/Village<span style="color: red">*</span>:</label>
                        <asp:dropdownlist id="ddlhabitation" runat="server" cssclass="form-control">
                        </asp:dropdownlist>
                    </div>
                </div>
              </div>
            </div>
    </section>       
</asp:Content>
