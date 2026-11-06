using SQLite;

namespace HomeHub.Models;

public class HomeItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = "Koti";

    public string StreetAddress { get; set; } = "";

    public string PostalCode { get; set; } = "";

    public string City { get; set; } = "";

    public int? ConstructionYear { get; set; }

    public double? Area { get; set; }

    public string HousingType { get; set; } = "";

    public string HeatingType { get; set; } = "";

    public string Notes { get; set; } = "";
}
