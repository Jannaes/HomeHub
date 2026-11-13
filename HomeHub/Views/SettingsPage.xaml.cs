
using HomeHub.ViewModels;

namespace HomeHub.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
        AppVersionLabel.Text = $"Versio {AppInfo.Current.VersionString}";
    }

    // Avataan Androidin HomeHub-ilmoitusasetukset
    private async void OpenNotificationSettings_Clicked(object sender, EventArgs e)
    {

        
#if ANDROID
        var context = Android.App.Application.Context;

        var intent = new Android.Content.Intent(Android.Provider.Settings.ActionApplicationDetailsSettings);

        intent.SetData(Android.Net.Uri.Parse($"package:{context.PackageName}"));

        intent.AddFlags(Android.Content.ActivityFlags.NewTask);

        context.StartActivity(intent);
#else
        await DisplayAlertAsync(
            "Ilmoitusasetukset",
            "Tämä toiminto on käytettävissä Androidissa.",
            "OK");
#endif
    }
}
