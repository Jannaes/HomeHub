using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

[QueryProperty(nameof(ItemId), "itemId")]
public partial class DocumentDetailsPage : ContentPage
{
    private readonly DatabaseService _db;
    private DocumentItem? _document;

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
    }

    // Asiakirjan avaaminen
    private async void OpenFile_Clicked(object sender, EventArgs e)
    {
        if (_document == null)
            return;

        if (!File.Exists(_document.FilePath))
        {
            await DisplayAlert(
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
            await DisplayAlert(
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
            await DisplayAlert(
                "Puuttuva tieto",
                "Anna asiakirjalle nimi.",
                "OK");
            return;
        }

        try
        {
            _document.Title = title;
            _document.Description = DescriptionEditor.Text?.Trim() ?? "";

            await _db.UpdateDocumentItemAsync(_document);

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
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
        bool confirm = await DisplayAlert(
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
            await DisplayAlert(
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
