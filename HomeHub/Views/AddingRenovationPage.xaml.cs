using System.Globalization;
using HomeHub.Models;
using HomeHub.Services;
using Microsoft.Maui;
using Microsoft.Maui.Platform;

namespace HomeHub;

public partial class AddingRenovationPage : ContentPage
{
    private readonly DatabaseService _db;

    public AddingRenovationPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void SaveRenovation_Clicked(
        object sender,
        EventArgs e)
    {
        // Tarkistetaan, että remontilla on nimi
        string title = TitleEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync (
                "Puuttuva tieto",
                "Anna remontille nimi.",
                "OK");
            return;
        }


        // Muutetaan kustannus tekstistä numeroksi
        decimal cost = 0;

        string costText = CostEntry.Text?.Trim() ?? "";

        if (!string.IsNullOrEmpty(costText) &&
            !decimal.TryParse(
                costText,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out cost))
        {
            await DisplayAlertAsync(
                "Virheellinen kustannus",
                "Anna kustannus numerona, esimerkiksi 1500,50.",
                "OK");
            return;
        }

        // Luodaan remonttiolio
        var renovation = new RenovationItem
        {
            Title = title,
            Description = DescriptionEditor.Text?.Trim() ?? "",
            CompletionDate = CompletionDatePicker.Date ?? DateTime.Today,
            Cost = cost
        };

        try
        {
            // Tallennetaan SQLite-tietokantaan
            await _db.AddRenovationItemAsync(renovation);

            // Palataan remonttilistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Remontin tallennus epäonnistui: {ex.Message}",
                "OK");
        }

    }
}