using HomeHub.Services;

namespace HomeHub.Platforms.Android;

public static class ReminderScheduler
{
    // Peruuttaa kaikkien nykyisten huoltojen, remonttien ja laitteiden muistutukset (varmuuskopion palautuksen yhteydessä, jottei ole päällekkäisiä)
    public static async Task CancelAllAsync(DatabaseService db)
    {
        // Peruutetaan huoltomuistutukset
        var maintenanceItems = await db.GetMaintenanceItemsAsync();

        foreach (var item in maintenanceItems)
        {
            // Peruutetaan huoltokohteen ajastettu puhelinilmoitus
            int notificationId = NotificationHelper.GetNotificationId("Maintenance", item.Id);

            NotificationHelper.CancelNotification(notificationId);
        }

        // Peruutetaan remonttimuistutukset
        var renovationItems = await db.GetRenovationItemsAsync();

        foreach (var item in renovationItems)
        {
            int notificationId = NotificationHelper.GetNotificationId("Renovation", item.Id);

            NotificationHelper.CancelNotification(notificationId);
        }

        // Peruutetaan laitteiden takuumuistutukset
        var deviceItems = await db.GetDeviceItemsAsync();

        foreach (var item in deviceItems)
        {
            int notificationId = NotificationHelper.GetNotificationId("Device", item.Id);

            NotificationHelper.CancelNotification(notificationId);
        }
    }


    // Ajastaa uudelleen kaikki huoltojen, remonttien ja laitteiden muistutukset

    public static async Task RescheduleAllAsync(DatabaseService db)
    {
        // Haetaan kaikki tallennetut huollot
        var maintenanceItems = await db.GetMaintenanceItemsAsync();

        // Käydään läpi kaikki huollot ja ajastetaan muistutukset
        foreach (var item in maintenanceItems)
        {
            int notificationId = NotificationHelper.GetNotificationId("Maintenance", item.Id);

            // Peruutetaan mahdollinen vanha ajastus
            NotificationHelper.CancelNotification(notificationId);

            // Jos muistutus ei ole päällä, siirrytään seuraavaan huoltoon
            if (!item.ShowReminder)
                continue;

            // Ilmoitus 14 päivää ennen seuraavaa huoltoa klo 9.00
            DateTime notificationDate =
                item.NextMaintenance.Date.AddDays(-14).AddHours(9);


            // Ajastetaan vain tulevaisuudessa oleva ilmoitus
            if (notificationDate > DateTime.Now)
            {
                NotificationHelper.ScheduleNotification(notificationId, "HomeHub – huoltomuistutus",
                    $"{item.Title}: seuraava huolto {item.NextMaintenance:dd.MM.yyyy}.",
                    notificationDate);
            }
        }


        // Haetaan kaikki tallennetut remontit
        var renovationItems = await db.GetRenovationItemsAsync();

        // Käydään läpi kaikki remontit ja ajastetaan muistutukset
        foreach (var item in renovationItems)
        {
            int notificationId = NotificationHelper.GetNotificationId("Renovation", item.Id);

            // Peruutetaan mahdollinen vanha ajastus
            NotificationHelper.CancelNotification(notificationId);

            // Jos muistutus ei ole päällä tai muistutuspäivä ei ole asetettu, siirrytään seuraavaan remonttiin
            if (!item.ShowReminder || !item.ReminderDate.HasValue)
                continue;

            // Ilmoitus valittuna muistutuspäivänä klo 9.00
            DateTime notificationDate =
                item.ReminderDate.Value.Date.AddHours(9);

            // Ajastetaan vain tulevaisuudessa oleva ilmoitus
            if (notificationDate > DateTime.Now)
            {
                NotificationHelper.ScheduleNotification(notificationId, "HomeHub – remonttimuistutus",
                    $"{item.Title}: remontin muistutuspäivä {item.ReminderDate.Value:dd.MM.yyyy}.",
                    notificationDate);
            }
        }


        // Haetaan kaikki tallennetut laitteet
        var deviceItems = await db.GetDeviceItemsAsync();

        // Käydään läpi kaikki laitteet ja ajastetaan muistutukset
        foreach (var item in deviceItems)
        {
            int notificationId = NotificationHelper.GetNotificationId("Device", item.Id);

            // Peruutetaan mahdollinen vanha ajastus
            NotificationHelper.CancelNotification(notificationId);

            // Jos muistutus ei ole päällä, siirrytään seuraavaan laitteeseen
            if (!item.ShowReminder)
                continue;

            // Ilmoitus 14 päivää ennen takuun päättymistä klo 9.00
            DateTime notificationDate = item.WarrantyEndDate.Date.AddDays(-14).AddHours(9);

            // Ajastetaan vain tulevaisuudessa oleva ilmoitus
            if (notificationDate > DateTime.Now)
            {
                NotificationHelper.ScheduleNotification(
                    notificationId, "HomeHub – takuumuistutus",
                    $"{item.Name}: takuuaika päättyy {item.WarrantyEndDate:dd.MM.yyyy}.",
                    notificationDate);
            }
        }

    }
}
