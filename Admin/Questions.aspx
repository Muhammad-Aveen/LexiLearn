<%@ Page Title="Quiz questions" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Questions.aspx.cs" Inherits="Admin_Questions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">

<asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="empty">
    <h2>We could not find that quiz</h2>
    <a class="btn btn-dark" runat="server" href="~/Admin/Quizzes.aspx">Back to quizzes</a>
</asp:Panel>

<asp:Panel ID="pnlPage" runat="server" Visible="false">
<div class="admin-head">
    <div>
        <div class="eyebrow"><a runat="server" href="~/Admin/Quizzes.aspx">Quizzes</a> &rsaquo; <asp:Literal ID="litCourse" runat="server" /></div>
        <h1><asp:Literal ID="litTitle" runat="server" /></h1>
        <p class="sub"><asp:Literal ID="litSummary" runat="server" /></p>
    </div>
    <asp:Button ID="btnNew" runat="server" Text="Add question" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlType" Text="Question type" />
            <asp:DropDownList ID="ddlType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlType_Changed">
                <asp:ListItem Value="MCQ" Text="Multiple choice" />
                <asp:ListItem Value="Fill" Text="Typed answer" />
            </asp:DropDownList>
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtText" Text="Question" />
        <asp:TextBox ID="txtText" runat="server" MaxLength="500" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtText" ValidationGroup="form" ErrorMessage="Write the question." CssClass="field-error" Display="Dynamic" />
    </div>

    <asp:Panel ID="pnlMcq" runat="server">
        <div class="cols-2">
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtA" Text="Option A" /><asp:TextBox ID="txtA" runat="server" MaxLength="200" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtB" Text="Option B" /><asp:TextBox ID="txtB" runat="server" MaxLength="200" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtC" Text="Option C (optional)" /><asp:TextBox ID="txtC" runat="server" MaxLength="200" /></div>
            <div class="field"><asp:Label runat="server" AssociatedControlID="txtD" Text="Option D (optional)" /><asp:TextBox ID="txtD" runat="server" MaxLength="200" /></div>
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlCorrect" Text="Which option is correct?" />
            <asp:DropDownList ID="ddlCorrect" runat="server">
                <asp:ListItem Value="A" Text="A" /><asp:ListItem Value="B" Text="B" /><asp:ListItem Value="C" Text="C" /><asp:ListItem Value="D" Text="D" />
            </asp:DropDownList>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlFill" runat="server" Visible="false">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtCorrectText" Text="Right answer" />
            <asp:TextBox ID="txtCorrectText" runat="server" MaxLength="200" />
            <p class="hint">Capital letters, spaces, punctuation and accent marks are ignored when marking. To accept more than one answer, separate them with | (for example: xiè xie|xiexie).</p>
        </div>
    </asp:Panel>

    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtExplain" Text="Explanation shown after the quiz (optional)" />
        <asp:TextBox ID="txtExplain" runat="server" MaxLength="500" />
    </div>
    <asp:Button ID="btnSave" runat="server" Text="Save question" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">#</th><th scope="col">Question</th><th scope="col">Type</th><th scope="col">Right answer</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><%# Container.ItemIndex + 1 %></td>
                    <td><%#: Eval("QuestionText") %></td>
                    <td><span class="pill"><%# Convert.ToString(Eval("QuestionType")) == "MCQ" ? "Multiple choice" : "Typed" %></span></td>
                    <td><%#: AnswerText(Container.DataItem) %></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("QuestionID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("QuestionID") %>' OnClientClick="return confirm('Delete this question?');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">This quiz has no questions yet. Press Add question.</asp:Panel>
</asp:Panel>
</asp:Content>
