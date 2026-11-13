using Android.App;
using Android.Content;

namespace HomeHub.Platforms.Android;

[BroadcastReceiver(Enabled = true, Exported = false)]
public class ReminderReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (intent == null)
            return;

        // Luetaan ajastetun muistutuksen tiedot
        string title = intent.GetStringExtra("title") ?? "HomeHub-muistutus";

        string message = intent.GetStringExtra("message")
            ?? "Sinulla on ajankohtainen muistutus.";

        int notificationId = intent.GetIntExtra("notificationId", 1001);


        NotificationHelper.ShowNotification(
            title,
            message,
            notificationId);
    }
}
