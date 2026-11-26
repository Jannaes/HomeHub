using CommunityToolkit.Mvvm.ComponentModel;
using HomeHub.Models;
using HomeHub.Services;
using System.Collections.ObjectModel;

namespace HomeHub.ViewModels;

public partial class DocumentViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    // Asiakirjat, jotka näytetään käyttöliittymässä
    public ObservableCollection<DocumentItem> DocumentItems { get; } = new();

    // Konstruktorissa otetaan vastaan DatabaseService-olio ja alustetaan kenttä
    public DocumentViewModel(DatabaseService db)
    {
        _db = db;
    }

    // Ladataan kaikki tietokantaan tallennetut asiakirjat
    public async Task LoadDocumentsAsync()
    {
        var documents = await _db.GetDocumentItemsAsync();

        DocumentItems.Clear();

        foreach (var document in documents.OrderByDescending(d => d.AddedDate))
        {
            DocumentItems.Add(document);
        }
    }
}

