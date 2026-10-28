<%@ Page Title="Flashcards" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Flashcards.aspx.cs" Inherits="Member_Flashcards" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Flashcards</h1>
<p class="muted">Words come back right before you forget them. Say how well you knew each one and LexiLearn plans the next review.</p>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-ok" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">
    <h2>You have no saved words yet</h2>
    <p>Press <strong>Save word</strong> on any lesson card, or add every word from the courses you joined in one go.</p>
    <asp:Button ID="btnAddAll" runat="server" Text="Add all words from my courses" CssClass="btn btn-coral" OnClick="btnAddAll_Click" />
    <a class="btn btn-outline" runat="server" href="~/Member/MyCourses.aspx">Go to my courses</a>
</asp:Panel>

<asp:Panel ID="pnlCaughtUp" runat="server" Visible="false" CssClass="empty">
    <h2>You are all caught up!</h2>
    <p><asp:Literal ID="litNext" runat="server" /></p>
    <a class="btn btn-coral" runat="server" href="~/Member/Flashcards.aspx?all=1">Practise anyway</a>
    <a class="btn btn-outline" runat="server" href="~/Member/Games.aspx">Play a game</a>
</asp:Panel>

<asp:Panel ID="pnlSession" runat="server" Visible="false" CssClass="fc">
    <div class="fc-top"><span id="fcCount" aria-live="polite"></span><span id="fcBox"></span></div>
    <div class="bar"><span id="fcBar" style="width:0%"></span></div>

    <div class="fc-card" id="fcCard" tabindex="0" role="button" aria-label="Card. Press to see the meaning.">
        <div id="fcFront">
            <div class="fc-word" id="fcWord"></div>
            <div class="fc-pron" id="fcPron"></div>
            <button type="button" class="btn btn-mint btn-sm" id="fcListen">Listen</button>
            <div class="fc-tap">Tap the card, or press Space, to see the meaning</div>
        </div>
        <div id="fcBack" hidden>
            <div class="fc-meaning" id="fcMeaning"></div>
            <div class="fc-ex" id="fcEx"></div>
        </div>
    </div>
    <p class="tts-note" id="fcNote" aria-live="polite"></p>

    <div class="fc-actions" id="fcRate" hidden>
        <button type="button" class="btn btn-outline" data-rate="again">Again<small>see it soon (1)</small></button>
        <button type="button" class="btn btn-dark" data-rate="good">Good<small>a bit later (2)</small></button>
        <button type="button" class="btn btn-mint" data-rate="easy">Easy<small>much later (3)</small></button>
    </div>

    <asp:HiddenField ID="hfResults" runat="server" />
    <asp:Button ID="btnFinish" runat="server" Text="Finish" CssClass="hp" CausesValidation="false" OnClick="btnFinish_Click" TabIndex="-1" />
    <asp:Literal ID="litData" runat="server" />
</asp:Panel>

<script src="<%= ResolveUrl("~/Content/js/flashcards.js") %>"></script>
</asp:Content>
