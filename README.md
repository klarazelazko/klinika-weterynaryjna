# Klinika weterynaryjna – aplikacja .NET MAUI (lab 1 – lab 3)

Technologie: C#, .NET MAUI (.NET 10), Entity Framework Core 10, SQL Server (LocalDB), LINQ, wzorzec MVVM.

## Co jest gotowe
- **Lab 1:** baza danych z 9 tabel (5 bez kluczy obcych, 4 z kluczami obcymi) + menu boczne z nawigacją (Shell).
- **Lab 2:** wyświetlanie danych z 5 tabel bez kluczy obcych: Właściciele, Gatunki, Weterynarze, Leki, Usługi.
- **Lab 3:**
  - dodawanie danych do 5 tabel bez kluczy obcych: przycisk **„+ Dodaj”** nad każdą listą otwiera formularz (Zapisz / Anuluj, sprawdzanie danych),
  - wyświetlanie 4 tabel z kluczami obcymi z powiązaniami: **Zwierzęta, Wizyty, Usługi na wizytach, Recepty** (zamiast numerów Id widać np. imię i nazwisko właściciela, nazwę gatunku, lekarza, leku).

### Jak pokazać lab 3 prowadzącemu (2 minuty)
1. **Leki → „+ Dodaj”** → wpisz nazwę, wybierz postać z listy, cena `19,99` → **Zapisz lek**. Wracasz do listy i nowy lek już tam jest.
2. Pokaż walidację: **Gatunki → „+ Dodaj”** → wpisz `Pies` → Zapisz → komunikat „Gatunek "Pies" już jest w bazie”.
3. **Zwierzęta**: kolumny Gatunek i Właściciel pochodzą z innych tabel (klucze obce `GatunekId`, `WlascicielId`).
4. **Wizyty**: zwierzę, gatunek, właściciel, lekarz i suma za usługi – dane z 5 tabel w jednym wierszu.
5. Otwórz w SSMS tabelę `Leki` i pokaż, że dodany lek jest w bazie.

## Uruchomienie krok po kroku (Windows, Visual Studio)

### 1. Sprawdź, czy Visual Studio ma potrzebne składniki (raz)
1. Uruchom **Visual Studio Installer** (wpisz w menu Start).
2. Przy swojej wersji Visual Studio kliknij **Modyfikuj**.
3. Zaznacz obciążenia (workloads):
   - **Programowanie aplikacji wieloplatformowych .NET (.NET MAUI)**,
   - **Magazynowanie i przetwarzanie danych** (instaluje SQL Server LocalDB, czyli małą bazę SQL Server na Twoim komputerze).
4. Kliknij **Modyfikuj** i poczekaj na koniec instalacji.

### 2. Otwórz projekt
1. Rozpakuj `KlinikaWeterynaryjna.zip`, np. do `C:\Projekty\KlinikaWeterynaryjna`.
2. W Visual Studio: **Plik → Otwórz → Projekt/rozwiązanie** i wskaż plik `KlinikaWeterynaryjna.csproj`.
3. Poczekaj, aż Visual Studio pobierze pakiety NuGet (pasek stanu na dole; za pierwszym razem 1–3 minuty).

### 3. Uruchom
1. Na górnym pasku, obok zielonej strzałki, wybierz **Windows Machine** (jeśli jest tam „Android Emulator”, kliknij strzałkę obok i zmień: *Platforma docelowa frameworku → net10.0-windows…*, potem *Windows Machine*).
2. Kliknij zieloną strzałkę **▶ Windows Machine** (albo F5).
3. Przy pierwszym uruchomieniu aplikacja sama utworzy bazę `KlinikaWeterynaryjna` i wpisze przykładowe dane. Trwa to kilka sekund.
4. Klikaj pozycje w menu po lewej: każda lista pokazuje dane z innej tabeli.

### 4. Podgląd bazy (jak na wykładzie)
- **SSMS:** połącz się z serwerem `(localdb)\MSSQLLocalDB` (uwierzytelnianie Windows). Baza: `KlinikaWeterynaryjna` → *Tabele*.
- Albo w Visual Studio: **Widok → Eksplorator obiektów SQL Server** → `(localdb)\MSSQLLocalDB`.
- Diagram bazy w SSMS: rozwiń bazę → PPM na *Diagramy bazy danych* → *Nowy diagram* → zaznacz wszystkie tabele.

