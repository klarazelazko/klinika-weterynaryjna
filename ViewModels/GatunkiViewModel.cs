using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.Views;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel listy "Gatunki". Całe ładowanie danych jest w klasie bazowej KolekcjaViewModel,
// tutaj podajemy tylko zapytanie LINQ, które EF zamieni na SELECT w SQL.
public class GatunkiViewModel : KolekcjaViewModel<Gatunek>
{
    public GatunkiViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    // Lab 3: przycisk "Dodaj" otwiera formularz GatunekView (trasa zarejestrowana w AppShell.xaml.cs).
    public override string? TrasaDodawania => nameof(GatunekView);

    public override Task<List<Gatunek>> GetItemsAsync()
    {
        // AsNoTracking: tylko wyświetlamy, więc EF nie musi śledzić zmian (szybciej).
        // Sortujemy alfabetycznie po nazwie gatunku.
        return _context.Gatunki
            .AsNoTracking()
            .OrderBy(g => g.Nazwa)
            .ToListAsync();
    }
}
