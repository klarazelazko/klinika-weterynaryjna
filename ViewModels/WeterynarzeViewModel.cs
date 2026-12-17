using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.Views;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel listy "Weterynarze". Całe ładowanie danych jest w klasie bazowej KolekcjaViewModel,
// tutaj podajemy tylko zapytanie LINQ, które EF zamieni na SELECT w SQL.
public class WeterynarzeViewModel : KolekcjaViewModel<Weterynarz>
{
    public WeterynarzeViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    // Lab 3: przycisk "Dodaj" otwiera formularz WeterynarzView (trasa zarejestrowana w AppShell.xaml.cs).
    public override string? TrasaDodawania => nameof(WeterynarzView);

    public override Task<List<Weterynarz>> GetItemsAsync()
    {
        // AsNoTracking: tylko wyświetlamy, więc EF nie musi śledzić zmian (szybciej).
        // Najpierw aktywni lekarze (true przed false), potem alfabetycznie po nazwisku.
        return _context.Weterynarze
            .AsNoTracking()
            .OrderByDescending(w => w.CzyAktywny)
            .ThenBy(w => w.Nazwisko)
            .ToListAsync();
    }
}
