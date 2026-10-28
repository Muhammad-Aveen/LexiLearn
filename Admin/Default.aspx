<%@ Page Title="Admin dashboard" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Admin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div>
        <span class="tag"><asp:Literal ID="litLevel" runat="server" /></span>
        <h1>Admin dashboard</h1>
    </div>
    <span class="who-pill">Signed in as <asp:Literal ID="litName" runat="server" /></span>
</div>

<div class="kpis">
    <div class="kpi up"><div class="k">Members</div><div class="v"><asp:Literal ID="litMembers" runat="server" /></div><div class="s">+<asp:Literal ID="litNew" runat="server" /> this week</div></div>
    <div class="kpi"><div class="k">Active today</div><div class="v"><asp:Literal ID="litActive" runat="server" /></div><div class="s">learners</div></div>
    <div class="kpi"><div class="k">Enrolments</div><div class="v"><asp:Literal ID="litEnrol" runat="server" /></div><div class="s">across <asp:Literal ID="litCourses" runat="server" /> published courses</div></div>
    <div class="kpi warn"><div class="k">Open reports</div><div class="v"><asp:Literal ID="litReports" runat="server" /></div><div class="s">forum posts to review</div></div>
</div>

<div class="quick">
    <a class="btn btn-dark btn-sm" runat="server" href="~/Admin/Lessons.aspx?new=1">Add lesson</a>
    <a class="btn btn-dark btn-sm" runat="server" href="~/Admin/Vocabulary.aspx?new=1">Add vocabulary</a>
    <a class="btn btn-dark btn-sm" runat="server" href="~/Admin/Quizzes.aspx?new=1">New quiz</a>
    <a class="btn btn-coral btn-sm" runat="server" href="~/Admin/Announcements.aspx">Send announcement</a>
</div>

<div class="grid-2">
    <div class="panel-box">
        <h2>New members, last 8 weeks</h2>
        <asp:Literal ID="litChart" runat="server" />
    </div>
    <div class="panel-box">
        <h2>Most popular courses</h2>
        <div class="hbars">
            <asp:Repeater ID="rptPopular" runat="server">
                <ItemTemplate>
                    <div class="hbar">
                        <div class="lab"><span><%#: Eval("Title") %></span><span><%#: Eval("Enrolled") %></span></div>
                        <div class="track"><span style="width:<%# BarWidth(Eval("Enrolled")) %>%"></span></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
    <div class="panel-box">
        <h2>Recent admin activity</h2>
        <ul class="feed">
            <asp:Repeater ID="rptActivity" runat="server">
                <ItemTemplate>
                    <li><strong><%#: Eval("AdminName") %></strong> <%#: Eval("Action") %><%# DetailText(Eval("Details")) %> <time>&middot; <%# ContentHelper.TimeAgo(Eval("CreatedAt")) %></time></li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
        <asp:Panel ID="pnlNoActivity" runat="server" Visible="false"><p class="muted">Nothing has happened yet.</p></asp:Panel>
    </div>
    <div class="panel-box">
        <h2>Needs attention</h2>
        <ul class="attn">
            <li><span><asp:Literal ID="litAttnReports" runat="server" /> forum posts reported</span> <a runat="server" href="~/Admin/Forum.aspx">Review</a></li>
            <li><span><asp:Literal ID="litAttnMessages" runat="server" /> unread contact messages</span> <a runat="server" href="~/Admin/Messages.aspx">Open</a></li>
            <li><span><asp:Literal ID="litAttnCourses" runat="server" /> draft courses</span> <a runat="server" href="~/Admin/Courses.aspx">Publish</a></li>
            <li><span><asp:Literal ID="litAttnLessons" runat="server" /> draft lessons</span> <a runat="server" href="~/Admin/Lessons.aspx">Publish</a></li>
        </ul>
    </div>
</div>
</asp:Content>
