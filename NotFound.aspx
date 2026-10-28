<%@ Page Title="Page not found" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeFile="NotFound.aspx.cs" Inherits="NotFoundPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<section class="wrap section" style="max-width:720px">
    <div class="empty">
        <h1 style="font-size:2rem">We could not find that page</h1>
        <p>The address may be wrong, or the page may have moved.</p>
        <p>
            <a class="btn btn-coral" runat="server" href="~/Default.aspx">Back to the home page</a>
            <a class="btn btn-outline" runat="server" href="~/Public/Courses.aspx">Browse courses</a>
        </p>
    </div>
</section>
</asp:Content>
