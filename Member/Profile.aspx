<%@ Page Title="Profile" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="Member_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Your profile</h1>
<p class="muted">Change your details, learning goals and reminder. Your email stays the same.</p>

<div class="form-card">
    <h2>Details and goals</h2>
    <asp:Panel ID="pnlMsg1" runat="server" Visible="false" CssClass="alert alert-ok" role="status"><asp:Literal ID="litMsg1" runat="server" /></asp:Panel>

    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtName" Text="Full name" />
        <asp:TextBox ID="txtName" runat="server" MaxLength="100" autocomplete="name" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ValidationGroup="profile" ErrorMessage="Enter your full name." CssClass="field-error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtName" ValidationGroup="profile" ValidationExpression="^.{2,100}$" ErrorMessage="Your name needs at least 2 characters." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="field">
        <span class="label">Email</span>
        <strong><asp:Literal ID="litEmail" runat="server" /></strong>
    </div>
    <div class="two">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLanguage" Text="Main language" />
            <asp:DropDownList ID="ddlLanguage" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlLanguage" ValidationGroup="profile" InitialValue="0" ErrorMessage="Choose a language." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLevel" Text="Level" />
            <asp:DropDownList ID="ddlLevel" runat="server">
                <asp:ListItem Value="A1" Text="A1 Beginner" />
                <asp:ListItem Value="A2" Text="A2 Elementary" />
                <asp:ListItem Value="B1" Text="B1 Intermediate" />
            </asp:DropDownList>
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="ddlGoal" Text="Daily goal" />
        <asp:DropDownList ID="ddlGoal" runat="server">
            <asp:ListItem Value="3" Text="Casual: 3 activities a day" />
            <asp:ListItem Value="5" Text="Regular: 5 activities a day" />
            <asp:ListItem Value="10" Text="Serious: 10 activities a day" />
            <asp:ListItem Value="15" Text="Intense: 15 activities a day" />
        </asp:DropDownList>
    </div>
    <div class="field">
        <div class="check"><asp:CheckBox ID="chkReminder" runat="server" Text="Email me a daily reminder" /></div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtTime" Text="Reminder time" />
        <asp:TextBox ID="txtTime" runat="server" TextMode="Time" />
    </div>
    <div class="field">
        <div class="check"><asp:CheckBox ID="chkLeaderboard" runat="server" Text="Show me on the leaderboard (as first name and last initial)" /></div>
    </div>
    <asp:Button ID="btnSaveProfile" runat="server" Text="Save changes" ValidationGroup="profile" CssClass="btn btn-coral" OnClick="btnSaveProfile_Click" />
</div>

<div class="form-card">
    <h2>Reminders and notifications</h2>
    <asp:Panel ID="pnlMsg3" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg3" runat="server" /></asp:Panel>
    <p class="muted">Turn the daily email on or off and choose its time in the form above. You can check how it looks with a test email.</p>
    <asp:Button ID="btnTestReminder" runat="server" Text="Send me a test reminder email" CssClass="btn btn-outline btn-sm" CausesValidation="false" OnClick="btnTestReminder_Click" />

    <h3 style="margin-top:22px;font-size:1.1rem">Pop-up reminders in this browser</h3>
    <p class="muted">While a LexiLearn tab is open, your browser can show a pop-up at your reminder time if you have not practised yet. This is separate from email and only works on this device.</p>
    <div class="row-actions">
        <button type="button" class="btn btn-mint btn-sm" id="bnOn">Turn on pop-ups</button>
        <button type="button" class="btn btn-outline btn-sm" id="bnOff">Turn off</button>
        <button type="button" class="btn btn-outline btn-sm" id="bnTest">Show a test pop-up</button>
    </div>
    <p class="tts-note" id="bnStatus" aria-live="polite"></p>
</div>

<div class="form-card">
    <h2>Change password</h2>
    <asp:Panel ID="pnlMsg2" runat="server" Visible="false" CssClass="alert alert-ok" role="status"><asp:Literal ID="litMsg2" runat="server" /></asp:Panel>

    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtCurrent" Text="Current password" />
        <asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" MaxLength="64" autocomplete="current-password" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCurrent" ValidationGroup="password" ErrorMessage="Enter your current password." CssClass="field-error" Display="Dynamic" />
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
            
        <p class="hint">8 to 64 characters, with at least one letter and one number.</p>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNew" ValidationGroup="password" ErrorMessage="Enter a new password." CssClass="field-error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtNew" ValidationGroup="password" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d).{8,64}$" ErrorMessage="Use 8 to 64 characters with at least one letter and one number." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm new password" />
        <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="64" autocomplete="new-password" />
        <div class="match-status" aria-live="polite"></div>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ValidationGroup="password" ErrorMessage="Type the new password again." CssClass="field-error" Display="Dynamic" />
        <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtNew" ValidationGroup="password" Operator="Equal" ErrorMessage="The two passwords do not match." CssClass="field-error" Display="Dynamic" />
    </div>
    <asp:Button ID="btnChangePassword" runat="server" Text="Change password" ValidationGroup="password" CssClass="btn btn-dark" OnClick="btnChangePassword_Click" />
</div>
</asp:Content>
