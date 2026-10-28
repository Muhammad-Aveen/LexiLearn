<%@ Page Title="Notifications" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Notifications.aspx.cs" Inherits="Account_Notifications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="page-head wrap">
    <h1>Notifications</h1>
    <p>Badges you earned, announcements and other messages.</p>
</section>

<section class="wrap" style="max-width:820px;margin:0 auto;padding-bottom:32px">
    <div class="actions" style="margin:0 0 16px">
        <asp:Button ID="btnReadAll" runat="server" Text="Mark all as read" CssClass="btn btn-outline btn-sm" OnClick="btnReadAll_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Clear all" CssClass="btn btn-danger btn-sm" OnClick="btnClear_Click" OnClientClick="return confirm('Delete all your notifications?');" />
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">
        <h2>You are all caught up</h2>
        <p>New badges and announcements will appear here.</p>
    </asp:Panel>

    <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
        <ItemTemplate>
            <div class="note <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "unread" %>">
                <div>
                    <h3><%#: Eval("Title") %></h3>
                    <p><%#: Eval("Message") %></p>
                    <span class="when"><%# ContentHelper.TimeAgo(Eval("CreatedAt")) %></span>
                </div>
                <div class="row-actions">
                    <asp:Button runat="server" Text="Open" CssClass="btn btn-outline btn-sm" CommandName="open" CommandArgument='<%# Eval("NotificationID") %>' Visible='<%# HasLink(Eval("LinkURL")) %>' />
                    <asp:Button runat="server" Text="Delete" CssClass="btn btn-outline btn-sm" CommandName="delete" CommandArgument='<%# Eval("NotificationID") %>' />
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</section>
</asp:Content>
