<%@ Page Title="Forgot password" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="Account_ForgotPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">

    <aside class="auth-side">
        <h2>It happens to everyone.</h2>
        <p class="muted">Enter the email you registered with. If we find it, we will send a 6-digit code so you can choose a new password.</p>
    </aside>

    <div class="auth-card">
        <h1>Reset your password</h1>

        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert">
            <asp:Literal ID="litMsg" runat="server" />
        </asp:Panel>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" autocomplete="email" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email address." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email, like name@example.com." CssClass="field-error" Display="Dynamic" />
        </div>

        <asp:Button ID="btnSend" runat="server" Text="Send code" CssClass="btn btn-coral btn-block" OnClick="btnSend_Click" />
        <p class="auth-foot"><a runat="server" href="~/Account/Login.aspx">Back to log in</a></p>
    </div>

</section>
</asp:Content>
