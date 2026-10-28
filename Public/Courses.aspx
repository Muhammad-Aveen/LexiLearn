<%@ Page Title="Courses" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Courses.aspx.cs" Inherits="Public_Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="page-head wrap">
    <h1>Courses</h1>
    <p>Browse every course. You can look around without an account; sign up when you are ready to enrol.</p>
</section>

<section class="wrap">
    <div class="filters" role="search">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLanguage" Text="Language" />
            <asp:DropDownList ID="ddlLanguage" runat="server" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLevel" Text="Level" />
            <asp:DropDownList ID="ddlLevel" runat="server">
                <asp:ListItem Value="" Text="All levels" />
                <asp:ListItem Value="A1" Text="A1 Beginner" />
                <asp:ListItem Value="A2" Text="A2 Elementary" />
                <asp:ListItem Value="B1" Text="B1 Intermediate" />
            </asp:DropDownList>
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtSearch" Text="Search" />
            <asp:TextBox ID="txtSearch" runat="server" MaxLength="60" placeholder="e.g. greetings" />
        </div>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-dark" OnClick="btnSearch_Click" />
    </div>

    <p class="muted" aria-live="polite"><asp:Literal ID="litCount" runat="server" /></p>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">
        <strong>No courses match your search.</strong><br />
        <a runat="server" href="~/Public/Courses.aspx">Clear the filters</a> and try again.
    </asp:Panel>

    <div class="course-grid">
        <asp:Repeater ID="rptCourses" runat="server">
            <ItemTemplate>
                <article class="course-card">
                    <div class="meta">
                        <span class="lang-tag"><%#: Eval("NativeName") %></span>
                        <span class="lvl"><%#: Eval("Level") %></span>
                    </div>
                    <h3><%#: Eval("Title") %></h3>
                    <p><%#: Eval("Description") %></p>
                    <div class="foot">
                        <span><%#: Eval("LessonCount") %> lessons &middot; <%#: Eval("LearnerCount") %> learners</span>
                        <a class="btn btn-outline btn-sm" href="<%# ResolveUrl("~/Public/CourseDetails.aspx?id=" + Eval("CourseID")) %>">View course</a>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</section>
</asp:Content>
