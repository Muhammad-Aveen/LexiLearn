<%@ Page Title="Activity log" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="ActivityLog.aspx.cs" Inherits="Admin_ActivityLog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
<div class="admin-head"><div><h1>Activity log</h1><p class="sub">Who did what, and when. Every change made by an admin is recorded here.</p></div></div>

<div class="toolbar" role="search">
    <div class="field">
        <asp:Label runat="server" AssociatedControlID="txtSearch" Text="Search by admin, action or item" />
        <asp:TextBox ID="txtSearch" runat="server" MaxLength="60" />
    </div>
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-dark" OnClick="btnSearch_Click" />
</div>
<p class="muted"><asp:Literal ID="litCount" runat="server" /></p>

<div class="board-wrap">
<table class="board">
    <thead><tr><th scope="col">When</th><th scope="col">Admin</th><th scope="col">Action</th><th scope="col">Details</th></tr></thead>
    <tbody>
        <asp:Repeater ID="rpt" runat="server">
            <ItemTemplate>
                <tr>
                    <td><%# Convert.ToDateTime(Eval("CreatedAt")).ToString("d MMM yyyy, HH:mm") %></td>
                    <td><strong><%#: Eval("AdminName") %></strong></td>
                    <td><%#: Eval("Action") %><small><%#: Eval("EntityType") %></small></td>
                    <td><%#: Eval("Details") %></td>
                </tr>
            </ItemTemplate>
        </asp:Repeater>
    </tbody>
</table>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty" style="margin-top:12px">Nothing found.</asp:Panel>
</asp:Content>
