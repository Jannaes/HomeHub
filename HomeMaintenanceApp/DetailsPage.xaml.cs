using HomeMaintenanceApp.Models;
using HomeMaintenanceApp.Services;

namespace HomeMaintenanceApp;

public partial class DetailsPage : ContentPage
{

    // Alustus
    private MainPage _mainPage;
    private MaintenanceItem _item;
    private DatabaseService _db;

    // TÄMÄ KUTSUTAAN, KUN SIVU AVAUTUU
    public DetailsPage(MaintenanceItem item)
	{
		InitializeComponent();

        _item = item;
        _db = new DatabaseService();

        TitleEntry.Text = item.Title;
        LastMaintenancePicker.Date = item.LastMaintenance;
        NextMaintenancePicker.Date = item.NextMaintenance;
        NotesEditor.Text = item.Notes;
    }

    // Tapahtumakäsittelijät

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA HUOLTOVÄLIÄ
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (LastMaintenancePicker == null || IntervalPicker.SelectedIndex == -1)
            return;

        int months = 0;

        switch (IntervalPicker.SelectedIndex)
        {
            case 0:
                months = 3;
                break;
            case 1:
                months = 6;
                break;
            case 2:
                months = 12;
                break;
            case 3:
                months = 24;
                break;
            case 4:
                months = 36;
                break;
            case 5:
                months = 48;
                break;
        }

        NextMaintenancePicker.Date = LastMaintenancePicker.Date.AddMonths(months);
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA VIIMEISEN HUOLLON PVM:N
    private void LastMaintenancePickerChanged(object sender, DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "TALLENNA" -NAPPIA
    private async void Save_Clicked(object sender, EventArgs e)
    {
        _item.Title = TitleEntry.Text;
        _item.LastMaintenance = LastMaintenancePicker.Date;
        _item.NextMaintenance = NextMaintenancePicker.Date;
        _item.Notes = NotesEditor.Text;

        await _db.UpdateMaintenanceItemAsync(_item);

        await Navigation.PopModalAsync();
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "PERUUTA" -NAPPIA
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}

