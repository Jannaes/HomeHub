namespace HomeHub.Services;

public class DialogService
{
    // varmistaa, että käyttäjä haluaa poistaa huollon
    public async Task<bool> ConfirmDeleteAsync(string title)
    {
        return await Shell.Current.DisplayAlert(
            "Poista huolto",
            $"Haluatko varmasti poistaa huollon '{title}'?",
            "Poista",
            "Peruuta");
    }
}