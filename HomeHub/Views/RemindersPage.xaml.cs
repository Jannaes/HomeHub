using HomeHub.Services;
using HomeHub.Models;

namespace HomeHub;

public partial class RemindersPage : ContentPage
{
    private readonly DatabaseService _db;

    public RemindersPage(DatabaseService db)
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

            RemindersCollectionView.ItemsSource = reminders;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Muistutusten lataaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }

    // Avataan muistutukseen liittyvän huollon tiedot
    private async void Reminder_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border &&
            border.BindingContext is MaintenanceItem item)
        {
            await Shell.Current.GoToAsync(
                $"{nameof(DetailsPage)}?itemId={item.Id}");
        }
    }
}