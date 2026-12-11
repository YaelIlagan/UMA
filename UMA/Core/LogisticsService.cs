using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace UMA.Core;

// One run (pick-up) in today's dispatch schedule
public record RunRow(int Id, DateTime Scheduled, DateTime? Actual, string Status, string Farmer, string Location,
    string Vehicle, string Driver, string? Vegetable, int? TravelDays, string? Risk,
    string? Destination, decimal? Km, int? Minutes);

// On-time record of one farm area over the last 30 days
public record AreaRow(string Location, int OnTime, int Total)
{
    public int Percent => (int)Math.Round(100.0 * OnTime / Total);
}

// A delayed trip this week. MinutesLate is null when the pick-up has not happened yet.
public record DelayedRow(string Farmer, string Location, int? MinutesLate);

public record LogisticsData(List<RunRow> Today, List<AreaRow> Areas, double Health, List<DelayedRow> Delayed, int RunsThisWeek);

// A farmer in a drop-down list. Location is used to fill in "Pickup location".
public record FarmerOption(int Id, string Name, string Location) : Option(Id, Name)
{
    public override string ToString() => Name;
}

public record PickupLists(List<FarmerOption> Farmers, List<Option> Vegetables, List<Option> Drivers,
    List<string> Vehicles, List<string> Destinations);

public record TripEstimate(int Minutes, int TravelDays);

// What the Edit Pickup form needs to fill in its boxes. Old pick-ups may have no vegetable, destination or distance.
public record PickupEdit(int Id, int FarmerId, int? VegetableId, int DriverId, string Vehicle, string? Destination,
    decimal? Km, DateTime Scheduled, DateTime? Actual);

// The same rules the website's API used for pick-ups. Save methods return an error message, or null when saved.
public static class LogisticsService
{
    const string LoginAgain = "Your account changed. Please log out and log in again.";

    // ---------- Reading ----------

    // Everything the Logistics page shows. Late pick-ups are marked "Delayed" first.
    public static async Task<LogisticsData> Load()
    {
        using var db = Db.Open();
        await Logic.SyncDeliveries(db);

        var now = Logic.Now();
        var today = Logic.Today();
        var weekStart = now.Date.AddDays(-6);
        var monthStart = now.Date.AddDays(-29);
        var tomorrow = now.Date.AddDays(1);

        var all = await db.Deliveries.AsNoTracking()
            .Include(d => d.Farmer).Include(d => d.Staff).Include(d => d.Vegetable)
            .Where(d => d.ScheduledTime >= monthStart && d.ScheduledTime < tomorrow)
            .OrderBy(d => d.ScheduledTime)
            .ToListAsync();

        var todayRuns = all
            .Where(d => DateOnly.FromDateTime(d.ScheduledTime) == today)
            .Select(d => new RunRow(d.DeliveryId, d.ScheduledTime, d.ActualTime, d.Status, d.Farmer.Name, d.Farmer.FarmLocation,
                d.VehicleUsed, d.Staff.Name, d.Vegetable?.Name, d.TravelDays, d.SpoilRisk,
                d.DeliveryDestination, d.EstimatedDistanceKm, d.EstimatedDurationMinutes))
            .ToList();

        // Only finished pick-ups count for the on-time record
        var areas = all
            .Where(d => d.Status is "On time" or "Delayed")
            .GroupBy(d => d.Farmer.FarmLocation)
            .Select(g => new AreaRow(g.Key, g.Count(d => d.Status == "On time"), g.Count()))
            .OrderByDescending(a => (double)a.OnTime / a.Total)
            .ThenBy(a => a.Location)
            .ToList();
        var health = Math.Round(100.0 * areas.Sum(a => a.OnTime) / Math.Max(1, areas.Sum(a => a.Total)), 1);

        var delayed = all
            .Where(d => d.Status == "Delayed" && d.ScheduledTime >= weekStart)
            .OrderByDescending(d => d.ScheduledTime)
            .Select(d => new DelayedRow(d.Farmer.Name, d.Farmer.FarmLocation,
                d.ActualTime == null ? (int?)null : (int)(d.ActualTime.Value - d.ScheduledTime).TotalMinutes))
            .ToList();

        var runsThisWeek = all.Count(d => d.ScheduledTime >= weekStart);

        return new LogisticsData(todayRuns, areas, health, delayed, runsThisWeek);
    }

