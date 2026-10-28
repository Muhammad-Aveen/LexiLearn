# LexiLearn - Final Build (Stage 5)

The complete website: accounts, courses, lessons, flashcards, quizzes, games, XP and badges, forum, notifications, reminders and the full admin area. The `LexiLearn-Documentation` folder next to this project holds the report material.

## Upgrading from stage 4
1. Stop the running site in Visual Studio and close it.
2. Unzip this package into a **new folder**.
3. **File > Open > Web Site** and choose the inner `LexiLearn` folder. Press **F5**.
4. Your database is kept. **No database changes** in this stage.

## What is new in stage 5
**Reminders**
- A timer starts with the website and checks once a minute.
- **Daily reminder:** emailed at the time each member chose, only if they have not practised yet that day. It also appears in their Notifications.
- **Streak at risk:** between 6 pm and 11 pm, to members with a streak of 2 or more days who have not practised today.
- Each member gets at most one of each per day, and every email links to the profile page where reminders can be turned off.
- **Admin > Reminders:** see how many reminders are on and sent today, send yourself a test email, or press **Run reminders now** (ignores the time of day). In demo mode the latest "emails" are shown on that page.
- **Profile > Reminders and notifications:** send yourself a test reminder, and turn optional **pop-up reminders** on or off for the browser you are using (they only show while a LexiLearn tab is open).

**Polish**
- Accessibility: every text colour pair measured against WCAG AA (one failing pair, the dimmed locked badges, fixed); "you are here" markers on menus for screen readers; language tags on Chinese, Japanese and Malay words so they are read correctly; table header scopes; focusable main area for the skip link; a notice when JavaScript is off; reduced-motion and print styles.
- Small phones: extra layout rules for narrow screens (stacked buttons, tighter tables, wrapped tabs).
- Friendly **error page** and **page-not-found page**. Details of unexpected errors go to `App_Data/error-log.txt` (open it and send it to me if something breaks).
- Larger touch targets for small buttons.

**Documentation** (in `LexiLearn-Documentation`): system overview, module guide with the CRUD map and page list, database design with ERD and every table, 116 test cases, assignment requirements mapping, user guide, and a presentation guide with demo script and likely questions.

## Before you present
- [ ] **Change the Owner password:** Admin > My account > Change password. The default in `Web.config` is a known value.
- [ ] Work through `04_Test_Cases.md` and fix what fails.
- [ ] Keep `DemoMode` = `true` in `Web.config` unless you have tested Gmail the day before.
- [ ] Set `customErrors mode="On"` in `Web.config` so a problem shows the friendly page, not technical details. (`RemoteOnly` shows details on your own computer, which is better while developing.)
- [ ] Register a couple of demo members and use the site a little so the dashboard, chart and leaderboard have data.
- [ ] Turn the sound on to show spoken words. Fonts load from the internet; without it the site uses normal fonts and still works.

## Real email (optional)
1. Gmail: turn on 2-Step Verification and create an **App Password**.
2. In `Web.config` set `SmtpUser`, `SmtpPassword`, `MailFrom` and change `DemoMode` to `false`.
3. Optional: set `SiteUrl` to your website address so links in emails are correct. Empty means "the address the site is running on".

## Good to know
- Reminder emails are sent by the timer inside the website, so they go out only while the website is running.
- Spoken words use the device's own voices. If a device has no voice for a language, a note appears; admins can attach real audio per word.
- For a real deployment use HTTPS and turn on secure cookies.
- Deleting a course also deletes its lessons, words, quizzes, forum posts and members' progress in it.

## Folder guide
| Folder / file | What it does |
|---|---|
| `Account/` `Public/` `Member/` `Admin/` | Pages by who can use them |
| `App_Code/DataAccess/` | All SQL, one repository per area |
| `App_Code/Services/` | Business rules: OTP, passwords, XP, badges, reminders, admin team, quiz marking |
| `Database/` | `01_schema.sql` to `04_stage3.sql` (24 tables) |
| `Content/` | `css/site.css` and the four scripts |
| `Site.master` `Member.master` `Admin.master` | Layouts |
| `Global.asax` | Start-up: database, reminder timer, roles, error log |
| `Web.config` | Settings and access rules |

## Troubleshooting
| Problem | Fix |
|---|---|
| "could not set up its database" | Command Prompt: `sqllocaldb info`; use the instance name it shows in both connection strings in `Web.config`; then `sqllocaldb start MSSQLLocalDB` |
| A page shows an error | Open `App_Data/error-log.txt` and send me the last entry |
| Reminders do not arrive | Check the member has reminders on and a time set; use Admin > Reminders > Run reminders now; in demo mode the emails are in `App_Data/mail-log.txt` |
| Fresh database wanted | Stop the site; View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases; delete `LexiLearn`; press F5 |