### 5. Na komputerze w laboratorium
W pliku `MauiProgram.cs` zmień tylko nazwę serwera w `ConnectionString`, np.:

```csharp
@"Server=C007-01;Database=KlinikaWeterynaryjna;Trusted_Connection=True;TrustServerCertificate=True;";
```

Nazwę serwera widać w oknie logowania SSMS. Bazy nie trzeba tworzyć ręcznie.

### Gdy coś nie działa
| Objaw | Co zrobić |
|---|---|
| Okienko „Błąd bazy danych” z tekstem *network-related…* lub *server was not found* | LocalDB nie działa. Otwórz **Widok → Terminal** i wpisz `sqllocaldb start MSSQLLocalDB`. Jeśli polecenie nie istnieje, wróć do kroku 1 (obciążenie „Magazynowanie i przetwarzanie danych”). |
| Błędy o Androidzie / iOS przy kompilacji | Upewnij się, że uruchamiasz **Windows Machine** (krok 3.1). |
| Zmieniłaś klasę w `Models`, a w bazie nie ma nowej kolumny | `EnsureCreated` nie aktualizuje istniejącej bazy. W SSMS usuń bazę `KlinikaWeterynaryjna` (PPM → Usuń, zaznacz „Zamknij istniejące połączenia”) i uruchom aplikację ponownie. |
| Listy są puste, brak błędu | Sprawdź w SSMS, czy tabele mają dane. Dane startowe wpisują się tylko, gdy tabela Wlasciciele jest pusta. |

## Struktura projektu (MVVM, jak na wykładzie)

| Folder / plik | Co zawiera | Warstwa |
|---|---|---|
| `Models/` | 9 klas encji – każda klasa = jedna tabela | Model |
| `Data/KlinikaDbContext.cs` | DbContext: lista tabel (DbSet), relacje, typy kolumn | dostęp do bazy |
| `Data/DaneStartowe.cs` | przykładowe rekordy wpisywane przy pierwszym uruchomieniu | dostęp do bazy |
| `ViewModels/Abstract/KolekcjaViewModel.cs` | wspólna klasa bazowa list: ładuje dane do `ObservableCollection` | ViewModel |
| `ViewModels/Abstract/ObiektViewModel.cs` | wspólna klasa bazowa formularzy: Zapisz/Anuluj, walidacja, obsługa błędów (lab 3) | ViewModel |
| `ViewModels/*ViewModel.cs` (liczba mnoga, np. `LekiViewModel`) | po jednej klasie na listę – tylko zapytanie LINQ | ViewModel |
| `ViewModels/*ViewModel.cs` (liczba pojedyncza, np. `LekViewModel`) | formularz dodawania: pola + `WalidujAsync` + `ZapiszAsync` (lab 3) | ViewModel |
| `ViewModels/ItemViewModel/*ForView.cs` | „wiersze do wyświetlania” tabel z kluczami obcymi (lab 3) | ViewModel |
| `Views/*View.xaml` (+ `.xaml.cs`) | listy (`LekiView`) i formularze (`LekView`) | View |
| `AppShell.xaml` | menu boczne | nawigacja |
| `AppShell.xaml.cs` | rejestracja tras formularzy dodawania (`Routing.RegisterRoute`) | nawigacja |
| `MauiProgram.cs` | połączenie z bazą, rejestracja ViewModeli i widoków (DI), utworzenie bazy | start aplikacji |
| `Resources/Styles/Styles.xaml` | style tabel i formularzy (na końcu pliku) | wygląd |
| `schemat.sql` | SQL, który EF wykonuje w SQL Server – do pokazania prowadzącemu | dokumentacja |

### Tabele
| Bez kluczy obcych (5) | Z kluczami obcymi (4) |
|---|---|
| Wlasciciele | Zwierzeta → Wlasciciele, Gatunki |
| Gatunki | Wizyty → Zwierzeta, Weterynarze |
| Weterynarze | PozycjeWizyt → Wizyty, Uslugi |
| Leki | Recepty → Wizyty, Leki |
| Uslugi | |

## Jak to działa – ściąga na pytania prowadzącego