    // The drop-down lists of the New Pickup form
    public static async Task<PickupLists> Lists()
    {
        using var db = Db.Open();
        return new PickupLists(
            await db.Farmers.AsNoTracking().Where(f => f.DeletedAt == null).OrderBy(f => f.Name)
                .Select(f => new FarmerOption(f.FarmerId, f.Name, f.FarmLocation)).ToListAsync(),
            await db.Vegetables.AsNoTracking().OrderBy(v => v.Name)
                .Select(v => new Option(v.VegetableId, v.Name)).ToListAsync(),
            await Logic.Drivers(db).AsNoTracking().OrderBy(s => s.Name)
                .Select(s => new Option(s.StaffId, s.Name)).ToListAsync(),
            Logic.Vehicles.ToList(),
            Logic.Destinations.SelectMany(d => d.Places).ToList());
    }

    // ---------- Distance and trip time (no internet needed) ----------

    // Each province is one point (roughly its capital). Distance = straight line between two points x RoadFactor,
    // because roads are not straight. Same as the website's built-in table.
    const double RoadFactor = 1.35;
    const double SameProvinceKm = 20;   // pickup and destination in the same province: a typical trip inside the province

    static readonly Dictionary<string, (double Lat, double Lon)> Provinces = new()
    {
        ["ilocos norte"] = (18.1978, 120.5936),
        ["ilocos sur"] = (17.5747, 120.3869),
        ["la union"] = (16.6159, 120.3209),
        ["pangasinan"] = (16.0214, 120.2318),
        ["cagayan"] = (17.6132, 121.7270),
        ["isabela"] = (17.1489, 121.8897),
        ["nueva vizcaya"] = (16.4833, 121.1500),
        ["quirino"] = (16.5167, 121.5167),
        ["abra"] = (17.5958, 120.6178),
        ["apayao"] = (18.0167, 121.1833),
        ["benguet"] = (16.4565, 120.5893),
        ["ifugao"] = (16.7833, 121.1167),
        ["kalinga"] = (17.4189, 121.4443),
        ["mountain province"] = (17.0872, 120.9769),
        ["aurora"] = (15.7586, 121.5617),
        ["bataan"] = (14.6761, 120.5360),
        ["bulacan"] = (14.8527, 120.8160),
        ["nueva ecija"] = (15.4900, 121.0000),
        ["pampanga"] = (15.0286, 120.6898),
        ["tarlac"] = (15.4755, 120.5963),
        ["zambales"] = (15.3276, 119.9783),
        // nearby provinces, in case a farm is located there
        ["metro manila"] = (14.5995, 120.9842),
        ["rizal"] = (14.5864, 121.1760),
        ["laguna"] = (14.2810, 121.4161),
        ["cavite"] = (14.4297, 120.9367),
        ["batangas"] = (13.7565, 121.0583),
    };

    // Places are written like "Bustos, Bulacan", so the province is the part after the last comma
    static (string Key, double Lat, double Lon)? FindProvince(string? place)
    {
        var text = (place ?? "").ToLowerInvariant().Trim();
        var last = text.Split(',').Last().Trim();
        if (Provinces.TryGetValue(last, out var exact)) return (last, exact.Lat, exact.Lon);

        var found = Provinces.Keys.OrderByDescending(k => k.Length).FirstOrDefault(k => text.Contains(k));
        return found == null ? null : (found, Provinces[found].Lat, Provinces[found].Lon);
    }

    // Estimated road distance in km, or null when a place is not in the table (then the user types it)
    public static double? EstimateKm(string? pickup, string? destination)
    {
        if (FindProvince(pickup) is not { } a || FindProvince(destination) is not { } b) return null;
        if (a.Key == b.Key) return SameProvinceKm;

        static double Rad(double degrees) => degrees * Math.PI / 180;
        var h = Math.Pow(Math.Sin(Rad(b.Lat - a.Lat) / 2), 2)
              + Math.Cos(Rad(a.Lat)) * Math.Cos(Rad(b.Lat)) * Math.Pow(Math.Sin(Rad(b.Lon - a.Lon) / 2), 2);
        var straight = 2 * 6371 * Math.Asin(Math.Sqrt(h));
        return Math.Max(1, Math.Round(straight * RoadFactor * 10, MidpointRounding.AwayFromZero) / 10);
    }

    // Trip time and expected travel days for a distance and vehicle
    public static TripEstimate Estimate(double km, string vehicle)
    {
        var minutes = Logic.EstimateMinutes(km, Logic.SpeedFor(vehicle), Logic.DelayAllowanceMinutes);
        return new TripEstimate(minutes, Logic.TravelDays(minutes, Logic.MaxDriveHoursPerDay));
    }

    public static string DurationText(int minutes)
    {
        var hours = minutes / 60;
        var rest = minutes % 60;
        var parts = new List<string>();
        if (hours > 0) parts.Add($"{hours} hour{(hours == 1 ? "" : "s")}");
        if (rest > 0) parts.Add($"{rest} minutes");
        return "Approximately " + string.Join(" and ", parts);
    }

