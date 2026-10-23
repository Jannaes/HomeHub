using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub.ViewModels;

public partial class RenovationViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    // Remontit-sivulla näytettävät remontit
    public ObservableCollection<RenovationItem> RenovationItems { get; }
        = new();

    public RenovationViewModel(DatabaseService db)
    {
        _db = db;
    }

    // Haetaan remontit tietokannasta
    public async Task LoadRenovationItemsAsync()
    {
        var items = await _db.GetRenovationItemsAsync();

        RenovationItems.Clear();

        // Uusimmat remontit ensimmäisinä
        foreach (var item in items.OrderByDescending(
                     item => item.CompletionDate.Date))
        {
            RenovationItems.Add(item);
        }
    }
}