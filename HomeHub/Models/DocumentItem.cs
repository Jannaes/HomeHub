using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace HomeHub.Models;

public class DocumentItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Asiakirjan käyttäjälle näkyvä nimi
    public string Title { get; set; } = "";

    // Asiakirjan lisätiedot
    public string Description { get; set; } = "";

    // Alkuperäisen tiedoston nimi
    public string FileName { get; set; } = "";

    // Sovellukseen kopioidun tiedoston sijainti
    public string FilePath { get; set; } = "";

    // Tiedoston tyyppi, esim. application/pdf tai image/jpeg
    public string ContentType { get; set; } = "";

    // Asiakirjan lisäyspäivä
    public DateTime AddedDate { get; set; } = DateTime.Now;

    // Mihin asiakirja liittyy: Device, Renovation, Maintenance
    public string RelatedItemType { get; set; } = "";

    // Liitetyn laitteen/remontin/huollon Id
    public int RelatedItemId { get; set; }
}
