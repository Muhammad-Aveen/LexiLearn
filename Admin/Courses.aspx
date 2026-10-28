<%@ Page Title="Courses" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Courses.aspx.cs" Inherits="Admin_Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Courses</h1><p class="sub">Draft courses are hidden from visitors until you publish them.</p></div>
    <asp:Button ID="btnNew" runat="server" Text="Add course" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <asp:HiddenField ID="hfStamp" runat="server" Value="0" />
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Course title" />
        <asp:TextBox ID="txtTitle" runat="server" MaxLength="150" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ValidationGroup="form" ErrorMessage="Enter a title." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLanguage" Text="Language" />
            <asp:DropDownList ID="ddlLanguage" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlLanguage" InitialValue="0" ValidationGroup="form" ErrorMessage="Choose a language." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlLevel" Text="Level" />
            <asp:DropDownList ID="ddlLevel" runat="server">
                <asp:ListItem Value="A1" Text="A1 Beginner" />
                <asp:ListItem Value="A2" Text="A2 Elementary" />
                <asp:ListItem Value="B1" Text="B1 Intermediate" />
            </asp:DropDownList>
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtDesc" Text="Description" />
        <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine" Rows="4" MaxLength="1000" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDesc" ValidationGroup="form" ErrorMessage="Enter a description." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="checks"><asp:CheckBox ID="chkPublished" runat="server" Text="Published (visible to visitors and members)" /></div>
    <asp:Button ID="btnSave" runat="server" Text="Save course" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="toolbar">
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="ddlFilter" Text="Show language" />
        <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_Changed" />
    </div>
</div>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Course</th><th scope="col">Lessons</th><th scope="col">Enrolled</th><th scope="col">Status</th><th scope="col">Last edited</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("Title") %></strong><small><%#: Eval("NativeName") %> &middot; <%#: Eval("Level") %></small></td>
                    <td><%#: Eval("LessonCount") %></td>
                    <td><%#: Eval("Enrolled") %></td>
                    <td><span class="pill <%# Convert.ToBoolean(Eval("IsPublished")) ? "pill-ok" : "pill-draft" %>"><%# Convert.ToBoolean(Eval("IsPublished")) ? "Published" : "Draft" %></span></td>
                    <td><%# EditedBy(Eval("EditedBy"), Eval("LastModifiedDate")) %></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("CourseID") %>' />
                        <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("IsPublished")) ? "Unpublish" : "Publish" %>' CssClass="btn btn-outline" CommandName="toggle" CommandArgument='<%# Eval("CourseID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("CourseID") %>'
                            OnClientClick="return confirm('Delete this course? This ALSO deletes its lessons, words, quizzes, forum posts and every member\'s progress in it.');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">No courses here yet.</asp:Panel>
</asp:Content>
