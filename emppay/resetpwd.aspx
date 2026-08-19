<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/site.Master" CodeBehind="resetpwd.aspx.vb" Inherits="emppay.resetpwd" %>

<%@ Register Src="~/usercontrols/loginandregistration/ucresetpwd.ascx" TagPrefix="uc1" TagName="ucresetpwd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ucresetpwd runat="server" id="ucresetpwd" />
</asp:Content>
