using Microsoft.Extensions.DependencyInjection;
using System.IO.Compression;
using HomeHub.Services;
using HomeHub.Platforms.Android;

namespace HomeHub
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;

        public App(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        // Luodaan ikkuna, joka sisältää AppShellin
        protected override Window CreateWindow(IActivationState? activationState)
        {
            try
            {
                // Tarkistetaan, onko palautus odottamassa
                FinishPendingRestore();

                // Siivotaan vanhat turvakopiot vasta, kun mahdollinen palautus on valmistunut
                CleanupSafetyBackups();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"HomeHub: Palautus epäonnistui: {ex}");

                // Tietokantaa ei avata, jos palautus jäi epävarmaan tilaan.
                // Luodaan sivu avaamatta AppShelliä tai tietokantaa.
                var errorPage = new ContentPage();

                // Näytetään virheilmoitus sivun latauduttua
                errorPage.Loaded += async (sender, args) =>
                {
                    await errorPage.DisplayAlertAsync(
                        "Palautus epäonnistui",
                        "Varmuuskopion palauttaminen epäonnistui. " +
                        "Sulje sovellus ja yritä uudelleen.",
                        "OK");
                };

                return new Window(errorPage);
            }

            // Luodaan AppShell vasta resurssien lataamisen jälkeen
            var appShell = _services.GetRequiredService<AppShell>();
            return new Window(appShell);
        }

        // Tarkistaa, onko palautus odottamassa, ja suorittaa sen, jos mahdollista
        private static void FinishPendingRestore()
        {
            // Sovelluksen AppData-hakemisto
            string appData = FileSystem.AppDataDirectory;

            // Hakemisto, johon palautus on valmisteltu
            string pendingFolder = Path.Combine(appData, "PendingRestore");
            // Tiedosto, joka merkitsee onnistuneen palautuksen
            string completedFile = Path.Combine(appData, "restore-completed.txt");

            // Poistetaan mahdollisesti kesken jäänyt palautuksen valmistelu
            string tempPendingFolder = Path.Combine(appData, "PendingRestore.tmp");

            if (Directory.Exists(tempPendingFolder))
                Directory.Delete(tempPendingFolder, recursive: true);

            // Aiempi palautus onnistui, mutta siivous saattoi keskeytyä
            if (File.Exists(completedFile))
            {
                // Poistetaan väliaikaiset tiedostot
                if (Directory.Exists(pendingFolder))
                    Directory.Delete(pendingFolder, recursive: true);

                // Ajastetaan käyttöön otetun tietokannan muistutukset
                RescheduleRestoredReminders();
                // Poistetaan merkintä onnistuneesta palautuksesta
                File.Delete(completedFile);
                return;
            }

            // Ei odottavaa palautusta
            if (!Directory.Exists(pendingFolder))
                return;

            // Tiedosto, joka merkitsee palautuksen aloittamista
            string startedFile = Path.Combine(pendingFolder, "restore-started.txt");

            // Tiedosto, joka sisältää palautuksen turvakopion nimen
            string safetyInfoFile = Path.Combine(pendingFolder, "safety-backup.txt");

            // Tarkistetaan, että turvakopion tiedot ovat olemassa
            if (!File.Exists(safetyInfoFile))
            {
                throw new InvalidDataException(
                    "Palautuksen turvakopion tiedot puuttuvat.");
            }

            // Luetaan turvakopion nimi
            string safetyBackupName = File.ReadAllText(safetyInfoFile).Trim();

            // Turvakopion nimen pitää olla pelkkä tiedostonimi
            if (string.IsNullOrWhiteSpace(safetyBackupName) ||
                Path.GetFileName(safetyBackupName) != safetyBackupName)
            {
                throw new InvalidDataException(
                    "Palautuksen turvakopion nimi on virheellinen.");
            }

            // Turvakopion polku
            string safetyBackupPath = Path.Combine(appData, "RestoreSafety", safetyBackupName);

            if (!File.Exists(safetyBackupPath))
            {
                throw new FileNotFoundException(
                    "Palautuksen turvakopiota ei löydy.");
            }

            // Tarkistetaan, onko palautus jo aloitettu
            if (File.Exists(startedFile))
            {
                // Edellinen yritys saattoi keskeytyä. Palautetaan vanhat tiedot turvallisesti uudelleen.
                RestoreOldData(safetyBackupPath, appData);

                // Merkitään vanhojen tietojen palauttaminen valmistuneeksi.
                File.WriteAllText(completedFile, "");

                // Poistetaan väliaikaiset tiedostot
                Directory.Delete(pendingFolder, recursive: true);

                // Ajastetaan käyttöön otetun tietokannan muistutukset
                RescheduleRestoredReminders();
                // Poistetaan valmistumismerkintä vasta siivouksen jälkeen.
                File.Delete(completedFile);

                return;
            }

            // Palautetaan turvakopiosta vanhat tiedot ennen uuden palautuksen aloittamista
            string newDatabase = Path.Combine(pendingFolder, "app.dbKoti");

            // Tarkistetaan, että palautettava tietokanta on olemassa
            if (!File.Exists(newDatabase))
            {
                throw new FileNotFoundException(
                    "Palautettavaa tietokantaa ei löydy.");
            }

            // Peruutetaan vanhan tietokannan muistutukset ennen tiedostojen vaihtamista
#if ANDROID
            var oldDb = new DatabaseService();

            try
            {
                Task.Run(async () =>
                {
                    await ReminderScheduler.CancelAllAsync(oldDb);
                }).GetAwaiter().GetResult();
            }
            finally
            {
                Task.Run(async () =>
                {
                    await oldDb.CloseDatabaseAsync();
                }).GetAwaiter().GetResult();
            }
#endif

            // Merkitään palautus aloitetuksi ennen ensimmäistä muutosta
            File.WriteAllText(startedFile, "");

            try
            {
                // Vaihdetaan tietokanta ja asiakirjat
                string databasePath = Path.Combine(appData, "app.dbKoti");
                string documentsPath = Path.Combine(appData, "Documents");

                // Poistetaan vanhat SQLite-lisätiedostot
                DeleteSqliteSidecars(databasePath);

                // Vaihdetaan tietokanta
                File.Copy(newDatabase, databasePath, overwrite: true);


                // Vaihdetaan asiakirjat
                if (Directory.Exists(documentsPath))
                    Directory.Delete(documentsPath, recursive: true);

                // Palautetaan asiakirjat, jos ne ovat olemassa
                string newDocuments = Path.Combine(pendingFolder, "Documents");

                // HomeHub tallentaa asiakirjat suoraan Documents-kansioon
                if (Directory.Exists(newDocuments))
                    CopyDocuments(newDocuments, documentsPath);
                else
                    // Luodaan tyhjä Documents-kansio, jos palautettavia asiakirjoja ei ole
                    Directory.CreateDirectory(documentsPath);

                // Merkitään onnistuminen ennen väliaikaisten tiedostojen poistoa
                File.WriteAllText(completedFile, "");

                // Poistetaan väliaikaiset tiedostot
                Directory.Delete(pendingFolder, recursive: true);

                // Ajastetaan käyttöön otetun tietokannan muistutukset
                RescheduleRestoredReminders();
                File.Delete(completedFile);
            }
            catch
            {
                // Jätetään PendingRestore ja aloitusmerkintä paikalleen. Seuraava käynnistys palauttaa vanhat tiedot.
                throw;
            }
        }

        // Ajastaa uudelleen kaikki palautetut muistutukset
        private static void RescheduleRestoredReminders()
        {
#if ANDROID
            Task.Run(async () =>
            {
                // Luodaan tietokantapalvelu ja palautetaan kaikki muistutukset
                var db = new DatabaseService();

                try
                {
                    // Palautetaan kaikki muistutukset tietokannasta ja asetetaan ne uudelleen
                    await ReminderScheduler.RescheduleAllAsync(db);
                }
                finally
                {
                    // Suljetaan tietokanta, kun muistutusten ajastus on valmis
                    await db.CloseDatabaseAsync();
                }
            }).GetAwaiter().GetResult();
#endif
        }

        // Palauttaa vanhat tiedot turvakopiosta, jos palautus epäonnistui
        private static void RestoreOldData(string safetyBackupPath, string appData)
        {
            // Polut tietokantaan ja asiakirjoihin
            string databasePath = Path.Combine(appData, "app.dbKoti");
            string documentsPath = Path.Combine(appData, "Documents");

            // Avataan turvakopio ZIP-tiedostona
            using var archive = ZipFile.OpenRead(safetyBackupPath);

            // Etsitään tietokannan tiedosto 
            var databaseEntry = archive.GetEntry("app.dbKoti");

            if (databaseEntry == null)
            {
                throw new InvalidDataException(
                    "Turvakopion tietokanta puuttuu.");
            }

            // Poistetaan vanhat SQLite-lisätiedostot, jos ne ovat olemassa
            DeleteSqliteSidecars(databasePath);

            // Palautetaan vanha tietokanta
            databaseEntry.ExtractToFile(databasePath, overwrite: true);

            // Palautetaan vanhat asiakirjat
            if (Directory.Exists(documentsPath))
                Directory.Delete(documentsPath, recursive: true);

            Directory.CreateDirectory(documentsPath);

            foreach (var entry in archive.Entries)
            {
                string entryName = entry.FullName.Replace('\\', '/');

                if (!entryName.StartsWith(
                    "Documents/", StringComparison.Ordinal))
                    continue;

                string relativeName = entryName["Documents/".Length..];

                // HomeHub tallentaa asiakirjat suoraan Documents-kansioon
                if (string.IsNullOrEmpty(relativeName) ||
                    relativeName.Contains('/') ||
                    relativeName == "." ||
                    relativeName == "..")
                    continue;

                // Palautetaan asiakirja
                string destinationPath = Path.Combine(documentsPath, relativeName);

                // Varmistetaan, että kohdekansio on olemassa
                entry.ExtractToFile(destinationPath, overwrite: true);
            }
        }

        // Poistaa SQLite-tietokannan lisätiedostot, jos ne ovat olemassa
        private static void DeleteSqliteSidecars(string databasePath)
        {
            // SQLite-lisätiedostot: -wal, -shm, -journal
            foreach (string suffix in new[] { "-wal", "-shm", "-journal" })
            {
                // Poistetaan lisätiedosto, jos se on olemassa
                string path = databasePath + suffix;

                if (File.Exists(path))
                    File.Delete(path);
            }
        }

        // Säilytetään vain uusin palautuksen turvakopio
        private static void CleanupSafetyBackups()
        {
            try
            {
                string safetyFolder = Path.Combine(FileSystem.AppDataDirectory, "RestoreSafety");

                if (!Directory.Exists(safetyFolder))
                    return;

                var oldBackups = new DirectoryInfo(safetyFolder)
                    .GetFiles("HomeHub-ennen-palautusta-*.zip")
                    .OrderByDescending(file => file.LastWriteTimeUtc)
                    .Skip(1);

                foreach (var backup in oldBackups)
                {
                    backup.Delete();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Turvakopioiden siivous epäonnistui: {ex}");
            }
        }

        // Kopioi asiakirjat lähdekansiosta kohdekansioon
        private static void CopyDocuments(string sourceFolder, string destinationFolder)
        {
            Directory.CreateDirectory(destinationFolder);

            foreach (string sourceFile in Directory.GetFiles(sourceFolder))
            {
                string destinationFile = Path.Combine(destinationFolder, Path.GetFileName(sourceFile));

                File.Copy(sourceFile, destinationFile, overwrite: true);
            }
        }
    }
}







