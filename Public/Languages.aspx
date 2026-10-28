<%@ Page Title="Languages" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Languages.aspx.cs" Inherits="Public_Languages" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="page-head wrap">
    <h1>Languages</h1>
    <p>Pick a language and start with a beginner course. Press a button to hear how a word sounds.</p>
</section>

<section class="section wrap" style="padding-top:16px">
    <div class="lang-grid">
        <asp:Repeater ID="rptLanguages" runat="server">
            <ItemTemplate>
                <article class="lang-card">
                    <div class="native" lang="<%#: Eval("LanguageCode") %>"><%#: Eval("NativeName") %></div>
                    <div class="name"><%#: Eval("LanguageName") %></div>
                    <p><%#: Eval("Description") %></p>
                    <p class="muted"><strong><%#: Eval("CourseCount") %></strong> course(s) &middot; <strong><%#: Eval("WordCount") %></strong> words</p>
                    <div class="actions">
                        <a class="btn btn-coral btn-sm" href="<%# ResolveUrl("~/Public/Courses.aspx?lang=" + Eval("LanguageID")) %>">Browse courses</a>
                        <%# SayButton(Eval("LanguageCode")) %>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <p class="tts-note" id="langNote" aria-live="polite"></p>
</section>
</asp:Content>
