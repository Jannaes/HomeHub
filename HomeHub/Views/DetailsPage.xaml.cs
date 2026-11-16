using HomeHub.ViewModels;
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

[QueryProperty(nameof(ItemId), "itemId")]
public partial class DetailsPage : ContentPage
{
    private readonly DatabaseService _db;
    private MaintenanceItem? _item;

    // Est‰‰ p‰iv‰m‰‰rien muuttumisen tietoja ladattaessa
    private bool _isInitializing = true;

    // Shell asettaa t‰m‰n navigoinnin yhteydess‰
    public string ItemId { get; set; } = "";

    public DetailsPage(DatabaseService db, MaintenanceViewModel maintenanceViewModel)
    {
        InitializeComponent();

        _db = db;
        BindingContext = maintenanceViewModel;
    }

    // TƒMƒ KUTSUTAAN, KUN SIVU AVAUTUU
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!int.TryParse(ItemId, out int id))
        {
            await DisplayAlertAsync(
                "Virhe",
                "Huollon tunniste puuttuu.",
                "OK");

            await Shell.Current.GoToAsync("..");
            return;
        }

        try
        {
            _item = await _db.GetMaintenanceItemAsync(id);

            if (_item == null)
            {
                await DisplayAlertAsync(
                    "Virhe",
                    "Huoltoa ei lˆytynyt.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            // Asetetaan valittu huoltokohde ViewModeliin, jotta Delete-komento tiet‰‰, mit‰ poistaa
            if (BindingContext is MaintenanceViewModel viewModel)
            {
                viewModel.SelectedMaintenance = _item;
            }

            _isInitializing = true;

            TitleEntry.Text = _item.Title;
            LastMaintenancePicker.Date = _item.LastMaintenance;
            NextMaintenancePicker.Date = _item.NextMaintenance;
            NotesEditor.Text = _item.Notes;
            ShowReminderCheckBox.IsChecked = _item.ShowReminder;

            IntervalPicker.SelectedIndex =
                GetIntervalSelectedIndex(
                    _item.MaintenanceIntervalMonths);

            // Ladataan t‰h‰n huoltoon liitetyt asiakirjat.
            var documents = await _db.GetDocumentsForItemAsync(
                "Maintenance", _item.Id);

            DocumentsCollectionView.ItemsSource = documents
                .OrderByDescending(d => d.AddedDate)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Huollon lataaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
        finally
        {
            _isInitializing = false;
        }
    }

    // Est‰‰ automaattisen p‰iv‰m‰‰r‰laskennan tapahtumien ketjuttumisen
    private bool _isCalculating;

    // Muuntaa Pickerin valinnan kuukausiksi
    private int GetMaintenanceIntervalMonths()
    {
        return IntervalPicker.SelectedIndex switch
        {
            0 => 3,
            1 => 6,
            2 => 12,
            3 => 24,
            4 => 36,
            5 => 48,
            _ => 0
        };
    }

    // Muuntaa tallennetun huoltov‰lin Pickerin indeksiksi
    private int GetIntervalSelectedIndex(int months)
    {
        return months switch
        {
            3 => 0,
            6 => 1,
            12 => 2,
            24 => 3,
            36 => 4,
            48 => 5,
            _ => -1
        };
    }

    // Kun k‰ytt‰j‰ muuttaa huoltov‰li‰
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (_isInitializing || LastMaintenancePicker == null)
            return;

        int months = GetMaintenanceIntervalMonths();

        if (months == 0)
            return;

        _isCalculating = true;

        try
        {
            NextMaintenancePicker.Date = (LastMaintenancePicker.Date ?? DateTime.Today).AddMonths(months);
        }
        finally
        {
            _isCalculating = false;
        }
    }

    // Kun k‰ytt‰j‰ muuttaa edellisen huollon p‰iv‰m‰‰r‰‰, p‰ivitet‰‰n seuraavan huollon p‰iv‰m‰‰r‰
    private void LastMaintenancePickerChanged(object sender, DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);

    }

    // Jos k‰ytt‰j‰ muuttaa seuraavan huollon p‰‰ttymisp‰iv‰‰, tyhjennet‰‰n huoltov‰lin valinta
    private void NextMaintenancePickerChanged(object sender, DateChangedEventArgs e)
    {
        // ƒl‰ tyhjenn‰ huoltov‰li‰, kun tietoja ladataan
        // tai seuraavaa huoltop‰iv‰‰ lasketaan automaattisesti.
        if (_isInitializing || _isCalculating)
            return;

        IntervalPicker.SelectedIndex = -1;
    }


    // Tallennuspainike
    private async void Save_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Anna huoltokohteen nimi.",
                "OK");
            return;
        }

        _item.Title = TitleEntry.Text.Trim();
        _item.LastMaintenance = LastMaintenancePicker.Date ?? DateTime.Today;
        _item.NextMaintenance = NextMaintenancePicker.Date ?? DateTime.Today;
        _item.Notes = NotesEditor.Text ?? "";
        _item.MaintenanceIntervalMonths =
            GetMaintenanceIntervalMonths();
        _item.ShowReminder = ShowReminderCheckBox.IsChecked;

        try
        {
            await _db.UpdateMaintenanceItemAsync(_item);

            // Androidissa ajastetaan ilmoitus, jos k‰ytt‰j‰ on valinnut muistutuksen
#if ANDROID
            int notificationId =
                HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                    "Maintenance", _item.Id);

            // Peruutetaan mahdollinen aikaisempi ajastus
            HomeHub.Platforms.Android.NotificationHelper.CancelNotification(
                notificationId);

            if (_item.ShowReminder)
            {
                // Ilmoitus 14 p‰iv‰‰ ennen seuraavaa huoltoa klo 9.00
                DateTime notificationDate =
                    _item.NextMaintenance.Date.AddDays(-14).AddHours(9);


                // Ajastetaan vain tulevaisuudessa oleva ilmoitus
                if (notificationDate > DateTime.Now)
                {
                    HomeHub.Platforms.Android.NotificationHelper.ScheduleNotification(
                        notificationId,
                        "HomeHub ñ huoltomuistutus",
                        $"{_item.Title}: seuraava huolto {_item.NextMaintenance:dd.MM.yyyy}.",
                        notificationDate);
                }
            }
#endif

            // Palataan huoltolistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Tallennus ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Asiakirjan avaaminen, kun k‰ytt‰j‰ napauttaa sit‰

    private async void Document_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not DocumentItem document)
        {
            System.Diagnostics.Debug.WriteLine(
                "Document_Tapped: Asiakirjan tietoja ei saatu.");
            return;
        }

        System.Diagnostics.Debug.WriteLine(
            $"Document_Tapped: Avataan asiakirja {document.Id}");

        try
        {
            await Shell.Current.GoToAsync(
                $"{nameof(DocumentDetailsPage)}?itemId={document.Id}");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Asiakirjan tietosivun avaaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }


    // Kun k‰ytt‰j‰ klikkaa "Lis‰‰ asiakirja" -painiketta, avataan asiakirjan lis‰yssivu
    private async void AddDocument_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(AddingDocumentPage)}?relatedType=Maintenance&relatedId={_item.Id}");
    }

    // Peruuta-painike
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
