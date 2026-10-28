<%@ Page Title="Lesson" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Lesson.aspx.cs" Inherits="Member_Lesson" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">

<asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty">
    <h2>We could not find that lesson</h2>
    <p>It may have been removed or not published yet.</p>
    <a class="btn btn-dark" runat="server" href="~/Member/MyCourses.aspx">Back to my courses</a>
</asp:Panel>

<asp:Panel ID="pnlLesson" runat="server" Visible="false" CssClass="lesson-wrap">
    <div class="crumbs"><asp:Literal ID="litCrumbs" runat="server" /></div>
    <h1><asp:Literal ID="litTitle" runat="server" /></h1>

    <asp:Literal ID="litVideo" runat="server" />
    <div class="lesson-content"><asp:Literal ID="litContent" runat="server" /></div>

    <h2>Words in this lesson</h2>
    <p class="muted">Press Listen to hear a word. Save the ones you want to practise later.</p>
    <div class="vocab-grid">
        <asp:Repeater ID="rptVocab" runat="server" OnItemCommand="rptVocab_ItemCommand">
            <ItemTemplate>
                <article class="vocab">
                    <div class="word" lang="<%#: LangCode %>"><%#: Eval("Word") %></div>
                    <div class="pron"><%#: Eval("Pronunciation") %></div>
                    <div class="meaning"><%#: Eval("Translation") %></div>
                    <%# ContentHelper.ExampleHtml(Container.DataItem, LangCode, "ttsNote") %>
                    <%# ContentHelper.AudioHtml(Container.DataItem) %>
                    <div class="actions">
                        <button type="button" class="btn btn-mint btn-sm" data-speak="<%#: Eval("Word") %>" data-lang="<%#: LangCode %>" data-note="ttsNote">Listen</button>
                        <asp:Button ID="btnSave" runat="server" CommandName="toggle" CommandArgument='<%# Eval("VocabID") %>'
                            Text='<%# SaveText(Eval("IsSaved")) %>' CssClass='<%# SaveClass(Eval("IsSaved")) %>' />
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <p class="tts-note" id="ttsNote" aria-live="polite"></p>

    <asp:Panel ID="pnlXp" runat="server" Visible="false" CssClass="alert alert-ok" role="status" style="margin-top:20px">
        <asp:Literal ID="litXp" runat="server" />
    </asp:Panel>

    <div class="complete-box">
        <asp:Panel ID="pnlNotDone" runat="server">
            <strong>Finished this lesson?</strong>
            <span class="muted"> Mark it complete to earn <%= GamificationService.XpForLesson %> XP.</span>
        </asp:Panel>
        <asp:Panel ID="pnlDone" runat="server" Visible="false">
            <span class="tag">Completed</span>
            <span class="muted"> Nice work. You can review this lesson any time.</span>
        </asp:Panel>
        <asp:Button ID="btnComplete" runat="server" Text="Mark lesson complete" CssClass="btn btn-coral" OnClick="btnComplete_Click" />
    </div>

    <div class="pager">
        <a class="btn btn-outline" runat="server" id="lnkPrev" href="~/Member/MyCourses.aspx">Previous lesson</a>
        <a class="btn btn-dark" runat="server" id="lnkNext" href="~/Member/MyCourses.aspx">Next lesson</a>
    </div>
</asp:Panel>
</asp:Content>
