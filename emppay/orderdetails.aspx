<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/secure.Master" CodeBehind="orderdetails.aspx.vb" Inherits="emppay.orderdetails" %>

<%@ Register Src="~/usercontrols/payments/ucorderdetails.ascx" TagPrefix="uc1" TagName="ucorderdetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ucorderdetails runat="server" id="ucorderdetails" /> 
</asp:Content>
