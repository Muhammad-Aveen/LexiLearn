<%@ Page Title="Quiz" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Quiz.aspx.cs" Inherits="Member_Quiz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">

<asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="empty">
    <h2><asp:Literal ID="litError" runat="server" /></h2>
    <a class="btn btn-dark" runat="server" href="~/Member/Quizzes.aspx">Back to quizzes</a>
</asp:Panel>

<asp:Panel ID="pnlQuiz" runat="server" Visible="false">
    <div class="crumbs"><a runat="server" href="~/Member/Quizzes.aspx">Quizzes</a> &rsaquo; <asp:Literal ID="litCourse" runat="server" /></div>
    <div class="hello">
        <h1><asp:Literal ID="litTitle" runat="server" /></h1>
        <div class="quiz-timer" id="quizTimer" runat="server" visible="false" role="timer"></div>
    </div>
    <asp:Literal ID="litQuestions" runat="server" />
    <p><asp:Button ID="btnSubmit" runat="server" Text="Submit answers" CssClass="btn btn-coral" OnClick="btnSubmit_Click" /></p>
</asp:Panel>

<asp:Panel ID="pnlResult" runat="server" Visible="false">
    <div class="box result">
        <div class="eyebrow"><asp:Literal ID="litResultTitle" runat="server" /></div>
        <h2 class="big"><asp:Literal ID="litResultScore" runat="server" /></h2>
        <p><asp:Literal ID="litResultText" runat="server" /></p>
        <p>
            <a class="btn btn-coral" runat="server" id="lnkRetry" href="~/Member/Quizzes.aspx">Try again</a>
            <a class="btn btn-outline" runat="server" href="~/Member/Quizzes.aspx">All quizzes</a>
            <a class="btn btn-outline" runat="server" href="~/Member/Progress.aspx">My progress</a>
        </p>
    </div>
    <h2 style="margin-top:28px">Review your answers</h2>
    <asp:Literal ID="litReview" runat="server" />
</asp:Panel>

<script src="<%= ResolveUrl("~/Content/js/quiz.js") %>"></script>
</asp:Content>
