<%@ Page Title="Badges" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Badges.aspx.cs" Inherits="Admin_Badges" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Badges</h1><p class="sub">Members earn a badge automatically when they reach its goal.</p></div>
    <asp:Button ID="btnNew" runat="server" Text="Add badge" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtName" Text="Badge name" />
            <asp:TextBox ID="txtName" runat="server" MaxLength="80" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ValidationGroup="form" ErrorMessage="Enter a name." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlIcon" Text="Colour" />
            <asp:DropDownList ID="ddlIcon" runat="server">
                <asp:ListItem Value="mint" Text="Mint" /><asp:ListItem Value="sun" Text="Sun yellow" /><asp:ListItem Value="coral" Text="Coral" /><asp:ListItem Value="ink" Text="Dark indigo" />
            </asp:DropDownList>
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtDesc" Text="Description" />
        <asp:TextBox ID="txtDesc" runat="server" MaxLength="250" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDesc" ValidationGroup="form" ErrorMessage="Enter a description." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlMetric" Text="Earned when the member reaches..." />
            <asp:DropDownList ID="ddlMetric" runat="server">
                <asp:ListItem Value="LESSONS" Text="Lessons finished" />
                <asp:ListItem Value="COURSES" Text="Courses completed" />
                <asp:ListItem Value="SAVED" Text="Words saved" />
                <asp:ListItem Value="REVIEWED" Text="Flashcards reviewed" />
                <asp:ListItem Value="STREAK" Text="Longest streak (days)" />
                <asp:ListItem Value="XP" Text="Total XP" />
                <asp:ListItem Value="QUIZ_PASS" Text="Quizzes passed" />
                <asp:ListItem Value="QUIZ_PERFECT" Text="Perfect quiz scores" />
                <asp:ListItem Value="GAMES" Text="Games played" />
                <asp:ListItem Value="LANGS" Text="Languages studied" />
            </asp:DropDownList>
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtAmount" Text="This number" />
            <asp:TextBox ID="txtAmount" runat="server" MaxLength="6" Text="1" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAmount" ValidationGroup="form" ErrorMessage="Enter a number." CssClass="field-error" Display="Dynamic" />
            <asp:RangeValidator runat="server" ControlToValidate="txtAmount" ValidationGroup="form" Type="Integer" MinimumValue="1" MaximumValue="100000" ErrorMessage="Use a number from 1 to 100000." CssClass="field-error" Display="Dynamic" />
        </div>
    </div>
    <asp:Button ID="btnSave" runat="server" Text="Save badge" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Badge</th><th scope="col">Goal</th><th scope="col">Earned by</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><span class="medal medal-<%#: Eval("IconKey") %>" style="width:36px;height:36px;font-size:1.1rem;vertical-align:middle;margin-right:8px" aria-hidden="true"></span><strong><%#: Eval("Name") %></strong><small><%#: Eval("Description") %></small></td>
                    <td><%#: Eval("Criteria") %></td>
                    <td><%#: Eval("EarnedCount") %> members</td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("BadgeID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("BadgeID") %>' OnClientClick="return confirm('Delete this badge? Members who earned it lose it.');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
</asp:Content>
