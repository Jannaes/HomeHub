using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using HomeMaintenanceApp.Models;

namespace HomeMaintenanceApp.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;


        public DatabaseService()  // Konstruktori luo yhteyden SQLite-tietokantaan ja luo taulun MaintenanceItem, jos sitä ei vielä ole olemassa.
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.dbKoti"); // Määritellään tietokantatiedoston polku sovelluksen data-kansioon
            _db = new SQLiteAsyncConnection(dbPath); // Luodaan SQLite-yhteys tietokantatiedostoon

            _db.CreateTableAsync<MaintenanceItem>().Wait(); // Luodaan taulu MaintenanceItem, jos sitä ei vielä ole olemassa. Wait() varmistaa, että taulu on luotu ennen kuin sovellus jatkaa.
        }

        // METODIT TIETOKANNAN KÄSITTELYYN:

        // Hae
        public Task<List<MaintenanceItem>> GetMaintenanceItemsAsync() // Metodi hakee kaikki MaintenanceItem-objektit tietokannasta ja palauttaa ne listana.
        {
            return _db.Table<MaintenanceItem>().ToListAsync();
        }

        // Lisää
        public Task<int> AddMaintenanceItemAsync(MaintenanceItem maintenanceItem) // Metodi lisää uuden MaintenanceItem-objektin tietokantaan ja palauttaa suoritettujen rivien määrän.
        {
            return _db.InsertAsync(maintenanceItem); // InsertAsync-metodi lisää uuden rivin tietokantaan, joka vastaa maintenanceItem-objektia.
        }

        // Poista
        public Task<int> DeleteMaintenanceItemAsync(MaintenanceItem item) // Metodi poistaa tietokannasta MaintenanceItem-objektin, joka vastaa annettua item-objektia, ja palauttaa suoritettujen rivien määrän.
        {
            return _db.DeleteAsync(item);
        }

        // Päivitä
        public Task<int> UpdateMaintenanceItemAsync(MaintenanceItem item) // Metodi päivittää tietokannassa MaintenanceItem-objektin, joka vastaa annettua item-objektia, ja palauttaa suoritettujen rivien määrän.
        {
            return _db.UpdateAsync(item);
        }

    }

}
