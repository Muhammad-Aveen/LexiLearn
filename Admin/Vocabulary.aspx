<%@ Page Title="Vocabulary" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Vocabulary.aspx.cs" Inherits="Admin_Vocabulary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Vocabulary</h1><p class="sub">The words and example sentences shown in lessons, flashcards, games and quizzes.</p></div>
    <asp:Button ID="btnNew" runat="server" Text="Add word" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="ddlLesson" Text="Lesson" />
        <asp:DropDownList ID="ddlLesson" runat="server" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlLesson" InitialValue="0" ValidationGroup="form" ErrorMessage="Choose a lesson." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="cols-3">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtWord" Text="Word or phrase" />
            <asp:TextBox ID="txtWord" runat="server" MaxLength="150" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtWord" ValidationGroup="form" ErrorMessage="Enter the word." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtTranslation" Text="Meaning" />
            <asp:TextBox ID="txtTranslation" runat="server" MaxLength="150" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTranslation" ValidationGroup="form" ErrorMessage="Enter the meaning." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtPron" Text="Pronunciation (pinyin, romaji...)" />
            <asp:TextBox ID="txtPron" runat="server" MaxLength="150" />
        </div>
    </div>
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtExample" Text="Example sentence" />
            <asp:TextBox ID="txtExample" runat="server" MaxLength="400" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtExampleTr" Text="Example translation" />
            <asp:TextBox ID="txtExampleTr" runat="server" MaxLength="400" />
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtAudio" Text="Audio file address (optional)" />
        <asp:TextBox ID="txtAudio" runat="server" MaxLength="300" placeholder="https://... or ~/Content/audio/hello.mp3" />
        <p class="hint">Leave empty to use the browser's built-in voice.</p>
    </div>
    <asp:Button ID="btnSave" runat="server" Text="Save word" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="toolbar">
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="ddlFilter" Text="Show words from" />
        <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFilter_Changed" />
    </div>
</div>
<p class="muted"><asp:Literal ID="litCount" runat="server" /></p>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Word</th><th scope="col">Meaning</th><th scope="col">Lesson</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("Word") %></strong><small><%#: Eval("Pronunciation") %></small></td>
                    <td><%#: Eval("Translation") %><small><%#: Eval("ExampleSentence") %></small></td>
                    <td><%#: Eval("LessonOrder") %>. <%#: Eval("LessonTitle") %><small><%#: Eval("CourseTitle") %></small></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("VocabID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("VocabID") %>' OnClientClick="return confirm('Delete this word?');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">No words here yet.</asp:Panel>
</asp:Content>
