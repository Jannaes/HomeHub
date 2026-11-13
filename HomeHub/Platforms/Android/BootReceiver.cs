using Android.App;
using Android.Content;
using HomeHub.Services;

namespace HomeHub.Platforms.Android;

[BroadcastReceiver(
    Enabled = true,
    Exported = true)]
[IntentFilter(new[] { Intent.ActionBootCompleted })]
public class BootReceiver : BroadcastReceiver
{
    public override void OnReceive(
        Context? context,
        Intent? intent)
    {
        if (intent?.Action != Intent.ActionBootCompleted)
            return;

        // Pidetään vastaanottaja käynnissä
        // asynkronisen tietokantatyön ajan.
        var pendingResult = GoAsync();

        _ = Task.Run(async () =>
        {
            try
            {
                var db = new DatabaseService();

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
