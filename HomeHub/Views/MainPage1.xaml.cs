using HomeHub.Services;

namespace HomeHub;

public partial class MainPage1 : ContentPage
{

    private readonly DatabaseService _db;

    public MainPage1(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var reminders = await _db.GetMaintenanceRemindersAsync();

            RemindersBorder.IsVisible = reminders.Count > 0;

            RemindersCountLabel.Text =
                reminders.Count == 1
                    ? "1 ajankohtainen huolto"
                    : $"{reminders.Count} ajankohtaista huoltoa";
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
    private async void OpenMaintenance_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MaintenancePage));
    }

    // Siirryt‰‰n remontteihin
    private async void OpenRenovations_Tapped(
    object sender,
    TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RenovationPage));
    }

    // Siirryt‰‰n laitteisiin
    private async void OpenDevices_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DevicePage));
    }

    // Siirryt‰‰n asiakirjoihin
    private async void OpenDocuments_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DocumentPage));
    }

    // Siirryt‰‰n kodin tietoihin
    private async void OpenHomeDetails_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HomeDetailsPage));
    }

    // Siirryt‰‰n muistutuksiin
    private async void OpenReminders_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RemindersPage));
    }
}