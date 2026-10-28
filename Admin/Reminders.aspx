<%@ Page Title="Reminders" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Reminders.aspx.cs" Inherits="Admin_Reminders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head"><div><h1>Reminders</h1><p class="sub">Daily practice emails and "your streak is at risk" emails.</p></div></div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<div class="kpis">
    <div class="kpi"><div class="k">Members with reminders on</div><div class="v"><asp:Literal ID="litEnabled" runat="server" /></div><div class="s"><asp:Literal ID="litPractised" runat="server" /> already practised today</div></div>
    <div class="kpi up"><div class="k">Daily reminders sent today</div><div class="v"><asp:Literal ID="litDaily" runat="server" /></div></div>
    <div class="kpi up"><div class="k">Streak warnings sent today</div><div class="v"><asp:Literal ID="litStreak" runat="server" /></div></div>
    <div class="kpi"><div class="k">Reminder timer</div><div class="v" style="font-size:1.4rem"><asp:Literal ID="litTimer" runat="server" /></div><div class="s"><asp:Literal ID="litLast" runat="server" /></div></div>
</div>

<div class="admin-card wide">
    <h2>How reminders work</h2>
    <ul>
        <li><strong>Daily reminder:</strong> sent at the time each member chose, only if they have not practised yet that day. Members can turn it off in their profile.</li>
        <li><strong>Streak at risk:</strong> between 6 pm and 11 pm, to members with a streak of 2 days or more who have not practised today.</li>
        <li>The timer wakes up every minute while the website is running. Each member gets at most one of each per day.</li>
        <li>Every reminder also appears in the member's Notifications.</li>
    </ul>
    <asp:Panel ID="pnlDemo" runat="server" Visible="false" CssClass="alert alert-demo">
        Demo mode is on, so reminder emails are not sent. They are written to <code>App_Data/mail-log.txt</code> (the latest lines are shown below).
    </asp:Panel>
    <div class="row-actions" style="margin-top:12px">
        <asp:Button ID="btnTest" runat="server" Text="Send myself a test reminder email" CssClass="btn btn-dark" OnClick="btnTest_Click" />
        <asp:Button ID="btnRun" runat="server" Text="Run reminders now (ignore the time)" CssClass="btn btn-coral" OnClick="btnRun_Click"
            OnClientClick="return confirm('Send reminders now to every member who has them switched on and has not practised today?');" />
    </div>
</div>

<asp:Panel ID="pnlLog" runat="server" Visible="false" CssClass="admin-card wide">
    <h2>Latest emails (demo log)</h2>
    <pre class="msg-body" style="white-space:pre-wrap;word-break:break-word;font-size:.85rem"><asp:Literal ID="litLog" runat="server" /></pre>
</asp:Panel>
</asp:Content>
