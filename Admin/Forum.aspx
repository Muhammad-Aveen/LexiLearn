<%@ Page Title="Forum moderation" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Forum.aspx.cs" Inherits="Admin_Forum" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head"><div><h1>Forum moderation</h1><p class="sub">Review what members reported, and look after recent posts.</p></div></div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<h2>Open reports</h2>
<asp:Panel ID="pnlNoReports" runat="server" Visible="false" CssClass="empty">No open reports. Nice and quiet.</asp:Panel>
<asp:Repeater ID="rptReports" runat="server" OnItemCommand="rptReports_ItemCommand">
    <ItemTemplate>
        <div class="admin-card">
            <div class="eyebrow"><%#: Eval("TargetType") %> by <%#: Eval("AuthorName") %> &middot; reported by <%#: Eval("ReporterName") %> &middot; <%# ContentHelper.TimeAgo(Eval("CreatedAt")) %></div>
            <div class="msg-body"><%# Eval("Preview") == DBNull.Value ? "<em>This content no longer exists.</em>" : Server.HtmlEncode(Convert.ToString(Eval("Preview"))) %></div>
            <p style="margin:10px 0"><strong>Reason:</strong> <%#: Eval("Reason") %></p>
            <div class="row-actions">
                <asp:Button runat="server" Text="Hide it" CssClass="btn btn-outline" CommandName="hide" CommandArgument='<%# Eval("ReportID") + "|" + Eval("TargetType") + "|" + Eval("TargetID") %>' />
                <asp:Button runat="server" Text="Delete it" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("ReportID") + "|" + Eval("TargetType") + "|" + Eval("TargetID") %>'
                    OnClientClick="return confirm('Delete this for good?');" />
                <asp:Button runat="server" Text="Dismiss report" CssClass="btn btn-outline" CommandName="dismiss" CommandArgument='<%# Eval("ReportID") + "|" + Eval("TargetType") + "|" + Eval("TargetID") %>' />
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>

<h2 style="margin-top:28px">Recent posts</h2>
<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Post</th><th scope="col">Course</th><th scope="col">Replies</th><th scope="col">Posted</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rptPosts" runat="server" OnItemCommand="rptPosts_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("Title") %></strong><small>by <%#: Eval("FullName") %> &mdash; <%#: Eval("Snippet") %></small></td>
                    <td><%#: Eval("CourseTitle") %></td>
                    <td><%#: Eval("ReplyCount") %></td>
                    <td><%# ContentHelper.TimeAgo(Eval("PostDate")) %></td>
                    <td><span class="pill <%# Convert.ToBoolean(Eval("IsHidden")) ? "pill-bad" : "pill-ok" %>"><%# Convert.ToBoolean(Eval("IsHidden")) ? "Hidden" : "Visible" %></span></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("IsHidden")) ? "Show" : "Hide" %>' CssClass="btn btn-outline" CommandName="toggle" CommandArgument='<%# Eval("PostID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("PostID") %>'
                            OnClientClick="return confirm('Delete this post and all its replies?');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlNoPosts" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">No forum posts yet.</asp:Panel>
</asp:Content>
