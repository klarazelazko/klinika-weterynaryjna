using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.ViewModels.ItemViewModel;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// Lista wizyt (tabela Z KLUCZAMI OBCYMI: ZwierzeId, WeterynarzId).
public class WizytyViewModel : KolekcjaViewModel<WizytaForView>
{
    public WizytyViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    public override Task<List<WizytaForView>> GetItemsAsync()
    {
        return
            (
                from wizyta in _context.Wizyty
                orderby wizyta.DataWizyty descending          // najnowsze wizyty na górze
                select new WizytaForView
                {
                    Id = wizyta.Id,
                    DataWizyty = wizyta.DataWizyty,
                    ZwierzeImie = wizyta.Zwierze.Imie,
                    // Dwa "skoki" po relacjach: Wizyta -> Zwierze -> Gatunek (jak Kontrahent -> Adres na wykładzie)
                    GatunekNazwa = wizyta.Zwierze.Gatunek.Nazwa,
                    WlascicielNazwa = wizyta.Zwierze.Wlasciciel.Imie + " " + wizyta.Zwierze.Wlasciciel.Nazwisko,
                    WeterynarzNazwa = wizyta.Weterynarz.Imie + " " + wizyta.Weterynarz.Nazwisko,
                    Powod = wizyta.Powod,
                    Rozpoznanie = wizyta.Rozpoznanie,
                    Status = wizyta.Status,
                    // Suma po pozycjach wizyty. Gdy wizyta nie ma pozycji, EF zwraca 0.
                    WartoscUslug = wizyta.PozycjeWizyty.Sum(p => p.Ilosc * p.CenaJednostkowa)
                }
            ).AsNoTracking().ToListAsync();
    }
}
