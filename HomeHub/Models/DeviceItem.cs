using SQLite;

namespace HomeHub.Models;

public class DeviceItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Brand { get; set; } = "";

    public string Model { get; set; } = "";

    public DateTime PurchaseDate { get; set; } = DateTime.Today;

    public DateTime WarrantyEndDate { get; set; } = DateTime.Today;

    public int WarrantyIntervalMonths { get; set; }

    public string Notes { get; set; } = "";

    // Näytetäänkö muistutus vai ei
    public bool ShowReminder { get; set; } = false;
}

