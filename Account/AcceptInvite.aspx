<%@ Page Title="Admin invitation" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="AcceptInvite.aspx.cs" Inherits="Account_AcceptInvite" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="auth wrap">
    <aside class="auth-side">
        <h2>Welcome to the team.</h2>
        <p class="muted">Admins keep LexiLearn's courses, members and community running. Accepting takes one click.</p>
    </aside>

    <div class="auth-card">
        <asp:Panel ID="pnlError" runat="server" Visible="false">
            <h1>Invitation problem</h1>
            <div class="alert alert-error" role="alert"><asp:Literal ID="litError" runat="server" /></div>
            <p><a class="btn btn-dark" runat="server" href="~/Account/Login.aspx">Go to log in</a></p>
        </asp:Panel>

        <asp:Panel ID="pnlConfirm" runat="server" Visible="false">
            <h1>Accept your invitation</h1>
            <p>You were invited to be an <strong>admin</strong> of LexiLearn with the email <strong><asp:Literal ID="litEmail" runat="server" /></strong>.</p>
            <p class="muted">When you accept, your account is created and we email you a temporary password. You will choose your own password the first time you log in.</p>
            <asp:Button ID="btnAccept" runat="server" Text="Accept invitation" CssClass="btn btn-coral btn-block" OnClick="btnAccept_Click" />
        </asp:Panel>

        <asp:Panel ID="pnlDone" runat="server" Visible="false">
            <h1>You are an admin!</h1>
            <div class="alert alert-ok" role="status"><asp:Literal ID="litDone" runat="server" /></div>
            <asp:Panel ID="pnlDemo" runat="server" Visible="false" CssClass="alert alert-demo">
                Demo mode is on, so no email was sent. Your temporary password is:
                <span class="code" style="letter-spacing:.05em;font-size:1.4rem"><asp:Literal ID="litTemp" runat="server" /></span>
            </asp:Panel>
            <p><a class="btn btn-coral btn-block" runat="server" href="~/Account/Login.aspx">Log in</a></p>
        </asp:Panel>
    </div>
</section>
</asp:Content>
