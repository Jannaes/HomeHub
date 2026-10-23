using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

public partial class AddingPage : ContentPage
{
    // Alustus
    private MaintenancePage _maintenancePage;

    public AddingPage(MaintenancePage maintenancePage)
	{
		InitializeComponent();

		_maintenancePage = maintenancePage;
	}

    // Tapahtumakäsittelijät

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "LISÄÄ HUOLTO" -NAPPIA
    private async void AddBtn_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(Kohde.Text))
        {
            await DisplayAlert("Tieto puuttuu", "Lisää kohde", "Ok");
            return;
        }
        else
        {
            int months = GetMaintenanceIntervalMonths();

            MaintenanceItem newItem = new MaintenanceItem
            {
                Title = Kohde.Text,
                LastMaintenance = Edellinen.Date,
                NextMaintenance = Seuraava.Date,
                Notes = Muistiinpano.Text ?? "",
                MaintenanceIntervalMonths = months
            };

            await _maintenancePage.AddItem(newItem);
            await Navigation.PopModalAsync();
        }
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "PERUUTA" -NAPPIA
    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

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

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA HUOLTOVÄLIÄ
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (Edellinen == null)
            return;

        int months = GetMaintenanceIntervalMonths();

        if (months == 0)
            return;

        Seuraava.Date = Edellinen.Date.AddMonths(months);
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA VIIMEISINTÄ HUOLTOPVM:Ä
    private void EdellinenChanged(object sender, DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);
    }
}