<%@ Page Title="Admin team" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="AdminTeam.aspx.cs" Inherits="Admin_AdminTeam" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Admin team</h1><p class="sub">Everyone who can manage LexiLearn. Owner and Super Admins can remove regular admins; only the Owner can make Super Admins.</p></div>
    <asp:Button ID="btnAdd" runat="server" Text="Add admin member" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnAdd_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
<asp:Panel ID="pnlDemoLink" runat="server" Visible="false" CssClass="invite-demo">
    <strong>Demo mode:</strong> no email was sent. Open this link to accept the invitation: <br /><asp:Literal ID="litLink" runat="server" />
</asp:Panel>

<asp:Panel ID="pnlInvite" runat="server" Visible="false" CssClass="admin-card wide">
    <h2>Invite a new admin</h2>
    <p class="muted">We email them a link. When they accept, their account is created with a random temporary password that we email to them, and they choose their own password at first login. If they already have a member account it is upgraded and keeps its password.</p>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Their email address" />
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="invite" ErrorMessage="Enter an email address." CssClass="field-error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="invite" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email, like name@example.com." CssClass="field-error" Display="Dynamic" />
    </div>
    <asp:Button ID="btnInvite" runat="server" Text="Send invitation" ValidationGroup="invite" CssClass="btn btn-coral" OnClick="btnInvite_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<h2>Team</h2>
<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Admin</th><th scope="col">Level</th><th scope="col">Last login</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rptAdmins" runat="server" OnItemCommand="rptAdmins_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("FullName") %></strong><small><%#: Eval("Email") %></small></td>
                    <td><span class="pill <%# LevelClass(Eval("AdminLevel")) %>"><%# AdminTeamService.LevelName(Convert.ToString(Eval("AdminLevel"))) %></span></td>
                    <td><%# Eval("LastLogin") == DBNull.Value ? "Never" : ContentHelper.TimeAgo(Eval("LastLogin")) %></td>
                    <td><span class="pill <%# Convert.ToString(Eval("Status")) == "Active" ? "pill-ok" : "pill-bad" %>"><%#: Eval("Status") %></span></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Make Super Admin" CssClass="btn btn-outline" CommandName="makesuper" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# CanMakeSuper(Container.DataItem) %>' />
                        <asp:Button runat="server" Text="Remove Super Admin" CssClass="btn btn-outline" CommandName="removesuper" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# CanRemoveSuper(Container.DataItem) %>' />
                        <asp:Button runat="server" Text="Suspend" CssClass="btn btn-outline" CommandName="suspend" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# CanManageRow(Container.DataItem) && Convert.ToString(Eval("Status")) == "Active" %>' OnClientClick="return confirm('Suspend this admin? They lose access straight away.');" />
                        <asp:Button runat="server" Text="Activate" CssClass="btn btn-outline" CommandName="activate" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# CanManageRow(Container.DataItem) && Convert.ToString(Eval("Status")) != "Active" %>' />
                        <asp:Button runat="server" Text="Remove admin" CssClass="btn btn-danger" CommandName="remove" CommandArgument='<%# Eval("UserID") %>'
                            Visible='<%# CanManageRow(Container.DataItem) %>' OnClientClick="return confirm('Remove admin rights? They stay registered as a normal member.');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>

<h2 style="margin-top:32px">Invitations</h2>
<asp:Panel ID="pnlNoInvites" runat="server" Visible="false" CssClass="empty">No invitations yet. Press Add admin member to invite someone.</asp:Panel>
<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Email</th><th scope="col">Invited by</th><th scope="col">Sent</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rptInvites" runat="server" OnItemCommand="rptInvites_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><%#: Eval("Email") %></td>
                    <td><%#: Eval("InvitedByName") %></td>
                    <td><%# ContentHelper.TimeAgo(Eval("CreatedAt")) %><small>expires <%# Convert.ToDateTime(Eval("ExpiresAt")).ToString("d MMM, HH:mm") %></small></td>
                    <td><span class="pill <%# InviteClass(Eval("EffectiveStatus")) %>"><%#: Eval("EffectiveStatus") %></span></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Resend" CssClass="btn btn-outline" CommandName="resend" CommandArgument='<%# Eval("InvitationID") %>'
                            Visible='<%# Convert.ToString(Eval("EffectiveStatus")) == "Pending" || Convert.ToString(Eval("EffectiveStatus")) == "Expired" %>' />
                        <asp:Button runat="server" Text="Revoke" CssClass="btn btn-danger" CommandName="revoke" CommandArgument='<%# Eval("InvitationID") %>'
                            Visible='<%# Convert.ToString(Eval("EffectiveStatus")) == "Pending" %>' OnClientClick="return confirm('Cancel this invitation?');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
</asp:Content>
