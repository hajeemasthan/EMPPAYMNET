<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ucorderdetails.ascx.vb" Inherits="emppay.ucorderdetails" %>
<div id="kt_content_container" class="d-flex flex-column-fluid align-items-start container-xxl">
    <div class="content flex-row-fluid" id="kt_content">
        <div class="row justify-content-center">
            <div class="col-xl-6">


                <div class="alert  bg-success d-flex flex-column flex-sm-row p-5 mb-10" id="divsuccess" runat="server" visible="false">
                    <span class="svg-icon svg-icon-4hx svg-icon-light me-4 mb-5 mb-sm-0">
                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                            <rect opacity="0.3" x="2" y="2" width="20" height="20" rx="10" fill="black" />
                            <path d="M10.4343 12.4343L8.75 10.75C8.33579 10.3358 7.66421 10.3358 7.25 10.75C6.83579 11.1642 6.83579 11.8358 7.25 12.25L10.2929 15.2929C10.6834 15.6834 11.3166 15.6834 11.7071 15.2929L17.25 9.75C17.6642 9.33579 17.6642 8.66421 17.25 8.25C16.8358 7.83579 16.1642 7.83579 15.75 8.25L11.5657 12.4343C11.2533 12.7467 10.7467 12.7467 10.4343 12.4343Z" fill="black" />
                        </svg></span>
                    <div class="d-flex flex-column text-light pe-0 pe-sm-10 pt-2">
                        <h4 class="mb-2 text-light"></h4>
                        <span>
                            <asp:Literal ID="ltlsmsge" runat="server"></asp:Literal></span>
                    </div>
                </div>

                <div class="alert  bg-danger d-flex flex-column flex-sm-row p-5 mb-10" id="divdanger" runat="server" visible="false">
                    <span class="svg-icon svg-icon-4hx svg-icon-light me-4 mb-5 mb-sm-0">
                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                            <rect opacity="0.3" x="2" y="2" width="20" height="20" rx="10" fill="black" />
                            <rect x="7" y="15.3137" width="12" height="2" rx="1" transform="rotate(-45 7 15.3137)" fill="black" />
                            <rect x="8.41422" y="7" width="12" height="2" rx="1" transform="rotate(45 8.41422 7)" fill="black" />
                        </svg></span>
                    <div class="d-flex flex-column text-light pe-0 pe-sm-10 pt-2">
                        <span>
                            <asp:Literal ID="ltldmsge" runat="server"></asp:Literal></span>
                    </div>
                </div>

                <div class="card card-flush">
                    <div class="card-header align-items-center py-5 gap-2 gap-md-5">
                        <div class="card-title">

                            <h2><%= Resources.top.aspx.orderid.ToString()%>
                                <asp:Literal ID="ltlorderidtop" runat="server"></asp:Literal></h2>

                        </div>

                    </div>
                    <div class="card-body pt-0">

                        <div class="table-responsive">
                            <table class="table align-middle table-row-dashed fs-6 gy-5 mb-0">
                                <thead>
                                    <tr class="bg-dark text-white text-start  fw-bolder fs-7 text-uppercase gs-0">
                                        <th class="ps-4 min-w-150px ">Items</th>
                                        <th class="text-end min-w-150px pe-4"><%= Resources.top.aspx.discription.ToString()%></th>
                                    </tr>
                                </thead>
                                <tbody class="fw-bold text-gray-800">

                                    <tr>
                                        <td class="ps-4 fw-bolder"><%= Resources.top.aspx.result.ToString()%>
                                                    </td>
                                        <td class="text-end pe-0 pe-4">
                                            <asp:Literal ID="ltlresult" runat="server"></asp:Literal>
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="ps-4 fw-bolder"><%= Resources.top.aspx.orderid.ToString()%>
                                                    </td>
                                        <td class="text-end pe-0 pe-4">
                                            <asp:Literal ID="ltlordennumber" runat="server"></asp:Literal>
                                        </td>

                                    </tr>

                                    <tr>
                                        <td class="ps-4 fw-bolder"><%= Resources.top.aspx.referenceid.ToString()%>
                                                    </td>
                                        <td class="text-end pe-0 pe-4">
                                            <asp:Literal ID="ltlrefencenumber" runat="server"></asp:Literal>
                                        </td>

                                    </tr>

                                    <%--<tr>
                                        <td class="fw-bolder">TrackId
                                                    </td>
                                        <td class="text-end pe-0">
                                            <asp:Literal ID="ltltrackid" runat="server"></asp:Literal>
                                        </td>

                                    </tr>--%>
                                    <tr>
                                        <td class="ps-4 fw-bolder"><%= Resources.top.aspx.transactionid.ToString()%>
                                                    </td>
                                        <td class="text-end pe-0 pe-4">
                                            <asp:Literal ID="ltltransactionid" runat="server"></asp:Literal>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="ps-4 fw-bolder"><%= Resources.top.aspx.patmentid.ToString()%>
                                                    </td>
                                        <td class="text-end pe-0 pe-4">
                                            <asp:Literal ID="ltlpaymentid" runat="server"></asp:Literal>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="ps-4 fw-bolder"><%= Resources.top.aspx.amount.ToString()%>
                                                    </td>
                                        <td class="text-end pe-0 pe-4">
                                            <asp:Literal ID="ltlamount" runat="server"></asp:Literal>
                                        </td>

                                    </tr>

                                </tbody>
                            </table>

                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
</div>
