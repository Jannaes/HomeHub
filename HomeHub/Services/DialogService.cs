namespace HomeHub.Services;

public class DialogService
{
    // varmistaa, että käyttäjä haluaa poistaa huollon
    public async Task<bool> ConfirmDeleteAsync(string title)
    {
        return await Shell.Current.DisplayAlertAsync(
            "Poista huolto",
            $"Haluatko varmasti poistaa huollon '{title}'?",
            "Poista",
            "Peruuta");
    }

    // Varmistaa kodin tietojen poistamisen
    public async Task<bool> ConfirmDeleteHomeAsync()
    {
        return await Shell.Current.DisplayAlertAsync(
            "Poista kodin tiedot",
            "Haluatko varmasti poistaa kodin perustiedot? " +
            "Huollot, remontit, laitteet ja asiakirjat säilyvät.",
            "Poista",
            "Peruuta");
    }
}

