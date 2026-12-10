using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

public record StockRow(string Name, double Kg, int Batches);
public record RejectRow(string Veg, double Kg, string Reason);
public record InventoryData(List<Batch> Fifo, List<StockRow> Stock, List<RejectRow> Rejects, double ReceivedToday);
public record StockLists(List<Option> Farmers, List<Option> Vegetables, List<Option> Staff, List<Option> Buyers);

// The same rules the website's API used. Save methods return an error message, or null when saved.
public static class InventoryService
{
    const string LoginAgain = "Your account changed. Please log out and log in again.";

    public static async Task<InventoryData> Load()
    {
        using var db = Db.Open();
        var today = Logic.Today();
        var batches = (await Logic.Batches(db)).OrderByDescending(b => b.Ratio).ToList();
        var stock = (await Logic.StockPerVeg(db))
            .Select(v => new StockRow(v.Name, v.Kg, batches.Count(b => b.VegetableId == v.Id))).ToList();
        var rejects = await db.Rejects.AsNoTracking().Include(r => r.StockIn).ThenInclude(s => s.Vegetable)
            .Where(r => r.DateRecorded == today).OrderByDescending(r => r.QuantityKg).ToListAsync();
        var received = await db.StockIns.Where(s => s.DateReceived == today).SumAsync(s => s.QuantityKg);

        return new InventoryData(batches, stock,
            rejects.Select(r => new RejectRow(r.StockIn.Vegetable.Name, r.QuantityKg, r.Reason)).ToList(), received);
    }

    public static async Task<StockLists> Lists()
    {
        using var db = Db.Open();
        return new StockLists(
            await db.Farmers.AsNoTracking().Where(f => f.DeletedAt == null).OrderBy(f => f.Name).Select(f => new Option(f.FarmerId, f.Name)).ToListAsync(),
            await db.Vegetables.AsNoTracking().OrderBy(v => v.Name).Select(v => new Option(v.VegetableId, v.Name)).ToListAsync(),
            await db.StaffMembers.AsNoTracking().Where(s => s.DeletedAt == null).OrderBy(s => s.Name).Select(s => new Option(s.StaffId, s.Name)).ToListAsync(),
            await db.Buyers.AsNoTracking().OrderBy(b => b.Name).Select(b => new Option(b.BuyerId, b.Name)).ToListAsync());
    }

    static string? Amount(string text, string label, double max, out double value)
    {
        if (!double.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) || value <= 0)
            return $"{label} must be a number greater than 0.";
        if (value > max) return $"{label} can't be more than {max:N0}.";
        value = Math.Round(value, 2);
        return null;
    }

    static string? PastDate(DateOnly date, string label)
    {
        var today = Logic.Today();
        if (date > today) return $"{label} can't be in the future.";
        if (date < today.AddDays(-30)) return $"{label} can't be more than 30 days ago.";
        return null;
    }

    public static async Task<string?> StockInAsync(int? farmerId, int? vegId, int? staffId, DateOnly received,
        string quantity, string? grade, string pricePerKg)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) staffId = Session.User!.StaffId;   // Staff always record their own name

        if (farmerId == null || !await db.Farmers.AnyAsync(f => f.FarmerId == farmerId && f.DeletedAt == null)) return "Please choose a farmer.";
        if (vegId == null || !await db.Vegetables.AnyAsync(v => v.VegetableId == vegId)) return "Please choose a vegetable.";
        if (staffId == null || !await db.StaffMembers.AnyAsync(s => s.StaffId == staffId && s.DeletedAt == null)) return "Please choose who received it.";

        var error = Amount(quantity, "Quantity", 10000, out var kg);
        if (error != null) return error;
        error = Amount(pricePerKg, "Price per kg", 1000, out var price)
            ?? PastDate(received, "Date received")
            ?? (grade is "A" or "B" or "C" ? null : "Quality grade must be one of: A, B, C.");
        if (error != null) return error;

        db.StockIns.Add(new StockIn
        {
            FarmerId = farmerId.Value,
            VegetableId = vegId.Value,
            StaffId = staffId.Value,
            DateReceived = received,
            QuantityKg = kg,
            QualityGrade = grade!,
            PricePerKg = price,
        });
        await db.SaveChangesAsync();
        return null;
    }

    public static async Task<string?> StockOutAsync(int? vegId, int? buyerId, int? staffId, DateOnly sold,
        string quantity, string pricePerKg)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) staffId = Session.User!.StaffId;

        if (vegId == null || !await db.Vegetables.AnyAsync(v => v.VegetableId == vegId)) return "Please choose a vegetable.";
        if (buyerId == null || !await db.Buyers.AnyAsync(b => b.BuyerId == buyerId)) return "Please choose a buyer.";
        if (staffId == null || !await db.StaffMembers.AnyAsync(s => s.StaffId == staffId && s.DeletedAt == null)) return "Please choose who handled it.";

        var error = Amount(quantity, "Quantity", 10000, out var kg);
        if (error != null) return error;
        error = Amount(pricePerKg, "Price per kg", 1000, out var price) ?? PastDate(sold, "Date sold");
        if (error != null) return error;

        var have = (await Logic.StockPerVeg(db)).FirstOrDefault(v => v.Id == vegId)?.Kg ?? 0;
        if (kg > Math.Round(have, 2)) return $"Only {Math.Round(have, 1)} kg in stock.";

        var parts = await Logic.Allocate(db, vegId.Value, kg);
        if (parts == null) return "Not enough stock in the available batches.";

        var sale = new StockOut
        {
            VegetableId = vegId.Value,
            BuyerId = buyerId.Value,
            StaffId = staffId.Value,
            DateSold = sold,
            QuantityKg = kg,
            PricePerKg = price,
        };
        foreach (var part in parts) part.StockOut = sale;
        db.StockOuts.Add(sale);
        db.StockOutBatches.AddRange(parts);
        await db.SaveChangesAsync();
        return null;
    }

    public static async Task<string?> RejectAsync(int? batchId, string quantity, string reason)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) return "Only the Admin can do this.";
        if (batchId == null) return "Please choose a batch.";

        var error = Amount(quantity, "Reject weight", 10000, out var kg);
        if (error != null) return error;
        reason = reason.Trim();
        if (reason.Length == 0) return "Reason is required.";
        if (reason.Length > 200) return "Reason must be at most 200 characters.";

        var batch = (await Logic.Batches(db)).FirstOrDefault(b => b.Id == batchId);
        if (batch == null) return "That batch is no longer on the floor.";
        if (kg > Math.Round(batch.Left, 2)) return $"Only {Math.Round(batch.Left, 1)} kg is left in that batch.";

        db.Rejects.Add(new Reject { StockInId = batch.Id, QuantityKg = kg, Reason = reason, DateRecorded = Logic.Today() });
        await db.SaveChangesAsync();
        return null;
    }
}
