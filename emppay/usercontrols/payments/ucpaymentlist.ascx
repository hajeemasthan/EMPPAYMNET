<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ucpaymentlist.ascx.vb" Inherits="emppay.ucpaymentlist" %>
<div id="kt_content_container" class="d-flex flex-column-fluid align-items-start container-xxl">
    <div class="content flex-row-fluid" id="kt_content">
        <div class="row ">
            <div class="col-xl-12">
                <!-- 
									<div class="alert  bg-success d-flex flex-column flex-sm-row p-5 mb-10">
										<span class="svg-icon svg-icon-4hx svg-icon-light me-4 mb-5 mb-sm-0"><svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
											<rect opacity="0.3" x="2" y="2" width="20" height="20" rx="10" fill="black"/>
											<path d="M10.4343 12.4343L8.75 10.75C8.33579 10.3358 7.66421 10.3358 7.25 10.75C6.83579 11.1642 6.83579 11.8358 7.25 12.25L10.2929 15.2929C10.6834 15.6834 11.3166 15.6834 11.7071 15.2929L17.25 9.75C17.6642 9.33579 17.6642 8.66421 17.25 8.25C16.8358 7.83579 16.1642 7.83579 15.75 8.25L11.5657 12.4343C11.2533 12.7467 10.7467 12.7467 10.4343 12.4343Z" fill="black"/>
											</svg></span>
										<div class="d-flex flex-column text-light pe-0 pe-sm-10 pt-2">
											<h4 class="mb-2 text-light">#1245414 Submitted for Quote Generation</h4>
											<span>Please note the order number for future reference</span>
										</div>
									</div> -->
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
                            <div class="d-flex align-items-center position-relative my-1">
                                <span class="svg-icon svg-icon-1 position-absolute ms-4">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                                        <rect opacity="0.5" x="17.0365" y="15.1223" width="8.15546" height="2" rx="1" transform="rotate(45 17.0365 15.1223)" fill="black" />
                                        <path d="M11 19C6.55556 19 3 15.4444 3 11C3 6.55556 6.55556 3 11 3C15.4444 3 19 6.55556 19 11C19 15.4444 15.4444 19 11 19ZM11 5C7.53333 5 5 7.53333 5 11C5 14.4667 7.53333 17 11 17C14.4667 17 17 14.4667 17 11C17 7.53333 14.4667 5 11 5Z" fill="black" />
                                    </svg>
                                </span>
                                <input type="text" data-kt-ecommerce-order-filter="search" class="form-control form-control-solid w-250px ps-14" placeholder="Search" />
                            </div>
                        </div>

                    </div>
                    <div class="card-body pt-0">

                        <table class="table table-sm align-middle table-row-dashed fs-6 gy-3 dataTable no-footer" id="kt_ecommerce_sales_table">
                            <thead>
                                <tr class="bg-dark text-white text-start  fw-bolder fs-7 text-uppercase gs-0">
                                    <%-- <th class="ps-4  min-w-100px"><%= Resources.top.aspx.employeeid.ToString()%></th>--%>
                                    <%--  <th class="ps-4  min-w-100px"><%= Resources.top.aspx.employeename.ToString()%></th>--%>
                                    <th class="text-start"><%= Resources.top.aspx.date.ToString()%></th>
                                    <th class="text-start"><%= Resources.top.aspx.amount.ToString()%></th>
                                    <%--  <th class="text-start min-w-200px "><%= Resources.top.aspx.amountinwords.ToString()%></th>--%>
                                    <%--    <th class="text-start min-w-200px "><%= Resources.top.aspx.jobtitle.ToString()%></th>
                                    <th class="text-start min-w-200px "><%= Resources.top.aspx.plans.ToString()%></th>--%>
                                    <th class="text-start"><%= Resources.top.aspx.action.ToString()%></th>

                                </tr>
                            </thead>
                            <tbody class="fw-bold text-gray-800">

                                <asp:Repeater ID="rptemppaymentlist" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <asp:HiddenField ID="hdnempid" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "PERNR")%>' />
                                            <asp:HiddenField ID="hdnsapdate" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "date")%>' />
                                            <asp:HiddenField ID="hdnplan" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "PERNR")%>' />
                                            <asp:HiddenField ID="hdnamount" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "BETRG")%>' />
                                            <asp:HiddenField ID="hdnyr" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "PABRJ")%>' />
                                            <asp:HiddenField ID="hdnmonth" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "PABRP")%>' />

                                            <asp:HiddenField ID="hdngateway" runat="server" Value='<%#DataBinder.Eval(Container.DataItem, "BUKRS")%>' />

                                            <%-- <td data-kt-ecommerce-order-filter="order_id"><%#DataBinder.Eval(Container.DataItem, "PERNR")%>
                                            </td>--%>
                                            <%-- <td data-kt-ecommerce-order-filter="order_id"><%#DataBinder.Eval(Container.DataItem, "ENAME")%>
                                            </td>--%>
                                            <td data-order="ps-4 2022-01-17">
                                                <span><%#DataBinder.Eval(Container.DataItem, "PAYDT")%></span>
                                            </td>
                                            <td data-order="2022-01-17">
                                                <span><%#DataBinder.Eval(Container.DataItem, "BETRG")%>  (<%= Resources.top.aspx.kwd.ToString()%>)</span>
                                            </td>
                                            <%-- <td data-order="2022-01-17">
                                                <span><%#DataBinder.Eval(Container.DataItem, "AMT_WORD_EN")%></span>
                                            </td>--%>
                                            <%-- <td data-order="2022-01-17">
                                                <span><%#DataBinder.Eval(Container.DataItem, "JOBTITLE")%></span>
                                            </td>--%>
                                            <%--  <td data-order="2022-01-17">
                                                <span><%#DataBinder.Eval(Container.DataItem, "PLANS")%></span>
                                            </td>--%>
                                            <td class="text-end">
                                                <%--  <img src="/assets/media/KNETLogo.svg" style="height: 20px">--%>
                                                <%-- <a href="#" class="btn btn-sm btn-primary btn-active-dark ">Pay now </a>--%>
                                                <asp:LinkButton ID="LinkButton1" runat="server" CssClass="btn btn-sm btn-primary btn-active-dark w-100" CommandArgument='<%#IIf(IsDBNull(DataBinder.Eval(Container.DataItem, "PERNR")) = True, "", DataBinder.Eval(Container.DataItem, "PERNR"))%>' CommandName="pay">
 <%= Resources.top.aspx.paynow.ToString()%>  
                                                </asp:LinkButton>
                                            </td>

                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

    </div>
</div>
