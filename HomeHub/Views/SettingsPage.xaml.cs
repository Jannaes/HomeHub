using HomeHub.Services;
using HomeHub.ViewModels;

namespace HomeHub.Views;

public partial class SettingsPage : ContentPage
{
    private readonly BackupService _backupService;

    public SettingsPage(SettingsViewModel viewModel, BackupService backupService)
    {
        InitializeComponent();

        BindingContext = viewModel;
        _backupService = backupService;

        AppVersionLabel.Text = $"Versio {AppInfo.Current.VersionString}";
        
    }

    // Avataan Androidin HomeHub-ilmoitusasetukset
    private async void OpenNotificationSettings_Clicked(object sender, EventArgs e)
    {


#if ANDROID
        // Avataan Androidin sovelluksen ilmoitusasetukset
        var context = Android.App.Application.Context;

        // Luodaan intent, joka avaa sovelluksen asetukset
        var intent = new Android.Content.Intent(Android.Provider.Settings.ActionApplicationDetailsSettings);

        // Asetetaan intentin data, joka sisältää sovelluksen paketin nimen
        intent.SetData(Android.Net.Uri.Parse($"package:{context.PackageName}"));

        // Asetetaan intentin liput, jotta asetukset avautuvat uudessa tehtävässä
        intent.AddFlags(Android.Content.ActivityFlags.NewTask);

        // Käynnistetään intent
        context.StartActivity(intent);
#else
        await DisplayAlertAsync(
            "Ilmoitusasetukset",
            "Tämä toiminto on käytettävissä Androidissa.",
            "OK");
#endif
    }

