using System.IO.Compression;
using System.Text.Json;
using SQLite;

namespace HomeHub.Services;

public class BackupService
{
    // SQLite-tietokannan käsittelyyn käytettävä palvelu
    private readonly DatabaseService _db;

    // Konstruktorissa otetaan vastaan DatabaseService-olio ja alustetaan kenttä
    public BackupService(DatabaseService db)
    {
        _db = db;
    }

    // Apuluokka SQLite-tietokannan taulujen nimien hakemiseen
    private class SQLiteMasterTable
    {
        public string Name { get; set; } = "";
    }

    // LUODAAN VARMUUSKOPIO (ZIP-TIEDOSTO) SOVELLUKSEN TIETOKANNASTA JA ASIAKIRJOISTA
    public async Task<string> CreateBackupAsync()
    {
        // Luodaan väliaikainen kansio varmuuskopiointia varten
        string workFolder = Path.Combine(FileSystem.CacheDirectory,
                        "HomeHubBackup_" + Guid.NewGuid().ToString("N"));

        // Luodaan kansio, jos sitä ei ole olemassa
        Directory.CreateDirectory(workFolder);

        try
        {
            // Määritellään varmuuskopion tietokantatiedoston polku
            string databaseBackupPath = Path.Combine(workFolder, "app.dbKoti");

            // Luodaan varmuuskopio tietokannasta
            await _db.CreateDatabaseBackupAsync(databaseBackupPath);

            // Luodaan varmuuskopion perustiedot
            var manifest = new
            {
                App = "HomeHub",
                BackupVersion = 1,
                CreatedUtc = DateTime.UtcNow
            };

            // Määritellään manifest.json-tiedoston polku
            string manifestPath = Path.Combine(workFolder, "manifest.json");

            string manifestJson = JsonSerializer.Serialize(
                manifest,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            // Kirjoitetaan manifest.json-tiedosto
            await File.WriteAllTextAsync(manifestPath, manifestJson);

            // Luodaan ZIP-varmuuskopiotiedoston nimi
            string backupFileName = $"HomeHub-varmuuskopio-{DateTime.Now:yyyy-MM-dd-HHmmss}.zip";

            // Määritellään varmuuskopion polku sovelluksen välimuistikansioon
            string backupPath = Path.Combine(FileSystem.CacheDirectory, backupFileName);

            // Luodaan ZIP-tiedosto
            using (var archive = ZipFile.Open(backupPath, ZipArchiveMode.Create))
            {
                // 1. Lisätään tietokannan varmuuskopio ZIP-tiedostoon
                archive.CreateEntryFromFile(databaseBackupPath, "app.dbKoti");

                // 2. Lisätään manifest.json ZIP-tiedostoon
                archive.CreateEntryFromFile(manifestPath, "manifest.json");

                // 3. Muodostetaan polku asiakirjakansioon sovelluksen data-kansiossa
                string documentsFolder = Path.Combine(FileSystem.AppDataDirectory, "Documents");

                // Tarkistetaan, onko asiakirjakansio olemassa ennen kuin yritetään lisätä tiedostoja
                if (Directory.Exists(documentsFolder))
                {
                    // Käydään läpi kaikki asiakirjat ja lisätään ne ZIP-tiedostoon säilyttäen kansiorakenne
                    foreach (string filePath in Directory.GetFiles(documentsFolder, "*", SearchOption.AllDirectories))
                    {
                        // Määritellään tiedoston polku 
                        string relativePath = Path.GetRelativePath(documentsFolder, filePath);

                        // Määritellään tiedoston nimi ZIP-tiedostossa
                        string entryName = "Documents/" + relativePath.Replace('\\', '/');

                        // Lisätään tiedosto ZIP-tiedostoon
                        archive.CreateEntryFromFile(filePath, entryName);
                    }
                }
            }

            return backupPath;
        }
        finally
        {
            // Poistetaan väliaikaiset tietokanta- ja manifestitiedostot
            if (Directory.Exists(workFolder))
            {
                Directory.Delete(workFolder, recursive: true);
            }
        }
    }


    // TARKISTETAAN VARMUUSKOPIOIN EHEYS JA SISÄLTÖ
    public async Task ValidateBackupAsync(string backupPath)
    {
        // Tarkistetaan onko varmuuskopiotiedosto olemassa
        if (!File.Exists(backupPath))
            throw new FileNotFoundException("Varmuuskopiotiedostoa ei löydy.");

        // Suurimmat sallitut koot
        const long maxZipSize = 1024L * 1024 * 1024; // 1 Gt
        const long maxTotalSize = 2L * 1024 * 1024 * 1024; // 2 Gt
        const long maxSingleFileSize = 512L * 1024 * 1024; // 512 Mt
        const int maxEntryCount = 10000; // Maksimi määrä tiedostoja ZIP-tiedostossa

        var zipInfo = new FileInfo(backupPath);

        if (zipInfo.Length > maxZipSize)
            throw new InvalidDataException("Varmuuskopiotiedosto on liian suuri.");

        // Avataan ZIP-tiedosto varmuuskopion tarkistusta varten
        using var archive = ZipFile.OpenRead(backupPath);

        if (archive.Entries.Count > maxEntryCount)
            throw new InvalidDataException("Varmuuskopio sisältää liian monta tiedostoa.");

        var entryNames = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        long totalUncompressedSize = 0;

        // Käydään läpi kaikki ZIP-tiedoston sisällöt
        foreach (var entry in archive.Entries)
        {
            string name = entry.FullName.Replace('\\', '/');

            // Varmuuskopiossa sallitaan vain tiedostot, ei erillisiä kansiomerkintöjä
            if (string.IsNullOrWhiteSpace(name) ||
                name.StartsWith('/') ||
                name.EndsWith('/') ||
                name.Contains(':') ||
                name.Split('/').Any(part =>
                     string.IsNullOrWhiteSpace(part) ||
                     part == "." ||
                     part == ".."))
            {
                throw new InvalidDataException(
                    "Varmuuskopio sisältää virheellisen tiedostopolun.");
            }

            // Tarkistetaan, että tiedostonimi on yksilöllinen ZIP-tiedostossa
            if (!entryNames.Add(name))
            {
                throw new InvalidDataException(
                    "Varmuuskopio sisältää päällekkäisiä tiedostoja.");
            }

            // Tarkistetaan, että varmuuskopio sisältää vain sallitut tiedostot
            if (name != "app.dbKoti" &&
                name != "manifest.json" &&
                !name.StartsWith("Documents/", StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Varmuuskopio sisältää tuntemattomia tiedostoja.");
            }

            // Tarkistetaan yksittäisen tiedoston koko ja pakkaussuhde
            if (entry.Length > maxSingleFileSize)
                throw new InvalidDataException(
                    $"Tiedosto on liian suuri: {name}");

            if (entry.CompressedLength > 0 &&
                entry.Length / (double)entry.CompressedLength > 1000)
            {
                throw new InvalidDataException(
                    $"Tiedoston pakkaussuhde on poikkeuksellinen: {name}");
            }

            // Lasketaan purettujen tiedostojen kokonaiskoko
            totalUncompressedSize = checked(totalUncompressedSize + entry.Length);

            // Tarkistetaan, että purettujen tiedostojen kokonaiskoko ei ylitä sallittua rajaa
            if (totalUncompressedSize > maxTotalSize)
                throw new InvalidDataException(
                    "Varmuuskopion purettu sisältö on liian suuri.");
        }
    

        // Tarkistetaan perustiedot
        var manifestEntry = archive.GetEntry("manifest.json")
            ?? throw new InvalidDataException("Varmuuskopion manifest.json puuttuu.");

        // Tarkistetaan, että manifest.json ei ole liian suuri
        if (manifestEntry.Length > 1024 * 1024)
            throw new InvalidDataException(
                "Varmuuskopion perustiedot ovat liian suuret.");

        // Luetaan manifest.json ja tarkistetaan sen sisältö
        using (var manifestStream = manifestEntry.Open())
        {
            // Tarkistetaan, että manifest.json on kelvollinen JSON-tiedosto
            using var manifest = await JsonDocument.ParseAsync(manifestStream);

            // Tarkistetaan, että manifest.json sisältää odotetut kentät ja arvot
            var root = manifest.RootElement;

            // Tarkistetaan, että manifest.json sisältää odotetut kentät ja arvot
            if (!root.TryGetProperty("App", out var app) ||
                app.ValueKind != JsonValueKind.String ||
                app.GetString() != "HomeHub" ||
                !root.TryGetProperty("BackupVersion", out var version) ||
                version.ValueKind != JsonValueKind.Number ||
                !version.TryGetInt32(out int backupVersion) ||
                backupVersion != 1)
            {
                throw new InvalidDataException(
                    "Varmuuskopio ei ole tuettu HomeHub-varmuuskopio.");
            }
        }

        // Tarkistetaan SQLite-tietokanta väliaikaisessa kansiossa
        var databaseEntry = archive.GetEntry("app.dbKoti")
            ?? throw new InvalidDataException("Varmuuskopiosta puuttuu tietokanta.");

        // Luodaan väliaikainen kansio tietokannan tarkistusta varten
        string tempFolder = Path.Combine(FileSystem.CacheDirectory, "HomeHubValidation_" 
                           + Guid.NewGuid().ToString("N"));

        // Luodaan kansio, jos sitä ei ole olemassa
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Määritellään väliaikaisen tietokantatiedoston polku
            string tempDatabasePath = Path.Combine(tempFolder, "validation.db");

            // Puretaan tietokanta väliaikaiseen tiedostoon
            databaseEntry.ExtractToFile(tempDatabasePath);

            // Luodaan SQLite-yhteys väliaikaiseen tietokantaan
            var connection = new SQLiteAsyncConnection(tempDatabasePath);

            try
            {
                // Suoritetaan SQLite-tietokannan eheystarkistus
                string integrity = await connection.ExecuteScalarAsync<string>("PRAGMA integrity_check");

                // Tarkistetaan, että tietokanta on eheä
                if (integrity != "ok")
                    throw new InvalidDataException(
                        "Varmuuskopion SQLite-tietokanta on vioittunut.");

                // Varmistetaan, että kaikki HomeHubin taulut löytyvät tietokannasta
                var requiredTables = new[]
                {
                "MaintenanceItem",
                "RenovationItem",
                "DeviceItem",
                "DocumentItem",
                "HomeItem"
            };

                // Haetaan tietokannan taulujen nimet
                var tables = await connection.QueryAsync<
                    SQLiteMasterTable>("SELECT name FROM sqlite_master WHERE type = 'table'");

                // Muodostetaan joukko taulujen nimistä vertailua varten
                var tableNames = tables
                    .Select(t => t.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                // Tarkistetaan, että kaikki vaaditut taulut löytyvät tietokannasta
                foreach (string table in requiredTables)
                {
                    if (!tableNames.Contains(table))
                        throw new InvalidDataException(
                            $"Tietokannasta puuttuu taulu: {table}");
                }


                // Tarkistetaan, että tietokantaan merkityt asiakirjat löytyvät varmuuskopiosta ja niiden sisältö voidaan lukea

                var documents = await connection.Table<HomeHub.Models.DocumentItem>().ToListAsync();

                // Käydään läpi kaikki asiakirjat ja tarkistetaan, että ne löytyvät varmuuskopiosta
                foreach (var document in documents)
                {
                    string fileName = Path.GetFileName(document.FilePath.Replace('\\', '/'));

                    // Tarkistetaan, että asiakirjan tiedosto löytyy varmuuskopiosta
                    if (string.IsNullOrWhiteSpace(fileName))
                        throw new InvalidDataException($"Asiakirjan '{document.Title}' tiedostopolku puuttuu.");
 
                    var documentEntry = archive.GetEntry("Documents/" + fileName);

                    if (documentEntry == null)
                        throw new InvalidDataException($"Asiakirjan '{document.Title}' tiedosto puuttuu.");

                    // Luetaan tiedoston sisältö, jotta myös vioittunut ZIP-merkintä havaitaan
                    using var stream = documentEntry.Open();
                    byte[] buffer = new byte[81920];

                    // Luetaan tiedosto kokonaan, mutta ei tallenneta sitä mihinkään
                    while (await stream.ReadAsync(buffer) > 0)
                    {
                      
                    }
                }
            }
            finally
            {
                // Suljetaan SQLite-yhteys väliaikaiseen tietokantaan
                await connection.CloseAsync();
            }
        }
        finally
        {
            // Poistetaan väliaikainen kansio tietokannan tarkistuksen jälkeen
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, recursive: true);
        }
    }


    // PURETAAN VARMUUSKOPIO JA PALAUTETAAN SEN SISÄLTÖ VÄLIAIKAISEEN KANSIOON

    // Tarkistetaan varmuuskopio ennen purkamista
    public async Task<string> ExtractBackupAsync(string backupPath, bool pendingRestore = false)
    {
        // Tarkistetaan varmuuskopio ennen purkamista
        await ValidateBackupAsync(backupPath);

        // Määritellään väliaikainen kansio varmuuskopion purkamista varten
        string extractFolder = pendingRestore
            ? Path.Combine(FileSystem.AppDataDirectory, "PendingRestore.tmp")
            : Path.Combine(FileSystem.CacheDirectory, "HomeHubRestore_" 
                + Guid.NewGuid().ToString("N"));

        // Tarkistetaan, onko aiempi palautus odottamassa käsittelyä
        if (pendingRestore &&
            (Directory.Exists(extractFolder) ||
             Directory.Exists(Path.Combine(
                 FileSystem.AppDataDirectory, "PendingRestore"))))
        {
            throw new IOException(
                "Aiempi palautus odottaa vielä käsittelyä.");
        }


        // Luodaan kansio, jos sitä ei ole olemassa
        Directory.CreateDirectory(extractFolder);

        try
        {
            // Avataan ZIP-tiedosto varmuuskopion purkamista varten
            using var archive = ZipFile.OpenRead(backupPath);

            // Enimmäiskoot tarkistetaan myös purkamisen aikana
            const long maxTotalSize = 2L * 1024 * 1024 * 1024;
            const long maxSingleFileSize = 512L * 1024 * 1024;

            // Lasketaan purettujen tiedostojen kokonaiskoko
            long totalExtractedSize = 0;

            // Käydään läpi kaikki ZIP-tiedoston sisällöt ja puretaan ne väliaikaiseen kansioon
            foreach (var entry in archive.Entries)
            {
                // Käytetään vain ValidateBackupAsync-metodin hyväksymiä tiedostopolkuja
                string relativePath = entry.FullName.Replace('\\', '/');

                // Määritellään kohdetiedoston polku väliaikaisessa kansiossa
                string destinationPath = Path.GetFullPath(Path.Combine(extractFolder, relativePath.Replace('/', 
                                        Path.DirectorySeparatorChar)));

                // Varmistetaan, että kohde pysyy purkukansiossa
                string folderPrefix = Path.GetFullPath(extractFolder).TrimEnd(Path.DirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;

                // Tarkistetaan, että kohdetiedosto on purkukansion sisällä
                if (!destinationPath.StartsWith(folderPrefix, StringComparison.Ordinal))
                {
                    throw new InvalidDataException(
                        "Varmuuskopio sisältää vaarallisen tiedostopolun.");
                }

                // Tarkistetaan yksittäisen tiedoston koko ennen purkamista
                if (entry.Length > maxSingleFileSize)
                    throw new InvalidDataException(
                        "Varmuuskopiossa on liian suuri tiedosto.");

                // Luodaan tarvittavat kansiot kohdetiedostolle
                string? parentFolder = Path.GetDirectoryName(destinationPath);

                if (parentFolder != null)
                    Directory.CreateDirectory(parentFolder);

                // Puretaan tiedosto väliaikaiseen kansioon
                await using var source = entry.Open();

                // Luodaan kohdetiedosto purkamista varten
                await using var destination =
                    new FileStream(
                        destinationPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None);

                // Luetaan tiedosto osissa ja kirjoitetaan se kohdetiedostoon
                byte[] buffer = new byte[81920];
 
                int bytesRead;

                long fileSize = 0;

                // Luetaan tiedosto osissa ja kirjoitetaan se kohdetiedostoon
                while ((bytesRead = await source.ReadAsync(buffer)) > 0)
                {
                    fileSize += bytesRead;
                    totalExtractedSize += bytesRead;

                    if (fileSize > maxSingleFileSize ||
                        totalExtractedSize > maxTotalSize)
                    {
                        throw new InvalidDataException(
                            "Varmuuskopion purettu sisältö on liian suuri.");
                    }

                    // Kirjoitetaan luettu osa kohdetiedostoon
                    await destination.WriteAsync(buffer.AsMemory(0, bytesRead));
                }

                // Varmistetaan, että purettu koko vastaa ZIP-tiedoston ilmoittamaa kokoa
                if (fileSize != entry.Length)
                    throw new InvalidDataException(
                        $"Tiedoston purkaminen epäonnistui: {relativePath}");
            }

            // Palautetaan väliaikaisen purkukansion polku
            return extractFolder;
        }
        catch
        {
            // Jos purkaminen epäonnistuu, poistetaan mahdollisesti jo puretut tiedostot
            if (Directory.Exists(extractFolder))
                Directory.Delete(extractFolder, recursive: true);

            throw;
        }
    }

    // Päivitetään palautettavan tietokannan asiakirjojen polut vastaamaan uuden laitteen tiedostopolkuja
    public async Task UpdateRestoredDocumentPathsAsync(string extractFolder)
    {
        string restoredDatabasePath = Path.Combine(extractFolder, "app.dbKoti");

        string restoredDocumentsFolder = Path.Combine(extractFolder, "Documents");

        // Tarkistetaan, että palautettava tietokanta on olemassa
        if (!File.Exists(restoredDatabasePath))
        {
            throw new FileNotFoundException(
                "Palautettavaa tietokantaa ei löydy.");
        }

        // Luodaan yhteys palautettavaan tietokantaan
        var connection = new SQLiteAsyncConnection(restoredDatabasePath);

        try
        {
            // Haetaan kaikki asiakirjat palautettavasta tietokannasta
            var documents = await connection
                .Table<HomeHub.Models.DocumentItem>()
                .ToListAsync();

            // Käydään läpi kaikki asiakirjat ja päivitetään niiden polut vastaamaan uuden laitteen tiedostopolkuja
            foreach (var document in documents)
            {
                // Haetaan vanhasta polusta pelkkä tiedostonimi
                string fileName = Path.GetFileName(document.FilePath.Replace('\\', '/'));

                // Tarkistetaan, että tiedostonimi on kelvollinen
                if (string.IsNullOrWhiteSpace(fileName) ||
                    fileName == "." ||
                    fileName == "..")
                {
                    throw new InvalidDataException(
                        $"Asiakirjan '{document.Title}' tiedostonimi on virheellinen.");
                }

                // Varmistetaan, että tiedosto todella löytyy puretusta varmuuskopiosta
                string extractedFilePath = Path.Combine(restoredDocumentsFolder, fileName);

                // Tarkistetaan, että purettu tiedosto on olemassa
                if (!File.Exists(extractedFilePath))
                {
                    throw new FileNotFoundException(
                        $"Asiakirjan '{document.Title}' tiedostoa ei löydy.");
                }

                // Muodostetaan uuden puhelimen tiedostopolku
                string newFilePath = Path.Combine(FileSystem.AppDataDirectory, "Documents", fileName);

                // Päivitetään palautettavan tietokannan polku
                document.FilePath = newFilePath;

                await connection.UpdateAsync(document);
            }
        }
        finally
        {
            await connection.CloseAsync();
        }
    }


    // VALMISTELLAAN VARMUUSKOPIO PALAUTTAMISTA VARTEN JA TARVITTAESSA MERKITÄÄN PALAUTUS ODOTTAMAAN KÄYNNISTYSTÄ
    public async Task<string> PrepareRestoreAsync(string backupPath, bool pendingRestore = false, string? safetyBackupPath = null)
    {
        string? extractFolder = null;

        try
        {
            // Puretaan ZIP välimuistikansioon, jos pendingRestore on false,
            // tai AppData-hakemiston PendingRestore.tmp-kansioon, jos pendingRestore on true
            extractFolder = await ExtractBackupAsync(backupPath, pendingRestore);

            // Päivitetään asiakirjojen polut nykyiselle puhelimelle
            await UpdateRestoredDocumentPathsAsync(extractFolder);

            // Jos palautus on odottamassa käsittelyä, siirretään valmisteltu kansio pysyvään paikkaan
            if (pendingRestore)
            {
                if (string.IsNullOrWhiteSpace(safetyBackupPath) ||
                    !File.Exists(safetyBackupPath))
                {
                    throw new InvalidOperationException(
                        "Palautuksen turvakopio puuttuu.");
                }

                // Tallennetaan turvakopion nimi ennen kuin palautus merkitään valmiiksi
                await File.WriteAllTextAsync(Path.Combine(extractFolder, "safety-backup.txt"),
                      Path.GetFileName(safetyBackupPath));

                // Merkitään valmistelu valmiiksi vasta, kun myös tietokanta on käsitelty
                string pendingFolder = Path.Combine(FileSystem.AppDataDirectory, "PendingRestore");

                // Siirretään valmisteltu kansio pysyvään paikkaan, jotta se voidaan palauttaa myöhemmin
                Directory.Move(extractFolder, pendingFolder);

                return pendingFolder;
            }

            // Palautetaan valmistellun varmuuskopion polku
            return extractFolder;
        }
        catch
        {
            // Poistetaan väliaikaiset tiedostot, jos valmistelu epäonnistuu
            if (extractFolder != null &&
                Directory.Exists(extractFolder))
            {
                Directory.Delete(extractFolder, recursive: true);
            }

            throw;
        }
    }


    // LUODAAN NYKYISISTÄ TIEDOISTA TURVAKOPIO ENNEN PALAUTUSTA (jos palautus epäonnistuu, voidaan palauttaa nykyiset tiedot)
    public async Task<string> CreatePreRestoreBackupAsync()
    {
        // Luodaan tavallinen ZIP-varmuuskopio
        string temporaryBackupPath = await CreateBackupAsync();

        // Turvakopiot säilytetään sovelluksen datakansiossa
        string safetyFolder = Path.Combine(FileSystem.AppDataDirectory, "RestoreSafety");

        // Luodaan kansio, jos sitä ei ole olemassa
        Directory.CreateDirectory(safetyFolder);

        // Määritellään turvakopion tiedostonimi ja polku
        string safetyBackupPath = Path.Combine(safetyFolder, "HomeHub-ennen-palautusta-" +
                                DateTime.Now.ToString("yyyy-MM-dd-HHmmss") +
                                "-" + Guid.NewGuid().ToString("N") + ".zip");

        try
        {
            // Kopioidaan turvakopio pysyvään kansioon
            File.Copy(temporaryBackupPath, safetyBackupPath);

            // Varmistetaan, että myös turvakopio on kelvollinen
            await ValidateBackupAsync(safetyBackupPath);

            return safetyBackupPath;
        }
        catch
        {
            // Poistetaan mahdollinen keskeneräinen turvakopio
            if (File.Exists(safetyBackupPath))
                File.Delete(safetyBackupPath);

            throw;
        }
        finally
        {
            // Poistetaan alkuperäinen väliaikainen ZIP
            if (File.Exists(temporaryBackupPath))
                File.Delete(temporaryBackupPath);
        }
    }
}

