<%@ Page Title="Progress" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Progress.aspx.cs" Inherits="Member_Progress" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Your progress</h1>
<p class="muted">Everything you have achieved so far.</p>

<div class="panel-grid">
    <div class="stat sun"><div class="k">Level</div><div class="v"><asp:Literal ID="litLevel" runat="server" /></div><div class="sub"><asp:Literal ID="litXp" runat="server" /> XP in total</div></div>
    <div class="stat"><div class="k">Streak</div><div class="v"><asp:Literal ID="litStreak" runat="server" /></div><div class="sub">Longest: <asp:Literal ID="litLongest" runat="server" /></div></div>
    <div class="stat"><div class="k">Lessons finished</div><div class="v"><asp:Literal ID="litLessons" runat="server" /></div><div class="sub"><asp:Literal ID="litCourses" runat="server" /> course(s) completed</div></div>
    <div class="stat"><div class="k">Words saved</div><div class="v"><asp:Literal ID="litSaved" runat="server" /></div><div class="sub"><asp:Literal ID="litMastered" runat="server" /> mastered</div></div>
    <div class="stat"><div class="k">Quizzes passed</div><div class="v"><asp:Literal ID="litQuizzes" runat="server" /></div><div class="sub"><asp:Literal ID="litPerfect" runat="server" /> perfect score(s)</div></div>
    <div class="stat"><div class="k">Games played</div><div class="v"><asp:Literal ID="litGames" runat="server" /></div><div class="sub"><asp:Literal ID="litBest" runat="server" /></div></div>
</div>

<div class="box" style="margin-bottom:16px">
    <div class="eyebrow">Course progress</div>
    <asp:Panel ID="pnlNoCourses" runat="server" Visible="false"><p class="muted" style="margin-top:10px">You have not joined a course yet. <a runat="server" href="~/Public/Courses.aspx">Browse courses</a></p></asp:Panel>
    <ul class="mini-list">
        <asp:Repeater ID="rptCourses" runat="server">
            <ItemTemplate>
                <li class="mini">
                    <div class="top"><span><%#: Eval("Title") %><small><%#: Eval("NativeName") %> &middot; <%#: Eval("Level") %></small></span></div>
                    <div class="progress-row">
                        <div class="bar"><span style="width:<%# ContentHelper.Percent(Eval("DoneLessons"), Eval("TotalLessons")) %>%"></span></div>
                        <%# Eval("DoneLessons") %>/<%# Eval("TotalLessons") %> lessons
                    </div>
                </li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</div>

<h2>Badges</h2>
<p class="muted"><asp:Literal ID="litBadgeCount" runat="server" /></p>
<div class="badge-grid">
    <asp:Repeater ID="rptBadges" runat="server">
        <ItemTemplate>
            <div class="badge-card <%# Convert.ToInt32(Eval("IsEarned")) == 1 ? "earned" : "locked" %>">
                <span class="medal medal-<%#: Eval("IconKey") %>" aria-hidden="true"></span>
                <strong><%#: Eval("Name") %></strong>
                <small><%#: Eval("Description") %></small>
                <small><%# EarnedText(Eval("DateEarned")) %></small>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

<h2 style="margin-top:32px">Quiz history</h2>
<asp:Panel ID="pnlNoQuizzes" runat="server" Visible="false" CssClass="empty">
    No quiz attempts yet. <a runat="server" href="~/Member/Quizzes.aspx">Take your first quiz</a>.
</asp:Panel>
<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Quiz</th><th scope="col">Score</th><th scope="col">Result</th><th scope="col">Date</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rptAttempts" runat="server">
            <ItemTemplate>
                <tr>
                    <td><%#: Eval("QuizTitle") %><br /><small class="muted"><%#: Eval("CourseTitle") %></small></td>
                    <td><%#: Eval("Score") %> / <%#: Eval("TotalQuestions") %></td>
                    <td><%# Convert.ToInt32(Eval("Passed")) == 1 ? "Passed" : "Not passed" %></td>
                    <td><%# Convert.ToDateTime(Eval("AttemptDate")).ToString("d MMM yyyy") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
</asp:Content>
