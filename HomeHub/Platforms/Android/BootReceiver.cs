using Android.App;
using Android.Content;
using HomeHub.Services;

namespace HomeHub.Platforms.Android;


[BroadcastReceiver(
    Enabled = true, Exported = true)]

// Tämä vastaanottaja käynnistyy, kun laite käynnistyy uudelleen, ja se varmistaa, että kaikki ajastetut muistutukset palautetaan
[IntentFilter(new[] { Intent.ActionBootCompleted })]
public class BootReceiver : BroadcastReceiver
{
    // Tämä metodi käynnistyy, kun laite käynnistyy uudelleen
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (intent?.Action != Intent.ActionBootCompleted)
            return;

        // Pidetään vastaanottaja käynnissä asynkronisen tietokantatyön ajan
        var pendingResult = GoAsync();

        _ = Task.Run(async () =>
        {
            try
            {
                // Tarkistetaan, onko palautus odottamassa tai kesken
                string appDataFolder = FileSystem.AppDataDirectory;

                // Tarkistetaan, onko "PendingRestore" tai "PendingRestore.tmp" -kansio olemassa
                bool restorePending = Directory.Exists(Path.Combine(appDataFolder, "PendingRestore")) ||
                                    Directory.Exists(Path.Combine(appDataFolder, "PendingRestore.tmp"));

                // Palautus odottaa tai on kesken. Muistutukset päivitetään palautuksen valmistuttua.
                if (restorePending)
                { 
                    return;
                }

                // Luodaan tietokantapalvelu ja palautetaan kaikki muistutukset
                var db = new DatabaseService();

                // Palautetaan kaikki muistutukset tietokannasta ja asetetaan ne uudelleen
                await ReminderScheduler.RescheduleAllAsync(db);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Muistutusten palautus epäonnistui: {ex}");
            }
            finally
            {
                pendingResult?.Finish();
            }
        });
    }
}
