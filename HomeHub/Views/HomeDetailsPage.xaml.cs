using System.Globalization;
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

public partial class HomeDetailsPage : ContentPage
{
    private readonly DatabaseService _db;

    private readonly DialogService _dialogService;
    private HomeItem? _home;

    public HomeDetailsPage(DatabaseService db, DialogService dialogService)
    {
        InitializeComponent();
        _db = db;
        _dialogService = dialogService;
    }

    // Ladataan kodin tiedot sivun avautuessa
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            _home = await _db.GetHomeItemAsync();

            if (_home == null)
            {
                // Kotia ei ole vielä tallennettu
                NameEntry.Text = "Koti";
                return;
            }

            NameEntry.Text = _home.Name;
            StreetAddressEntry.Text = _home.StreetAddress;
            PostalCodeEntry.Text = _home.PostalCode;
            CityEntry.Text = _home.City;

            ConstructionYearEntry.Text = _home.ConstructionYear?.ToString() ?? "";

            AreaEntry.Text = _home.Area?.ToString(CultureInfo.CurrentCulture) ?? "";

            HousingTypePicker.SelectedItem =
                string.IsNullOrWhiteSpace(_home.HousingType)
                    ? null
                    : _home.HousingType;

            HeatingTypePicker.SelectedItem =
                string.IsNullOrWhiteSpace(_home.HeatingType)
                    ? null
                    : _home.HeatingType;

            NotesEditor.Text = _home.Notes;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Kodin tietojen lataaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }

    // Tallennetaan kodin tiedot
    private async void Save_Clicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Anna kodille nimi.",
                "OK");
            return;
        }

        // Rakennusvuosi on vapaaehtoinen
        int? constructionYear = null;
        string yearText = ConstructionYearEntry.Text?.Trim() ?? "";

        if (!string.IsNullOrEmpty(yearText))
        {
            if (!int.TryParse(yearText, out int year) ||
                year < 1800 ||
                year > DateTime.Today.Year)
            {
                await DisplayAlertAsync(
                    "Virheellinen rakennusvuosi",
                    "Anna kelvollinen rakennusvuosi.",
                    "OK");
                return;
            }

            constructionYear = year;
        }

        // Pinta-ala on vapaaehtoinen
        double? area = null;
        string areaText = AreaEntry.Text?.Trim() ?? "";

        if (!string.IsNullOrEmpty(areaText))
        {
            if (!double.TryParse(
                    areaText,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out double parsedArea) ||
                parsedArea <= 0)
            {
                await DisplayAlertAsync(
                    "Virheellinen pinta-ala",
                    "Anna pinta-ala numerona, esimerkiksi 125,5.",
                    "OK");
                return;
            }

            area = parsedArea;
        }

        try
        {
            // Jos kotia ei vielä ole, luodaan uusi
            bool isNewHome = _home == null;

            HomeItem home = _home ?? new HomeItem();

            home.Name = name;
            home.StreetAddress = StreetAddressEntry.Text?.Trim() ?? "";
            home.PostalCode = PostalCodeEntry.Text?.Trim() ?? "";
            home.City = CityEntry.Text?.Trim() ?? "";
            home.ConstructionYear = constructionYear;
            home.Area = area;
            home.HousingType =
                HousingTypePicker.SelectedItem?.ToString() ?? "";
            home.HeatingType =
                HeatingTypePicker.SelectedItem?.ToString() ?? "";
            home.Notes = NotesEditor.Text?.Trim() ?? "";

            if (isNewHome)
            {
                await _db.AddHomeItemAsync(home);
            }
            else
            {
                await _db.UpdateHomeItemAsync(home);
            }

            _home = home;

            await DisplayAlertAsync(
                "Tallennettu",
                "Kodin tiedot tallennettiin onnistuneesti.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Kodin tietojen tallentaminen epäonnistui: {ex.Message}",
                "OK");
        }

        // Palataan edelliselle sivulle
        await Shell.Current.GoToAsync("..");

    }

    // Poistetaan kodin tiedot
    private async void Delete_Clicked(object sender, EventArgs e)
    {
        if (_home == null)
        {
            await DisplayAlertAsync(
                "Ei poistettavia tietoja",
                "Kodin tietoja ei ole vielä tallennettu.",
                "OK");
            return;
        }

        bool confirmed =
            await _dialogService.ConfirmDeleteHomeAsync();

        if (!confirmed)
            return;

        try
        {
            // Poistetaan vain kodin perustiedot.
            await _db.DeleteHomeItemAsync(_home);

            _home = null;

            // Palataan edelliselle sivulle.
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Kodin tietojen poistaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }


    // Peruuta muutokset ja palaa edelliselle sivulle
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
