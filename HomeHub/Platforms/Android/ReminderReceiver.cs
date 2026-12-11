using Android.App;
using Android.Content;

namespace HomeHub.Platforms.Android;

// BroadcastReceiver, joka vastaanottaa ajastetut muistutusilmoitukset
[BroadcastReceiver(Enabled = true, Exported = false)]
public class ReminderReceiver : BroadcastReceiver
{
    // Vastaanotetaan ajastettu muistutusilmoitus
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (intent == null)
            return;

        // Luetaan ajastetun muistutuksen tiedot
        string title = intent.GetStringExtra("title") ?? "HomeHub-muistutus";

        string message = intent.GetStringExtra("message")
            ?? "Sinulla on ajankohtainen muistutus.";

        int notificationId = intent.GetIntExtra("notificationId", 1001);

        // Näytetään ilmoitus puhelimessa
        NotificationHelper.ShowNotification(
            title,
            message,
            notificationId);
    }
}
