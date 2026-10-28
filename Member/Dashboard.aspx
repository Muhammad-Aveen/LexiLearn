<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Member_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">

<div class="hello">
    <h1><asp:Literal ID="litGreeting" runat="server" />, <asp:Literal ID="litName" runat="server" /></h1>
    <span class="lang-tag"><asp:Literal ID="litLanguage" runat="server" /> &middot; level <asp:Literal ID="litLevel" runat="server" /></span>
</div>

<asp:Panel ID="pnlBadge" runat="server" Visible="false" CssClass="alert alert-ok" role="status" style="margin-top:16px">
    <asp:Literal ID="litBadge" runat="server" />
</asp:Panel>

<div class="panel-grid">
    <div class="stat sun">
        <div class="k">Daily streak</div>
        <div class="v"><asp:Literal ID="litStreak" runat="server" /></div>
        <div class="sub">Longest: <asp:Literal ID="litLongest" runat="server" /></div>
    </div>
    <div class="stat">
        <div class="k">Level <asp:Literal ID="litLevelNo" runat="server" /> &middot; <asp:Literal ID="litXp" runat="server" /> XP</div>
        <div class="bar" role="img" aria-label="Progress to the next level"><span runat="server" id="barLevel"></span></div>
        <div class="sub"><asp:Literal ID="litToNext" runat="server" /></div>
    </div>
    <div class="stat">
        <div class="k">Daily goal</div>
        <div class="v"><asp:Literal ID="litGoal" runat="server" /></div>
        <div class="bar" role="img" aria-label="Progress to today's goal"><span runat="server" id="barGoal"></span></div>
        <div class="sub">activities done today</div>
    </div>
</div>

<div class="cards-2">
    <asp:Panel ID="pnlContinue" runat="server" CssClass="continue">
        <div class="eyebrow">Continue learning</div>
        <h2><asp:Literal ID="litContCourse" runat="server" /></h2>
        <div class="bar"><span runat="server" id="barCont"></span></div>
        <p style="margin:10px 0 0;color:#C9C5F2"><asp:Literal ID="litContText" runat="server" /></p>
        <a class="btn btn-sun" runat="server" id="lnkContinue" href="~/Member/MyCourses.aspx">Resume lesson</a>
    </asp:Panel>

    <div class="box">
        <div class="eyebrow">Flashcards</div>
        <h2 style="margin:8px 0"><asp:Literal ID="litDue" runat="server" /></h2>
        <p class="muted"><asp:Literal ID="litDueText" runat="server" /></p>
        <a class="btn btn-coral btn-sm" runat="server" id="lnkReview" href="~/Member/Flashcards.aspx">Start review</a>
    </div>
</div>

<div class="cards-2">
    <asp:Panel ID="pnlWotd" runat="server" CssClass="box">
        <div class="eyebrow">Word of the day</div>
        <div class="fc-word wotd"><asp:Literal ID="litWord" runat="server" /></div>
        <div class="choice-pron"><asp:Literal ID="litWordPron" runat="server" /></div>
        <p style="font-weight:700;margin:0 0 12px"><asp:Literal ID="litWordMeaning" runat="server" /></p>
        <button type="button" class="btn btn-mint btn-sm" runat="server" id="btnWotdListen">Listen</button>
        <asp:Button ID="btnSaveWotd" runat="server" Text="Save word" CssClass="btn btn-outline btn-sm" OnClick="btnSaveWotd_Click" />
        <p class="tts-note" id="wotdNote" aria-live="polite"><asp:Literal ID="litWotdMsg" runat="server" /></p>
    </asp:Panel>

    <div class="box">
        <div class="eyebrow">Daily challenge</div>
        <h2 style="margin:8px 0">5 questions, up to +40 XP</h2>
        <p class="muted"><asp:Literal ID="litDailyState" runat="server" /></p>
        <a class="btn btn-coral btn-sm" runat="server" id="lnkDaily" href="~/Member/Play.aspx?game=daily">Play now</a>
        <a class="btn btn-outline btn-sm" runat="server" href="~/Member/Games.aspx">All games</a>
    </div>
</div>

<div class="box" style="margin-bottom:16px">
    <div class="eyebrow">XP this week</div>
    <div class="week">
        <asp:Repeater ID="rptWeek" runat="server">
            <ItemTemplate>
                <div class="col <%# (bool)Eval("IsToday") ? "today" : "" %>">
                    <div class="barwrap"><div class="barv" style="height:<%# Eval("Percent") %>%" title="<%# Eval("Xp") %> XP"></div></div>
                    <span><%#: Eval("Label") %></span>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>

<div class="box" style="margin-bottom:16px">
    <div class="eyebrow">Latest badges</div>
    <asp:Panel ID="pnlNoBadges" runat="server" Visible="false"><p class="muted" style="margin-top:10px">Finish a lesson to earn your first badge.</p></asp:Panel>
    <div class="badge-row">
        <asp:Repeater ID="rptBadges" runat="server">
            <ItemTemplate>
                <div class="badge-chip">
                    <span class="medal medal-<%#: Eval("IconKey") %>" aria-hidden="true"></span>
                    <span><strong><%#: Eval("Name") %></strong><small><%#: Eval("Description") %></small></span>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <a runat="server" href="~/Member/Progress.aspx">See all badges and progress</a>
</div>

<div class="cards-2">
    <div class="box">
        <div class="eyebrow">My courses</div>
        <asp:Panel ID="pnlNoCourses" runat="server" Visible="false">
            <p class="muted" style="margin-top:10px">You have not enrolled in a course yet.</p>
            <a class="btn btn-coral btn-sm" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
        </asp:Panel>
        <ul class="mini-list">
            <asp:Repeater ID="rptMyCourses" runat="server">
                <ItemTemplate>
                    <li class="mini">
                        <div class="top">
                            <span><%#: Eval("Title") %><small><%#: Eval("NativeName") %> &middot; <%#: Eval("Level") %></small></span>
                            <a href="<%# ResolveUrl("~/Public/CourseDetails.aspx?id=" + Eval("CourseID")) %>">Open</a>
                        </div>
                        <div class="progress-row">
                            <div class="bar"><span style="width:<%# ContentHelper.Percent(Eval("DoneLessons"), Eval("TotalLessons")) %>%"></span></div>
                            <%# Eval("DoneLessons") %>/<%# Eval("TotalLessons") %>
                        </div>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
    </div>

    <div class="box">
        <div class="eyebrow">Recommended for you</div>
        <asp:Panel ID="pnlNoRecs" runat="server" Visible="false">
            <p class="muted" style="margin-top:10px">You have joined every course we have. More are on the way.</p>
        </asp:Panel>
        <ul class="mini-list">
            <asp:Repeater ID="rptRecs" runat="server">
                <ItemTemplate>
                    <li class="mini">
                        <div class="top">
                            <span><%#: Eval("Title") %><small><%#: Eval("NativeName") %> &middot; <%#: Eval("LessonCount") %> lessons</small></span>
                            <a class="btn btn-outline btn-sm" href="<%# ResolveUrl("~/Public/CourseDetails.aspx?id=" + Eval("CourseID")) %>">View</a>
                        </div>
                    </li>
                </ItemTemplate>
            </asp:Repeater>
        </ul>
    </div>
</div>

</asp:Content>
