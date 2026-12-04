using HomeHub.Services;
using Microsoft.Maui.ApplicationModel;
using HomeHub.Views;

namespace HomeHub;

public partial class MainPage1 : ContentPage
{
    // Pyydet‰‰n k‰ytt‰j‰lt‰ lupa l‰hett‰‰ ilmoituksia
    private async Task RequestNotificationPermissionAsync()
    {
#if ANDROID
        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            var status = await Permissions.CheckStatusAsync<
                HomeHub.Platforms.Android.NotificationPermission>();

            if (status != PermissionStatus.Granted)
            {
                await Permissions.RequestAsync<
                    HomeHub.Platforms.Android.NotificationPermission>();
            }
        }
#endif
    }


    private readonly DatabaseService _db;

    public MainPage1(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Pyydet‰‰n k‰ytt‰j‰lt‰ lupa l‰hett‰‰ ilmoituksia
        await RequestNotificationPermissionAsync();


        // Huoltojen, remonttien ja laitteiden muistutusten ajastaminen
#if ANDROID
        // Ajastetaan kaikki muistutukset uudelleen, jotta ne n‰kyv‰t ilmoituksina
        await HomeHub.Platforms.Android.ReminderScheduler.RescheduleAllAsync(_db);
#endif

        try
        {
            // Haetaan huoltojen muistutukset
            var maintenancereminders = await _db.GetMaintenanceRemindersAsync();

            // Haetaan remonttien muistutukset
            var renovationreminders = await _db.GetRenovationRemindersAsync();

            //Haetaan laitteiden muistutukset
            var devicereminders = await _db.GetDeviceRemindersAsync();

            // Lasketaan muistutusten kokonaism‰‰r‰
            int reminderCount = maintenancereminders.Count + renovationreminders.Count + devicereminders.Count;

            // N‰ytet‰‰n kortti vain, jos muistutuksia on
            RemindersBorder.IsVisible = reminderCount > 0;

            RemindersCountLabel.Text = reminderCount == 1
                    ? "1 ajankohtainen muistutus"
                    : $"{reminderCount} ajankohtaista muistutusta";

        }
        catch (Exception ex)
        {
            RemindersBorder.IsVisible = false;

            await DisplayAlertAsync(
                "Virhe",
                $"Muistutusten lataaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }


    // Siirryt‰‰n huoltoihin
    private async void OpenMaintenance_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MaintenancePage));
    }

    // Siirryt‰‰n remontteihin
    private async void OpenRenovations_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RenovationPage));
    }

    // Siirryt‰‰n laitteisiin
    private async void OpenDevices_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DevicePage));
    }

    // Siirryt‰‰n asiakirjoihin
    private async void OpenDocuments_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DocumentPage));
    }

    // Siirryt‰‰n kodin tietoihin
    private async void OpenHomeDetails_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HomeDetailsPage));
    }

    // Siirryt‰‰n muistutuksiin
    private async void OpenReminders_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RemindersPage));
    }

    // Siirryt‰‰n asetuksiin
    private async void OpenSettings_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
}