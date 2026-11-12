namespace HomeHub.Models;

public class ReminderItem
{
    // Alkuperäisen huollon, remontin tai laitteen tunniste
    public int ItemId { get; set; }

    // "Maintenance", "Renovation" tai "Device"
    public string ItemType { get; set; } = "";

    // Muistutuksen otsikko
    public string Title { get; set; } = "";

    // Muistutuksen määräpäivä
    public DateTime ReminderDate { get; set; }

    // Näytetään muistutuslistalla
    public string TypeText { get; set; } = "";

    // Onko muistutuksen päivämäärä jo mennyt?
    public bool IsOverdue =>
        ReminderDate.Date < DateTime.Today;

    // Muistutuksen tilateksti
    public string StatusText =>
        IsOverdue ? "Myöhässä" : "Tulossa";
}
