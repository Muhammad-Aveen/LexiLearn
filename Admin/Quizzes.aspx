<%@ Page Title="Quizzes" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Quizzes.aspx.cs" Inherits="Admin_Quizzes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Quizzes</h1><p class="sub">Create a quiz here, then add its questions.</p></div>
    <asp:Button ID="btnNew" runat="server" Text="New quiz" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlCourse" Text="Course" />
            <asp:DropDownList ID="ddlCourse" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCourse" InitialValue="0" ValidationGroup="form" ErrorMessage="Choose a course." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Quiz title" />
            <asp:TextBox ID="txtTitle" runat="server" MaxLength="150" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ValidationGroup="form" ErrorMessage="Enter a title." CssClass="field-error" Display="Dynamic" />
        </div>
    </div>
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtTime" Text="Time limit in minutes (0 = no limit)" />
            <asp:TextBox ID="txtTime" runat="server" MaxLength="3" Text="0" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTime" ValidationGroup="form" ErrorMessage="Enter a number." CssClass="field-error" Display="Dynamic" />
            <asp:RangeValidator runat="server" ControlToValidate="txtTime" ValidationGroup="form" Type="Integer" MinimumValue="0" MaximumValue="120" ErrorMessage="Use 0 to 120." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtPass" Text="Pass mark (percent)" />
            <asp:TextBox ID="txtPass" runat="server" MaxLength="3" Text="60" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPass" ValidationGroup="form" ErrorMessage="Enter a number." CssClass="field-error" Display="Dynamic" />
            <asp:RangeValidator runat="server" ControlToValidate="txtPass" ValidationGroup="form" Type="Integer" MinimumValue="1" MaximumValue="100" ErrorMessage="Use 1 to 100." CssClass="field-error" Display="Dynamic" />
        </div>
    </div>
    <div class="checks"><asp:CheckBox ID="chkPublished" runat="server" Text="Published" /></div>
    <asp:Button ID="btnSave" runat="server" Text="Save quiz" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Quiz</th><th scope="col">Questions</th><th scope="col">Time</th><th scope="col">Pass</th><th scope="col">Attempts</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("Title") %></strong><small><%#: Eval("CourseTitle") %></small></td>
                    <td><%#: Eval("QuestionCount") %></td>
                    <td><%# Convert.ToInt32(Eval("TimeLimit")) == 0 ? "None" : Eval("TimeLimit") + " min" %></td>
                    <td><%#: Eval("PassMark") %>%</td>
                    <td><%#: Eval("Attempts") %></td>
                    <td><span class="pill <%# Convert.ToBoolean(Eval("IsPublished")) ? "pill-ok" : "pill-draft" %>"><%# Convert.ToBoolean(Eval("IsPublished")) ? "Published" : "Draft" %></span></td>
                    <td><div class="row-actions">
                        <a class="btn btn-dark" href="<%# ResolveUrl("~/Admin/Questions.aspx?quiz=" + Eval("QuizID")) %>">Questions</a>
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("QuizID") %>' />
                        <asp:Button runat="server" Text='<%# Convert.ToBoolean(Eval("IsPublished")) ? "Unpublish" : "Publish" %>' CssClass="btn btn-outline" CommandName="toggle" CommandArgument='<%# Eval("QuizID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("QuizID") %>'
                            OnClientClick="return confirm('Delete this quiz with all its questions and attempts?');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">No quizzes yet.</asp:Panel>
</asp:Content>
