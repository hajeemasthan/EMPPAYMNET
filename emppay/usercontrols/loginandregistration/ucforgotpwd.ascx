<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ucforgotpwd.ascx.vb" Inherits="emppay.ucforgotpwd" %>
<%@ Register Src="~/usercontrols/common/regwithlang.ascx" TagPrefix="uc1" TagName="regwithlang" %>
<style type ="text/css" >
    .Requiredcls {
        color:red;
    }
</style>
<div class="w-lg-500px bg-body rounded shadow-sm p-10 p-lg-15 mx-auto">
    <div class="form w-100" novalidate="novalidate" id="kt_password_reset_form">
        <div class="text-center mb-10">
            <div class="text-center mb-10">
                <a href="index.html" class="m-12">
                    <img alt="Logo" src="/assets/media/alsayer-logo.svg" class="h-120px" />
                </a>
                <h1 class="text-dark my-6"><%= Resources.top.aspx.welcometoALSAYERdealersportal.ToString()%></h1>
            </div>
            <div class="text-gray-800 fw-bold fs-4"><b><%= Resources.top.aspx.forgotpassword.ToString()%></b></div>
            <div class="text-gray-800 fw-bold fs-4"><%= Resources.top.aspx.enteryourusernametoresetyourpassword.ToString()%></div>
        </div>
        <div class="d-flex flex-wrap justify-content-center pb-lg-0">
            <div id="wait" class="spinner-border text-danger" style="display: none">
                <span class="sr-only">loading</span>
            </div>
            <a href='/<%=Global.Resources.top.aspx.CurrentLang.ToString()%>/login' class="btn btn-lg btn-light-primary fw-bolder mx-2"><%=Global.Resources.top.aspx.cancel.ToString()%></a>
        </div>
        <uc1:regwithlang runat="server" ID="regwithlang" />
    </div>
</div>