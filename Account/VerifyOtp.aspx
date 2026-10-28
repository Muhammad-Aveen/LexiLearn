<%@ Page Title="Enter your code" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="VerifyOtp.aspx.cs" Inherits="Account_VerifyOtp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">

    <aside class="auth-side">
        <h2>Check your inbox.</h2>
        <p class="muted">The code works for <%= OtpService.ExpiryMinutes %> minutes. You have <%= OtpService.MaxAttempts %> tries before you need a new one.</p>
    </aside>

    <div class="auth-card">
        <h1>Enter your 6-digit code</h1>
        <p class="muted">We sent a code to <strong><asp:Literal ID="litEmail" runat="server" /></strong>.</p>

        <asp:Panel ID="pnlDemo" runat="server" Visible="false" CssClass="alert alert-demo">
            Demo mode is on, so no email was sent. Your code is:
            <span class="code"><asp:Literal ID="litDemoCode" runat="server" /></span>
        </asp:Panel>

        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert">
            <asp:Literal ID="litMsg" runat="server" />
        </asp:Panel>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtCode" Text="Verification code" />
            <asp:TextBox ID="txtCode" runat="server" MaxLength="6" CssClass="otp-input" inputmode="numeric" autocomplete="one-time-code" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCode" ErrorMessage="Enter the 6-digit code." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCode" ValidationExpression="^\d{6}$" ErrorMessage="The code is exactly 6 digits." CssClass="field-error" Display="Dynamic" />
        </div>

        <asp:Button ID="btnVerify" runat="server" Text="Verify" CssClass="btn btn-coral btn-block" OnClick="btnVerify_Click" />

        <div class="resend" id="resendWrap" data-seconds="<%= ResendSeconds %>">
            <span id="resendText">Did not get the code?</span>
            <asp:Button ID="btnResend" runat="server" Text="Send a new code" CssClass="btn-link" CausesValidation="false" OnClick="btnResend_Click" />
        </div>
        <p class="auth-foot"><a runat="server" href="~/Account/Login.aspx">Back to log in</a></p>
    </div>

</section>
</asp:Content>
