<%@ Page Title="Leaderboard" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Leaderboard.aspx.cs" Inherits="Member_Leaderboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Leaderboard</h1>
<p class="muted">See who is learning the most. Names show as first name and last initial. You can hide yourself in your profile.</p>

<div class="tabs">
    <a class="tab <%= TabClass(true) %>" href="<%= ResolveUrl("~/Member/Leaderboard.aspx?range=week") %>">This week</a>
    <a class="tab <%= TabClass(false) %>" href="<%= ResolveUrl("~/Member/Leaderboard.aspx?range=all") %>">All time</a>
</div>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">
    <h2>No one is on the board yet</h2>
    <p>Finish a lesson or play a game to earn XP and be the first.</p>
    <a class="btn btn-coral" runat="server" href="~/Member/Games.aspx">Play a game</a>
</asp:Panel>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">#</th><th scope="col">Learner</th><th scope="col">Level</th><th scope="col">XP</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rptBoard" runat="server">
            <ItemTemplate>
                <tr class="<%# (bool)Eval("IsMe") ? "me" : "" %>">
                    <td class="rank"><%#: Eval("Rank") %></td>
                    <td><%#: Eval("Name") %><%# (bool)Eval("IsMe") ? " (you)" : "" %></td>
                    <td><%#: Eval("Level") %></td>
                    <td><%#: Eval("Xp") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<p class="muted" style="margin-top:14px"><asp:Literal ID="litMe" runat="server" /></p>
</asp:Content>