//using Microsoft.Extensions.DependencyInjection;
//using System.IO.Compression;

//namespace HomeHub
//{
//    public partial class App : Application
//    {
//        private readonly IServiceProvider _services;

//        public App(IServiceProvider services)
//        {
//            // Ladataan ensin App.xaml:n värit ja tyylit
//            InitializeComponent();

//            // Tallennetaan palveluntarjoaja myöhempää käyttöä varten
//            _services = services;
//        }

//        // Luodaan ikkuna, joka sisältää AppShellin
//        protected override Window CreateWindow(IActivationState? activationState)
//        {
//            // Tarkistetaan, onko palautus odottamassa
//            string pendingFolder = Path.Combine(FileSystem.AppDataDirectory, "PendingRestore");

//            if (Directory.Exists(pendingFolder))
//            {
//                string restoreStartedFile = Path.Combine(pendingFolder, "restore-started.txt");

//                if (File.Exists(restoreStartedFile))
//                {
//                    // Palautus on aloitettu aiemmin. Se on voinut keskeytyä.
//                    System.Diagnostics.Debug.WriteLine("HomeHub: Aiempi palautus on kesken.");
//                }
//                else
//                {
//                    // Palautus on valmisteltu, mutta tiedostojen vaihtamista ei ole aloitettu.
//                    System.Diagnostics.Debug.WriteLine("HomeHub: Palautus odottaa käyttöönottoa.");
//                }
//            }

//            // Luodaan AppShell vasta resurssien lataamisen jälkeen
//            var appShell = _services.GetRequiredService<AppShell>();

//            return new Window(appShell);
//        }
//    }
//}
