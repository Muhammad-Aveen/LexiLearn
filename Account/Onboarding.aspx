<%@ Page Title="Set up your learning" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Onboarding.aspx.cs" Inherits="Account_Onboarding" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">

    <aside class="auth-side">
        <h2>Your account is ready.</h2>
        <p class="muted">Two quick questions so LexiLearn can suit you. You can change both later in your profile.</p>
    </aside>

    <div class="auth-card">
        <h1>Set up your learning</h1>

        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert">
            <asp:Literal ID="litMsg" runat="server" />
        </asp:Panel>

        <div class="field">
            <span class="label">Where are you starting from?</span>
            <asp:RadioButtonList ID="rblLevel" runat="server" RepeatLayout="UnorderedList" CssClass="choice-list">
                <asp:ListItem Value="A1" Text="A1: I am a complete beginner" Selected="True" />
                <asp:ListItem Value="A2" Text="A2: I know basic words and phrases" />
                <asp:ListItem Value="B1" Text="B1: I can handle everyday conversations" />
            </asp:RadioButtonList>
        </div>

        <div class="field">
            <span class="label">Daily reminder</span>
            <div class="check">
                <asp:CheckBox ID="chkReminder" runat="server" Text="Email me a reminder to practise" Checked="true" />
            </div>
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtTime" Text="What time suits you?" />
            <asp:TextBox ID="txtTime" runat="server" TextMode="Time" Text="19:00" />
            <p class="hint">We only email you at this time, once a day, and only if you have not practised yet.</p>
        </div>

        <asp:Button ID="btnSave" runat="server" Text="Start learning" CssClass="btn btn-coral btn-block" OnClick="btnSave_Click" />
        <p class="auth-foot"><a runat="server" href="~/Member/Dashboard.aspx">Skip for now</a></p>
    </div>

</section>
</asp:Content>
