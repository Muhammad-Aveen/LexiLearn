<%@ Page Title="Forum" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="Forum.aspx.cs" Inherits="Member_Forum" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">
<h1>Community forum</h1>
<p class="muted">Ask questions and help other learners. Each course has its own forum. Please be kind: admins review anything that is reported.</p>

<asp:Panel ID="pnlNoCourse" runat="server" Visible="false" CssClass="empty">
    <h2>Join a course to use its forum</h2>
    <a class="btn btn-coral" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
</asp:Panel>

<asp:Panel ID="pnlMain" runat="server">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

    <div class="toolbar">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlCourse" Text="Course" />
            <asp:DropDownList ID="ddlCourse" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCourse_Changed" />
        </div>
        <asp:Button ID="btnNew" runat="server" Text="New post" CssClass="btn btn-coral" CausesValidation="false" OnClick="btnNew_Click" />
    </div>

    <asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="form-card">
        <h2>Start a conversation</h2>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Title" />
            <asp:TextBox ID="txtTitle" runat="server" MaxLength="200" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ValidationGroup="post" ErrorMessage="Give your post a title." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTitle" ValidationGroup="post" ValidationExpression="^.{5,200}$" ErrorMessage="The title needs 5 to 200 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtBody" Text="Your question or message" />
            <asp:TextBox ID="txtBody" runat="server" TextMode="MultiLine" Rows="5" MaxLength="4000" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtBody" ValidationGroup="post" ErrorMessage="Write your message." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtBody" ValidationGroup="post" ValidationExpression="^[\s\S]{10,4000}$" ErrorMessage="Your message needs 10 to 4000 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnPost" runat="server" Text="Post" ValidationGroup="post" CssClass="btn btn-coral" OnClick="btnPost_Click" />
        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
    </asp:Panel>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty">No posts yet in this course. Be the first to start a conversation.</asp:Panel>
    <asp:Repeater ID="rpt" runat="server">
        <ItemTemplate>
            <a class="thread" href="<%# ResolveUrl("~/Member/ForumThread.aspx?id=" + Eval("PostID")) %>">
                <h3><%#: Eval("Title") %></h3>
                <p><%#: Eval("Snippet") %></p>
                <span class="meta"><%#: ContentHelper.DisplayName(Convert.ToString(Eval("FullName"))) %> &middot; <%# ContentHelper.TimeAgo(Eval("PostDate")) %> &middot; <%#: Eval("ReplyCount") %> replies</span>
            </a>
        </ItemTemplate>
    </asp:Repeater>
</asp:Panel>
</asp:Content>
