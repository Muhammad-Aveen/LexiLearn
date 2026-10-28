<%@ Page Title="Forum" Language="C#" MasterPageFile="~/Member.master" AutoEventWireup="true" CodeFile="ForumThread.aspx.cs" Inherits="Member_ForumThread" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MemberContent" runat="server">

<asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty">
    <h2>We could not find that post</h2>
    <p>It may have been deleted or hidden by a moderator.</p>
    <a class="btn btn-dark" runat="server" href="~/Member/Forum.aspx">Back to the forum</a>
</asp:Panel>

<asp:Panel ID="pnlThread" runat="server" Visible="false">
    <div class="crumbs"><a runat="server" id="lnkBack" href="~/Member/Forum.aspx">Forum</a> &rsaquo; <asp:Literal ID="litCourse" runat="server" /></div>

    <asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

    <div class="post">
        <h1 style="font-size:1.8rem"><asp:Literal ID="litTitle" runat="server" /></h1>
        <div class="meta"><asp:Literal ID="litMeta" runat="server" /></div>
        <div class="body"><asp:Literal ID="litBody" runat="server" /></div>
        <div class="tools">
            <asp:Button ID="btnEditPost" runat="server" Text="Edit" CssClass="btn btn-outline" CausesValidation="false" OnClick="btnEditPost_Click" />
            <asp:Button ID="btnDeletePost" runat="server" Text="Delete" CssClass="btn btn-danger" CausesValidation="false" OnClick="btnDeletePost_Click" OnClientClick="return confirm('Delete your post and all its replies?');" />
            <asp:Button ID="btnReportPost" runat="server" Text="Report" CssClass="btn btn-outline" CausesValidation="false" OnClick="btnReportPost_Click" />
        </div>
    </div>

    <asp:Panel ID="pnlEditPost" runat="server" Visible="false" CssClass="form-card">
        <h2>Edit your post</h2>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtEditTitle" Text="Title" />
            <asp:TextBox ID="txtEditTitle" runat="server" MaxLength="200" ValidateRequestMode="Disabled" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEditTitle" ValidationGroup="editpost" ValidationExpression="^.{5,200}$" ErrorMessage="The title needs 5 to 200 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtEditBody" Text="Message" />
            <asp:TextBox ID="txtEditBody" runat="server" TextMode="MultiLine" Rows="5" MaxLength="4000" ValidateRequestMode="Disabled" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEditBody" ValidationGroup="editpost" ValidationExpression="^[\s\S]{10,4000}$" ErrorMessage="Your message needs 10 to 4000 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnSavePost" runat="server" Text="Save changes" ValidationGroup="editpost" CssClass="btn btn-coral" OnClick="btnSavePost_Click" />
        <asp:Button ID="btnCancelPost" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancelPost_Click" />
    </asp:Panel>

    <asp:Panel ID="pnlReport" runat="server" Visible="false" CssClass="form-card">
        <h2>Report this <asp:Literal ID="litReportWhat" runat="server" /></h2>
        <p class="muted">Tell the admins what is wrong. They will review it.</p>
        <asp:HiddenField ID="hfReportType" runat="server" />
        <asp:HiddenField ID="hfReportId" runat="server" />
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtReason" Text="Reason" />
            <asp:TextBox ID="txtReason" runat="server" MaxLength="300" ValidateRequestMode="Disabled" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtReason" ValidationGroup="report" ErrorMessage="Tell us why you are reporting this." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtReason" ValidationGroup="report" ValidationExpression="^.{5,300}$" ErrorMessage="Use 5 to 300 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnSendReport" runat="server" Text="Send report" ValidationGroup="report" CssClass="btn btn-coral" OnClick="btnSendReport_Click" />
        <asp:Button ID="btnCancelReport" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancelReport_Click" />
    </asp:Panel>

    <h2 style="margin-top:24px"><asp:Literal ID="litReplyCount" runat="server" /></h2>
    <asp:Repeater ID="rptReplies" runat="server" OnItemCommand="rptReplies_ItemCommand">
        <ItemTemplate>
            <div class="post reply">
                <div class="meta"><%#: ContentHelper.DisplayName(Convert.ToString(Eval("FullName"))) %> &middot; <%# ContentHelper.TimeAgo(Eval("ReplyDate")) %></div>
                <div class="body"><%#: Eval("ReplyText") %></div>
                <div class="tools">
                    <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("ReplyID") %>' CausesValidation="false" Visible='<%# IsMine(Eval("UserID")) %>' />
                    <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("ReplyID") %>' CausesValidation="false" Visible='<%# IsMine(Eval("UserID")) %>' OnClientClick="return confirm('Delete your reply?');" />
                    <asp:Button runat="server" Text="Report" CssClass="btn btn-outline" CommandName="report" CommandArgument='<%# Eval("ReplyID") %>' CausesValidation="false" Visible='<%# !IsMine(Eval("UserID")) %>' />
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Panel ID="pnlEditReply" runat="server" Visible="false" CssClass="form-card">
        <h2>Edit your reply</h2>
        <asp:HiddenField ID="hfReplyId" runat="server" />
        <div class="field">
            <asp:TextBox ID="txtEditReply" runat="server" TextMode="MultiLine" Rows="4" MaxLength="2000" ValidateRequestMode="Disabled" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEditReply" ValidationGroup="editreply" ValidationExpression="^[\s\S]{2,2000}$" ErrorMessage="Your reply needs 2 to 2000 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnSaveReply" runat="server" Text="Save reply" ValidationGroup="editreply" CssClass="btn btn-coral" OnClick="btnSaveReply_Click" />
        <asp:Button ID="btnCancelReply" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancelReply_Click" />
    </asp:Panel>

    <div class="form-card" style="margin-top:16px">
        <h2>Write a reply</h2>
        <div class="field">
            <asp:TextBox ID="txtReply" runat="server" TextMode="MultiLine" Rows="4" MaxLength="2000" ValidateRequestMode="Disabled" aria-label="Your reply" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtReply" ValidationGroup="reply" ErrorMessage="Write your reply." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtReply" ValidationGroup="reply" ValidationExpression="^[\s\S]{2,2000}$" ErrorMessage="Your reply needs 2 to 2000 characters." CssClass="field-error" Display="Dynamic" />
        </div>
        <asp:Button ID="btnReply" runat="server" Text="Post reply" ValidationGroup="reply" CssClass="btn btn-coral" OnClick="btnReply_Click" />
    </div>
</asp:Panel>
</asp:Content>
