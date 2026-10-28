<%@ Page Title="Log in" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Account_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">

    <aside class="auth-side">
        <h2>Welcome back. Your streak is waiting.</h2>
        <p class="muted">Pick up where you left off, review today's flashcards and keep your daily goal on track.</p>
        <ul class="greetings" aria-label="Welcome back in four languages">
            <li><span class="g">Welcome back</span><span class="l">English</span></li>
            <li><span class="g">Selamat kembali</span><span class="l">Bahasa Melayu</span></li>
            <li><span class="g">欢迎回来</span><span class="l">Mandarin</span></li>
            <li><span class="g">おかえりなさい</span><span class="l">Japanese</span></li>
        </ul>
    </aside>

    <div class="auth-card">
        <h1>Log in</h1>

        <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert alert-ok" role="status">
            Your password was changed. Log in with your new password.
        </asp:Panel>
        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert">
            <asp:Literal ID="litMsg" runat="server" />
        </asp:Panel>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" autocomplete="email" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email address." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email, like name@example.com." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
            <div class="pw-wrap">
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="64" autocomplete="current-password" />
                <button type="button" class="pw-toggle" data-toggle-pw>Show</button>
            </div>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Enter your password." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field check">
            <asp:CheckBox ID="chkRemember" runat="server" Text="Keep me logged in for 14 days" />
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn btn-coral btn-block" OnClick="btnLogin_Click" />
        <p class="auth-foot"><a runat="server" href="~/Account/ForgotPassword.aspx">Forgot your password?</a></p>
        <p class="auth-foot">New to LexiLearn? <a runat="server" href="~/Account/Register.aspx">Create an account</a></p>
    </div>

</section>
</asp:Content>
