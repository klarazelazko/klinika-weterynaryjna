using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.Views;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel listy "Leki". Całe ładowanie danych jest w klasie bazowej KolekcjaViewModel,
// tutaj podajemy tylko zapytanie LINQ, które EF zamieni na SELECT w SQL.
public class LekiViewModel : KolekcjaViewModel<Lek>
{
    public LekiViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    // Lab 3: przycisk "Dodaj" otwiera formularz LekView (trasa zarejestrowana w AppShell.xaml.cs).
    public override string? TrasaDodawania => nameof(LekView);

    public override Task<List<Lek>> GetItemsAsync()
    {
        // AsNoTracking: tylko wyświetlamy, więc EF nie musi śledzić zmian (szybciej).
        // Sortujemy alfabetycznie po nazwie leku.
        return _context.Leki
            .AsNoTracking()
            .OrderBy(l => l.Nazwa)
            .ToListAsync();
    }
}
