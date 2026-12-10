@"
# Moja Biblioteczka

Aplikacja wieloplatformowa (.NET MAUI) służąca do zarządzania domowym księgozbiorem, katalogowania przeczytanych pozycji, pobierania informacji o książkach z zewnętrznego API (Open Library) oraz śledzenia statystyk czytelniczych.

**Autor:** Jakub Feliciak

---

## Technologie i architektura

* **Framework:** .NET MAUI (C# / XAML)
* **Wzorzec architektoniczny:** MVVM (*Model – View – ViewModel*)
* **Integracje zewnętrzne:** Open Library API (`OpenLibraryService`)
* **Testy jednostkowe:** xUnit / NUnit (`Moja Biblioteczka.Tests`)

### Struktura projektu
* `Modele/` – modele danych (`Ksiazka.cs`)
* `Widoki/` – interfejs użytkownika w XAML (`ListaStrona`, `FormularzStrona`, `StatystykiStrona`)
* `ViewModele/` – logika prezentacji i powiązania danych (`ListaViewModel`, `FormularzViewModel`, `StatystykiViewModel`)
* `Serwisy/` – logika biznesowa, przechowywanie danych, walidacja oraz komunikacja z API (`MagazynKsiazek`, `OpenLibraryService`, `Statystyki`, `WalidatorKsiazki`)
* `Moja Biblioteczka.Tests/` – testy jednostkowe logiki i walidacji

---

## Instrukcja uruchomienia

### Wymagania wstępne
* **Visual Studio 2022 / 2026** z zainstalowanym obciążeniem **Programowanie aplikacji wieloplatformowych .NET (.NET MAUI)**
* **.NET SDK** (zgodny z wersją w pliku `Moja Biblioteczka.csproj`)
* Emulator Androida lub włączony tryb dewelopera w systemie Windows (dla celu `Windows Machine`)

### Kroki uruchomienia
1. **Sklonuj repozytorium:**
   ```bash
   git clone https://github.com/Felixolol/Moja-biblioteczka
   ```
2. **Otwórz rozwiązanie:**
   Przejdź do folderu `Moja Biblioteczka` i otwórz plik `Moja Biblioteczka.slnx` w programie Visual Studio.
3. **Przywróć pakiety NuGet:**
   Visual Studio automatycznie przywróci pakiety przy otwieraniu projektu.
4. **Wybierz urządzenie docelowe i uruchom:**
   Na górnym pasku wybierz platformę (np. **Windows Machine** lub **Android Emulator**) i kliknij **Uruchom** (`F5`).

---

## Uruchamianie testów

1. W Visual Studio otwórz **Test -> Eksplorator testów** (`Ctrl + E, T`).
2. Kliknij **Uruchom wszystkie testy** (`Ctrl + R, V`).
3. Wszystkie testy z projektu `Moja Biblioteczka.Tests` powinny zakończyć się statusem **Zaliczony**.

---

## Dokumentacja
Pełna dokumentacja projektu znajduje się w pliku [`Feliciak_Jakub_Dokumentacja.pdf`](./Feliciak_Jakub_Dokumentacja.pdf).
