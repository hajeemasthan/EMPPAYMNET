<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="recall.aspx.vb" Inherits="emppay.recall" %>

<%@ Register Src="~/usercontrols/payments/ucorderdetails.ascx" TagPrefix="uc1" TagName="ucorderdetails" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>RECALL</title>
    <style>
        table {
            border-collapse: collapse;
        }

            table,
            table tr,
            table td,
            table th {
                border: 1px solid #000000;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="text-align: center">
            <table>
                <tr>
                    <td>Order id:
                        <asp:TextBox ID="txtorderid" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>Employee Id :
                        <asp:TextBox ID="txtempid" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="ltldmsge" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnsubmit" runat="server" Text="Button" />
                    </td>
                </tr>
                <hr />
                <tr>
                    <td>
                        <div class="row  row-cols-1 row-cols-md-3  g-4" id="divcontent" runat="server" visible="false">
                            <table class="table table-bordered  table-dark table-hover table-lg" style="border: 1px solid #000000">
                                <thead>
                                    <tr>
                                        <th scope="col">order_no</th>
                                        <th>amt</th>
                                        <th scope="col">paymentid</th>
                                        <th scope="col">reference_number</th>
                                        <th scope="col">result</th>
                                        <th scope="col">tranid</th>
                                        <th scope="col">auth</th>
                                        <th scope="col">reference_number</th>
                                        <th scope="col">otturesult</th>
                                    </tr>
                                </thead>
                                <tbody>

                                    <asp:Repeater ID="rptcustomer" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <asp:HiddenField ID="hdnid" runat="server" Value='<%#IIf(IsDBNull(DataBinder.Eval(Container.DataItem, "Id")) = True, "", DataBinder.Eval(Container.DataItem, "id"))%>' />
                                                <asp:HiddenField ID="hdnorderid" runat="server" Value='<%#IIf(IsDBNull(DataBinder.Eval(Container.DataItem, "order_no")) = True, "", DataBinder.Eval(Container.DataItem, "order_no"))%>' />
                                                <td>
                                                    <%#Eval("order_no")%></td>
                                                <td><%#Eval("amt")%>
                                                </td>
                                                <td><%#Eval("paymentid")%></td>
                                                <td><%#Eval("reference_number")%></td>
                                                <td><%#Eval("result")%></td>
                                                <td><%#Eval("tranid")%></td>
                                                <td><%#Eval("auth")%></td>
                                                <td><%#Eval("reference_number")%></td>
                                                <td><%#Eval("otturesult")%></td>
                                                <td>
                                                    <div class="button-container">


                                                        <asp:LinkButton ID="LinkButton1" runat="server" Text="RECALL SAP API" CssClass=" btn btn-warning btn-sm listbtn" CommandName="RECALL" CommandArgument='<%#IIf(IsDBNull(DataBinder.Eval(Container.DataItem, "id")) = True, "", DataBinder.Eval(Container.DataItem, "id"))%>'></asp:LinkButton>

                                                        <!-- Modal -->

                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
