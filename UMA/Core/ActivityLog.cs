using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace UMA.Core;

public record LogRow(DateTime LoggedAt, string UserName, string Action);

// Watches every save and writes down who did what
public class ActivityLog : SaveChangesInterceptor
{
    readonly ConcurrentDictionary<DbContext, List<(EntityEntry Entry, string Verb)>> _pending = new();

    public static void Add(string action)
    {
        if (Session.User is null) return;
        using var db = Db.Open();
        Write(db, action);
    }

    static void Write(DbContext db, string action)
    {
        if (Session.User is not { } user) return;
        // A logging problem must never stop the real work
        try { db.Database.ExecuteSqlInterpolated($"INSERT INTO activity_log (logged_at, user_id, user_name, action) VALUES (GETDATE(), (SELECT user_id FROM user_account WHERE staff_id = {user.StaffId}), {user.Name}, {action})"); }
        catch (Exception) { }
    }

    void Collect(DbContext? db)
    {
        if (db is null || Session.User is null) return;
        var list = new List<(EntityEntry, string)>();
        foreach (var e in db.ChangeTracker.Entries())
        {
            // Alerts and batch links are changed automatically by the system
            if (e.Entity is Alert or StockOutBatch) continue;
            var soft = e.Metadata.FindProperty("DeletedAt") is null ? null : e.Property("DeletedAt");
            string? verb = e.State switch
            {
                EntityState.Added => "Added",
                // Skips the automatic clean-up of records that were already deleted
                EntityState.Deleted => soft?.OriginalValue is null ? "Deleted" : null,
                EntityState.Modified => soft is { IsModified: true } ? (soft.CurrentValue is null ? "Restored" : "Deleted") : "Edited",
                _ => null
            };
            if (verb != null) list.Add((e, verb));
        }
        _pending[db] = list;
    }

    void Flush(DbContext? db)
    {
        if (db is null || !_pending.TryRemove(db, out var list)) return;
        foreach (var (e, verb) in list)
        {
            var type = e.Entity switch
            {
                StockIn => "stock-in",
                StockOut => "sale",
                Delivery => "pick-up",
                UserAccount => "login account",
                Staff => "user",
                _ => e.Metadata.ClrType.Name.ToLower()
            };
            var label = e.Metadata.FindProperty("Name") is null
                ? "#" + e.Property(e.Metadata.FindPrimaryKey()!.Properties[0].Name).CurrentValue
                : $"{e.Property("Name").CurrentValue}";
            Write(db, $"{verb} {type} {label}");
        }
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData data, InterceptionResult<int> result)
    {
        Collect(data.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData data, InterceptionResult<int> result, CancellationToken token = default)
    {
        Collect(data.Context);
        return ValueTask.FromResult(result);
    }

    public override int SavedChanges(SaveChangesCompletedEventData data, int result)
    {
        Flush(data.Context);
        return result;
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData data, int result, CancellationToken token = default)
    {
        Flush(data.Context);
        return ValueTask.FromResult(result);
    }

    public override void SaveChangesFailed(DbContextErrorEventData data)
    {
        if (data.Context != null) _pending.TryRemove(data.Context, out _);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData data, CancellationToken token = default)
    {
        SaveChangesFailed(data);
        return Task.CompletedTask;
    }
}