    // Luodaan varmuuskopio tietokannasta ja asiakirjoista (Luo varmuuskpoio-nappi)
    private async void CreateBackup_Clicked(object sender, EventArgs e)
    {
        // Estetään useiden varmuuskopiointipainallusten käsittely
        if (sender is Button button)
            button.IsEnabled = false;

        try
        {
            // Luodaan varmuuskopio, joka sisältää tietokannan ja asiakirjat ZIP-tiedostona
            string backupPath = await _backupService.CreateBackupAsync();

            // Avataan jakamisvalikko, jotta käyttäjä voi tallentaa varmuuskopion haluamaansa paikkaan
            await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Tallenna HomeHub-varmuuskopio",
                    File = new ShareFile(backupPath, "application/zip")
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Varmuuskopiointi epäonnistui",
                $"Varmuuskopiota ei voitu luoda: {ex.Message}",
                "OK");
        }
        finally
        {
            // Palautetaan varmuuskopiointipainike käyttöön
            if (sender is Button buttonToEnable)
                buttonToEnable.IsEnabled = true;
        }
    }


    // Tarkistetaan varmuuskopion eheys (Tarkista varmuuskopio-nappi)
    private async void ValidateBackup_Clicked(object sender, EventArgs e)
    {
        // Estetään useiden tarkistuspainallusten käsittely
        if (sender is Button button)
            button.IsEnabled = false;

        try
        {
            // Avataan Androidin tiedostonvalitsin
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Valitse HomeHub-varmuuskopio",
                    FileTypes = new FilePickerFileType(
                        new Dictionary<DevicePlatform, IEnumerable<string>>
                        {
                        {
                            DevicePlatform.Android,
                            new[]
                            {
                                "application/zip",
                                "application/x-zip-compressed"
                            }
                        }
                        })
                });

            // Käyttäjä peruutti valinnan
            if (result == null)
                return;

            // Kopioidaan valittu tiedosto sovelluksen välimuistiin tarkistamista varten
            string tempPath = Path.Combine(FileSystem.CacheDirectory, "HomeHubCheck_" 
                            + Guid.NewGuid().ToString("N") + ".zip");

            try
            {
                // Kopioidaan valittu tiedosto väliaikaiseen tiedostoon
                await using (var source = await result.OpenReadAsync())

                // Luodaan väliaikainen tiedosto tarkistusta varten
                await using (var destination = File.Create(tempPath))
                {
                    await source.CopyToAsync(destination);
                }

                // Tarkistetaan ja puretaan varmuuskopio
                string? extractFolder = null;

                try
                {
                    extractFolder = await _backupService.PrepareRestoreAsync(tempPath);


                    // Varmistetaan, että tietokanta on purettu
                    string databasePath = Path.Combine(extractFolder, "app.dbKoti");

                    // Tarkistetaan, että purettu tietokanta on olemassa
                    if (!File.Exists(databasePath))
                    {
                        throw new InvalidDataException(
                            "Purettua tietokantaa ei löytynyt.");
                    }

                    await DisplayAlertAsync(
                        "Palautuksen valmistelu onnistui",
                        "Varmuuskopio purettiin ja asiakirjojen " +
                        "tiedostopolut päivitettiin onnistuneesti. " +
                        "Nykyisiä tietoja ei muutettu.",
                        "OK");
                }
                finally
                {
                    // Poistetaan testissä puretut tiedostot
                    if (extractFolder != null &&
                        Directory.Exists(extractFolder))
                    {
                        Directory.Delete(
                            extractFolder,
                            recursive: true);
                    }
                }
            }
            finally
            {
                // Poistetaan väliaikainen tiedosto tarkistuksen jälkeen
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Tarkistus epäonnistui",
                $"Varmuuskopiota ei voitu tarkistaa: {ex.Message}",
                "OK");
        }
        finally
        {
            // Palautetaan tarkistuspainike käyttöön
            if (sender is Button buttonToEnable)
                buttonToEnable.IsEnabled = true;
        }
    }


    // Palauta varmuuskopio -painike
    private async void RestoreBackup_Clicked(object sender, EventArgs e)
    {
        // Estetään painikkeen toistuvat painallukset
        if (sender is Button button)
            button.IsEnabled = false;

        try
        {
            // Avataan Androidin tiedostonvalitsin.
            var result = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Valitse palautettava HomeHub-varmuuskopio",
                    FileTypes = new FilePickerFileType(
                        new Dictionary<DevicePlatform, IEnumerable<string>>
                        {
                            {
                                DevicePlatform.Android,
                                new[]
                                {
                                    "application/zip",
                                    "application/x-zip-compressed"
                                }
                            }
                        })
                });

            // Käyttäjä peruutti tiedoston valinnan.
            if (result == null)
                return;

            // Kopioidaan valittu ZIP väliaikaiseen tiedostoon
            string tempPath = Path.Combine(FileSystem.CacheDirectory, "HomeHubRestoreCheck_" +
                            Guid.NewGuid().ToString("N") + ".zip");

            string? extractFolder = null;

            try
            {
                // Luetaan valittu tiedosto esim. Google Drivestä
                await using (var source = await result.OpenReadAsync())
                await using (var destination = File.Create(tempPath))
                {
                    // Kopioidaan valittu tiedosto väliaikaiseen tiedostoon
                    await source.CopyToAsync(destination);
                }

                // Tarkistetaan ja valmistellaan varmuuskopio
                extractFolder = await _backupService.PrepareRestoreAsync(tempPath);

                // Kysytään käyttäjältä vahvistus
                bool confirmed = await DisplayAlertAsync(
                    "Korvataanko nykyiset tiedot?",
                    "Varmuuskopio on tarkistettu onnistuneesti.\n\n" +
                    "Palauttaminen korvaa nykyisen tietokannan " +
                    "ja tallennetut asiakirjat varmuuskopion tiedoilla.\n\n" +
                    "Haluatko jatkaa?",
                    "Jatka",
                    "Peruuta");


                if (confirmed)
                {
                    // Tallennetaan nykyiset tiedot turvaan
                    string safetyBackupPath =
                        await _backupService.CreatePreRestoreBackupAsync();

                    // Valmistellaan uudet tiedot pysyvään kansioon, jotta ne voidaan palauttaa seuraavassa käynnistyksessä
                    string pendingFolder = await _backupService.PrepareRestoreAsync(tempPath, pendingRestore: true, 
                                           safetyBackupPath: safetyBackupPath);


                    await DisplayAlertAsync(
                        "Palautus valmisteltu",
                        "Nykyisistä tiedoista on luotu turvakopio.\n\n" +
                        "Sulje HomeHub kokonaan ja käynnistä se uudelleen " +
                        "varmuuskopion palauttamiseksi.",
                        "OK");
                }

            }
            finally
            {
                // Poistetaan valmistelussa puretut tiedostot
                if (extractFolder != null &&
                    Directory.Exists(extractFolder))
                {
                    Directory.Delete(
                        extractFolder,
                        recursive: true);
                }

                // Poistetaan väliaikainen ZIP
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }

        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Tiedoston valinta epäonnistui",
                ex.Message,
                "OK");
        }
        finally
        {
            // Otetaan painike takaisin käyttöön
            if (sender is Button buttonToEnable)
                buttonToEnable.IsEnabled = true;
        }
    }
}
