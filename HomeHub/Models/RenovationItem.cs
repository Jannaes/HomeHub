using SQLite;

namespace HomeHub.Models;

public class RenovationItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CompletionDate { get; set; } = DateTime.Today;

    public decimal Cost { get; set; }

    // Näytetäänkö muistutus vai ei
    public bool ShowReminder { get; set; } = false;

    // Päivämäärä, jota ennen muistutus näytetään
    public DateTime? ReminderDate { get; set; }
}
