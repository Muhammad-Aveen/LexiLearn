<%@ Page Title="Announcements" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Announcements.aspx.cs" Inherits="Admin_Announcements" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head"><div><h1>Announcements</h1><p class="sub">Send a notification to every active member. They see it under Notifications.</p></div></div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<div class="admin-card wide">
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Title" />
        <asp:TextBox ID="txtTitle" runat="server" MaxLength="120" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ValidationGroup="send" ErrorMessage="Enter a title." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtMessage" Text="Message" />
        <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="4" MaxLength="500" />
        <p class="hint">Up to 500 characters.</p>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMessage" ValidationGroup="send" ErrorMessage="Write a message." CssClass="field-error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMessage" ValidationGroup="send" ValidationExpression="^[\s\S]{3,500}$" ErrorMessage="Use 3 to 500 characters." CssClass="field-error" Display="Dynamic" />
    </div>
    <asp:Button ID="btnSend" runat="server" Text="Send to all members" ValidationGroup="send" CssClass="btn btn-coral" OnClick="btnSend_Click"
        OnClientClick="if (typeof Page_ClientValidate === 'function') { if (Page_ClientValidate('send')) { return confirm('Send this announcement to every active member now?'); } return false; }" />
</div>

<h2>Recently sent</h2>
<asp:Panel ID="pnlNone" runat="server" Visible="false" CssClass="empty">Nothing sent yet.</asp:Panel>
<ul class="feed">
    <asp:Repeater ID="rpt" runat="server">
        <ItemTemplate>
            <li><strong><%#: Eval("AdminName") %></strong> sent: <%#: Eval("Details") %> <time>&middot; <%# ContentHelper.TimeAgo(Eval("CreatedAt")) %></time></li>
        </ItemTemplate>
    </asp:Repeater>
</ul>
</asp:Content>
