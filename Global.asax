<%@ Application Language="C#" %>
<script runat="server">
    // Runs once when the website starts: creates the database (first run only) and starts the reminder timer.
    void Application_Start(object sender, EventArgs e)
    {
        DbInitializer.EnsureCreated();
        ReminderService.Start();
    }

    void Application_End(object sender, EventArgs e)
    {
        ReminderService.Stop();
    }

    // Runs on every request: remembers the website address for reminder emails.
    void Application_BeginRequest(object sender, EventArgs e)
    {
        ReminderService.RememberBaseUrl(HttpContext.Current);
    }

    // Runs on every request: turns the login cookie into a user with roles (Member / Admin).
    void Application_PostAuthenticateRequest(object sender, EventArgs e)
    {
        AuthService.AttachRoles(HttpContext.Current);
    }

    // Any unexpected error is written to App_Data/error-log.txt
    void Application_Error(object sender, EventArgs e)
    {
        ErrorLog.Write(Server.GetLastError());
    }
</script>
