<%@ Page Title="My account" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="MyAccount.aspx.cs" Inherits="Admin_MyAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head"><div><h1>My account</h1><p class="sub">Your details as an admin.</p></div></div>

<div class="admin-card wide">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false" role="status"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
    <p>Email: <strong><asp:Literal ID="litEmail" runat="server" /></strong> &nbsp; <span class="pill"><asp:Literal ID="litLevel" runat="server" /></span></p>
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtName" Text="Your name" />
        <asp:TextBox ID="txtName" runat="server" MaxLength="100" autocomplete="name" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ValidationGroup="acct" ErrorMessage="Enter your name." CssClass="field-error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtName" ValidationGroup="acct" ValidationExpression="^.{2,100}$" ErrorMessage="Your name needs at least 2 characters." CssClass="field-error" Display="Dynamic" />
    </div>
    <asp:Button ID="btnSave" runat="server" Text="Save name" ValidationGroup="acct" CssClass="btn btn-coral" OnClick="btnSave_Click" />
    <a class="btn btn-outline" runat="server" href="~/Account/ChangePassword.aspx">Change password</a>
</div>
</asp:Content>
