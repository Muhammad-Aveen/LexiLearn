<%@ Page Title="Games" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Games.aspx.cs" Inherits="Member_Games" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Games</h1>
<p class="muted">Short, playful practice with the words from your courses. Every game gives XP and counts towards your daily goal.</p>

<asp:Panel ID="pnlNoCourse" runat="server" Visible="false" CssClass="empty">
    <h2>Join a course to unlock the games</h2>
    <p>The games use the words from the courses you enrol in.</p>
    <a class="btn btn-coral" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
</asp:Panel>

<asp:Panel ID="pnlHub" runat="server">
    <div class="filters">
        <div class="field">
            <label for="courseSelect">Practise with</label>
            <select id="courseSelect" data-course-select>
                <asp:Repeater ID="rptCourses" runat="server">
                    <ItemTemplate><option value="<%#: Eval("CourseID") %>" <%# SelectedAttr(Eval("CourseID")) %>><%#: Eval("Title") %></option></ItemTemplate>
                </asp:Repeater>
            </select>
        </div>
    </div>

    <a class="game-card daily" data-game-link="daily" href="<%= GameUrl("daily") %>">
        <span class="eyebrow">Daily challenge</span>
        <h3>5 questions, up to +40 XP</h3>
        <p>The same five words for the whole day. Get all five right for a bonus.</p>
        <span class="best"><asp:Literal ID="litDaily" runat="server" /></span>
    </a>

    <div class="game-grid">
        <a class="game-card" data-game-link="match" href="<%= GameUrl("match") %>">
            <h3>Match Pairs</h3>
            <p>Match six words with their meanings. Fewer mistakes, more XP.</p>
            <span class="best"><asp:Literal ID="litMatch" runat="server" /></span>
        </a>
        <a class="game-card" data-game-link="sentence" href="<%= GameUrl("sentence") %>">
            <h3>Sentence Builder</h3>
            <p>Tap the pieces in the right order to build the sentence.</p>
            <span class="best"><asp:Literal ID="litSentence" runat="server" /></span>
        </a>
        <a class="game-card" data-game-link="listening" href="<%= GameUrl("listening") %>">
            <h3>Listening Challenge</h3>
            <p>Hear a word and pick what it means. Eight rounds.</p>
            <span class="best"><asp:Literal ID="litListening" runat="server" /></span>
        </a>
        <a class="game-card" data-game-link="speed" href="<%= GameUrl("speed") %>">
            <h3>Speed Round</h3>
            <p>How many can you get right in 60 seconds?</p>
            <span class="best"><asp:Literal ID="litSpeed" runat="server" /></span>
        </a>
    </div>
</asp:Panel>
</asp:Content>
