using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel formularza "Dodaj właściciela" (lab 3: dodawanie do tabeli bez klucza obcego).
// Każde pole formularza ma tu swoją właściwość. Entry w XAML ma Text="{Binding Imie}",
// więc to, co użytkownik wpisze, od razu trafia do tej właściwości (wiązanie dwukierunkowe).
public class WlascicielViewModel : ObiektViewModel
{
    private string? _Imie;
    public string? Imie
    {
        get => _Imie;
        set
        {
            _Imie = value;
            OnPropertyChanged();
        }
    }

    private string? _Nazwisko;
    public string? Nazwisko
    {
        get => _Nazwisko;
        set
        {
            _Nazwisko = value;
            OnPropertyChanged();
        }
    }

    private string? _Telefon;
    public string? Telefon
    {
        get => _Telefon;
        set
        {
            _Telefon = value;
            OnPropertyChanged();
        }
    }

    private string? _Email;
    public string? Email
    {
        get => _Email;
        set
        {
            _Email = value;
            OnPropertyChanged();
        }
    }

    private string? _Adres;
    public string? Adres
    {
        get => _Adres;
        set
        {
            _Adres = value;
            OnPropertyChanged();
        }
    }

    public WlascicielViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    protected override Task<string?> WalidujAsync()
    {
        string? blad = null;
        if (string.IsNullOrWhiteSpace(Imie)) blad = "Podaj imię.";
        else if (string.IsNullOrWhiteSpace(Nazwisko)) blad = "Podaj nazwisko.";
        else if (string.IsNullOrWhiteSpace(Telefon)) blad = "Podaj numer telefonu.";
        else if (!string.IsNullOrWhiteSpace(Email) && !Email.Contains('@')) blad = "Adres e-mail musi zawierać znak @.";
        // Task.FromResult: metoda jest "async" w klasie bazowej, ale tu nie musimy czekać na bazę.
        return Task.FromResult(blad);
    }

    public override async Task ZapiszAsync()
    {
        var wlasciciel = new Wlasciciel
        {
            Imie = Imie!.Trim(),
            Nazwisko = Nazwisko!.Trim(),
            Telefon = Telefon!.Trim(),
            Email = Oczysc(Email),
            Adres = Oczysc(Adres),
            DataRejestracji = DateTime.Today
        };
        _context.Wlasciciele.Add(wlasciciel);   // EF zapamiętuje obiekt jako "do dodania"
        await _context.SaveChangesAsync();       // dopiero tu EF wysyła INSERT do SQL Server
    }
}
