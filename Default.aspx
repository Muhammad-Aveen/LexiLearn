<%@ Page Title="Learn languages one small lesson at a time" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <section class="hero wrap">
        <div class="hero-copy">
            <span class="pill">Free &middot; A1 to B1 &middot; 5 minutes a day</span>
            <h1>Speak a new language, one small lesson at a time.</h1>
            <p class="lead">Flashcards, games and quizzes for English, Bahasa Melayu, Mandarin and Japanese. Daily streaks and reminders keep you coming back.</p>
            <div class="hero-cta">
                <asp:PlaceHolder ID="phHeroGuest" runat="server">
                    <a class="btn btn-coral" runat="server" href="~/Account/Register.aspx">Start learning free</a>
                    <a class="btn btn-outline" runat="server" href="~/Public/Sample.aspx">Try a free lesson</a>
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="phHeroMember" runat="server" Visible="false">
                    <a class="btn btn-coral" runat="server" id="lnkHeroDash" href="~/Member/Dashboard.aspx">Go to my dashboard</a>
                    <a class="btn btn-outline" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
                </asp:PlaceHolder>
            </div>
            <ul class="chips" aria-label="Available languages">
                <asp:Repeater ID="rptChips" runat="server">
                    <ItemTemplate><li lang="<%#: Eval("LanguageCode") %>"><%#: Eval("NativeName") %></li></ItemTemplate>
                </asp:Repeater>
            </ul>
        </div>

        <div class="demo-card" id="demoCard">
            <div class="demo-top">
                <span>Sample card &middot; Malay greetings</span>
                <span class="streak"><asp:Literal ID="litDemoPill" runat="server" /></span>
            </div>
            <div class="flash">
                <small>Bahasa Melayu</small>
                <div class="word">Selamat pagi</div>
                <div class="phon">s&#601;-LA-mat PA-gi</div>
                <div class="answer" id="demoAnswer" aria-live="polite"></div>
                <button type="button" class="btn btn-mint" id="demoListen">Listen</button>
            </div>
            <div class="demo-actions">
                <button type="button" class="btn btn-outline" id="demoReveal">Show answer</button>
                <a class="btn btn-dark" runat="server" id="lnkDemo" href="~/Account/Register.aspx">Try it free</a>
            </div>
            <p class="tts-note" id="demoNote" aria-live="polite"></p>
            <div class="xp-label"><asp:Literal ID="litDemoXp" runat="server" /></div>
            <asp:PlaceHolder ID="phDemoBar" runat="server" Visible="false"><div class="bar"><span runat="server" id="demoBar"></span></div></asp:PlaceHolder>
        </div>
    </section>

    <section class="section wrap" id="languages">
        <h2>Choose a language to start</h2>
        <p class="muted">Each language has beginner-friendly courses with audio, flashcards and quizzes.</p>
        <div class="lang-grid">
            <asp:Repeater ID="rptLanguages" runat="server">
                <ItemTemplate>
                    <article class="lang-card">
                        <div class="native" lang="<%#: Eval("LanguageCode") %>"><%#: Eval("NativeName") %></div>
                        <div class="name"><%#: Eval("LanguageName") %></div>
                        <p><%#: Eval("Description") %></p>
                        <a class="btn btn-outline" href="<%# LanguageLink(Eval("LanguageID")) %>"><%# LanguageLinkText(Eval("LanguageName")) %></a>
                    </article>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <section class="section wrap" id="features">
        <h2>Built to make practice a habit</h2>
        <div class="feature-grid">
            <div class="feature">
                <h3>Smart flashcards</h3>
                <p>Spaced repetition brings words back right before you forget them.</p>
            </div>
            <div class="feature">
                <h3>Games, not homework</h3>
                <p>Match pairs, build sentences, race the clock and get instant quiz feedback.</p>
            </div>
            <div class="feature">
                <h3>Streaks and reminders</h3>
                <p>Daily goals, XP, badges and email reminders at the time you choose.</p>
            </div>
        </div>
    </section>

    <section class="section wrap">
        <div class="band">
            <h2><asp:Literal ID="litBandTitle" runat="server" /></h2>
            <a class="btn btn-sun" runat="server" id="lnkBand" href="~/Account/Register.aspx">Create a free account</a>
        </div>
    </section>

</asp:Content>
