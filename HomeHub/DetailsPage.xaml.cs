using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

public partial class DetailsPage : ContentPage
{

    // Alustus
    private MaintenancePage _maintenancePage;
    private MaintenanceItem _item;
    private DatabaseService _db;

    // Est‰‰ p‰iv‰m‰‰r‰n muuttumisen sivun alustuksen aikana
    private bool _isInitializing = true;


    // TƒMƒ KUTSUTAAN, KUN SIVU AVAUTUU
    public DetailsPage(MaintenanceItem item)
    {
        InitializeComponent();

        _item = item;
        _db = new DatabaseService();

        TitleEntry.Text = item.Title;
        LastMaintenancePicker.Date = item.LastMaintenance;
        NextMaintenancePicker.Date = item.NextMaintenance;
        NotesEditor.Text = item.Notes;

        // N‰ytet‰‰n tallennettu huoltov‰li.
        // Jos huoltov‰li on 0, mit‰‰n ei valita.
        IntervalPicker.SelectedIndex =
            GetIntervalSelectedIndex(item.MaintenanceIntervalMonths);

        _isInitializing = false;

    }

    // Muuntaa Pickerin valinnan kuukausiksi
    private int GetMaintenanceIntervalMonths()
    {
        return IntervalPicker.SelectedIndex switch
        {
            0 => 3,
            1 => 6,
            2 => 12,
            3 => 24,
            4 => 36,
            5 => 48,
            _ => 0
        };
    }

    // Muuntaa tallennetun huoltov‰lin Pickerin indeksiksi
    private int GetIntervalSelectedIndex(int months)
    {
        return months switch
        {
            3 => 0,
            6 => 1,
            12 => 2,
            24 => 3,
            36 => 4,
            48 => 5,
            _ => -1
        };
    }


    // Kun k‰ytt‰j‰ muuttaa huoltov‰li‰
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (_isInitializing || LastMaintenancePicker == null)
            return;

        int months = GetMaintenanceIntervalMonths();

        if (months == 0)
            return;

        NextMaintenancePicker.Date =
            LastMaintenancePicker.Date.AddMonths(months);
    }

    // Kun k‰ytt‰j‰ muuttaa edellisen huollon p‰iv‰m‰‰r‰‰
    private void LastMaintenancePickerChanged(
        object sender,
        DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);
    }


    // Tallennuspainike
    private async void Save_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert(
                "Tieto puuttuu",
                "Anna huoltokohteen nimi.",
                "OK");

            return;
        }

        _item.Title = TitleEntry.Text.Trim();
        _item.LastMaintenance = LastMaintenancePicker.Date;
        _item.NextMaintenance = NextMaintenancePicker.Date;
        _item.Notes = NotesEditor.Text ?? "";

        // Tallennetaan huoltov‰li (0, jos mit‰‰n ei valittu)
        _item.MaintenanceIntervalMonths =
            GetMaintenanceIntervalMonths();

        await _db.UpdateMaintenanceItemAsync(_item);

        await Navigation.PopModalAsync();
    }

    // Peruuta-painike
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}

