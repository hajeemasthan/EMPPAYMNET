<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/secure.Master" CodeBehind="transactiondetails.aspx.vb" Inherits="emppay.transactiondetails" %>

<%@ Register Src="~/usercontrols/payments/uctransactiondetails.ascx" TagPrefix="uc1" TagName="uctransactiondetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:uctransactiondetails runat="server" id="uctransactiondetails" />
</asp:Content>
