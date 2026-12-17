using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.ViewModels.ItemViewModel;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// Lista usług wykonanych na wizytach (tabela PozycjeWizyt, klucze obce: WizytaId, UslugaId).
public class PozycjeWizytViewModel : KolekcjaViewModel<PozycjaWizytyForView>
{
    public PozycjeWizytViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    public override Task<List<PozycjaWizytyForView>> GetItemsAsync()
    {
        return
            (
                from pozycja in _context.PozycjeWizyt
                orderby pozycja.Wizyta.DataWizyty descending, pozycja.Id
                select new PozycjaWizytyForView
                {
                    Id = pozycja.Id,
                    WizytaId = pozycja.WizytaId,
                    DataWizyty = pozycja.Wizyta.DataWizyty,
                    ZwierzeImie = pozycja.Wizyta.Zwierze.Imie,
                    UslugaNazwa = pozycja.Usluga.Nazwa,
                    Ilosc = pozycja.Ilosc,
                    CenaJednostkowa = pozycja.CenaJednostkowa,
                    // Wartosc w klasie PozycjaWizyty nie jest kolumną w bazie, więc liczymy ją w zapytaniu.
                    Wartosc = pozycja.Ilosc * pozycja.CenaJednostkowa
                }
            ).AsNoTracking().ToListAsync();
    }
}
