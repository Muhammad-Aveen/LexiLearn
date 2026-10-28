<%@ Page Title="Course" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="CourseDetails.aspx.cs" Inherits="Public_CourseDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="wrap section">
    <div class="empty">
        <h2>We could not find that course</h2>
        <p>It may have been removed or not published yet.</p>
        <a class="btn btn-dark" runat="server" href="~/Public/Courses.aspx">See all courses</a>
    </div>
</asp:Panel>

<asp:Panel ID="pnlCourse" runat="server" Visible="false">
<section class="wrap detail-top">
    <div class="info">
        <div class="eyebrow"><a runat="server" href="~/Public/Courses.aspx">Courses</a> &rsaquo; <asp:Literal ID="litLangCrumb" runat="server" /></div>
        <h1><asp:Literal ID="litTitle" runat="server" /></h1>
        <p class="lead"><asp:Literal ID="litDescription" runat="server" /></p>
        <ul class="facts">
            <li><asp:Literal ID="litLevel" runat="server" /></li>
            <li><asp:Literal ID="litLessons" runat="server" /></li>
            <li><asp:Literal ID="litWords" runat="server" /></li>
            <li><asp:Literal ID="litLearners" runat="server" /></li>
        </ul>
    </div>

    <div class="enrol-box">
        <asp:Panel ID="pnlJoin" runat="server">
            <strong>Free to join</strong>
            <p class="muted" style="margin:6px 0 12px">Enrol to unlock every lesson, save words and track your progress.</p>
            <asp:Button ID="btnEnroll" runat="server" Text="Enrol in this course" CssClass="btn btn-coral btn-block" OnClick="btnEnroll_Click" />
            <asp:Panel ID="pnlGuestNote" runat="server" Visible="false"><p class="hint">You will be asked to log in or create a free account first.</p></asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlEnrolled" runat="server" Visible="false">
            <span class="tag">You are enrolled</span>
            <p class="muted" style="margin:10px 0 12px"><asp:Literal ID="litProgress" runat="server" /></p>
            <a class="btn btn-coral btn-block" runat="server" id="lnkContinue" href="~/Member/MyCourses.aspx">Continue learning</a>
            <asp:Button ID="btnUnenroll" runat="server" Text="Leave this course" CssClass="btn btn-outline btn-block btn-sm"
                OnClick="btnUnenroll_Click" OnClientClick="return confirm('Leave this course? Your progress is saved if you join again.');" />
        </asp:Panel>
    </div>
</section>

<section class="wrap section" style="padding-top:8px">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-ok" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
    <h2>Lessons</h2>
    <ol class="lesson-list">
        <asp:Repeater ID="rptLessons" runat="server">
            <ItemTemplate>
                <li class="lesson-row <%# RowClass(Container.DataItem) %>">
                    <span class="num"><%#: Eval("LessonOrder") %></span>
                    <span class="t"><%#: Eval("Title") %><small><%#: Eval("WordCount") %> words<%# FreeTag(Container.DataItem) %></small></span>
                    <%# LessonLink(Container.DataItem) %>
                </li>
            </ItemTemplate>
        </asp:Repeater>
    </ol>
</section>
</asp:Panel>
</asp:Content>
