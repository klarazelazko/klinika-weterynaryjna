using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.Views;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel listy "Właściciele". Całe ładowanie danych jest w klasie bazowej KolekcjaViewModel,
// tutaj podajemy tylko zapytanie LINQ, które EF zamieni na SELECT w SQL.
public class WlascicieleViewModel : KolekcjaViewModel<Wlasciciel>
{
    public WlascicieleViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    // Lab 3: przycisk "Dodaj" otwiera formularz WlascicielView (trasa zarejestrowana w AppShell.xaml.cs).
    public override string? TrasaDodawania => nameof(WlascicielView);

    public override Task<List<Wlasciciel>> GetItemsAsync()
    {
        // AsNoTracking: tylko wyświetlamy, więc EF nie musi śledzić zmian (szybciej).
        // Sortujemy alfabetycznie: najpierw po nazwisku, potem po imieniu.
        return _context.Wlasciciele
            .AsNoTracking()
            .OrderBy(w => w.Nazwisko)
            .ThenBy(w => w.Imie)
            .ToListAsync();
    }
}
