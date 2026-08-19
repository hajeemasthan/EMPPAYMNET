<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/site.Master" CodeBehind="forgotpwd.aspx.vb" Inherits="emppay.forgotpwd" %>

<%@ Register Src="~/usercontrols/loginandregistration/ucforgotpwd_new.ascx" TagPrefix="uc1" TagName="ucforgotpwd_new" %>


<%--<%@ Register Src="~/usercontrols/loginandregistration/ucforgotpwd.ascx" TagPrefix="uc1" TagName="ucforgotpwd" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<uc1:ucforgotpwd runat="server" ID="ucforgotpwd" />--%>
    <uc1:ucforgotpwd_new runat="server" id="ucforgotpwd_new" />
</asp:Content>