**Jak aplikacja łączy się z bazą?** W `MauiProgram.cs` rejestrujemy `KlinikaDbContext` z `UseSqlServer(ConnectionString)`. DbContext to most między C# a bazą: każdy `DbSet` to tabela, a zapytania LINQ na `DbSet` Entity Framework tłumaczy na SQL.

**Skąd się wzięła baza?** Podejście *Code First*: najpierw napisaliśmy klasy w `Models`, a `Database.EnsureCreated()` przy starcie tworzy z nich bazę i tabele (skrypt w `schemat.sql`). Na wykładzie było odwrotnie (*Database First*: baza w SSMS, potem `dotnet ef dbcontext scaffold` generuje klasy). Efekt jest ten sam: klasy encji + DbContext.

**Jak działa wyświetlanie listy (od kliknięcia w menu)?**
1. Klik w „Leki” → Shell otwiera `LekiView` (trasa `LekiView` w `AppShell.xaml`).
2. Kontener DI tworzy `LekiView`, a do konstruktora wstrzykuje `LekiViewModel`, który dostaje `KlinikaDbContext`.
3. Konstruktor bazowy `KolekcjaViewModel` wywołuje `LoadAsync()` → `GetItemsAsync()` wykonuje LINQ: `_context.Leki.AsNoTracking().OrderBy(l => l.Nazwa).ToListAsync()`.
4. Wyniki trafiają do `ObservableCollection Kolekcja`, a `CollectionView` (`ItemsSource="{Binding Kolekcja}"`) rysuje wiersz dla każdego leku.

**Po co `AsNoTracking()`?** Dane tylko wyświetlamy, więc EF nie musi pamiętać ich stanu do późniejszego zapisu. Jest szybciej i zużywa mniej pamięci.

**Po co `ObservableCollection`, a nie `List`?** Powiadamia widok o każdym dodanym/usuniętym elemencie, więc lista na ekranie odświeża się sama.

**Po co klasa abstrakcyjna `KolekcjaViewModel<T>`?** Kod ładowania (czyszczenie kolekcji, dodawanie, obsługa błędu) jest wspólny dla wszystkich list. Każda lista podaje tylko swoje zapytanie LINQ (metoda `GetItemsAsync`).

**Co robi `x:DataType`?** Mówi, jakiego typu są dane w `{Binding}` (w stronie: ViewModel, w wierszu: np. `models:Lek`). Kompilator sprawdza wtedy nazwy właściwości i wiązania działają szybciej.

**Dlaczego `AddTransient`?** Przy każdym otwarciu strony powstaje nowy widok i ViewModel, więc lista zawsze pobiera aktualne dane z bazy.

**Dlaczego `decimal(10,2)`?** Kwoty (ceny) przechowujemy dokładnie, z 2 miejscami po przecinku. Ustawia to `ConfigureConventions` w `KlinikaDbContext`.

**Co oznaczają `Restrict` i `Cascade` w `KlinikaDbContext`?** `Restrict`: nie da się usunąć np. właściciela, który ma zwierzęta. `Cascade`: usunięcie wizyty usuwa też jej pozycje i recepty.

## Lab 3 – ściąga na pytania prowadzącego

**Jak działa dodawanie (od kliknięcia „+ Dodaj”)?**
1. Przycisk ma `Command="{Binding DodajCommand}"`. Komenda jest w `KolekcjaViewModel` i robi `Shell.Current.GoToAsync("LekView")`.
2. Trasa `LekView` jest zarejestrowana w `AppShell.xaml.cs` (`Routing.RegisterRoute`). Shell tworzy stronę przez DI i kładzie ją nad listą.
3. Każde pole ma `Text="{Binding Nazwa}"`. To wiązanie dwukierunkowe: to, co wpiszesz, od razu trafia do właściwości `Nazwa` w `LekViewModel`.
4. „Zapisz” → `ZapiszCommand` (z `ObiektViewModel`) → najpierw `WalidujAsync()` (puste pola, liczby, duplikaty), potem `ZapiszAsync()`: `new Lek { ... }`, `_context.Leki.Add(lek)`, `await _context.SaveChangesAsync()` – tu EF wysyła `INSERT` do SQL Server.
5. `GoToAsync("..")` wraca do listy. Lista w `OnAppearing` ładuje dane od nowa, więc nowy rekord jest od razu widoczny.

