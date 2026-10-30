using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

public partial class AddingDocumentPage : ContentPage
{
    private readonly DatabaseService _db;
    private FileResult? _selectedFile; // sis‰lt‰‰ valitun tiedoston tietoja, voi olla null

    public AddingDocumentPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }


    private async void SelectFile_Clicked(object sender, EventArgs e)
    {
        try
        {
            var fileTypes = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                {
                    DevicePlatform.Android,
                    new[]
                    {
                        "application/pdf",
                        "image/jpeg",
                        "image/png"
                    }
                }
                });

            var options = new PickOptions
            {
                PickerTitle = "Valitse asiakirja",
                FileTypes = fileTypes
            };

            var result = await FilePicker.Default.PickAsync(options);

            // K‰ytt‰j‰ peruutti tiedostonvalinnan
            if (result == null)
                return;

            _selectedFile = result;

            // N‰ytet‰‰n valitun tiedoston nimi lomakkeessa
            SelectedFileLabel.Text = result.FileName;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Virhe",
                $"Tiedoston valinta ep‰onnistui: {ex.Message}",
                "OK");
        }
    }



    private async void Save_Clicked(object sender, EventArgs e)
    {
        // Tarkistetaan asiakirjan nimi
        string title = TitleEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlert(
                "Puuttuva tieto",
                "Anna asiakirjalle nimi.",
                "OK");
            return;
        }

        // Tarkistetaan, ett‰ tiedosto on valittu
        if (_selectedFile == null)
        {
            await DisplayAlert(
                "Puuttuva tiedosto",
                "Valitse asiakirjalle tiedosto.",
                "OK");
            return;
        }

        // Sallitaan vain PDF-, JPG- ja PNG-tiedostot
        string extension = Path.GetExtension(_selectedFile.FileName).ToLowerInvariant();

        if (extension != ".pdf" &&
            extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png")
        {
            await DisplayAlert(
                "Virheellinen tiedosto",
                "Valitse PDF-, JPG- tai PNG-tiedosto.",
                "OK");
            return;
        }

        string? savedFilePath = null;

        try
        {
            // Luodaan asiakirjoille oma kansio
            string documentsFolder = Path.Combine(FileSystem.AppDataDirectory, "Documents");

            Directory.CreateDirectory(documentsFolder);

            // Annetaan tiedostolle yksilˆllinen nimi
            string uniqueFileName =
                $"{Guid.NewGuid()}{extension}";

            savedFilePath = Path.Combine(documentsFolder, uniqueFileName);

            // Kopioidaan valittu tiedosto sovelluksen kansioon
            using (var sourceStream =
                await _selectedFile.OpenReadAsync())
            using (var destinationStream =
                File.Create(savedFilePath))
            {
                await sourceStream.CopyToAsync(destinationStream);
            }

            // Luodaan tietokantaan tallennettava asiakirja
            var document = new DocumentItem
            {
                Title = title,
                Description = DescriptionEditor.Text?.Trim() ?? "",
                FileName = _selectedFile.FileName,
                FilePath = savedFilePath,
                ContentType = extension switch
                {
                    ".pdf" => "application/pdf",
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    _ => ""
                },
                AddedDate = DateTime.Now
            };

            // Tallennetaan tiedot SQLiteen
            await _db.AddDocumentItemAsync(document);

            // Palataan asiakirjalistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            // Poistetaan kopio, jos tietokantatallennus ep‰onnistui
            if (savedFilePath != null &&
                File.Exists(savedFilePath))
            {
                try
                {
                    File.Delete(savedFilePath);
                }
                catch
                {
                    // S‰ilytet‰‰n alkuper‰inen virheilmoitus
                }
            }

            await DisplayAlert(
                "Tallennus ep‰onnistui",
                $"Asiakirjaa ei voitu tallentaa: {ex.Message}",
                "OK");
        }
    }


    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
