<%@ Page Title="My courses" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="MyCourses.aspx.cs" Inherits="Member_MyCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>My courses</h1>
<p class="muted">Pick up where you left off. Your progress is saved after every lesson.</p>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-ok" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">
    <h2>You have not enrolled in a course yet</h2>
    <p>Choose a language and join your first course. It is free.</p>
    <a class="btn btn-coral" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
</asp:Panel>

<asp:Repeater ID="rptCourses" runat="server" OnItemCommand="rptCourses_ItemCommand">
    <ItemTemplate>
        <div class="mycourse">
            <div class="main">
                <span class="lang-tag"><%#: Eval("NativeName") %></span> <span class="lvl"><%#: Eval("Level") %></span>
                <h3><%#: Eval("Title") %></h3>
                <div class="progress-row">
                    <div class="bar"><span style="width:<%# ContentHelper.Percent(Eval("DoneLessons"), Eval("TotalLessons")) %>%"></span></div>
                    <%# Eval("DoneLessons") %> of <%# Eval("TotalLessons") %> lessons
                </div>
            </div>
            <div class="btns">
                <a class="btn btn-coral btn-sm" href="<%# ContinueUrl(Container.DataItem) %>"><%# ContinueText(Container.DataItem) %></a>
                <a class="btn btn-outline btn-sm" href="<%# ResolveUrl("~/Public/CourseDetails.aspx?id=" + Eval("CourseID")) %>">Lessons</a>
                <asp:Button ID="btnLeave" runat="server" Text="Leave" CssClass="btn btn-outline btn-sm"
                    CommandName="leave" CommandArgument='<%# Eval("CourseID") %>'
                    OnClientClick="return confirm('Leave this course? Your progress is saved if you join again.');" />
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
</asp:Content>
