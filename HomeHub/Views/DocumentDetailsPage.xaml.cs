using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

// Navigoinnin yhteydessä Shell asettaa ItemId:n, jotta tiedetään, minkä asiakirjan tietoja näytetään
[QueryProperty(nameof(ItemId), "itemId")]
public partial class DocumentDetailsPage : ContentPage
{
    private readonly DatabaseService _db;
    private DocumentItem? _document;

    // Estää RelatedItemPickerin tyhjentymisen, kun tietoja ladataan
    private bool _isLoadingRelatedSelection;

    // Shell asettaa tämän navigoinnin yhteydessä
    public string ItemId { get; set; } = "";

    public DocumentDetailsPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // Ladataan asiakirjan tiedot sivun avautuessa
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!int.TryParse(ItemId, out int id))
            return;

        _document = await _db.GetDocumentItemAsync(id);

        if (_document == null)
            return;

        TitleEntry.Text = _document.Title;
        DescriptionEditor.Text = _document.Description;
        FileNameLabel.Text = _document.FileName;

        _isLoadingRelatedSelection = true;

        try
        {
            // Asetetaan RelatedTypePickerin valinta asiakirjan tietojen perusteella
            RelatedTypePicker.SelectedIndex = _document.RelatedItemType switch
            {
                "Device" => 1,
                "Renovation" => 2,
                "Maintenance" => 3,
                _ => 0
            };
        }

        finally
        {
            _isLoadingRelatedSelection = false;
        }


        // Odotetaan, että valitun tyypin kohteet latautuvat
        await LoadRelatedItemsAsync();

        // Etsitään aiemmin valittu kohde ID:n perusteella
        if (RelatedItemPicker.ItemsSource is List<RelatedItemOption> items)
        {
            RelatedItemPicker.SelectedItem = items
                .FirstOrDefault(item => item.Id == _document.RelatedItemId);
        }
    }

    // Kohteen tyypin valinnan muutos
    private async void RelatedTypePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isLoadingRelatedSelection)
            return;

        await LoadRelatedItemsAsync();
    }

    // Kohteen valinnan muutos
    private async Task LoadRelatedItemsAsync()
    {
        RelatedItemPicker.SelectedIndex = -1;
        RelatedItemPicker.ItemsSource = null;

        int selectedType = RelatedTypePicker.SelectedIndex;

        if (selectedType <= 0)
        {
            RelatedItemPicker.IsVisible = false;
            return;
        }

        RelatedItemPicker.IsVisible = true;

        try
        {
            List<RelatedItemOption> items;

            if (selectedType == 1) // Laite
            {
                var devices = await _db.GetDeviceItemsAsync();

                items = devices
                    .OrderBy(d => d.Name)
                    .Select(d => new RelatedItemOption
                    {
                        Id = d.Id,
                        Name = d.Name
                    })
                    .ToList();
            }
            else if (selectedType == 2) // Remontti
            {
                var renovations = await _db.GetRenovationItemsAsync();

                items = renovations
                    .OrderBy(r => r.Title)
                    .Select(r => new RelatedItemOption
                    {
                        Id = r.Id,
                        Name = r.Title
                    })
                    .ToList();
            }
            else // Huolto
            {
                var maintenances = await _db.GetMaintenanceItemsAsync();

                items = maintenances
                    .OrderBy(m => m.Title)
                    .Select(m => new RelatedItemOption
                    {
                        Id = m.Id,
                        Name = m.Title
                    })
                    .ToList();
            }

            RelatedItemPicker.ItemsSource = items;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Kohteiden lataaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }


    // Asiakirjan avaaminen
    private async void OpenFile_Clicked(object sender, EventArgs e)
    {
        if (_document == null)
            return;

        if (!File.Exists(_document.FilePath))
        {
            await DisplayAlertAsync(
                "Tiedostoa ei löydy",
                "Asiakirjan tiedostoa ei löytynyt laitteen tallennustilasta.",
                "OK");

            return;
        }

        try
        {
            await Launcher.Default.OpenAsync(
                new OpenFileRequest
                {
                    Title = _document.Title,
                    File = new ReadOnlyFile(_document.FilePath, _document.ContentType)
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Asiakirjan avaaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }


    // Asiakirjan tallentaminen
    private async void Save_Clicked(object sender, EventArgs e)
    {
        if (_document == null)
            return;

        string title = TitleEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync(
                "Puuttuva tieto",
                "Anna asiakirjalle nimi.",
                "OK");
            return;
        }


        string relatedItemType = "";
        int relatedItemId = 0;

        int selectedType = RelatedTypePicker.SelectedIndex;

        if (selectedType > 0)
        {
            if (RelatedItemPicker.SelectedItem is not RelatedItemOption selectedItem)
            {
                await DisplayAlertAsync(
                    "Puuttuva kohde",
                    "Valitse kohde tai valitse 'Ei liitettyä kohdetta'.",
                    "OK");
                return;
            }

            relatedItemType = selectedType switch
            {
                1 => "Device",
                2 => "Renovation",
                3 => "Maintenance",
                _ => ""
            };

            relatedItemId = selectedItem.Id;
        }

        try
        {
            _document.Title = title;
            _document.Description = DescriptionEditor.Text?.Trim() ?? "";

            _document.RelatedItemType = relatedItemType;
            _document.RelatedItemId = relatedItemId;

            await _db.UpdateDocumentItemAsync(_document);

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Muutosten tallentaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }

    // Asiakirjan poistaminen
    private async void Delete_Clicked(object sender, EventArgs e)
    {
        if (_document == null)
            return;

        // Kysytään käyttäjältä varmistus 
        bool confirm = await DisplayAlertAsync(
            "Poista asiakirja",
            $"Haluatko varmasti poistaa asiakirjan '{_document.Title}'?",
            "Poista",
            "Peruuta");

        if (!confirm)
            return;

        try
        {
            // Tallennetaan tiedoston polku ennen asiakirjan poistamista
            string filePath = _document.FilePath;

            // Poistetaan asiakirjan tiedot tietokannasta (tietokantarivi)
            await _db.DeleteDocumentItemAsync(_document);

            // Poistetaan myös sovelluksen tallentama tiedosto
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // Palataan asiakirjalistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Asiakirjan poistaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }

    // Peruuta 
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
