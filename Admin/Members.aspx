<%@ Page Title="Members" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Members.aspx.cs" Inherits="Admin_Members" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Members</h1><p class="sub">Learners who registered on the website. Suspended members cannot log in.</p></div>
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<div class="toolbar" role="search">
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtSearch" Text="Search name or email" />
        <asp:TextBox ID="txtSearch" runat="server" MaxLength="60" />
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="ddlStatus" Text="Status" />
        <asp:DropDownList ID="ddlStatus" runat="server">
            <asp:ListItem Value="" Text="All" />
            <asp:ListItem Value="Active" Text="Active" />
            <asp:ListItem Value="Suspended" Text="Suspended" />
            <asp:ListItem Value="Pending" Text="Not verified yet" />
        </asp:DropDownList>
    </div>
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-dark" OnClick="btnSearch_Click" />
</div>
<p class="muted"><asp:Literal ID="litCount" runat="server" /></p>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Member</th><th scope="col">Learning</th><th scope="col">Level</th><th scope="col">Joined</th><th scope="col">Last login</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("FullName") %></strong><small><%#: Eval("Email") %></small></td>
                    <td><%# Eval("LanguageName") == DBNull.Value ? "-" : Server.HtmlEncode(Convert.ToString(Eval("LanguageName"))) %></td>
                    <td><%#: Eval("Level") %><small><%#: Eval("TotalXP") %> XP</small></td>
                    <td><%# Convert.ToDateTime(Eval("DateRegistered")).ToString("d MMM yyyy") %></td>
                    <td><%# Eval("LastLogin") == DBNull.Value ? "Never" : ContentHelper.TimeAgo(Eval("LastLogin")) %></td>
                    <td><span class="pill <%# StatusClass(Eval("Status")) %>"><%# StatusText(Eval("Status")) %></span></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Suspend" CssClass="btn btn-outline" CommandName="suspend" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) == "Active" %>' OnClientClick="return confirm('Suspend this member? They will not be able to log in.');" />
                        <asp:Button runat="server" Text="Activate" CssClass="btn btn-outline" CommandName="activate" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# Convert.ToString(Eval("Status")) != "Active" %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("UserID") %>'
                            OnClientClick="return confirm('Delete this member for good? Their progress, badges, forum posts and everything else is removed.');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">No members match.</asp:Panel>
</asp:Content>
