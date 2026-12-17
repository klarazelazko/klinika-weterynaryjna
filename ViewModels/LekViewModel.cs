using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel formularza "Dodaj lek".
public class LekViewModel : ObiektViewModel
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

    private string? _SubstancjaCzynna;
    public string? SubstancjaCzynna
    {
        get => _SubstancjaCzynna;
        set
        {
            _SubstancjaCzynna = value;
            OnPropertyChanged();
        }
    }

    // Postać leku wybieramy z listy (Picker), żeby nie było literówek typu "tabletka" / "tabl.".
    public List<string> DostepnePostacie { get; } = new()
    {
        "tabletki", "kapsułki", "zawiesina doustna", "zastrzyk", "maść", "krople", "spray"
    };

    private string? _Postac;
    public string? Postac
    {
        get => _Postac;
        set
        {
            _Postac = value;
            OnPropertyChanged();
        }
    }

    // Cena jako tekst, bo Entry zawsze daje tekst. Na liczbę zamieniamy przy walidacji.
    private string? _CenaOpakowania;
    public string? CenaOpakowania
    {
        get => _CenaOpakowania;
        set
        {
            _CenaOpakowania = value;
            OnPropertyChanged();
        }
    }

    public LekViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    protected override Task<string?> WalidujAsync()
    {
        string? blad = null;
        if (string.IsNullOrWhiteSpace(Nazwa)) blad = "Podaj nazwę leku.";
        else if (string.IsNullOrWhiteSpace(Postac)) blad = "Wybierz postać leku.";
        else if (!SprobujKwote(CenaOpakowania, out var cena) || cena <= 0) blad = "Cena musi być liczbą większą od zera, np. 35,50.";
        return Task.FromResult(blad);
    }

    public override async Task ZapiszAsync()
    {
        SprobujKwote(CenaOpakowania, out var cena);   // poprawność sprawdziła już WalidujAsync
        var lek = new Lek
        {
            Nazwa = Nazwa!.Trim(),
            SubstancjaCzynna = Oczysc(SubstancjaCzynna),
            Postac = Postac!,
            CenaOpakowania = cena
        };
        _context.Leki.Add(lek);
        await _context.SaveChangesAsync();
    }
}
