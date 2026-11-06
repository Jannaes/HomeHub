using HomeHub.Services;
using HomeHub.Models;

namespace HomeHub;

public partial class AddingDevicePage : ContentPage
{

    private readonly DatabaseService _db;

    // Alustus
    public AddingDevicePage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }


    // TƒMƒ KUTSUTAAN, KUN KƒYTTƒJƒ PAINAA "TALLENNA" -NAPPIA
    private async void Save_Clicked(object sender, EventArgs e)
    {
        // Laitteen nimi on pakollinen
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Anna laitteen nimi.",
                "OK");
            return;
        }

        // Luodaan uusi laite lomakkeen tiedoista
        DeviceItem newDevice = new DeviceItem
        {
            Name = NameEntry.Text.Trim(),
            Brand = BrandEntry.Text?.Trim() ?? "",
            Model = ModelEntry.Text?.Trim() ?? "",
            PurchaseDate = PurchaseDatePicker.Date ?? DateTime.Today,
            WarrantyEndDate = WarrantyEndDatePicker.Date ?? DateTime.Today,
            WarrantyIntervalMonths = GetWarrantyMonths(),
            Notes = NotesEditor.Text?.Trim() ?? ""
        };

        try
        {
            // Tallennetaan laite SQLite-tietokantaan
            await _db.AddDeviceItemAsync(newDevice);

            // Palataan laitelistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Laitteen tallennus ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        // Palataan tallentamatta
        await Shell.Current.GoToAsync("..");
    }

    

    private int GetWarrantyMonths()
    {
        return WarrantyIntervalPicker.SelectedIndex switch
        {
            0 => 6,
            1 => 12,
            2 => 24,
            3 => 36,
            4 => 60,
            5 => 120,
            _ => 0
        };
    }

    private bool _isCalculatingWarranty;

    private void WarrantyIntervalChanged(object sender, EventArgs e)
    {
        int months = GetWarrantyMonths();

        if (months == 0)
            return;

        _isCalculatingWarranty = true;

        try
        {
            // Lasketaan takuun p‰‰ttymisp‰iv‰ ostop‰iv‰n perusteella
            WarrantyEndDatePicker.Date = (PurchaseDatePicker.Date ?? DateTime.Today).AddMonths(months);
        }
        finally
        {
            _isCalculatingWarranty = false;
        }
    }

    private void WarrantyEndDateChanged(object sender, DateChangedEventArgs e)
    {
        if (_isCalculatingWarranty)
            return;

        WarrantyIntervalPicker.SelectedIndex = -1;
    }


    private void PurchaseDateChanged(object sender, DateChangedEventArgs e)
    {
        WarrantyIntervalChanged(sender, EventArgs.Empty);
    }


}