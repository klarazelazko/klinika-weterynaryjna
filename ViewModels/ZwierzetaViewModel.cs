using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using KlinikaWeterynaryjna.ViewModels.ItemViewModel;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// Lista zwierząt (tabela Z KLUCZAMI OBCYMI: WlascicielId, GatunekId).
// Tak jak FakturyViewModel na wykładzie: KolekcjaViewModel<ZwierzeForView>, a w zapytaniu LINQ
// przechodzimy po właściwościach nawigacyjnych (zwierze.Wlasciciel.Nazwisko).
// EF zamienia to na SQL z JOIN-ami do tabel Wlasciciele i Gatunki.
public class ZwierzetaViewModel : KolekcjaViewModel<ZwierzeForView>
{
    public ZwierzetaViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    public override Task<List<ZwierzeForView>> GetItemsAsync()
    {
        return
            (
                from zwierze in _context.Zwierzeta
                orderby zwierze.Imie
                select new ZwierzeForView
                {
                    Id = zwierze.Id,
                    Imie = zwierze.Imie,
                    GatunekNazwa = zwierze.Gatunek.Nazwa,
                    Plec = zwierze.Plec,
                    DataUrodzenia = zwierze.DataUrodzenia,
                    MasaKg = zwierze.MasaKg,
                    NumerChipa = zwierze.NumerChipa,
                    // PelneNazwisko ma [NotMapped] (nie ma go w bazie), więc EF nie umie go użyć w SQL.
                    // Dlatego sklejamy imię i nazwisko ręcznie – to EF przetłumaczy na SQL.
                    WlascicielNazwa = zwierze.Wlasciciel.Imie + " " + zwierze.Wlasciciel.Nazwisko,
                    WlascicielTelefon = zwierze.Wlasciciel.Telefon,
                    // Count() na kolekcji = podzapytanie SELECT COUNT(*) FROM Wizyty WHERE ZwierzeId = ...
                    LiczbaWizyt = zwierze.Wizyty.Count()
                }
            ).AsNoTracking().ToListAsync();
    }
}
