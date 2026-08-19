<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="regwithlang.ascx.vb" Inherits="emppay.regwithlang" %>
<div class="d-flex flex-center flex-column pt-3 text-center">
    <a href="#" class="text-hover-primary py-5" id ="HrefLang" runat ="server" style="font-family:El Messiri">
        <img class="w-15px h-15px rounded-1 me-2" src="/assets/media/flags/<%= Resources.top.aspx.flag.ToString()%>" alt="">
       <%= Resources.top.aspx.langdesc.ToString()%> </a>
    <a href="tel:1803803" class="text-hover-primary px-2"><%= Resources.top.aspx.mastercontactinfo.ToString()%></a>
</div>