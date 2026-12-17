using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel formularza "Dodaj usługę" (pozycja cennika).
public class UslugaViewModel : ObiektViewModel
{
    private string? _Nazwa;
    public string? Nazwa
    {
        get => _Nazwa;
        set
        {
            _Nazwa = value;
            OnPropertyChanged();
        }
    }

    private string? _Opis;
    public string? Opis
    {
        get => _Opis;
        set
        {
            _Opis = value;
            OnPropertyChanged();
        }
    }

    private string? _Cena;
    public string? Cena
    {
        get => _Cena;
        set
        {
            _Cena = value;
            OnPropertyChanged();
        }
    }

    private string? _CzasTrwaniaMinuty;
    public string? CzasTrwaniaMinuty
    {
        get => _CzasTrwaniaMinuty;
        set
        {
            _CzasTrwaniaMinuty = value;
            OnPropertyChanged();
        }
    }

    public UslugaViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    protected override Task<string?> WalidujAsync()
    {
        string? blad = null;
        if (string.IsNullOrWhiteSpace(Nazwa)) blad = "Podaj nazwę usługi.";
        else if (!SprobujKwote(Cena, out var cena) || cena < 0) blad = "Cena musi być liczbą (0 lub więcej), np. 120.";
        else if (!SprobujLiczbeCalkowita(CzasTrwaniaMinuty, out var minuty) || minuty <= 0) blad = "Czas trwania podaj w pełnych minutach, np. 30.";
        return Task.FromResult(blad);
    }

    public override async Task ZapiszAsync()
    {
        SprobujKwote(Cena, out var cena);
        SprobujLiczbeCalkowita(CzasTrwaniaMinuty, out var minuty);
        var usluga = new Usluga
        {
            Nazwa = Nazwa!.Trim(),
            Opis = Oczysc(Opis),
            Cena = cena,
            CzasTrwaniaMinuty = minuty
        };
        _context.Uslugi.Add(usluga);
        await _context.SaveChangesAsync();
    }
}
