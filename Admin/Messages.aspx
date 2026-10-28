<%@ Page Title="Messages" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Messages.aspx.cs" Inherits="Admin_Messages" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head"><div><h1>Messages</h1><p class="sub">Messages sent from the Contact page.</p></div></div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<div class="tabs">
    <asp:LinkButton ID="lnkAll" runat="server" CssClass="tab active" OnClick="lnkAll_Click" CausesValidation="false">All</asp:LinkButton>
    <asp:LinkButton ID="lnkUnread" runat="server" CssClass="tab" OnClick="lnkUnread_Click" CausesValidation="false">Unread only</asp:LinkButton>
</div>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">No messages here.</asp:Panel>
<asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
    <ItemTemplate>
        <div class="admin-card <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "unread" %>" <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "style=\"border-left:6px solid #C93A17\"" %>>
            <details class="msg">
                <summary><%#: Eval("Subject") %> <span class="muted" style="font-weight:500">&mdash; <%#: Eval("Name") %> &middot; <%# ContentHelper.TimeAgo(Eval("CreatedAt")) %></span></summary>
                <p style="margin:8px 0 0"><a href="mailto:<%#: Eval("Email") %>?subject=<%# Server.UrlEncode("Re: " + Convert.ToString(Eval("Subject"))) %>"><%#: Eval("Email") %></a></p>
                <div class="msg-body"><%#: Eval("Message") %></div>
            </details>
            <div class="row-actions" style="margin-top:12px">
                <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("IsRead")) ? "Mark as unread" : "Mark as read" %>' CssClass="btn btn-outline" CommandName="toggle" CommandArgument='<%# Eval("MessageID") %>' />
                <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("MessageID") %>' OnClientClick="return confirm('Delete this message?');" />
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
</asp:Content>
