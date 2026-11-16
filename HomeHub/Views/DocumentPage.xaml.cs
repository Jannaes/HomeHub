using System.Threading.Tasks;
using HomeHub.ViewModels;
using HomeHub.Models;

namespace HomeHub;

public partial class DocumentPage : ContentPage
{
    private readonly DocumentViewModel _viewModel;

    public DocumentPage(DocumentViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        // Yhdistet‰‰n XAML-n‰kym‰ ViewModeliin
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Haetaan asiakirjat tietokannasta
        await _viewModel.LoadDocumentsAsync();
    }


    // Asiakirjan lis‰ys
    private async void AddDocument_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddingDocumentPage));
    }


    // Asiakirjan tietosivun avaaminen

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


}
