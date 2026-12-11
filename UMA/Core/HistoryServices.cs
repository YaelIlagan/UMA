using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

public record StockInRow(int Id, DateOnly Date, string Veg, string Farmer, double Kg, string Grade, double Price)
{
    public double Total => Kg * Price;
}
public record SaleRow(int Id, DateOnly Date, string Veg, string Buyer, string By, double Kg, double Price)
{
    public double Total => Kg * Price;
}
public record HistoryData(List<StockInRow> StockIn, List<SaleRow> Sales);

public static class HistoryService
{
    const string Denied = "Only a logged-in Admin can do this. Please log in again.";

    public static async Task<HistoryData> Load()
    {
        using var db = Db.Open();
        var ins = await db.StockIns.AsNoTracking().Include(s => s.Vegetable).Include(s => s.Farmer)
            .OrderByDescending(s => s.DateReceived).ThenByDescending(s => s.StockInId).Take(2000).ToListAsync();
        var outs = await db.StockOuts.AsNoTracking().Include(o => o.Vegetable).Include(o => o.Buyer).Include(o => o.Staff)
            .OrderByDescending(o => o.DateSold).ThenByDescending(o => o.StockOutId).Take(2000).ToListAsync();
        return new HistoryData(
            ins.Select(s => new StockInRow(s.StockInId, s.DateReceived, s.Vegetable.Name, s.Farmer.Name, s.QuantityKg, s.QualityGrade, s.PricePerKg)).ToList(),
            outs.Select(o => new SaleRow(o.StockOutId, o.DateSold, o.Vegetable.Name, o.Buyer.Name, o.Staff.Name, o.QuantityKg, o.PricePerKg)).ToList());
    }

    public static async Task<string?> DeleteSaleAsync(int id)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db) || !Session.IsAdmin) return Denied;
        var sale = await db.StockOuts.FirstOrDefaultAsync(o => o.StockOutId == id);
        if (sale == null) return "That sale no longer exists.";
        db.StockOutBatches.RemoveRange(await db.StockOutBatches.Where(a => a.StockOutId == id).ToListAsync());
        db.StockOuts.Remove(sale);
        await db.SaveChangesAsync();
        return null;
    }

    public static async Task<string?> DeleteStockInAsync(int id)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db) || !Session.IsAdmin) return Denied;
        var batch = await db.StockIns.FirstOrDefaultAsync(s => s.StockInId == id);
        if (batch == null) return "That stock-in no longer exists.";

        const string Sold = "Part of this batch was already sold, so it can't be deleted. Delete the sale first.";
        if (await db.StockOutBatches.AnyAsync(a => a.StockInId == id)) return Sold;
        var rejects = await db.Rejects.Where(r => r.StockInId == id).ToListAsync();
        var have = (await Logic.StockPerVeg(db)).FirstOrDefault(v => v.Id == batch.VegetableId)?.Kg ?? 0;
        if (have - batch.QuantityKg + rejects.Sum(r => r.QuantityKg) < -0.001) return Sold;

        db.Alerts.RemoveRange(await db.Alerts.Where(a => a.StockInId == id).ToListAsync());
        db.Rejects.RemoveRange(rejects);
        db.StockIns.Remove(batch);
        await db.SaveChangesAsync();
        return null;
    }
}
