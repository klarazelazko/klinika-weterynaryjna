using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using KlinikaWeterynaryjna.Data;

namespace KlinikaWeterynaryjna.ViewModels.Abstract;

// Wspólna klasa bazowa dla wszystkich formularzy "Dodaj ..." (tak jak ObiektViewModel na wykładzie).
// INotifyPropertyChanged: gdy właściwość się zmieni, widok dostaje powiadomienie i odświeża pole.
public abstract class ObiektViewModel : INotifyPropertyChanged
{
    protected readonly KlinikaDbContext _context;

    public event PropertyChangedEventHandler? PropertyChanged;

    // Przyciski formularza są powiązane z tymi komendami: Command="{Binding ZapiszCommand}".
    public ICommand ZapiszCommand { get; }
    public ICommand AnulujCommand { get; }

    protected ObiektViewModel(KlinikaDbContext context)
    {
        _context = context;
        ZapiszCommand = new Command(async () => await ZapiszZeSprawdzeniemAsync());
        AnulujCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    // Klasa pochodna sprawdza dane z formularza.
    // Zwraca opis błędu albo null, gdy wszystko jest dobrze.
    protected abstract Task<string?> WalidujAsync();

    // Klasa pochodna tworzy obiekt (np. new Lek {...}), dodaje go do DbSet i zapisuje.
    public abstract Task ZapiszAsync();

    // Wspólny schemat zapisu dla wszystkich formularzy:
    // 1) sprawdź dane, 2) zapisz do bazy, 3) wróć do listy. Każdy błąd pokazujemy w okienku.
    private async Task ZapiszZeSprawdzeniemAsync()
    {
        var blad = await WalidujAsync();
        if (blad is not null)
        {
            await Shell.Current.DisplayAlertAsync("Popraw dane", blad, "OK");
            return;
        }

        try
        {
            await ZapiszAsync();
            // ".." = wróć o jedną stronę (do listy). Lista w OnAppearing pobierze dane od nowa,
            // więc nowy rekord od razu będzie widoczny.
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            // Np. brak połączenia z SQL Server. Czyścimy niezapisany obiekt z DbContext,
            // żeby kolejna próba zapisu nie dodała go drugi raz.
            _context.ChangeTracker.Clear();
            await Shell.Current.DisplayAlertAsync("Błąd zapisu", ex.InnerException?.Message ?? ex.Message, "OK");
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? nazwa = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
    }

    // --- Pomocnicze metody do zamiany tekstu z pola Entry na liczbę ---
    // Entry zawsze daje tekst (string). Przyjmujemy przecinek i kropkę: "12,50" i "12.50".

    protected static bool SprobujKwote(string? tekst, out decimal wynik)
    {
        wynik = 0;
        if (string.IsNullOrWhiteSpace(tekst)) return false;
        return decimal.TryParse(tekst.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out wynik);
    }

    protected static bool SprobujLiczbeCalkowita(string? tekst, out int wynik)
    {
        wynik = 0;
        if (string.IsNullOrWhiteSpace(tekst)) return false;
        return int.TryParse(tekst.Trim(), out wynik);
    }

    // "  Anna  " -> "Anna", a pusty tekst -> null (pole opcjonalne zapisze się w bazie jako NULL).
    protected static string? Oczysc(string? tekst)
        => string.IsNullOrWhiteSpace(tekst) ? null : tekst.Trim();
}
