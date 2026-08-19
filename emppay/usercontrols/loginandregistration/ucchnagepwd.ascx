<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="ucchnagepwd.ascx.vb" Inherits="emppay.ucchnagepwd" %>

<div class="w-lg-500px bg-body rounded shadow-sm p-10 p-lg-15 mx-auto">
    <div class="form w-100" novalidate="novalidate" id="kt_password_reset_form">
        <div class="text-center mb-10">
            <%--<div class="text-center mb-10">
                <a href="index.html" class="m-12">
                    <img alt="Logo" src="/assets/media/alsayer-logo.svg" class="h-120px" />
                </a>
                <h1 class="text-dark my-6"><%= Resources.top.aspx.welcometoALSAYERdealersportal.ToString()%></h1>
            </div>--%>
            <div class="text-gray-800 fw-bold fs-4"> <%= Resources.top.aspx.kindlysetnewpasswordforuser.ToString()%> </div>
        </div>

        <div class="alert  bg-light-success border border-success border-3 d-flex flex-column flex-sm-row w-100 p-5 mb-10" id="DivSucess" runat="server" visible="false">
            <span class="svg-icon svg-icon-2hx svg-icon-success me-4 mb-5 mb-sm-0">
                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                    <path opacity="0.3" d="M10.3 14.3L11 13.6L7.70002 10.3C7.30002 9.9 6.7 9.9 6.3 10.3C5.9 10.7 5.9 11.3 6.3 11.7L10.3 15.7C9.9 15.3 9.9 14.7 10.3 14.3Z" fill="black" />
                    <path d="M22 12C22 17.5 17.5 22 12 22C6.5 22 2 17.5 2 12C2 6.5 6.5 2 12 2C17.5 2 22 6.5 22 12ZM11.7 15.7L17.7 9.70001C18.1 9.30001 18.1 8.69999 17.7 8.29999C17.3 7.89999 16.7 7.89999 16.3 8.29999L11 13.6L7.70001 10.3C7.30001 9.89999 6.69999 9.89999 6.29999 10.3C5.89999 10.7 5.89999 11.3 6.29999 11.7L10.3 15.7C10.5 15.9 10.8 16 11 16C11.2 16 11.5 15.9 11.7 15.7Z" fill="black" />
                </svg>
            </span>
            
            <div class="d-flex flex-column pe-0 ">
                <h5 class="mb-1">  <%= Resources.top.aspx.passwordhasbeensuccessfullychanged.ToString()%> </h5>
                <span><b>Please use link to  <a href ='/<%=Global.Resources.top.aspx.CurrentLang.ToString()%>/login'><%=Global.Resources.top.aspx.login.ToString()%></a></b></span>
            </div>
        </div>

        <div class="alert bg-light-danger border border-danger border-3 d-flex flex-column flex-sm-row w-100 p-5 mb-10" id="DivDanger" runat="server" visible="false">
            <span class="svg-icon svg-icon-2hx svg-icon-danger me-4 mb-5 mb-sm-0">
                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none">
                    <path opacity="0.3" d="M12 10.6L14.8 7.8C15.2 7.4 15.8 7.4 16.2 7.8C16.6 8.2 16.6 8.80002 16.2 9.20002L13.4 12L12 10.6ZM10.6 12L7.8 14.8C7.4 15.2 7.4 15.8 7.8 16.2C8 16.4 8.3 16.5 8.5 16.5C8.7 16.5 8.99999 16.4 9.19999 16.2L12 13.4L10.6 12Z" fill="black" />
                    <path d="M22 12C22 17.5 17.5 22 12 22C6.5 22 2 17.5 2 12C2 6.5 6.5 2 12 2C17.5 2 22 6.5 22 12ZM13.4 12L16.2 9.20001C16.6 8.80001 16.6 8.19999 16.2 7.79999C15.8 7.39999 15.2 7.39999 14.8 7.79999L12 10.6L9.2 7.79999C8.8 7.39999 8.2 7.39999 7.8 7.79999C7.4 8.19999 7.4 8.80001 7.8 9.20001L10.6 12L7.8 14.8C7.4 15.2 7.4 15.8 7.8 16.2C8 16.4 8.3 16.5 8.5 16.5C8.7 16.5 9 16.4 9.2 16.2L12 13.4L14.8 16.2C15 16.4 15.3 16.5 15.5 16.5C15.7 16.5 16 16.4 16.2 16.2C16.6 15.8 16.6 15.2 16.2 14.8L13.4 12Z" fill="black" />
                </svg>
            </span>
            <div class="d-flex flex-column pe-0 ">
                <h5 class="mb-1"><%= Resources.top.aspx.somethingwentwrong.ToString()%></h5>
                <span>
                    <b>
                        <asp:Literal ID="ltlMsge" runat="server"></asp:Literal></b></span>
            </div>
        </div>
        <div class="mb-10 fv-row" data-kt-password-meter="true">
            <div class="mb-1">
               <%-- <label class="form-label fw-bolder text-dark fs-6">Password</label>--%>
                <div class="position-relative mb-3">
                    <input class="form-control form-control-lg form-control-solid" type="password" placeholder="" name="password" autocomplete="off" runat="server" id="txtoldpwd" />

                </div>
                
                <div class="fv-plugins-message-container invalid-feedback">
                    <div data-field="username" data-validator="notEmpty">
                        <asp:RequiredFieldValidator ID="reqolspwd" runat="server" CssClass="Requiredcls"
                            ValidationGroup="P1" ControlToValidate="txtoldpwd" Display="Dynamic" ErrorMessage=""></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
            
        </div>

        <div class="mb-10 fv-row" data-kt-password-meter="true">
            <div class="mb-1">
               <%-- <label class="form-label fw-bolder text-dark fs-6">Password</label>--%>
                <div class="position-relative mb-3">
                    <input class="form-control form-control-lg form-control-solid" type="password" placeholder="" name="password" autocomplete="off" runat="server" id="txtnewpwd" />

                    <span class="btn btn-sm btn-icon position-absolute translate-middle top-50 end-0 me-n2" data-kt-password-meter-control="visibility">
                        <i class="bi bi-eye-slash fs-2"></i>
                        <i class="bi bi-eye fs-2 d-none"></i>
                    </span>
                </div>
                <div class="d-flex align-items-center mb-3" data-kt-password-meter-control="highlight">
                    <div class="flex-grow-1 bg-secondary bg-active-success rounded h-5px me-2"></div>
                    <div class="flex-grow-1 bg-secondary bg-active-success rounded h-5px me-2"></div>
                    <div class="flex-grow-1 bg-secondary bg-active-success rounded h-5px me-2"></div>
                    <div class="flex-grow-1 bg-secondary bg-active-success rounded h-5px"></div>
                </div>
                <div class="fv-plugins-message-container invalid-feedback">
                    <div data-field="username" data-validator="notEmpty">
                        <asp:RequiredFieldValidator ID="reqpwd" runat="server" CssClass="Requiredcls"
                            ValidationGroup="P1" ControlToValidate="txtnewpwd" Display="Dynamic" ErrorMessage=""></asp:RequiredFieldValidator>

                         <span style="display: none;" class="Requiredcls" id="ContentPlaceHolder1_PW_CV_Special"><%= Resources.top.aspx.passwordStrenth.ToString()%></span>
                    </div>
                </div>
            </div>
            <div class="text-muted"> <%= Resources.top.aspx.useormorecharacterswithamixoflettersnumberssymbols.ToString()%> </div>
        </div>
        <div class="fv-row mb-10">
           <%-- <label class="form-label fw-bolder text-dark fs-6">Confirm Password</label>--%>
            <input class="form-control form-control-lg form-control-solid" id="txtcomppwd" runat="server" type="password" placeholder="" name="confirm-password" autocomplete="off" />
            <!-- <div class="fv-plugins-message-container invalid-feedback"><div data-field="username" data-validator="username">Confirm Password doesnot match</div></div> -->

            <div class="fv-plugins-message-container invalid-feedback">
                <div data-field="username" data-validator="notEmpty">
                    <asp:RequiredFieldValidator ID="reqconpwd" runat="server" CssClass="Requiredcls"
                        ValidationGroup="P1" ControlToValidate="txtcomppwd" Display="Dynamic" ErrorMessage=""></asp:RequiredFieldValidator>

                    <asp:CompareValidator ID="comparePasswords" runat="server" ControlToCompare="txtnewpwd" ControlToValidate="txtcomppwd"
                        ErrorMessage="Your passwords do not match up!"
                        Display="Dynamic" ValidationGroup="P1" />
                </div>
            </div>
        </div>
       
        <div class="text-center">
            <%-- <button type="button" id="kt_new_password_submit" class="btn btn-lg btn-primary fw-bolder">
            <span class="indicator-label">Submit</span>
            <span class="indicator-progress">Please wait...
								
                <span class="spinner-border spinner-border-sm align-middle ms-2"></span></span>  btn btn-lg btn-primary fw-bolder
        </button>--%>

            <asp:Button ID="btnsignin" runat="server" Text="Button" CausesValidation ="true" ValidationGroup ="P1" CssClass="btn btn-lg btn-primary w-100 mb-5 mt-5" />
        </div>

    </div>
</div>