<%@ Page Title="Quizzes" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Quizzes.aspx.cs" Inherits="Member_Quizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Quizzes</h1>
<p class="muted">Test what you have learned. Multiple choice and typed answers, with an explanation for every question.</p>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">
    <h2>No quizzes yet</h2>
    <p>Quizzes appear for the courses you join.</p>
    <a class="btn btn-coral" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
</asp:Panel>

<asp:Repeater ID="rptQuizzes" runat="server">
    <ItemTemplate>
        <div class="mycourse">
            <div class="main">
                <span class="lang-tag"><%#: Eval("NativeName") %></span>
                <span class="muted"><%#: Eval("CourseTitle") %></span>
                <h3><%#: Eval("Title") %></h3>
                <ul class="facts">
                    <li><%#: Eval("QuestionCount") %> questions</li>
                    <li><%# TimeText(Eval("TimeLimit")) %></li>
                    <li>Pass mark <%#: Eval("PassMark") %>%</li>
                    <li><%# BestText(Eval("BestPercent"), Eval("Attempts")) %></li>
                </ul>
            </div>
            <div class="btns">
                <a class="btn btn-coral btn-sm" href="<%# ResolveUrl("~/Member/Quiz.aspx?id=" + Eval("QuizID")) %>"><%# Convert.ToInt32(Eval("Attempts")) == 0 ? "Start quiz" : "Try again" %></a>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
</asp:Content>
