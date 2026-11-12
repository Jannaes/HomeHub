using System.Globalization;
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

[QueryProperty(nameof(ItemId), "itemId")]
public partial class RenovationDetailsPage : ContentPage
{
    private readonly DatabaseService _db;
    private RenovationItem? _item; 

    // Shell asettaa tämän navigoinnin yhteydessä
    public string ItemId { get; set; } = "";

    public RenovationDetailsPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // Ladataan valitun remontin tiedot sivun avautuessa
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!int.TryParse(ItemId, out int id))
        {
            await DisplayAlertAsync(
                "Virhe",
                "Remontin tunniste puuttuu.",
                "OK");

            await Shell.Current.GoToAsync("..");
            return;
        }

        try
        {
            _item = await _db.GetRenovationItemAsync(id);

            if (_item == null)
            {
                await DisplayAlertAsync(
                    "Virhe",
                    "Remonttia ei löytynyt.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            // Näytetään remontin tiedot
            TitleEntry.Text = _item.Title;
            DescriptionEditor.Text = _item.Description;
            CompletionDatePicker.Date = _item.CompletionDate;

            CostEntry.Text = _item.Cost.ToString("F2", CultureInfo.CurrentCulture);
            ShowReminderCheckBox.IsChecked = _item.ShowReminder;
            ReminderDatePicker.Date = _item.ReminderDate ?? DateTime.Today;

            // Ladataan remonttiin liittyvät asiakirjat, jos niitä on
            var documents = await _db.GetDocumentsForItemAsync(
                "Renovation",
                _item.Id);

            DocumentsCollectionView.ItemsSource = documents
                .OrderByDescending(d => d.AddedDate)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Remontin lataaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }

    // Valitaan/avataan asiakirja
    private async void Document_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is DocumentItem document)
        {
            await Shell.Current.GoToAsync(
                $"{nameof(DocumentDetailsPage)}?itemId={document.Id}");
        }
    }

    // Asiakirjan lisäys-toiminto
    private async void AddDocument_Clicked(object sender, EventArgs e)

    {
        if (_item == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(AddingDocumentPage)}?relatedType=Renovation&relatedId={_item.Id}");
    }



    // Tallennetaan remontin muutokset
    private async void Save_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        string title = TitleEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Anna remontille nimi.",
                "OK");
            return;
        }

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

        _item.Title = title;
        _item.Description = DescriptionEditor.Text?.Trim() ?? "";
        _item.CompletionDate = CompletionDatePicker.Date ?? DateTime.Today;
        _item.Cost = cost;
        _item.ShowReminder = ShowReminderCheckBox.IsChecked;
        _item.ReminderDate = _item.ShowReminder
              ? ReminderDatePicker.Date
              : null;

        try
        {
            await _db.UpdateRenovationItemAsync(_item);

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

    // Palataan tallentamatta muutoksia
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }


    // Poistetaan remontti
    private async void Delete_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        bool confirm = await DisplayAlertAsync(
            "Poista remontti",
            $"Haluatko varmasti poistaa remontin '{_item.Title}'?",
            "Poista",
            "Peruuta");

        if (!confirm)
            return;

        try
        {
            // Poistetaan remonttiin liitettyjen asiakirjojen yhteys
            await _db.UnlinkDocumentsFromItemAsync("Renovation", _item.Id);

            // Poistetaan remontti tietokannasta
            await _db.DeleteRenovationItemAsync(_item);

            // Palataan remonttilistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Remontin poistaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }
}
