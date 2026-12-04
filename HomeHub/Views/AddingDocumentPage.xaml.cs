using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

// T‰m‰ attribuutti mahdollistaa parametrien v‰litt‰misen sivulle, kun navigoidaan Shellin kautta
[QueryProperty(nameof(RelatedType), "relatedType")]
[QueryProperty(nameof(RelatedId), "relatedId")]

public partial class AddingDocumentPage : ContentPage
{

    // Shell asettaa n‰m‰ navigoinnin yhteydess‰, jotta tiedet‰‰n, mihin kohteeseen asiakirja liitet‰‰n (laite, remontti, huolto)
    public string RelatedType { get; set; } = "";
    public string RelatedId { get; set; } = "";

    // Est‰‰ RelatedItemPickerin tyhjentymisen, kun tietoja ladataan
    private bool _isSettingRelatedItem;

    private readonly DatabaseService _db;
    private FileResult? _selectedFile; // sis‰lt‰‰ valitun tiedoston tietoja, voi olla null

    public AddingDocumentPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // Kutsutaan, kun sivu avautuu ja tarkistetaan, onko k‰ytt‰j‰ tullut sivulle tietyn kohteen kautta (remontti, laite, huolto)
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!int.TryParse(RelatedId, out int relatedId))
            return;

        int typeIndex = RelatedType switch
        {
            "Device" => 1,
            "Renovation" => 2,
            "Maintenance" => 3,
            _ => 0
        };


        if (typeIndex == 0)
            return;

        _isSettingRelatedItem = true;

        try
        {
            //valitaan kohteen tyyppi
            RelatedTypePicker.SelectedIndex = typeIndex;

            // Ladataan kyseisen tyypin kohteet
            await LoadRelatedItemsAsync();

            // Valitaan juuri se kohde, josta k‰ytt‰j‰ tuli sivulle
            if (RelatedItemPicker.ItemsSource is List<RelatedItemOption> items)
            {
                var selectedItem = items.FirstOrDefault(item => item.Id == relatedId);

                RelatedItemPicker.SelectedItem = selectedItem;

                if (selectedItem == null)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Kohdetta ei lˆytynyt: {RelatedType}, ID {relatedId}");
                }
            }
        }

        finally
        {
            _isSettingRelatedItem = false;
        }
    }
        
    

    // T‰m‰ metodi kutsutaan, kun k‰ytt‰j‰ valitsee kohteen tyypin (Laite, Remontti, Huolto)
    private async void RelatedTypePicker_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (_isSettingRelatedItem)
            return;

        await LoadRelatedItemsAsync();

    }

    // Ladataan valitun kohteen tyypin mukaiset kohteet (esim. remontit, laitteet, huollot) RelatedItemPickeriin
    private async Task LoadRelatedItemsAsync()
    {

        // Tyhjennet‰‰n kohteen valintalista, jos k‰ytt‰j‰ vaihtaa kohteen tyyppi‰
        RelatedItemPicker.SelectedIndex = -1;
        RelatedItemPicker.ItemsSource = null;

        int selectedType = RelatedTypePicker.SelectedIndex;

        if (selectedType <= 0)
        {
            RelatedItemPicker.IsVisible = false;
            return;
        }

        // N‰ytet‰‰n kohteen valintalista
        RelatedItemPicker.IsVisible = true;

        try
        {
            if (selectedType == 1) // Laite
            {
                var devices = await _db.GetDeviceItemsAsync();

                RelatedItemPicker.ItemsSource = devices
                    .OrderBy(d => d.Name)
                    .Select(d => new RelatedItemOption
                    {
                        Id = d.Id,
                        Name = d.Name
                    }).ToList();
            }
            else if (selectedType == 2) // Remontti
            {
                var renovations = await _db.GetRenovationItemsAsync();

                RelatedItemPicker.ItemsSource = renovations
                    .OrderBy(r => r.Title)
                    .Select(r => new RelatedItemOption
                    {
                        Id = r.Id,
                        Name = r.Title
                    })
                    .ToList();
            }
            else if (selectedType == 3) // Huolto
            {
                var maintenances = await _db.GetMaintenanceItemsAsync();

                RelatedItemPicker.ItemsSource = maintenances
                    .OrderBy(m => m.Title)
                    .Select(m => new RelatedItemOption
                    {
                        Id = m.Id,
                        Name = m.Title
                    })
                    .ToList();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Kohteiden lataus ep‰onnistui: {ex.Message}",
                "OK");
        }
    }


    // T‰m‰ metodi kutsutaan, kun k‰ytt‰j‰ valitsee tiedoston asiakirjalle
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
                            "image/png",
                            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                            "application/msword"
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
                    await DisplayAlertAsync(
                        "Virhe",
                        $"Tiedoston valinta ep‰onnistui: {ex.Message}",
                        "OK");
                }
        }
    

    // T‰m‰ metodi kutsutaan, kun k‰ytt‰j‰ painaa "Tallenna" -nappia
    private async void Save_Clicked(object sender, EventArgs e)
    {
        // Tarkistetaan asiakirjan nimi
        string title = TitleEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync(
                "Puuttuva tieto",
                "Anna asiakirjalle nimi.",
                "OK");
            return;
        }

        // Tarkistetaan, ett‰ tiedosto on valittu
        if (_selectedFile == null)
        {
            await DisplayAlertAsync(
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
            extension != ".png" &&
            extension != ".docx" &&
            extension != ".doc")
        {
            await DisplayAlertAsync(
                "Virheellinen tiedosto",
                "Valitse PDF-, JPG- PNG- tai WORD-tiedosto.",
                "OK");
            return;
        }

        // Tarkistetaan, onko k‰ytt‰j‰ valinnut kohteen, johon asiakirja liitet‰‰n
        string relatedItemType = "";
        int relatedItemId = 0;

        // Haetaan valitun kohteen tyyppi ja ID
        int selectedType = RelatedTypePicker.SelectedIndex;

        // Jos k‰ytt‰j‰ on valinnut kohteen tyypin, tarkistetaan, ett‰ myˆs kohde on valittu
        if (selectedType > 0)
        {
            if (RelatedItemPicker.SelectedItem is not RelatedItemOption selectedItem)
            {
                await DisplayAlertAsync(
                    "Puuttuva kohde",
                    "Valitse kohde tai valitse 'Ei liitetty‰ kohdetta'.",
                    "OK");
                return;
            }
            
            // M‰‰ritet‰‰n valitun kohteen tyyppi
            relatedItemType = selectedType switch
            {
                1 => "Device",
                2 => "Renovation",
                3 => "Maintenance",
                _ => ""
            };

            // M‰‰ritet‰‰n valitun kohteen ID
            relatedItemId = selectedItem.Id;
        }

        // TIEDOSTON TALLENNUS SOVELLUKSEN KANSIOON JA TIETOKANTAAN:

        string? savedFilePath = null;

        try
        {
            // Luodaan asiakirjoille oma kansio
            string documentsFolder = Path.Combine(FileSystem.AppDataDirectory, "Documents");

            Directory.CreateDirectory(documentsFolder);

            // Annetaan tiedostolle yksilˆllinen nimi 
            string uniqueFileName = $"{Guid.NewGuid()}{extension}";

            // M‰‰ritet‰‰n polku, johon tiedosto tallennetaan
            savedFilePath = Path.Combine(documentsFolder, uniqueFileName);

            // Kopioidaan valittu tiedosto sovelluksen kansioon, jotta se s‰ilyy myˆs sovelluksen sulkemisen j‰lkeen
            using (var sourceStream = await _selectedFile.OpenReadAsync())
            using (var destinationStream = File.Create(savedFilePath))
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
                    ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    ".doc" => "application/msword",
                    _ => "application/octet-stream"
                },
                AddedDate = DateTime.Now,

                // Liitet‰‰n valittu kohde, jos sellainen on valittu
                RelatedItemType = relatedItemType,
                RelatedItemId = relatedItemId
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

            await DisplayAlertAsync(
                "Tallennus ep‰onnistui",
                $"Asiakirjaa ei voitu tallentaa: {ex.Message}",
                "OK");
        }
    }

    // T‰m‰ metodi kutsutaan, kun k‰ytt‰j‰ painaa "Peruuta" -nappia
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
