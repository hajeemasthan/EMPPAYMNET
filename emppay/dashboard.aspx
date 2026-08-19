<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/secure.Master" CodeBehind="dashboard.aspx.vb" Inherits="emppay.dashboard" %>

<%@ Register Src="~/usercontrols/payments/ucpaymentlist.ascx" TagPrefix="uc1" TagName="ucpaymentlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ucpaymentlist runat="server" id="ucpaymentlist" />
</asp:Content>
