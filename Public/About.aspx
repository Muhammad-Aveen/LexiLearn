<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="About.aspx.cs" Inherits="Public_About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="page-head wrap">
    <h1>About LexiLearn</h1>
    <p>A small, friendly place to build a language habit, five minutes at a time.</p>
</section>

<section class="wrap section prose" style="padding-top:16px">
    <h2>Why we built it</h2>
    <p>Many learners give up because lessons feel long and practice feels like homework. LexiLearn keeps every step small: a short lesson, a handful of words, a quick review. Streaks, XP and reminders turn that small step into a daily habit.</p>

    <h2>What you can learn</h2>
    <p>Right now you can learn <strong>English</strong>, <strong>Bahasa Melayu</strong>, <strong>Mandarin Chinese</strong> and <strong>Japanese</strong>. Each course starts at beginner level and includes pronunciation, example sentences and audio you can play as often as you like.</p>

    <h2>How it works</h2>
    <ol class="steps">
        <li><strong>Create a free account.</strong> We email you a one-time code to confirm it is you.</li>
        <li><strong>Enrol in a course.</strong> Pick the language and level that fit you.</li>
        <li><strong>Learn a lesson.</strong> Read the short explanation, hear every word, save the ones you want to practise.</li>
        <li><strong>Come back daily.</strong> Finish activities to earn XP, grow your streak and reach your daily goal.</li>
    </ol>

    <h2>Who made it</h2>
    <p>LexiLearn was designed and built by Group 25 for the CT050-3-2 Web Applications module at Asia Pacific University of Technology and Innovation (APU).</p>

    <p style="margin-top:24px">
        <asp:PlaceHolder ID="phGuest" runat="server">
            <a class="btn btn-coral" runat="server" href="~/Account/Register.aspx">Start learning free</a>
        </asp:PlaceHolder>
        <asp:PlaceHolder ID="phMember" runat="server" Visible="false">
            <a class="btn btn-coral" runat="server" id="lnkDash" href="~/Member/Dashboard.aspx">Go to my dashboard</a>
        </asp:PlaceHolder>
        <a class="btn btn-outline" runat="server" href="~/Public/Contact.aspx">Get in touch</a>
    </p>
</section>
</asp:Content>
