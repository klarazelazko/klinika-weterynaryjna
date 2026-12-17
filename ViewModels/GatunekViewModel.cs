using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel formularza "Dodaj gatunek".
public class GatunekViewModel : ObiektViewModel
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

    public GatunekViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    protected override async Task<string?> WalidujAsync()
    {
        if (string.IsNullOrWhiteSpace(Nazwa))
            return "Podaj nazwę gatunku.";

        // Nazwa gatunku jest unikalna w bazie (HasIndex(...).IsUnique() w KlinikaDbContext).
        // Sprawdzamy to wcześniej zapytaniem LINQ, żeby pokazać czytelny komunikat zamiast błędu SQL.
        // AnyAsync = SELECT ... WHERE EXISTS: zwraca true, jeśli istnieje choć jeden taki rekord.
        var nazwa = Nazwa.Trim();
        if (await _context.Gatunki.AnyAsync(g => g.Nazwa == nazwa))
            return $"Gatunek \"{nazwa}\" już jest w bazie.";

        return null;
    }

    public override async Task ZapiszAsync()
    {
        var gatunek = new Gatunek
        {
            Nazwa = Nazwa!.Trim(),
            Opis = Oczysc(Opis)
        };
        _context.Gatunki.Add(gatunek);
        await _context.SaveChangesAsync();
    }
}
