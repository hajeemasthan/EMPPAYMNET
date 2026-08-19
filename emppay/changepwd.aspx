<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/secure.Master" CodeBehind="changepwd.aspx.vb" Inherits="emppay.changepwd" %>

<%@ Register Src="~/usercontrols/loginandregistration/ucchnagepwd.ascx" TagPrefix="uc1" TagName="ucchnagepwd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:ucchnagepwd runat="server" id="ucchnagepwd" />
</asp:Content>
