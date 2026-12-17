using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.Views;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel listy "Usługi". Całe ładowanie danych jest w klasie bazowej KolekcjaViewModel,
// tutaj podajemy tylko zapytanie LINQ, które EF zamieni na SELECT w SQL.
public class UslugiViewModel : KolekcjaViewModel<Usluga>
{
    public UslugiViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    // Lab 3: przycisk "Dodaj" otwiera formularz UslugaView (trasa zarejestrowana w AppShell.xaml.cs).
    public override string? TrasaDodawania => nameof(UslugaView);

    public override Task<List<Usluga>> GetItemsAsync()
    {
        // AsNoTracking: tylko wyświetlamy, więc EF nie musi śledzić zmian (szybciej).
        // Sortujemy od najtańszej do najdroższej usługi.
        return _context.Uslugi
            .AsNoTracking()
            .OrderBy(u => u.Cena)
            .ToListAsync();
    }
}
