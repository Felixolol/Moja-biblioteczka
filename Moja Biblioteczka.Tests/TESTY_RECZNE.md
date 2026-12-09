# Scenariusze testów ręcznych – Moja Biblioteczka

**Środowisko:** emulator Android / Windows Machine, aplikacja zainstalowana od zera (pusta biblioteczka).

| # | Scenariusz | Kroki | Oczekiwany wynik |
|---|-----------|-------|------------------|
| 1 | Dodanie książki | 1. Zakładka **Książki** → widoczny napis „Brak wpisów – dodaj pierwszy”.<br>2. Kliknij **Dodaj książkę**.<br>3. Wpisz Tytuł „Lalka”, Autor „Prus”, Status „Czytam”, Ocena „4”, Notatka „Klasyka”.<br>4. Kliknij **Zapisz**. | Powrót do listy. Napis „Brak wpisów” znika, na liście jest „Lalka / Prus / Czytam”. Przycisk **Usuń** nie był widoczny w formularzu dodawania. |
| 2 | Walidacja formularza | 1. **Dodaj książkę** → od razu **Zapisz**.<br>2. Wpisz tylko Tytuł, **Zapisz**.<br>3. Uzupełnij Autora, wpisz Ocenę „7”, **Zapisz**.<br>4. Zmień Ocenę na „abc”, potem na „0”, potem na „5”, za każdym razem **Zapisz**. | 1: czerwone „Tytuł jest wymagany” i „Autor jest wymagany”, formularz zostaje.<br>2: znika błąd tytułu, zostaje błąd autora.<br>3–4: „Ocena musi być liczbą od 1 do 5” dla „7”, „abc” i „0”; ocena „5” zapisuje książkę i wraca do listy. Pusta ocena jest dozwolona. |
| 3 | Edycja i usuwanie | 1. Na liście kliknij książkę „Lalka”.<br>2. Sprawdź, czy formularz ma wypełnione dane, a przycisk **Usuń** jest widoczny.<br>3. Zmień Status na „Przeczytana”, **Zapisz**.<br>4. Wejdź ponownie w książkę i kliknij **Usuń**. | Dane w formularzu zgadzają się z zapisanymi. Po zapisie lista pokazuje status „Przeczytana” (nadal 1 wpis, bez duplikatu). Po **Usuń** powrót do listy i napis „Brak wpisów”. |
| 4 | Statystyki | 1. Dodaj 4 książki: 2× Przeczytana (oceny 4 i 5), 1× Czytam (bez oceny), 1× Do przeczytania.<br>2. Przejdź do zakładki **Statystyki**. | „Przeczytane: 2”, „Czytam: 1”, „Do przeczytania: 1”, „Średnia ocena: 4,5” (książka bez oceny nie wlicza się do średniej). Po usunięciu wszystkich książek: same zera. |
| 5 | Trwałość danych i imienia | 1. W zakładce **Statystyki** wpisz imię „Ola”.<br>2. Dodaj książkę.<br>3. Całkowicie zamknij aplikację (usuń z ostatnich) i uruchom ponownie. | Po restarcie w polu imienia nadal „Ola”, a dodana książka jest na liście i w statystykach. |
