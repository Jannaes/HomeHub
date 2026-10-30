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
        if (sender is not Border border ||
            border.BindingContext is not DocumentItem document)
        {
            return;
        }

        await Shell.Current.GoToAsync(
            $"{nameof(DocumentDetailsPage)}?itemId={document.Id}");

    }

}
