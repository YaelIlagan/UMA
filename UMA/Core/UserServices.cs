using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

public record UserRow(int Id, string Name, string Job, string Contact, bool HasPin, bool Locked, bool IsAdmin);
public record DeletedRow(int Id, string Name, string Detail, int DaysLeft);

// Users (staff) and the "Recently deleted" list for farmers and users.
// Save methods return an error message, or null when saved.
public static class UsersService
{
    const string LoginAgain = "Your account changed. Please log out and log in again.";

    public static async Task<List<UserRow>> Load()
    {
        using var db = Db.Open();
        var now = Logic.Now();
        var rows = await db.StaffMembers.AsNoTracking().Include(s => s.Account)
            .Where(s => s.DeletedAt == null).OrderBy(s => s.StaffId).ToListAsync();
        return rows.Select(s => new UserRow(s.StaffId, s.Name, s.Role, s.Contact, s.Account != null,
            s.Account != null && s.Account.LockedUntil > now, Auth.IsAdminRole(s.Role))).ToList();
    }

    public static async Task<string?> SaveAsync(int? id, string name, string role, string contact, string pin)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) return "Only the Admin can do this.";

        name = name.Trim();
        role = role.Trim();
        contact = contact.Trim();

        var error = Rules.PersonName(name, "Name");
        if (error != null) return error;
        if (role.Length == 0) return "Role is required.";
        if (role.Length > 100) return "Role must be at most 100 characters.";
        error = Rules.Phone(contact, "Contact", out var phone);
        if (error != null) return error;

        // Drivers are only records for pick-ups; they never log in, so they get no PIN
        var isDriver = role.Trim().Equals("driver", StringComparison.OrdinalIgnoreCase);
        if (isDriver) pin = "";

        if (pin.Length == 0) { if (id == null && !isDriver) return "PIN is required."; }
        else if (!Auth.ValidPin(pin)) return "PIN must be exactly 4 digits.";
        else if (Auth.WeakPin(pin)) return "That PIN is too easy to guess (like 1234 or 1111). Choose another.";

        if (await db.StaffMembers.AnyAsync(s => s.Name == name && s.StaffId != id && s.DeletedAt == null)) return "A user with that name already exists.";

        var member = id == null ? new Staff()
            : await db.StaffMembers.Include(s => s.Account).FirstOrDefaultAsync(s => s.StaffId == id.Value && s.DeletedAt == null);
        if (member == null) return "That user no longer exists.";

        // The job title decides the access level: Owner / Manager / Admin = Admin, everything else = Staff
        var level = Auth.IsAdminRole(role) ? "Admin" : "Staff";
        if (id != null && member.Account?.Role == "Admin" && level != "Admin")
        {
            var otherAdmin = await db.UserAccounts.AnyAsync(a => a.StaffId != member.StaffId && a.Role == "Admin"
                && a.AccountStatus == "Active" && a.Staff.DeletedAt == null);
            if (!otherAdmin) return "There must be at least one Admin.";
        }

        member.Name = name;
        member.Role = role;
        member.Contact = phone;

        if (member.Account == null)
        {
            if (pin.Length > 0)
                member.Account = new UserAccount { Username = Logic.NewUsername(db, name), PinHash = Auth.Hash(pin), Role = level };
        }
        else
        {
            member.Account.Role = level;
            member.Account.LockCount = 0;
            member.Account.UpdatedAt = Logic.Now();
            if (pin.Length > 0)
            {
                member.Account.PinHash = Auth.Hash(pin);
                member.Account.PinFailed = 0;
                member.Account.LockedUntil = null;   // a new PIN also unlocks the account
            }
        }
        if (id == null) db.StaffMembers.Add(member);
        await db.SaveChangesAsync();
        return null;
    }

    // Delete = hide for 30 days. It can be restored from "Recently deleted".
    public static async Task<string?> DeleteAsync(int id)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) return "Only the Admin can do this.";

        var member = await db.StaffMembers.FirstOrDefaultAsync(s => s.StaffId == id && s.DeletedAt == null);
        if (member == null) return "That user no longer exists.";
        if (Session.User!.StaffId == id) return "You can't delete your own account while you are logged in.";

        var isAdmin = await db.UserAccounts.AnyAsync(a => a.StaffId == id && a.Role == "Admin");
        var otherAdmin = await db.UserAccounts.AnyAsync(a => a.StaffId != id && a.Role == "Admin"
            && a.AccountStatus == "Active" && a.Staff.DeletedAt == null);
        if (isAdmin && !otherAdmin) return "There must be at least one Admin.";

        member.DeletedAt = Logic.Now();
        await db.SaveChangesAsync();
        return null;
    }

    // ---------- Recently deleted (kind is "farmer" or "staff") ----------

    public static async Task<List<DeletedRow>> Deleted(string kind)
    {
        using var db = Db.Open();
        var cutoff = Logic.Now().AddDays(-Logic.RestoreDays);

        if (kind == "farmer")
        {
            var farmers = await db.Farmers.AsNoTracking().Where(f => f.DeletedAt != null && f.DeletedAt >= cutoff)
                .OrderByDescending(f => f.DeletedAt).ToListAsync();
            return farmers.Select(f => new DeletedRow(f.FarmerId, f.Name, f.FarmLocation, Logic.DaysLeft(f.DeletedAt!.Value))).ToList();
        }

        var members = await db.StaffMembers.AsNoTracking().Where(s => s.DeletedAt != null && s.DeletedAt >= cutoff)
            .OrderByDescending(s => s.DeletedAt).ToListAsync();
        return members.Select(s => new DeletedRow(s.StaffId, s.Name, s.Role, Logic.DaysLeft(s.DeletedAt!.Value))).ToList();
    }

    public static async Task<string?> RestoreAsync(string kind, int id)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) return "Only the Admin can do this.";
        var cutoff = Logic.Now().AddDays(-Logic.RestoreDays);

        if (kind == "farmer")
        {
            var farmer = await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id && f.DeletedAt != null && f.DeletedAt >= cutoff);
            if (farmer == null) return "This farmer can't be restored any more.";
            if (await db.Farmers.AnyAsync(f => f.Name == farmer.Name && f.DeletedAt == null))
                return $"An active farmer named {farmer.Name} already exists.";
            farmer.DeletedAt = null;
        }
        else
        {
            var member = await db.StaffMembers.FirstOrDefaultAsync(s => s.StaffId == id && s.DeletedAt != null && s.DeletedAt >= cutoff);
            if (member == null) return "This user can't be restored any more.";
            if (await db.StaffMembers.AnyAsync(s => s.Name == member.Name && s.DeletedAt == null))
                return $"An active user named {member.Name} already exists.";
            member.DeletedAt = null;
        }
        await db.SaveChangesAsync();
        return null;
    }

    // Delete now: ends the 30-day restore window. Unused records are removed; records with history stay hidden.
    public static async Task<string?> DeleteForGoodAsync(string kind, int id)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) return "Only the Admin can do this.";
        var expired = Logic.Now().AddDays(-(Logic.RestoreDays + 1));

        if (kind == "farmer")
        {
            var farmer = await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == id && f.DeletedAt != null);
            if (farmer == null) return "That farmer isn't in Recently deleted.";
            farmer.DeletedAt = expired;
        }
        else
        {
            var member = await db.StaffMembers.FirstOrDefaultAsync(s => s.StaffId == id && s.DeletedAt != null);
            if (member == null) return "That user isn't in Recently deleted.";
            member.DeletedAt = expired;
        }
        await db.SaveChangesAsync();
        await Logic.PurgeExpired(db);
        return null;
    }
}