<%@ Page Title="Something went wrong" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="Error.aspx.cs" Inherits="ErrorPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="wrap section" style="max-width:720px">
    <div class="empty">
        <h1 style="font-size:2rem">Something went wrong</h1>
        <p>Sorry, we hit a problem on our side. It has been recorded. Please try again in a moment.</p>
        <p>
            <a class="btn btn-coral" runat="server" href="~/Default.aspx">Back to the home page</a>
            <a class="btn btn-outline" runat="server" href="~/Public/Contact.aspx">Tell us about it</a>
        </p>
    </div>
</section>
</asp:Content>
