using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

public record VegetableRow(int Id, string Name, string Category, int ShelfLifeDays, bool InUse);
public record BuyerRow(int Id, string Name, string Type, string Contact, bool InUse);
public record CatalogData(List<VegetableRow> Vegetables, List<BuyerRow> Buyers);

public static class CatalogService
{
    const string Denied = "Only a logged-in Admin can do this. Please log in again.";

    static async Task<bool> Allowed(UmaDb db) => await Session.StillValid(db) && Session.IsAdmin;

    public static async Task<CatalogData> Load()
    {
        using var db = Db.Open();
        var used = (await db.StockIns.Select(s => s.VegetableId).ToListAsync())
            .Concat(await db.StockOuts.Select(o => o.VegetableId).ToListAsync()).ToHashSet();
        used.UnionWith(await db.Deliveries.Where(d => d.VegetableId != null).Select(d => d.VegetableId!.Value).ToListAsync());
        var buyersUsed = (await db.StockOuts.Select(o => o.BuyerId).ToListAsync()).ToHashSet();

        var vegetables = await db.Vegetables.AsNoTracking().OrderBy(v => v.Name).ToListAsync();
        var buyers = await db.Buyers.AsNoTracking().OrderBy(b => b.Name).ToListAsync();
        return new CatalogData(
            vegetables.Select(v => new VegetableRow(v.VegetableId, v.Name, v.Category, v.ShelfLifeDays, used.Contains(v.VegetableId))).ToList(),
            buyers.Select(b => new BuyerRow(b.BuyerId, b.Name, b.BuyerType, b.ContactInfo, buyersUsed.Contains(b.BuyerId))).ToList());
    }

    public static async Task<string?> SaveVegetableAsync(int? id, string? chosen, int shelf)
    {
        using var db = Db.Open();
        if (!await Allowed(db)) return Denied;

        var known = Logic.KnownVegetables.FirstOrDefault(v => v.Name == chosen);
        if (known.Name == null) return "Please choose a vegetable from the list.";
        var cat = Logic.VegetableCategories.First(c => c.Name == known.Category);
        if (shelf < cat.Min || shelf > cat.Max)
            return $"{cat.Name} vegetables usually keep {cat.Min} to {cat.Max} days, so shelf life must be in that range.";

        var name = known.Name;
        if (await db.Vegetables.AnyAsync(v => v.Name == name && v.VegetableId != id)) return "A vegetable with that name already exists.";

        var veg = id == null ? new Vegetable() : await db.Vegetables.FirstOrDefaultAsync(v => v.VegetableId == id);
        if (veg == null) return "That vegetable no longer exists.";
        veg.Name = name;
        veg.Category = cat.Name;
        veg.ShelfLifeDays = shelf;
        if (id == null) db.Vegetables.Add(veg);
        await db.SaveChangesAsync();
        return null;
    }

    public static async Task<string?> SaveBuyerAsync(int? id, string name, string? type, string contact)
    {
        using var db = Db.Open();
        if (!await Allowed(db)) return Denied;

        name = name.Trim();
        var error = Rules.PersonName(name, "Name");
        if (error != null) return error;
        if (type == null || !Logic.BuyerTypes.Contains(type)) return "Please choose a buyer type from the list.";
        error = Rules.Phone(contact.Trim(), "Contact number", out var phone);
        if (error != null) return error;
        if (await db.Buyers.AnyAsync(b => b.Name == name && b.BuyerId != id)) return "A buyer with that name already exists.";

        var buyer = id == null ? new Buyer() : await db.Buyers.FirstOrDefaultAsync(b => b.BuyerId == id);
        if (buyer == null) return "That buyer no longer exists.";
        buyer.Name = name;
        buyer.BuyerType = type;
        buyer.ContactInfo = phone;
        if (id == null) db.Buyers.Add(buyer);
        await db.SaveChangesAsync();
        return null;
    }

    public static async Task<string?> DeleteVegetableAsync(int id)
    {
        using var db = Db.Open();
        if (!await Allowed(db)) return Denied;
        var veg = await db.Vegetables.FirstOrDefaultAsync(v => v.VegetableId == id);
        if (veg == null) return "That vegetable no longer exists.";
        if (await db.StockIns.AnyAsync(s => s.VegetableId == id) || await db.StockOuts.AnyAsync(o => o.VegetableId == id)
            || await db.Deliveries.AnyAsync(d => d.VegetableId == id))
            return "This vegetable has stock, sales or pick-up records, so it can't be deleted.";
        db.Vegetables.Remove(veg);
        await db.SaveChangesAsync();
        return null;
    }

    public static async Task<string?> DeleteBuyerAsync(int id)
    {
        using var db = Db.Open();
        if (!await Allowed(db)) return Denied;
        var buyer = await db.Buyers.FirstOrDefaultAsync(b => b.BuyerId == id);
        if (buyer == null) return "That buyer no longer exists.";
        if (await db.StockOuts.AnyAsync(o => o.BuyerId == id)) return "This buyer has sales records, so it can't be deleted.";
        db.Buyers.Remove(buyer);
        await db.SaveChangesAsync();
        return null;
    }
}
