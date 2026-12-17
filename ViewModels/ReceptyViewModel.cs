using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.ViewModels.ItemViewModel;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// Lista recept (tabela Z KLUCZAMI OBCYMI: WizytaId, LekId).
public class ReceptyViewModel : KolekcjaViewModel<ReceptaForView>
{
    public ReceptyViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    public override Task<List<ReceptaForView>> GetItemsAsync()
    {
        return
            (
                from recepta in _context.Recepty
                orderby recepta.Wizyta.DataWizyty descending
                select new ReceptaForView
                {
                    Id = recepta.Id,
                    DataWizyty = recepta.Wizyta.DataWizyty,
                    ZwierzeImie = recepta.Wizyta.Zwierze.Imie,
                    WlascicielNazwa = recepta.Wizyta.Zwierze.Wlasciciel.Imie + " " + recepta.Wizyta.Zwierze.Wlasciciel.Nazwisko,
                    WeterynarzNazwa = recepta.Wizyta.Weterynarz.Imie + " " + recepta.Wizyta.Weterynarz.Nazwisko,
                    LekNazwa = recepta.Lek.Nazwa,
                    LekPostac = recepta.Lek.Postac,
                    Dawkowanie = recepta.Dawkowanie,
                    IloscOpakowan = recepta.IloscOpakowan,
                    Koszt = recepta.IloscOpakowan * recepta.Lek.CenaOpakowania
                }
            ).AsNoTracking().ToListAsync();
    }
}
