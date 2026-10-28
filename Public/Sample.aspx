<%@ Page Title="Free sample lesson" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Sample.aspx.cs" Inherits="Public_Sample" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<asp:Panel ID="pnlNone" runat="server" Visible="false" CssClass="wrap section">
    <div class="empty">
        <h2>No free sample lessons right now</h2>
        <p>You can still look at our courses.</p>
        <a class="btn btn-dark" runat="server" href="~/Public/Courses.aspx">See all courses</a>
    </div>
</asp:Panel>

<asp:Panel ID="pnlLesson" runat="server" Visible="false">
<section class="wrap lesson-wrap section">
    <div class="crumbs"><span class="tag">Free sample</span> &nbsp;<asp:Literal ID="litCrumbs" runat="server" /></div>
    <h1><asp:Literal ID="litTitle" runat="server" /></h1>

    <asp:Literal ID="litVideo" runat="server" />
    <div class="lesson-content"><asp:Literal ID="litContent" runat="server" /></div>

    <h2>Words in this lesson</h2>
    <p class="muted"><asp:Literal ID="litNote" runat="server" /></p>
    <div class="vocab-grid">
        <asp:Repeater ID="rptVocab" runat="server">
            <ItemTemplate>
                <article class="vocab">
                    <div class="word" lang="<%#: LangCode %>"><%#: Eval("Word") %></div>
                    <div class="pron"><%#: Eval("Pronunciation") %></div>
                    <div class="meaning"><%#: Eval("Translation") %></div>
                    <%# ContentHelper.ExampleHtml(Container.DataItem, LangCode, "ttsNote") %>
                    <%# ContentHelper.AudioHtml(Container.DataItem) %>
                    <div class="actions">
                        <button type="button" class="btn btn-mint btn-sm" data-speak="<%#: Eval("Word") %>" data-lang="<%#: LangCode %>" data-note="ttsNote">Listen</button>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <p class="tts-note" id="ttsNote" aria-live="polite"></p>

    <div class="cta-strip">
        <h2><asp:Literal ID="litStrip" runat="server" /></h2>
        <span>
            <asp:PlaceHolder ID="phStripGuest" runat="server">
                <a class="btn btn-sun" runat="server" href="~/Account/Register.aspx">Create a free account</a>
                <a class="btn btn-outline" style="border-color:#fff;color:#fff" runat="server" href="~/Account/Login.aspx">Log in</a>
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="phStripMember" runat="server" Visible="false">
                <a class="btn btn-sun" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
                <a class="btn btn-outline" style="border-color:#fff;color:#fff" runat="server" id="lnkStripDash" href="~/Member/Dashboard.aspx">My dashboard</a>
            </asp:PlaceHolder>
        </span>
    </div>

    <h2 style="margin-top:36px">More free samples</h2>
    <ul class="chips">
        <asp:Repeater ID="rptOthers" runat="server">
            <ItemTemplate>
                <li><a href="<%# ResolveUrl("~/Public/Sample.aspx?id=" + Eval("LessonID")) %>"><%#: Eval("NativeName") %> &middot; <%#: Eval("Title") %></a></li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</section>
</asp:Panel>
</asp:Content>
