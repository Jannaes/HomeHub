using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub.ViewModels;

public partial class DeviceViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    // Laitteet-sivulla näytettävät laitteet
    public ObservableCollection<DeviceItem> DeviceItems { get; }
        = new();

    // Konstruktorissa otetaan vastaan DatabaseService-olio ja alustetaan kenttä
    public DeviceViewModel(DatabaseService db)
    {
        _db = db;
    }

    // Haetaan laitteet tietokannasta
    public async Task LoadDevicesAsync()
    {
        var devices = await _db.GetDeviceItemsAsync();

        DeviceItems.Clear();

        // Järjestetään laitteet ostopäivän mukaan, uusimmat ensin
        foreach (var device in devices.OrderByDescending(d => d.PurchaseDate))
        {
            DeviceItems.Add(device);
        }
    }
}