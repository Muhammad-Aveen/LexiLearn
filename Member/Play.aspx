<%@ Page Title="Play" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Play.aspx.cs" Inherits="Member_Play" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">

<asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="empty">
    <h2><asp:Literal ID="litError" runat="server" /></h2>
    <a class="btn btn-dark" runat="server" href="~/Member/Games.aspx">Back to games</a>
</asp:Panel>

<asp:Panel ID="pnlGame" runat="server" Visible="false">
    <div class="crumbs"><a runat="server" href="~/Member/Games.aspx">Games</a> &rsaquo; <asp:Literal ID="litCourse" runat="server" /></div>
    <h1><asp:Literal ID="litTitle" runat="server" /></h1>

    <div class="game" runat="server" id="gameRoot">
        <div class="box" id="gameIntro">
            <p><asp:Literal ID="litHelp" runat="server" /></p>
            <button type="button" class="btn btn-coral" id="gameStart">Start</button>
        </div>
        <div id="gameStage" hidden></div>
        <p class="tts-note" id="gameNote" aria-live="polite"></p>
    </div>

    <asp:HiddenField ID="hfScore" runat="server" />
    <asp:HiddenField ID="hfTotal" runat="server" />
    <asp:Button ID="btnFinish" runat="server" Text="Finish" CssClass="hp" CausesValidation="false" OnClick="btnFinish_Click" TabIndex="-1" />
    <asp:Literal ID="litData" runat="server" />
</asp:Panel>

<asp:Panel ID="pnlResult" runat="server" Visible="false" CssClass="box result">
    <div class="eyebrow"><asp:Literal ID="litResultGame" runat="server" /></div>
    <h2 class="big"><asp:Literal ID="litResultScore" runat="server" /></h2>
    <p><asp:Literal ID="litResultText" runat="server" /></p>
    <p>
        <a class="btn btn-coral" runat="server" id="lnkAgain" href="~/Member/Games.aspx">Play again</a>
        <a class="btn btn-outline" runat="server" href="~/Member/Games.aspx">All games</a>
        <a class="btn btn-outline" runat="server" href="~/Member/Leaderboard.aspx">Leaderboard</a>
    </p>
</asp:Panel>

<script src="<%= ResolveUrl("~/Content/js/games.js") %>"></script>
</asp:Content>
