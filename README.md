# Klinika weterynaryjna

Desktopowa aplikacja biznesowa do obsługi kliniki weterynaryjnej: rejestr właścicieli i ich zwierząt, wizyty, wykonane usługi, recepty oraz słowniki (gatunki, weterynarze, leki, cennik usług).

## Technologie

- C# / .NET 10
- .NET MAUI (Windows), nawigacja Shell
- Entity Framework Core 10 (podejście Code First)
- SQL Server (domyślnie LocalDB)
- LINQ
- wzorzec MVVM

## Funkcje

- Menu boczne z nawigacją do wszystkich widoków.
- Przeglądanie tabel słownikowych: właściciele, gatunki, weterynarze, leki, usługi.
- Dodawanie rekordów do tabel słownikowych przez formularze z walidacją danych (pola wymagane, format liczb, unikalność nazwy gatunku i numeru PWZ).
- Przeglądanie tabel powiązanych z danymi z tabel nadrzędnych:
  - zwierzęta (gatunek, właściciel, liczba wizyt),
  - wizyty (zwierzę, gatunek, właściciel, weterynarz, status, wartość usług),
  - usługi wykonane na wizytach (data wizyty, zwierzę, usługa, wartość),
  - recepty (wizyta, zwierzę, właściciel, weterynarz, lek, koszt).

## Model danych

| Tabela | Klucze obce | Opis |
|---|---|---|
| Wlasciciele | – | klienci kliniki |
| Gatunki | – | słownik gatunków zwierząt |
| Weterynarze | – | lekarze (unikalny numer PWZ) |
| Leki | – | leki z ceną opakowania |
| Uslugi | – | cennik usług |
| Zwierzeta | Wlasciciele, Gatunki | pacjenci |
| Wizyty | Zwierzeta, Weterynarze | wizyty ze statusem |
| PozycjeWizyt | Wizyty, Uslugi | usługi wykonane na wizycie |
| Recepty | Wizyty, Leki | leki przepisane na wizycie |

Kwoty są przechowywane jako `decimal(10,2)`. Pełny schemat SQL: [`schemat.sql`](schemat.sql).

## Struktura projektu

| Ścieżka | Zawartość |
|---|---|
| `Models/` | klasy encji (jedna klasa = jedna tabela) |
| `Data/KlinikaDbContext.cs` | kontekst EF Core: tabele, relacje, konfiguracja kolumn |
| `Data/DaneStartowe.cs` | dane przykładowe wpisywane do pustej bazy |
| `ViewModels/Abstract/` | klasy bazowe: `KolekcjaViewModel<T>` (listy), `ObiektViewModel` (formularze) |
| `ViewModels/ItemViewModel/` | modele wierszy dla list tabel z kluczami obcymi |
| `ViewModels/` | ViewModele list i formularzy |
| `Views/` | widoki XAML list i formularzy |
| `AppShell.xaml(.cs)` | menu i rejestracja tras nawigacji |
| `MauiProgram.cs` | konfiguracja aplikacji, połączenie z bazą, rejestracja usług (DI) |

## Uruchomienie

Wymagania: Visual Studio z obsługą .NET 10 oraz obciążeniami „Programowanie aplikacji wieloplatformowych .NET (.NET MAUI)” oraz „Magazynowanie i przetwarzanie danych” (SQL Server LocalDB).

1. Otwórz `KlinikaWeterynaryjna.csproj` w Visual Studio.
2. Wybierz cel **Windows Machine** i uruchom (F5).
3. Przy pierwszym uruchomieniu aplikacja tworzy bazę `KlinikaWeterynaryjna` i wypełnia ją danymi przykładowymi.

Aby użyć innego serwera SQL, zmień `ConnectionString` w `MauiProgram.cs`, np.:

```csharp
@"Server=NAZWA_SERWERA;Database=KlinikaWeterynaryjna;Trusted_Connection=True;TrustServerCertificate=True;";
```

`EnsureCreated` nie aktualizuje istniejącej bazy. Po zmianie modelu należy usunąć bazę i uruchomić aplikację ponownie.
