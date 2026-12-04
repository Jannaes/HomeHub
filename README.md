# HomeHub – Kodin kansio

HomeHub on .NET MAUI -teknologialla toteutettu Android-mobiilisovellus kodin tietojen, kunnossapidon, remonttien, laitteiden ja asiakirjojen hallintaan.

Sovelluksen tavoitteena on helpottaa kodin ylläpitoa kokoamalla tärkeät tiedot yhteen paikkaan.

## Ominaisuudet

- Kodin perustietojen hallinta
- Huoltojen ja remonttien hallinta
- Laitteiden ja takuutietojen tallentaminen
- Asiakirjojen tallentaminen ja liittäminen kohteisiin
- Automaattiset muistutusilmoitukset
- Ajankohtaisten muistutusten tarkastelu
- ZIP-varmuuskopiointi ja tietojen palauttaminen
- Tietojen siirtäminen toiselle Android-laitteelle

## Kuvakaappauksia sovelluksen sivuista
<img width="391" height="655" alt="image" src="https://github.com/user-attachments/assets/b3e06364-2a8f-4d5a-92e4-df1b76e818be" />

<img width="392" height="628" alt="image" src="https://github.com/user-attachments/assets/2fdd4f49-a8e2-4d20-874f-602eaccbaf9c" />

<img width="386" height="743" alt="image" src="https://github.com/user-attachments/assets/9cde0c60-8f48-4c2a-84f2-f5021f7ab36d" />

<img width="386" height="475" alt="image" src="https://github.com/user-attachments/assets/26d1e5af-839d-4464-bc89-66d4320f68e7" />


## Käytetyt teknologiat

- .NET MAUI 10
- C#
- XAML
- SQLite ja sqlite-net-pcl
- MVVM ja CommunityToolkit.Mvvm
- MAUI Shell
- Android AlarmManager
- Visual Studio 2026

## Sovelluksen rakenne

- **Models:** Sovelluksen tietomallit
- **Views:** Käyttöliittymäsivut
- **ViewModels:** Käyttöliittymän toimintalogiikka
- **Services:** Tietokannan käsittely ja varmuuskopiointi
- **Platforms/Android:** Android-kohtaiset muistutustoiminnot

## Tietojen tallennus

Sovellus tallentaa tiedot paikalliseen SQLite-tietokantaan ja asiakirjat sovelluksen omaan tiedostokansioon. Sovellus ei edellytä erillistä pilvitietokantaa tai käyttäjätiliä.

## Varmuuskopiointi

Käyttäjä voi luoda ZIP-varmuuskopion, joka sisältää tietokannan ja tallennetut asiakirjat. Varmuuskopio voidaan siirtää esimerkiksi Google Driven kautta toiselle laitteelle.

Palautus korvaa sovelluksen nykyiset tiedot. Ennen palauttamista nykyisistä tiedoista luodaan automaattinen turvakopio.

## Testaus

Sovellusta on testattu Android-emulaattoreilla. Testauksessa on tarkistettu muun muassa tietojen tallentaminen, muokkaaminen, poistaminen, varmuuskopiointi, 
tietojen palauttaminen, palautuksen virheenkäsittely ja muistutusajastukset.

## Projektin toteutus

HomeHub on toteutettu osana ohjelmistokehityksen opiskelua. 
