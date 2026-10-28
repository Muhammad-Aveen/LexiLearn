<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Contact.aspx.cs" Inherits="Public_Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="page-head wrap">
    <h1>Contact us</h1>
    <p>Questions, ideas or something not working? Send us a message and an admin will read it.</p>
</section>

<section class="wrap section" style="padding-top:16px">
    <div class="form-card">
        <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="alert alert-ok" role="status">
            Thank you! Your message was sent. We will reply to your email if needed.
        </asp:Panel>
        <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-error" role="alert">
            <asp:Literal ID="litMsg" runat="server" />
        </asp:Panel>

        <div class="two">
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtName" Text="Your name" />
                <asp:TextBox ID="txtName" runat="server" MaxLength="100" autocomplete="name" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Enter your name." CssClass="field-error" Display="Dynamic" />
            </div>
            <div class="field">
                <asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="150" autocomplete="email" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Enter your email." CssClass="field-error" Display="Dynamic" />
                <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email address." CssClass="field-error" Display="Dynamic" />
            </div>
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="ddlSubject" Text="Topic" />
            <asp:DropDownList ID="ddlSubject" runat="server">
                <asp:ListItem Value="" Text="Choose a topic" />
                <asp:ListItem Value="Question about a course" />
                <asp:ListItem Value="Problem with my account" />
                <asp:ListItem Value="Report a mistake in a lesson" />
                <asp:ListItem Value="Suggest a language or feature" />
                <asp:ListItem Value="Something else" />
            </asp:DropDownList>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlSubject" InitialValue="" ErrorMessage="Choose a topic." CssClass="field-error" Display="Dynamic" />
        </div>

        <div class="field">
            <asp:Label runat="server" AssociatedControlID="txtMessage" Text="Message" />
            <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="6" MaxLength="2000" />
            <p class="hint">10 to 2000 characters.</p>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMessage" ErrorMessage="Write a message." CssClass="field-error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMessage" ValidationExpression="^[\s\S]{10,2000}$" ErrorMessage="Your message needs 10 to 2000 characters." CssClass="field-error" Display="Dynamic" />
        </div>

        <!-- Spam trap: people never see this box, robots fill it in -->
        <div class="hp" aria-hidden="true">
            <label for="website">Leave this empty</label>
            <input type="text" id="website" name="website" tabindex="-1" autocomplete="off" />
        </div>

        <asp:Button ID="btnSend" runat="server" Text="Send message" CssClass="btn btn-coral" OnClick="btnSend_Click" />
    </div>
</section>
</asp:Content>
