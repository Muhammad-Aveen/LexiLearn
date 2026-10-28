using System;

/// <summary>Plain data holder for one row of the Users table.</summary>
public class UserInfo
{
    public int UserID;
    public string FullName;
    public string Email;
    public string PasswordHash;
    public string Role;          // "Member" or "Admin"
    public string AdminLevel;    // "Owner", "SuperAdmin", "Admin" (admins only)
    public string Status;        // "Pending", "Active", "Suspended"
    public bool IsEmailVerified;
    public bool MustChangePassword;
    public int FailedLoginCount;
    public DateTime? LockoutUntil;

    public bool IsAdmin { get { return Role == "Admin"; } }
}
