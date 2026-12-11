using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;
using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;

namespace HomeHub.Platforms.Android;

public static class NotificationHelper
{
    // Ilmoituskanavan tunnus 
    private const string ChannelId = "homehub_reminders";

    // Näytetään ilmoitus puhelimessa
    public static void ShowNotification(string title, string message, int notificationId = 1001)
    {
        var context = global::Android.App.Application.Context;

        if (context == null)
            return;

        // Luodaan ilmoituskanava, jos laite tukee sitä
        CreateNotificationChannel(context);

        // Luodaan ilmoitus
        var builder = new NotificationCompat.Builder(context, ChannelId);

        builder.SetContentTitle(title);
        builder.SetContentText(message);
        builder.SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo);
        builder.SetAutoCancel(true);

        // Rakennetaan ilmoitus
        var notification = builder.Build();

        if (notification == null)
            return;

        // Näytetään ilmoitus
        var notificationManager = NotificationManagerCompat.From(context);

        if (notificationManager != null && notificationManager.AreNotificationsEnabled())
        {
            notificationManager.Notify(notificationId, notification);
        }
    }

    // Tarkistetaan, tukeeko laite ilmoituskanavia (Android 8.0 ja uudemmat)
    [SupportedOSPlatformGuard("android26.0")]
    private static bool SupportsNotificationChannels() =>
    OperatingSystem.IsAndroidVersionAtLeast(26);

    // Luodaan ilmoituskanava, jos laite tukee sitä
    private static void CreateNotificationChannel(Context context)
    {
        if (!SupportsNotificationChannels())
            return;

        var channel = new NotificationChannel(
            ChannelId,
            "HomeHub-muistutukset",
            NotificationImportance.Default)
        {
            Description = "Huoltojen, remonttien ja laitteiden muistutukset"
        };

        var manager = context.GetSystemService(
            Context.NotificationService) as NotificationManager;

        manager?.CreateNotificationChannel(channel);
    }

    // Luodaan yksilöllinen ilmoitustunnus muistutustyypin ja kohteen ID:n perusteella
    public static int GetNotificationId(string itemType, int itemId)
    {
        return itemType switch
        {
            "Maintenance" => 100000 + itemId,
            "Renovation" => 200000 + itemId,
            "Device" => 300000 + itemId,
            _ => throw new ArgumentException("Tuntematon muistutustyyppi.", nameof(itemType))
        };
    }

    // Ajastetaan ilmoitus tiettyyn ajankohtaan
    public static void ScheduleNotification(int notificationId, string title, string message, DateTime notificationDate)
    {
        var context = global::Android.App.Application.Context;

        if (context == null)
            return;

        // Luodaan viesti Androidin vastaanottajalle
        var intent = new Intent(context, typeof(ReminderReceiver));

        intent.PutExtra("title", title);
        intent.PutExtra("message", message);
        intent.PutExtra("notificationId", notificationId);

        var flags = PendingIntentFlags.UpdateCurrent;

        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            flags |= PendingIntentFlags.Immutable;
        }

        // Luodaan PendingIntent ilmoituksen ajastamista varten
        var pendingIntent = PendingIntent.GetBroadcast(
            context,
            notificationId,
            intent,
            flags);

        if (pendingIntent == null)
            return;

        // Muutetaan ajankohta Androidin käyttämään muotoon
        long triggerTime = new DateTimeOffset(notificationDate.ToLocalTime()).ToUnixTimeMilliseconds();

        var alarmManager = context.GetSystemService(Context.AlarmService) 
            as AlarmManager;

        if (alarmManager == null)
            return;

        // Ajastetaan ilmoitus ilman tarkkojen hälytysten erityislupaa myös laitteen ollessa lepotilassa
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            alarmManager.SetAndAllowWhileIdle(
                AlarmType.RtcWakeup,
                triggerTime,
                pendingIntent);
        }
        else
        {
            alarmManager.Set(
                AlarmType.RtcWakeup,
                triggerTime,
                pendingIntent);
        }
    }

    // Peruutetaan ajastettu ilmoitus
    public static void CancelNotification(int notificationId)
    {
        var context = global::Android.App.Application.Context;

        if (context == null)
            return;

        // Etsitään aiemmin ajastettu ilmoitus
        var intent = new Intent(context, typeof(ReminderReceiver));

        var flags = PendingIntentFlags.NoCreate;

        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            flags |= PendingIntentFlags.Immutable;
        }

        var pendingIntent = PendingIntent.GetBroadcast(
            context,
            notificationId,
            intent,
            flags);

        if (pendingIntent == null)
            return;

        // Peruutetaan ajastus
        var alarmManager = context.GetSystemService(Context.AlarmService) 
            as AlarmManager;

        alarmManager?.Cancel(pendingIntent);

        // Vapautetaan PendingIntent, jotta sitä ei voi käyttää uudelleen
        pendingIntent.Cancel();
    }
}
