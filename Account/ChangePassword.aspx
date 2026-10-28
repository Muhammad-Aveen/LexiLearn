<%@ Page Title="Change password" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="Account_ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">
    <aside class="auth-side">
        <h2><asp:Literal ID="litSideTitle" runat="server" /></h2>
        <p class="muted"><asp:Literal ID="litSideText" runat="server" /></p>
    </aside>

    <div class="auth-card">
        <h1>Change your password</h1>

        <asp:Panel ID="pnlForced" runat="server" Visible="false" CssClass="alert alert-demo">
            You are using a temporary password. Choose your own now to continue.
        </asp:Panel>
        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtCurrent" Text="Current password" />
            <asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" MaxLength="64" autocomplete="current-password" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCurrent" ErrorMessage="Enter your current password." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtNew" Text="New password" />
            <div class="pw-wrap">
                <asp:TextBox ID="txtNew" runat="server" TextMode="Password" MaxLength="64" autocomplete="new-password" data-strength="pwMeter" />
                <button type="button" class="pw-toggle" data-toggle-pw>Show</button>
            </div>
            <div class="meter" id="pwMeter"><span></span></div>
            <div class="meter-label" id="pwMeterLabel"></div>
            <ul class="rules" id="pwMeterRules" aria-label="Password rules">
                <li data-rule="len">8 to 64 characters</li>
                <li data-rule="letter">A letter</li>
                <li data-rule="digit">A number</li>
            </ul>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew" ErrorMessage="Enter a new password." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNew" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,64}$" ErrorMessage="Use 8 to 64 characters with at least one letter and one number." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm new password" />
            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="64" autocomplete="new-password" />
            <div class="match-status" aria-live="polite"></div>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Type the new password again." CssClass="field-error" Display="Dynamic" />
            <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtNew" Operator="Equal" ErrorMessage="The two passwords do not match." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnSave" runat="server" Text="Save new password" CssClass="btn btn-coral btn-block" OnClick="btnSave_Click" />
    </div>
</section>
</asp:Content>
