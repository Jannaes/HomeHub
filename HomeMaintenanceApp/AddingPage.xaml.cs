using HomeMaintenanceApp.Models;
using HomeMaintenanceApp.Services;

namespace HomeMaintenanceApp;

public partial class AddingPage : ContentPage
{
    // Alustus
    private MainPage _mainPage;

    public AddingPage(MainPage mainPage)
	{
		InitializeComponent();

		_mainPage = mainPage;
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
            MaintenanceItem newItem = new MaintenanceItem
            {
                Title = Kohde.Text,
                LastMaintenance = Edellinen.Date,
                NextMaintenance = Seuraava.Date,
                Notes = Muistiinpano.Text ?? ""
            };

            await _mainPage.AddItem(newItem);
            await Navigation.PopModalAsync();
        }
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "PERUUTA" -NAPPIA
    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA HUOLTOVÄLIÄ
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (Edellinen == null || IntervalPicker.SelectedIndex == -1)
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

        Seuraava.Date = Edellinen.Date.AddMonths(months);
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA VIIMEISINTÄ HUOLTOPVM:Ä
    private void EdellinenChanged(object sender, DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);
    }
}