    // One pick-up, for the Edit Pickup form. Null when it no longer exists.
    public static async Task<PickupEdit?> GetPickupAsync(int deliveryId)
    {
        using var db = Db.Open();
        var d = await db.Deliveries.AsNoTracking().FirstOrDefaultAsync(x => x.DeliveryId == deliveryId);
        return d == null ? null : new PickupEdit(d.DeliveryId, d.FarmerId, d.VegetableId, d.StaffId, d.VehicleUsed,
            d.DeliveryDestination, d.EstimatedDistanceKm, d.ScheduledTime, d.ActualTime);
    }

    // ---------- Saving ----------

    static string? Amount(string text, string label, double max, out double value)
    {
        if (!double.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) || value <= 0)
            return $"{label} must be a number greater than 0.";
        if (value > max) return $"{label} can't be more than {max:N0}.";
        value = Math.Round(value, 2);
        return null;
    }

    // Schedules a new pick-up, or changes an existing one when editId is given. Only the Admin may do this.
    // A pick-up that already arrived can't be edited. After an edit the status goes back to "Scheduled".
    public static async Task<string?> SchedulePickupAsync(int? farmerId, int? vegId, int? driverId,
        string? vehicle, string? destination, string distance, DateTime when, int? editId = null)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;
        if (!Session.IsAdmin) return "Only the Admin can do this.";

        var farm = farmerId == null ? null
            : await db.Farmers.FirstOrDefaultAsync(f => f.FarmerId == farmerId && f.DeletedAt == null);
        if (farm == null) return "Please choose a farmer.";
        if (driverId == null || !await Logic.Drivers(db).AnyAsync(s => s.StaffId == driverId))
            return "Please choose a driver. Only active users with the Driver role can be assigned.";
        if (vehicle == null || !Logic.Vehicles.Contains(vehicle))
            return $"Vehicle must be one of: {string.Join(", ", Logic.Vehicles)}.";
        if (vegId == null || !await db.Vegetables.AnyAsync(v => v.VegetableId == vegId))
            return "Please choose the vegetable being picked up.";
        if (string.IsNullOrWhiteSpace(destination)) return "Please choose a delivery destination.";
        if (!Logic.IsValidDestination(destination))
            return "Delivery destination must be a province in Northern or Central Luzon. Please choose one from the list.";
        if (vehicle == "Tricycle Sidecar" && !Logic.SameProvince(farm.FarmLocation, destination))
            return "The Tricycle Sidecar can only be used inside the same province as the farm. Choose a Multicab or Truck for this destination.";

        var error = Amount(distance, "Estimated distance", 1000, out var km);
        if (error != null) return error;

        var now = Logic.Now();
        if (when < now.AddDays(-7) || when > now.AddDays(90))
            return "Scheduled time must be within the last 7 days and the next 90 days.";

        // Trip time and travel days are worked out from the distance, not typed in
        var estimate = Estimate(km, vehicle);

        Delivery trip;
        if (editId == null)
        {
            trip = new Delivery();
            db.Deliveries.Add(trip);
        }
        else
        {
            var existing = await db.Deliveries.FirstOrDefaultAsync(x => x.DeliveryId == editId.Value);
            if (existing == null) return "That pick-up no longer exists.";
            if (existing.ActualTime != null) return "This pick-up is already completed, so it can't be edited.";
            trip = existing;
        }

        trip.FarmerId = farm.FarmerId;
        trip.StaffId = driverId.Value;
        trip.VegetableId = vegId.Value;
        trip.TravelDays = estimate.TravelDays;
        trip.ScheduledTime = when;
        trip.VehicleUsed = vehicle;
        trip.DeliveryDestination = destination;
        trip.EstimatedDistanceKm = (decimal)km;
        trip.EstimatedDurationMinutes = estimate.Minutes;
        trip.Status = "Scheduled";
        await db.SaveChangesAsync();
        return null;
    }

    // Admin and Staff may both mark a pick-up as arrived. "On time" when it arrives within the grace period.
    public static async Task<string?> MarkArrivedAsync(int deliveryId)
    {
        using var db = Db.Open();
        if (!await Session.StillValid(db)) return LoginAgain;

        var d = await db.Deliveries.FindAsync(deliveryId);
        if (d == null) return "That pick-up no longer exists.";
        if (d.ActualTime != null) return "This pick-up is already completed.";

        d.ActualTime = Logic.Now();
        d.Status = d.ActualTime <= d.ScheduledTime.AddMinutes(Logic.GracePeriod) ? "On time" : "Delayed";
        await db.SaveChangesAsync();
        return null;
    }
}