using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using Microsoft.Maui.Graphics;

namespace HomeHub.Models
{
    public class MaintenanceItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Notes { get; set; } = "";

        public DateTime LastMaintenance { get; set; }

        public DateTime NextMaintenance { get; set; }

        public int MaintenanceIntervalMonths { get; set; }

        // Näytetäänkö muistutus vai ei
        public bool ShowReminder { get; set; } = false;



        // TÄMÄ METODI LASKEE EROA KAHDEN PVM:N VÄLILLÄ VUOSINA, KUUKAUSINA JA PÄIVINÄ
        private (int years, int months, int days) GetDateDifference(DateTime from, DateTime to)
        {
            if (from > to) // Varmistaa, että from on aina aikaisempi päivämäärä
            {
                var temp = from; // Vaihdetaan tarvittaessa
                from = to;
                to = temp;
            }

            // Alustetaan laskurit
            int years = 0; 
            int months = 0;

            var tempDate = from; // Aloitetaan lasku tästä päivämäärästä

            // Lasketaan vuodet
            while (tempDate.AddYears(1) <= to)
            {
                tempDate = tempDate.AddYears(1);
                years++;
            }

            // Lasketaan kuukaudet
            while (tempDate.AddMonths(1) <= to)
            {
                tempDate = tempDate.AddMonths(1);
                months++;
            }

            // Lasketaan loput päivät
            int days = (to - tempDate).Days;

            return (years, months, days);
        }

        // PALAUTETAAN TEKSTI, JOKA KERTOO KUINKA PALJON AIKAA ON JÄLJELLÄ TAI KUINKA PALJON ON MYÖHÄSSÄ
        [Ignore] // tietoa ei tallenneta tietokantaan
        public string StatusText
        {
            get
            {
                DateTime today = DateTime.Today;
                DateTime target = NextMaintenance.Date;

                // Huolto on tänään
                if (target == today)
                    return "📅 Huolto tänään";

                // Lasketaan ero nykyhetken ja seuraavan huollon välillä
                bool isOverdue = target < today;

                var (years, months, days) = GetDateDifference(today, target);

                string timeText = "";

                if (years > 0)
                    timeText += $"{years} {(years == 1 ? "vuosi" : "vuotta")} ";

                if (months > 0)
                    timeText += $"{months} {(months == 1 ? "kuukausi" : "kuukautta")} ";

                if (days > 0)
                    timeText += $"{days} {(days == 1 ? "päivä" : "päivää")}";

                timeText = timeText.Trim();

                if (isOverdue)
                    return $"🔥 Myöhässä {timeText}";

                if ((target - today).Days <= 30)
                    return $"⏳ {timeText} jäljellä";

                return $"✔ {timeText} jäljellä";
            }
        }

        // PALAUTETAAN VÄRI, JOKA KERTOO HUOLLON TILAN
        [Ignore] // tietoa ei tallenneta tietokantaan
        public Color StatusColor
        {
            get
            {
                int days = (NextMaintenance.Date - DateTime.Today).Days;

                if (days < 0)
                    return Colors.Red;

                if (days <= 30)
                    return Colors.Orange;

                return Colors.Green;
            }
        }
    }
}
