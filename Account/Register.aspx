<%@ Page Title="Create your account" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Account_Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">

    <aside class="auth-side">
        <h2>Four languages. One small habit.</h2>
        <p class="muted">Join to save your progress, build a streak and unlock every course.</p>
        <ul class="greetings" aria-label="Hello in four languages">
            <li><span class="g">Hello</span><span class="l">English</span></li>
            <li><span class="g">Selamat datang</span><span class="l">Bahasa Melayu</span></li>
            <li><span class="g">你好</span><span class="l">Mandarin</span></li>
            <li><span class="g">こんにちは</span><span class="l">Japanese</span></li>
        </ul>
    </aside>

    <div class="auth-card">
        <h1>Create your account</h1>
        <p class="muted">We will email you a 6-digit code to confirm it is really you.</p>

        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert">
            <asp:Literal ID="litMsg" runat="server" />
        </asp:Panel>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtName" Text="Full name" />
            <asp:TextBox ID="txtName" runat="server" MaxLength="100" autocomplete="name" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Enter your full name." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtName" ValidationExpression="^.{2,100}$" ErrorMessage="Your name needs at least 2 characters." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" autocomplete="email" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email address." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email, like name@example.com." CssClass="field-error" Display="Dynamic" />
            <asp:Panel ID="pnlEmailTaken" runat="server" Visible="false" CssClass="field-error" role="alert">
                This email is already registered.
                <a runat="server" href="~/Account/Login.aspx">Log in</a> or
                <a runat="server" href="~/Account/ForgotPassword.aspx">reset your password</a>.
            </asp:Panel>
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
            <div class="pw-wrap">
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="64" autocomplete="new-password" data-strength="pwMeter" />
                <button type="button" class="pw-toggle" data-toggle-pw>Show</button>
            </div>
            <div class="meter" id="pwMeter"><span></span></div>
            <div class="meter-label" id="pwMeterLabel"></div>
            <ul class="rules" id="pwMeterRules" aria-label="Password rules">
                <li data-rule="len">8 to 64 characters</li>
                <li data-rule="letter">A letter</li>
                <li data-rule="digit">A number</li>
            </ul>
            
            <p class="hint">8 to 64 characters, with at least one letter and one number.</p>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Create a password." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,64}$" ErrorMessage="Use 8 to 64 characters with at least one letter and one number." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm password" />
            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="64" autocomplete="new-password" />
        <div class="match-status" aria-live="polite"></div>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Type your password again." CssClass="field-error" Display="Dynamic" />
            <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" Operator="Equal" ErrorMessage="The two passwords do not match." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLanguage" Text="Language you want to learn first" />
            <asp:DropDownList ID="ddlLanguage" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlLanguage" InitialValue="0" ErrorMessage="Choose a language to start with." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field">
            <span class="label">Daily goal</span>
            <asp:RadioButtonList ID="rblGoal" runat="server" RepeatLayout="UnorderedList" CssClass="choice-list">
                <asp:ListItem Value="3" Text="Casual: 3 activities a day" />
                <asp:ListItem Value="5" Text="Regular: 5 activities a day" Selected="True" />
                <asp:ListItem Value="10" Text="Serious: 10 activities a day" />
            </asp:RadioButtonList>
        </div>

        <asp:Button ID="btnRegister" runat="server" Text="Create account" CssClass="btn btn-coral btn-block" OnClick="btnRegister_Click" />
        <p class="auth-foot">Already have an account? <a runat="server" href="~/Account/Login.aspx">Log in</a></p>
    </div>

</section>
</asp:Content>
