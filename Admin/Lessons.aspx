<%@ Page Title="Lessons" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Lessons.aspx.cs" Inherits="Admin_Lessons" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Lessons</h1><p class="sub">Write the lesson text, then add its words on the Vocabulary page.</p></div>
    <asp:Button ID="btnNew" runat="server" Text="Add lesson" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <asp:HiddenField ID="hfStamp" runat="server" Value="0" />
    <div class="cols-3">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlCourse" Text="Course" />
            <asp:DropDownList ID="ddlCourse" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCourse" InitialValue="0" ValidationGroup="form" ErrorMessage="Choose a course." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Lesson title" />
            <asp:TextBox ID="txtTitle" runat="server" MaxLength="150" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ValidationGroup="form" ErrorMessage="Enter a title." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtOrder" Text="Order in the course" />
            <asp:TextBox ID="txtOrder" runat="server" MaxLength="3" Text="1" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOrder" ValidationGroup="form" ErrorMessage="Enter a number." CssClass="field-error" Display="Dynamic" />
            <asp:RangeValidator runat="server" ControlToValidate="txtOrder" ValidationGroup="form" Type="Integer" MinimumValue="1" MaximumValue="200" ErrorMessage="Use a number from 1 to 200." CssClass="field-error" Display="Dynamic" />
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtContent" Text="Lesson text (HTML allowed)" />
        <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" Rows="10" CssClass="code" ValidateRequestMode="Disabled" />
        <p class="hint">Use simple tags like &lt;p&gt;, &lt;strong&gt;, &lt;em&gt;, &lt;ul&gt;&lt;li&gt; and &lt;div class="tip"&gt;. Scripts and event handlers are removed automatically.</p>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtContent" ValidationGroup="form" ErrorMessage="Write the lesson text." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtVideo" Text="YouTube video link (optional)" />
        <asp:TextBox ID="txtVideo" runat="server" MaxLength="300" placeholder="https://www.youtube.com/watch?v=..." />
        <p class="hint">Only YouTube links can be embedded.</p>
    </div>
    <div class="checks">
        <asp:CheckBox ID="chkFree" runat="server" Text="Free sample (anyone can open it without an account)" />
        <asp:CheckBox ID="chkPublished" runat="server" Text="Published" />
    </div>
    <asp:Button ID="btnSave" runat="server" Text="Save lesson" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="toolbar">
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="ddlFilter" Text="Show course" />
        <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_Changed" />
    </div>
</div>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">#</th><th scope="col">Lesson</th><th scope="col">Words</th><th scope="col">Status</th><th scope="col">Last edited</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><%#: Eval("LessonOrder") %></td>
                    <td><strong><%#: Eval("Title") %></strong><small><%#: Eval("CourseTitle") %></small></td>
                    <td><%#: Eval("WordCount") %></td>
                    <td><span class="pill <%# Convert.ToBoolean(Eval("IsPublished")) ? "pill-ok" : "pill-draft" %>"><%# Convert.ToBoolean(Eval("IsPublished")) ? "Published" : "Draft" %></span>
                        <%# Convert.ToBoolean(Eval("IsFreeSample")) ? "<span class=\"pill\">Free sample</span>" : "" %></td>
                    <td><%# EditedBy(Eval("EditedBy"), Eval("LastModifiedDate")) %></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("LessonID") %>' />
                        <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("IsPublished")) ? "Unpublish" : "Publish" %>' CssClass="btn btn-outline" CommandName="toggle" CommandArgument='<%# Eval("LessonID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("LessonID") %>'
                            OnClientClick="return confirm('Delete this lesson? Its words and members\' progress in it are deleted too.');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">No lessons here yet.</asp:Panel>
</asp:Content>
