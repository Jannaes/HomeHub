using CommunityToolkit.Mvvm.ComponentModel;
using HomeHub.Services;

namespace HomeHub.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    // CommunityToolkit luo näistä julkiset ominaisuudet
    // TotalMaintenanceCount, OverdueCount ja UpcomingCount.

    [ObservableProperty]
    private int totalMaintenanceCount;

    [ObservableProperty]
    private int overdueCount;

    [ObservableProperty]
    private int upcomingCount;

    public HomeViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task LoadStatisticsAsync()
    {
        // Haetaan kaikki huoltokohteet tietokannasta
        var items = await _db.GetMaintenanceItemsAsync();

        DateTime today = DateTime.Today;
        DateTime limit = today.AddDays(30);

        // Kaikkien huoltokohteiden määrä
        TotalMaintenanceCount = items.Count;

        // Huoltopäivä on jo mennyt
        OverdueCount = items.Count(item =>
            item.NextMaintenance.Date < today);

        // Huolto on tänään tai seuraavan 30 päivän aikana
        UpcomingCount = items.Count(item =>
            item.NextMaintenance.Date >= today &&
            item.NextMaintenance.Date <= limit);
    }
}
