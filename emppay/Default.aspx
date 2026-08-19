<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/site.Master" CodeBehind="Default.aspx.vb" Inherits="emppay._Default" %>

<%@ Register Src="~/usercontrols/loginandregistration/uclogin.ascx" TagPrefix="uc1" TagName="uclogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:uclogin runat="server" id="uclogin" />
</asp:Content>
