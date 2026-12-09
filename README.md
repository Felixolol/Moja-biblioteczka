# Moja Biblioteczka

Aplikacja mobilna napisana w **.NET MAUI** do prowadzenia osobistej biblioteczki.
Pozwala zapisywać książki, oznaczać postęp czytania, oceniać je i oglądać proste statystyki.

## Funkcje

- **Lista książek** – wyświetla tytuł, autora i status każdej książki; komunikat, gdy lista jest pusta.
- **Dodawanie i edycja** – formularz z polami: tytuł, autor, status, ocena (1–5) i notatka.
- **Usuwanie** – przycisk dostępny przy edycji istniejącej książki.
- **Walidacja** – tytuł i autor są wymagane, ocena może być pusta albo liczbą od 1 do 5; błędy są pokazywane pod polami.
- **Statusy** – „Do przeczytania”, „Czytam”, „Przeczytana”.
- **Statystyki** – liczba książek w każdym statusie i średnia ocena (książki bez oceny są pomijane).
- **Imię użytkownika** – zapamiętywane w ustawieniach aplikacji (`Preferences`).
- **Trwałe dane** – książki zapisywane w lokalnym pliku JSON.

## Wymagania

- .NET SDK 10 z zainstalowanym workloadem **.NET MAUI**
- Visual Studio z obsługą .NET MAUI (lub `dotnet` CLI)
- Dla wybranej platformy: emulator/urządzenie Android, symulator iOS, macOS (Mac Catalyst) albo Windows 10 (build 17763+)

Zależności NuGet:

| Pakiet | Wersja |
| --- | --- |
| Microsoft.Maui.Controls | 10.0.20 |
| CommunityToolkit.Mvvm | 8.4.2 |
| Microsoft.Extensions.Logging.Debug | 10.0.1 |

## Uruchomienie

```bash
git clone <adres-repozytorium>
cd <folder-repozytorium>
dotnet workload install maui
dotnet build "Moja Biblioteczka/Moja Biblioteczka.csproj" -f net10.0-android
```

Najwygodniej otworzyć plik `Moja Biblioteczka.slnx` w Visual Studio, wybrać platformę docelową i uruchomić projekt (F5).

Dostępne platformy docelowe: `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, `net10.0-windows10.0.19041.0` (iOS i Mac Catalyst tylko poza Linuksem, Windows tylko na Windowsie).

## Architektura

Aplikacja używa wzorca **MVVM** (CommunityToolkit.Mvvm) i wstrzykiwania zależności (`MauiProgram`).

```
Moja Biblioteczka/
├── Modele/          Ksiazka – model danych i stałe statusów
├── Serwisy/
│   ├── MagazynKsiazek.cs      zapis i odczyt książek z pliku JSON
│   ├── WalidatorKsiazki.cs    klasa Walidator – sprawdzanie pól formularza
│   ├── Statystyki.cs          liczenie statusów i średniej oceny
│   └── OpenLibraryService.cs  pobieranie tytułu i autora z Open Library po ISBN
├── ViewModele/      ListaViewModel, FormularzViewModel, StatystykiViewModel
├── Widoki/          ListaStrona, FormularzStrona, StatystykiStrona (XAML)
├── AppShell.xaml    nawigacja: zakładki „Książki” i „Statystyki”
├── MauiProgram.cs   rejestracja serwisów, ViewModeli i stron
└── Platforms/       kod specyficzny dla Android, iOS, Mac Catalyst, Windows
```

### Przepływ danych

1. `ListaStrona` przy każdym wyświetleniu odświeża listę z `MagazynKsiazek`.
2. Kliknięcie książki otwiera `FormularzStrona` z parametrem `Id` (nawigacja Shell); „Dodaj książkę” otwiera pusty formularz.
3. `FormularzViewModel` waliduje pola przez `Walidator`, zapisuje książkę w `MagazynKsiazek` i wraca do listy.
4. `StatystykiViewModel` przelicza statystyki na podstawie aktualnej zawartości magazynu.

### Przechowywanie danych

- Książki: plik `ksiazki.json` w folderze `FileSystem.AppDataDirectory` (prywatny folder aplikacji).
- Imię użytkownika: `Preferences` pod kluczem `imie`.

## Stan projektu

- `OpenLibraryService` jest zaimplementowany, ale **nie jest jeszcze podłączony** do interfejsu (brak pola ISBN w formularzu i rejestracji w DI).
- Szablonowy `MainPage` z projektu startowego nie jest używany przez aplikację.
- Projekt testów xUnit i scenariusze testów ręcznych – do dodania.

## Zrzuty ekranu

<!-- Dodaj zrzuty do folderu docs/screenshots i odkomentuj:
![Lista książek](docs/screenshots/lista.png)
![Formularz](docs/screenshots/formularz.png)
![Statystyki](docs/screenshots/statystyki.png)
-->

_Do uzupełnienia._