**Po co `INotifyPropertyChanged` i `OnPropertyChanged()`?** Gdy właściwość się zmienia, ViewModel wysyła zdarzenie `PropertyChanged`, a widok odświeża pole. `[CallerMemberName]` sam wstawia nazwę właściwości.

**Po co `ObiektViewModel`?** Wspólny kod wszystkich formularzy (komendy Zapisz/Anuluj, kolejność: walidacja → zapis → powrót, okienko z błędem) jest w jednym miejscu. Formularz podaje tylko swoje pola, `WalidujAsync` i `ZapiszAsync`. To ta sama idea co `KolekcjaViewModel` dla list.

**Dlaczego cena w ViewModelu to `string`, a nie `decimal`?** `Entry` zawsze daje tekst. Zamieniamy go na liczbę przy walidacji (`SprobujKwote`), dzięki temu działa i `12,50`, i `12.50`, a zły tekst daje czytelny komunikat zamiast awarii.

**Skąd wiadomo, że gatunek już istnieje?** `await _context.Gatunki.AnyAsync(g => g.Nazwa == nazwa)` – EF robi z tego `SELECT ... EXISTS`. W bazie i tak jest indeks unikalny, ale tak użytkownik dostaje zrozumiały komunikat.

**Dlaczego lista ładuje dane w `OnAppearing`, a nie w konstruktorze?** Shell zapamiętuje strony z menu. Konstruktor wykonałby się tylko raz, a `OnAppearing` wykonuje się przy każdym pokazaniu strony, także po powrocie z formularza.

**Jak wyświetlamy tabele z kluczami obcymi?** Tak jak `FakturyViewModel` na wykładzie: `KolekcjaViewModel<ZwierzeForView>` i zapytanie LINQ `from zwierze in _context.Zwierzeta select new ZwierzeForView { GatunekNazwa = zwierze.Gatunek.Nazwa, ... }`. `zwierze.Gatunek` to właściwość nawigacyjna; EF zamienia ją na `INNER JOIN Gatunki ON GatunekId = Id`. Klasa `ZwierzeForView` nie jest tabelą – to tylko kształt wiersza do pokazania.

**Przykład SQL, który generuje EF dla listy zwierząt:**
```sql
SELECT z.Id, g.Nazwa, w.Imie + N' ' + w.Nazwisko,
       (SELECT COUNT(*) FROM Wizyty AS w0 WHERE z.Id = w0.ZwierzeId)
FROM Zwierzeta AS z
INNER JOIN Gatunki AS g ON z.GatunekId = g.Id
INNER JOIN Wlasciciele AS w ON z.WlascicielId = w.Id
ORDER BY z.Imie
```

**Dlaczego nie użyliśmy `PelneNazwisko` w zapytaniu?** Ma `[NotMapped]`, więc nie ma takiej kolumny i EF nie umie przetłumaczyć jej na SQL. Sklejamy `Imie + " " + Nazwisko`, co EF tłumaczy.

**Skąd suma w kolumnie „Usługi” na liście wizyt?** `wizyta.PozycjeWizyty.Sum(p => p.Ilosc * p.CenaJednostkowa)` – EF robi z tego podzapytanie `SUM(...)`.

## Sprawdzone
Lab 3: kod skompilowano tak samo (0 błędów, 0 ostrzeżeń, łącznie ze sprawdzeniem wiązań w XAML). Zapisy z formularzy, walidację i 4 zapytania list z kluczami obcymi przetestowano na bazie w pamięci z danymi startowymi, a SQL dla SQL Server sprawdzono przez `ToQueryString()`.

Lab 1–2: kod (modele, DbContext, ViewModele i wszystkie pliki XAML) skompilowano z Microsoft.Maui.Controls 10.0.130 i EF Core 10.0.16: 0 błędów, 0 ostrzeżeń (kompilator sprawdza też wiązania w XAML). Dane startowe zapisują się poprawnie, a EF generuje dla SQL Server 9 tabel z 8 kluczami obcymi (`schemat.sql`). Nie dało się uruchomić samego okna aplikacji ani SQL Server, bo to wymaga Windowsa – pierwsze uruchomienie zrób według kroków powyżej.
