using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>
/// One forum post with its replies. Members can reply (INSERT), edit (UPDATE) and delete (DELETE) their own posts and replies,
/// and report anyone else's. Every change is checked against the database so only the author can change their own text.
/// </summary>
public partial class Member_ForumThread : System.Web.UI.Page
{
    private int postId;
    private DataRow post;
    private int userId;
    private bool ok;

    protected void Page_Load(object sender, EventArgs e)
    {
        userId = AuthService.CurrentUserId;
        if (!int.TryParse(Request.QueryString["id"], out postId)) { NotFound(); return; }

        post = ForumRepository.GetPost(postId);
        if (post == null) { NotFound(); return; }

        int courseId = Convert.ToInt32(post["CourseID"]);
        bool mine = Convert.ToInt32(post["UserID"]) == userId;
        if (!CourseRepository.IsEnrolled(userId, courseId) || (Convert.ToBoolean(post["IsHidden"]) && !mine)) { NotFound(); return; }

        ok = true;
        if (IsPostBack) pnlMsg.Visible = false; else Render();
    }

    private bool PostIsMine { get { return Convert.ToInt32(post["UserID"]) == userId; } }

    private void Render()
    {
        Page.Title = Convert.ToString(post["Title"]);
        litCourse.Text = Server.HtmlEncode(Convert.ToString(post["CourseTitle"]));
        lnkBack.HRef = ResolveUrl("~/Member/Forum.aspx?course=" + Convert.ToInt32(post["CourseID"]));
        litTitle.Text = Server.HtmlEncode(Convert.ToString(post["Title"]));
        litMeta.Text = Server.HtmlEncode(ContentHelper.DisplayName(Convert.ToString(post["FullName"])) + " - " + ContentHelper.TimeAgo(post["PostDate"]));
        litBody.Text = Server.HtmlEncode(Convert.ToString(post["Body"]));

        bool mine = PostIsMine;
        btnEditPost.Visible = mine;
        btnDeletePost.Visible = mine;
        btnReportPost.Visible = !mine;

        BindReplies();
        pnlThread.Visible = true;
        pnlNotFound.Visible = false;
    }

    private void BindReplies()
    {
        DataTable replies = ForumRepository.GetReplies(postId);
        rptReplies.DataSource = replies;
        rptReplies.DataBind();
        litReplyCount.Text = replies.Rows.Count + (replies.Rows.Count == 1 ? " reply" : " replies");
    }

    private void NotFound() { pnlNotFound.Visible = true; pnlThread.Visible = false; }

    private void Show(string text, bool good)
    {
        pnlMsg.CssClass = good ? "alert alert-ok" : "alert alert-error";
        litMsg.Text = Server.HtmlEncode(text);
        pnlMsg.Visible = true;
    }

    protected bool IsMine(object authorId) { return Convert.ToInt32(authorId) == userId; }

    // ---------- the post ----------
    protected void btnEditPost_Click(object sender, EventArgs e)
    {
        if (!ok || !PostIsMine) return;
        txtEditTitle.Text = Convert.ToString(post["Title"]);
        txtEditBody.Text = Convert.ToString(post["Body"]);
        pnlEditPost.Visible = true;
    }

    protected void btnCancelPost_Click(object sender, EventArgs e) { pnlEditPost.Visible = false; }

    protected void btnSavePost_Click(object sender, EventArgs e)
    {
        if (!ok || !Page.IsValid) return;
        string title = txtEditTitle.Text.Trim(), body = txtEditBody.Text.Trim();
        if (title.Length < 5 || title.Length > 200 || body.Length < 10 || body.Length > 4000) { Show("Check the length of your title and message.", false); return; }

        if (ForumRepository.UpdatePost(postId, userId, title, body))
        {
            post = ForumRepository.GetPost(postId);
            pnlEditPost.Visible = false;
            Render();
            Show("Your post was updated.", true);
        }
    }

    protected void btnDeletePost_Click(object sender, EventArgs e)
    {
        if (!ok || !PostIsMine) return;
        int courseId = Convert.ToInt32(post["CourseID"]);
        if (ForumRepository.DeletePost(postId, userId)) Response.Redirect("~/Member/Forum.aspx?course=" + courseId);
    }

    protected void btnReportPost_Click(object sender, EventArgs e)
    {
        if (!ok || PostIsMine) return;
        OpenReport("Post", postId);
    }

    // ---------- replies ----------
    protected void btnReply_Click(object sender, EventArgs e)
    {
        if (!ok || !Page.IsValid) return;
        string text = txtReply.Text.Trim();
        if (text.Length < 2 || text.Length > 2000) { Show("Your reply needs 2 to 2000 characters.", false); return; }

        ForumRepository.AddReply(postId, userId, text);
        txtReply.Text = "";
        BindReplies();
        Show("Your reply was posted.", true);
    }

    protected void rptReplies_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (!ok) return;
        int replyId;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out replyId)) return;
        DataRow reply = ForumRepository.GetReply(replyId);
        if (reply == null || Convert.ToInt32(reply["PostID"]) != postId) { BindReplies(); return; }
        bool mine = Convert.ToInt32(reply["UserID"]) == userId;

        if (e.CommandName == "edit" && mine)
        {
            hfReplyId.Value = replyId.ToString();
            txtEditReply.Text = Convert.ToString(reply["ReplyText"]);
            pnlEditReply.Visible = true;
        }
        else if (e.CommandName == "delete" && mine)
        {
            ForumRepository.DeleteReply(replyId, userId);
            BindReplies();
            Show("Your reply was deleted.", true);
        }
        else if (e.CommandName == "report" && !mine)
        {
            OpenReport("Reply", replyId);
        }
    }

    protected void btnSaveReply_Click(object sender, EventArgs e)
    {
        if (!ok || !Page.IsValid) return;
        int replyId;
        if (!int.TryParse(hfReplyId.Value, out replyId)) return;
        string text = txtEditReply.Text.Trim();
        if (text.Length < 2 || text.Length > 2000) { Show("Your reply needs 2 to 2000 characters.", false); return; }

        if (ForumRepository.UpdateReply(replyId, userId, text))
        {
            pnlEditReply.Visible = false;
            BindReplies();
            Show("Your reply was updated.", true);
        }
    }

    protected void btnCancelReply_Click(object sender, EventArgs e) { pnlEditReply.Visible = false; }

    // ---------- reporting ----------
    private void OpenReport(string type, int id)
    {
        hfReportType.Value = type;
        hfReportId.Value = id.ToString();
        litReportWhat.Text = type == "Post" ? "post" : "reply";
        txtReason.Text = "";
        pnlReport.Visible = true;
    }

    protected void btnSendReport_Click(object sender, EventArgs e)
    {
        if (!ok || !Page.IsValid) return;
        int id;
        string type = hfReportType.Value == "Reply" ? "Reply" : "Post";
        if (!int.TryParse(hfReportId.Value, out id)) return;

        string reason = txtReason.Text.Trim();
        if (reason.Length < 5 || reason.Length > 300) { Show("Use 5 to 300 characters for the reason.", false); return; }

        bool added = ForumRepository.AddReport(type, id, userId, reason);
        pnlReport.Visible = false;
        Show(added ? "Thank you. An admin will review your report." : "You already reported this and an admin has not reviewed it yet.", added);
    }

    protected void btnCancelReport_Click(object sender, EventArgs e) { pnlReport.Visible = false; }
}
