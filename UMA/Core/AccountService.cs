using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

public record Option(int Id, string Name)
{
    public override string ToString() => Name;
}

public record SignedInUser(int StaffId, string Name, bool IsAdmin);

public static class Session
{
    public static SignedInUser? User { get; set; }
    public static bool IsAdmin => User?.IsAdmin == true;

    // A deleted or disabled user, or one whose role changed, may not save anything
    public static async Task<bool> StillValid(UmaDb db)
    {
        if (User is not { } user) return false;
        var account = await db.UserAccounts.AsNoTracking().FirstOrDefaultAsync(a =>
            a.StaffId == user.StaffId && a.AccountStatus == "Active" && a.Staff.DeletedAt == null);
        return account != null && (account.Role == "Admin") == user.IsAdmin;
    }
}

public static class AccountService
{
    public static async Task<List<Option>> Users()
    {
        using var db = Db.Open();
        return await db.StaffMembers.AsNoTracking().Where(s => s.DeletedAt == null).OrderBy(s => s.Name)
            .Select(s => new Option(s.StaffId, s.Name)).ToListAsync();
    }

    static string Wait(int secs) => secs < 60 ? $"{secs} second(s)" : $"{(int)Math.Ceiling(secs / 60.0)} minute(s)";

    // Returns an error message, or null after signing in
    public static async Task<string?> Login(int staffId, string pin)
    {
        if (!Auth.ValidPin(pin)) return "Choose your name and type your 4-digit PIN.";

        using var db = Db.Open();
        var member = await db.StaffMembers.Include(x => x.Account).FirstOrDefaultAsync(x => x.StaffId == staffId && x.DeletedAt == null);
        if (member == null) return "Wrong name or PIN.";
        if (member.Role.Trim().Equals("driver", StringComparison.OrdinalIgnoreCase)) return "Drivers can't log in.";
        var account = member.Account;

        var now = Logic.Now();
        if (account != null && account.LockedUntil > now)
        {
            var left = (int)Math.Ceiling((account.LockedUntil.Value - now).TotalSeconds);
            return $"Too many wrong tries. Try again in {Wait(left)}, or ask the Admin.";
        }
        if (account == null) return "No PIN yet. Ask the Admin to set your PIN.";
        if (account.AccountStatus != "Active") return "This account is disabled. Ask the Admin.";

        if (!Auth.Verify(pin, account.PinHash))
        {
            account.PinFailed++;
            string message;
            if (account.PinFailed >= Auth.MaxTries)
            {
                var lockSecs = Auth.LockFor(account.LockCount);
                account.LockedUntil = now.AddSeconds(lockSecs);
                account.LockCount++;
                account.PinFailed = 0;
                message = $"Too many wrong tries. Locked for {Wait(lockSecs)}.";
            }
            else
            {
                var triesLeft = Auth.MaxTries - account.PinFailed;
                message = $"Wrong PIN. {triesLeft} {(triesLeft == 1 ? "try" : "tries")} left.";
            }
            await db.SaveChangesAsync();
            return message;
        }

        account.PinFailed = 0;
        account.LockCount = 0;
        account.LockedUntil = null;
        await db.SaveChangesAsync();

        Session.User = new SignedInUser(member.StaffId, member.Name, account.Role == "Admin");
        ActivityLog.Add("Logged in");
        return null;
    }
}
