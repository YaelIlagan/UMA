using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

public static class Db
{
    static DbContextOptions<UmaDb>? _options;

    // Every action opens a short-lived context, like each web request did
    public static UmaDb Open() => new(_options ?? throw new InvalidOperationException("The database is not set up yet."));

    static string ReadConnectionString()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var json = JsonDocument.Parse(File.ReadAllText(file));
        return json.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString()
            ?? throw new InvalidOperationException("DefaultConnection is empty in appsettings.json.");
    }

    // Same start-up work the website did. Returns messages the user should see.
    public static List<string> Initialize()
    {
        _options = new DbContextOptionsBuilder<UmaDb>().UseSqlServer(ReadConnectionString()).AddInterceptors(new ActivityLog()).Options;
        var notes = new List<string>();

        using var db = Open();
        db.Database.EnsureCreated();

        // Older databases get the newer columns automatically
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('farmer', 'deleted_at') IS NULL ALTER TABLE farmer ADD deleted_at DATETIME2 NULL");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('staff', 'deleted_at') IS NULL ALTER TABLE staff ADD deleted_at DATETIME2 NULL");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'vegetable_id') IS NULL ALTER TABLE delivery ADD vegetable_id INT NULL");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'travel_days') IS NULL ALTER TABLE delivery ADD travel_days INT NULL");
        db.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT 1 FROM sys.foreign_key_columns c WHERE c.parent_object_id = OBJECT_ID('delivery') " +
            "AND COL_NAME(c.parent_object_id, c.parent_column_id) = 'vegetable_id') ALTER TABLE delivery ADD CONSTRAINT fk_delivery_vegetable FOREIGN KEY (vegetable_id) REFERENCES vegetable(vegetable_id)");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'delivery_destination') IS NULL ALTER TABLE delivery ADD delivery_destination NVARCHAR(250) NULL");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'estimated_distance_km') IS NULL ALTER TABLE delivery ADD estimated_distance_km DECIMAL(7,2) NULL");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('delivery', 'estimated_duration_minutes') IS NULL ALTER TABLE delivery ADD estimated_duration_minutes INT NULL");

        db.Database.ExecuteSqlRaw("IF OBJECT_ID('activity_log') IS NULL CREATE TABLE activity_log (log_id INT IDENTITY PRIMARY KEY, " +
            "logged_at DATETIME2 NOT NULL, user_name NVARCHAR(100) NOT NULL, action NVARCHAR(300) NOT NULL)");
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('activity_log', 'log_id') IS NULL EXEC sp_rename 'activity_log.id', 'log_id', 'COLUMN'");

        // Links each log entry to its login account. The name is kept, so history survives if the account is purged.
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('activity_log', 'user_id') IS NULL BEGIN " +
            "ALTER TABLE activity_log ADD user_id INT NULL CONSTRAINT fk_activity_log_user FOREIGN KEY REFERENCES user_account(user_id) ON DELETE SET NULL; " +
            "IF COL_LENGTH('activity_log', 'staff_id') IS NOT NULL " +
            "EXEC('UPDATE a SET user_id = u.user_id FROM activity_log a JOIN user_account u ON u.staff_id = a.staff_id') " +
            "ELSE EXEC('UPDATE a SET user_id = u.user_id FROM activity_log a JOIN staff s ON s.name = a.user_name " +
            "JOIN user_account u ON u.staff_id = s.staff_id WHERE (SELECT COUNT(*) FROM staff x WHERE x.name = a.user_name) = 1'); END");
        // Removes the earlier link to staff, if it was ever added
        db.Database.ExecuteSqlRaw("IF COL_LENGTH('activity_log', 'staff_id') IS NOT NULL ALTER TABLE activity_log DROP CONSTRAINT fk_activity_log_staff, COLUMN staff_id");

        // Brand-new database: create the first Admin so someone can log in
        if (!db.StaffMembers.Any())
        {
            db.StaffMembers.Add(new Staff { Name = "Nena Cruz", Role = "Owner / Admin", Contact = "0917-555-0001" });
            db.SaveChanges();
        }

        // Never get locked out: if nobody is an active Admin, the first person becomes one
        var people = db.StaffMembers.Include(s => s.Account).Where(s => s.DeletedAt == null).OrderBy(s => s.StaffId).ToList();
        if (people.Count > 0 && !people.Any(s => s.Account is { Role: "Admin", AccountStatus: "Active" }))
        {
            people[0].Role = "Owner / Admin";
            if (people[0].Account is { } account)
            {
                account.Role = "Admin";
                account.AccountStatus = "Active";
            }
            notes.Add($"No Admin found, so {people[0].Name} is now Owner / Admin.");
        }
        foreach (var s in people.Where(s => s.Account == null && Auth.IsAdminRole(s.Role)))
        {
            s.Account = new UserAccount { Username = Logic.NewUsername(db, s.Name), PinHash = Auth.Hash(Auth.TempPin), Role = "Admin" };
            notes.Add($"Temporary PIN for {s.Name}: {Auth.TempPin} (change it after the first login).");
        }
        db.SaveChanges();

        // A problem while tidying old vegetables must never stop the app from starting
        try { Logic.TidyVegetables(db); }
        catch (Exception ex) { notes.Add("Could not tidy the old vegetable records: " + ex.Message); }

        return notes;
    }

    // Removes records deleted more than 30 days ago. Tried again later if it fails.
    public static async Task Purge()
    {
        try
        {
            using var db = Open();
            await Logic.PurgeExpired(db);
        }
        catch (Exception) { }
    }
}