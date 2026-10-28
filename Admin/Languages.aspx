<%@ Page Title="Languages" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Languages.aspx.cs" Inherits="Admin_Languages" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head">
    <div><h1>Languages</h1><p class="sub">The languages members can learn. Courses belong to a language.</p></div>
    <asp:Button ID="btnNew" runat="server" Text="Add language" CssClass="btn btn-coral btn-sm" CausesValidation="false" OnClick="btnNew_Click" />
</div>

<asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>

<asp:Panel ID="pnlForm" runat="server" Visible="false" CssClass="admin-card wide">
    <h2><asp:Literal ID="litFormTitle" runat="server" /></h2>
    <asp:HiddenField ID="hfId" runat="server" Value="0" />
    <div class="cols-2">
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtName" Text="Name (English)" />
            <asp:TextBox ID="txtName" runat="server" MaxLength="60" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ValidationGroup="form" ErrorMessage="Enter the language name." CssClass="field-error" Display="Dynamic" />
        </div>
        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtNative" Text="Name in the language itself" />
            <asp:TextBox ID="txtNative" runat="server" MaxLength="80" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNative" ValidationGroup="form" ErrorMessage="Enter the native name." CssClass="field-error" Display="Dynamic" />
        </div>
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtCode" Text="Speech code" />
        <asp:TextBox ID="txtCode" runat="server" MaxLength="10" placeholder="e.g. es-ES" />
        <p class="hint">Language and region used by the browser's voices, such as en-US, ms-MY, zh-CN, ja-JP or es-ES.</p>
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCode" ValidationGroup="form" ErrorMessage="Enter the speech code." CssClass="field-error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCode" ValidationGroup="form" ValidationExpression="^[a-z]{2,3}-[A-Z]{2}$" ErrorMessage="Use the format xx-XX, for example es-ES." CssClass="field-error" Display="Dynamic" />
    </div>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtDesc" Text="Short description" />
        <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" />
    </div>
    <div class="checks"><asp:CheckBox ID="chkActive" runat="server" Text="Active (visible to visitors and members)" Checked="true" /></div>
    <asp:Button ID="btnSave" runat="server" Text="Save language" ValidationGroup="form" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false" CssClass="btn btn-outline" OnClick="btnCancel_Click" />
</asp:Panel>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">Language</th><th scope="col">Code</th><th scope="col">Courses</th><th scope="col">Status</th><th scope="col">Actions</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server" OnItemCommand="rpt_ItemCommand">
            <ItemTemplate>
                <tr>
                    <td><strong><%#: Eval("LanguageName") %></strong><small><%#: Eval("NativeName") %></small></td>
                    <td><%#: Eval("LanguageCode") %></td>
                    <td><%#: Eval("CourseCount") %></td>
                    <td><span class="pill <%# Convert.ToBoolean(Eval("IsActive")) ? "pill-ok" : "pill-draft" %>"><%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %></span></td>
                    <td><div class="row-actions">
                        <asp:Button runat="server" Text="Edit" CssClass="btn btn-outline" CommandName="edit" CommandArgument='<%# Eval("LanguageID") %>' />
                        <asp:Button runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="delete" CommandArgument='<%# Eval("LanguageID") %>' OnClientClick="return confirm('Delete this language?');" />
                    </div></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
</asp:Content>
