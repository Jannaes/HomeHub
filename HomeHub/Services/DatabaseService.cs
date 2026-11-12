using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using HomeHub.Models;

namespace HomeHub.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;


        public DatabaseService()  // Konstruktori luo yhteyden SQLite-tietokantaan ja luo taulun MaintenanceItem, RenovationItem jne. jos sitä ei vielä ole olemassa.
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.dbKoti"); // Määritellään tietokantatiedoston polku sovelluksen data-kansioon
            _db = new SQLiteAsyncConnection(dbPath); // Luodaan SQLite-yhteys tietokantatiedostoon

            // Luodaan huoltojen taulu
            _db.CreateTableAsync<MaintenanceItem>().Wait();

            // Luodaan remonttien taulu
            _db.CreateTableAsync<RenovationItem>().Wait();

            // Luodaan laitteiden taulu
            _db.CreateTableAsync<DeviceItem>().Wait();

            // Luodaan dokumenttien taulu
            _db.CreateTableAsync<DocumentItem>().Wait();

            // Luodaan koti- taulu
            _db.CreateTableAsync<HomeItem>().Wait();
        }



        // HUOLTOJEN TIETOKANTAMETODIT:

            // Hae kaikki huoltokohteet
        public Task<List<MaintenanceItem>> GetMaintenanceItemsAsync() // Metodi hakee kaikki MaintenanceItem-objektit tietokannasta ja palauttaa ne listana.
        {
            return _db.Table<MaintenanceItem>().ToListAsync();
        }

        // Hae yksi huolto (id)
        public Task<MaintenanceItem> GetMaintenanceItemAsync(int id)
        {
            return _db.Table<MaintenanceItem>()
                      .Where(item => item.Id == id)
                      .FirstOrDefaultAsync();
        }

        // Lisää uusi huoltokohde
        public Task<int> AddMaintenanceItemAsync(MaintenanceItem maintenanceItem) // Metodi lisää uuden MaintenanceItem-objektin tietokantaan ja palauttaa suoritettujen rivien määrän.
        {
            return _db.InsertAsync(maintenanceItem); // InsertAsync-metodi lisää uuden rivin tietokantaan, joka vastaa maintenanceItem-objektia.
        }

        // Poista huoltokohde
        public Task<int> DeleteMaintenanceItemAsync(MaintenanceItem item) // Metodi poistaa tietokannasta MaintenanceItem-objektin, joka vastaa annettua item-objektia, ja palauttaa suoritettujen rivien määrän.
        {
            return _db.DeleteAsync(item);
        }

        // Päivitä huoltokohde
        public Task<int> UpdateMaintenanceItemAsync(MaintenanceItem item) // Metodi päivittää tietokannassa MaintenanceItem-objektin, joka vastaa annettua item-objektia, ja palauttaa suoritettujen rivien määrän.
        {
            return _db.UpdateAsync(item);
        }

        // Hae huoltokohteet, joissa on muistutus on päällä ja joiden seuraava huolto on 14 päivän sisällä
        public async Task<List<MaintenanceItem>> GetMaintenanceRemindersAsync()
        {
            var today = DateTime.Today;
            var reminderLimit = today.AddDays(14);

            var maintenanceItems = await _db.Table<MaintenanceItem>()
                .Where(item => item.ShowReminder)
                .ToListAsync();

            return maintenanceItems
                .Where(item => item.NextMaintenance.Date <= reminderLimit)
                .OrderBy(item => item.NextMaintenance)
                .ToList();
        }



        // REMONTTIEN TIETOKANTAMETODIT

        // Hae kaikki remontit
        public Task<List<RenovationItem>> GetRenovationItemsAsync()
        {
            return _db.Table<RenovationItem>().ToListAsync();
        }

        // Hae yksi remontti (id)
        public Task<RenovationItem> GetRenovationItemAsync(int id)
        {
            return _db.Table<RenovationItem>()
                      .Where(item => item.Id == id)
                      .FirstOrDefaultAsync();
        }

        // Lisää uusi remontti
        public Task<int> AddRenovationItemAsync(RenovationItem item)
        {
            return _db.InsertAsync(item);
        }

        // Poista remontti
        public Task<int> DeleteRenovationItemAsync(RenovationItem item)
        {
            return _db.DeleteAsync(item);
        }

        // Päivitä remontti
        public Task<int> UpdateRenovationItemAsync(RenovationItem item)
        {
            return _db.UpdateAsync(item);
        }

        // Hae remontit, joissa on muistutus on päällä ja joiden muistutuspäivä on 14 päivän sisällä
        public async Task<List<RenovationItem>> GetRenovationRemindersAsync()
        {
            var reminderLimit = DateTime.Today.AddDays(14);

            var renovations = await _db.Table<RenovationItem>()
                .Where(item => item.ShowReminder)
                .ToListAsync();

            return renovations
                .Where(item =>
                    item.ReminderDate.HasValue &&
                    item.ReminderDate.Value.Date <= reminderLimit)
                .OrderBy(item => item.ReminderDate)
                .ToList();
        }



        // LAITTEIDEN TIETOKANTAMETODIT

        // Hae kaikki laitteet
        public Task<List<DeviceItem>> GetDeviceItemsAsync()
        {
            return _db.Table<DeviceItem>().ToListAsync();
        }

        // Hae yksi laite (id)
        public Task<DeviceItem> GetDeviceItemAsync(int id)
        {
            return _db.Table<DeviceItem>()
                      .Where(item => item.Id == id)
                      .FirstOrDefaultAsync();
        }

        // Lisää uusi laite
        public Task<int> AddDeviceItemAsync(DeviceItem item)
        {
            return _db.InsertAsync(item);
        }

        // Poista laite
        public Task<int> DeleteDeviceItemAsync(DeviceItem item)
        {
            return _db.DeleteAsync(item);
        }

        // Päivitä laite
        public Task<int> UpdateDeviceItemAsync(DeviceItem item)
        {
            return _db.UpdateAsync(item);
        }


        // Hae laitteet, joissa on muistutus on päällä ja joiden seuraava huolto on 14 päivän sisällä
        public async Task<List<DeviceItem>> GetDeviceRemindersAsync()
        { 
            var reminderLimit = DateTime.Today.AddDays(14);

            var devices = await _db.Table<DeviceItem>()
                .Where(item => item.ShowReminder)
                .ToListAsync();
            return devices
                .Where(item => item.WarrantyEndDate.Date <= reminderLimit)
                .OrderBy(item => item.WarrantyEndDate)
                .ToList();
        }



        // ASIAKIRJOJEN TIETOKANTAMETODIT

        // Hae kaikki asiakirjat
        public Task<List<DocumentItem>> GetDocumentItemsAsync()
        {
            return _db.Table<DocumentItem>().ToListAsync();
        }

        // Hae yksi asiakirja (id)
        public Task<DocumentItem> GetDocumentItemAsync(int id)
        {
            return _db.Table<DocumentItem>()
                      .Where(item => item.Id == id)
                      .FirstOrDefaultAsync();
        }

        // Lisää asiakirja
        public Task<int> AddDocumentItemAsync(DocumentItem item)
        {
            return _db.InsertAsync(item);
        }

        // Poista asiakirja
        public Task<int> DeleteDocumentItemAsync(DocumentItem item)
        {
            return _db.DeleteAsync(item);
        }

        // Päivitä asiakirja
        public Task<int> UpdateDocumentItemAsync(DocumentItem item)
        {
            return _db.UpdateAsync(item);
        }


        // Haetaan tiettyyn laitteeseen, remonttiin tai huoltoon liitetyt asiakirjat
        public Task<List<DocumentItem>> GetDocumentsForItemAsync(string relatedItemType, int relatedItemId)
        {
            return _db.Table<DocumentItem>()
                      .Where(item =>
                          item.RelatedItemType == relatedItemType &&
                          item.RelatedItemId == relatedItemId)
                      .ToListAsync();
        }

        // Poistetaan tiettyyn laitteeseen, remonttiin tai huoltoon liitetyt asiakirjat, jos käyttäjä poistaa esim. huollon, mutta ei itse asiakirjoja, vaan vain kohdeyhteys tyhjennetään
        public async Task UnlinkDocumentsFromItemAsync(string relatedItemType, int relatedItemId)
        {
            // Haetaan poistettavaan kohteeseen liitetyt asiakirjat
            var documents = await GetDocumentsForItemAsync(relatedItemType, relatedItemId);

            // Poistetaan jokaisesta asiakirjasta kohdeyhteys
            foreach (var document in documents)
            {
                document.RelatedItemType = "";
                document.RelatedItemId = 0;

                // Tallennetaan muutos tietokantaan
                await UpdateDocumentItemAsync(document);
            }
        }

        // KODIN TIETOKANTAMETODIT

        // Hae tallennetut kodin tiedot (oletetaan, että on vain yksi koti)
        public Task<HomeItem> GetHomeItemAsync()
        {
            return _db.Table<HomeItem>()
                      .FirstOrDefaultAsync();
        }

        // Lisää uusi koti
        public Task<int> AddHomeItemAsync(HomeItem item)
        {
            return _db.InsertAsync(item);
        }

        // Päivitä olemassa olevan kodin tiedot
        public Task<int> UpdateHomeItemAsync(HomeItem item)
        {
            return _db.UpdateAsync(item);
        }

        // Poista koti
        //public Task<int> DeleteHomeItemAsync(HomeItem item)
        //{
        //    return _db.DeleteAsync(item);
        //}


    }
}
