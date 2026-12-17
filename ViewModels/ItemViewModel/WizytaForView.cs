using KlinikaWeterynaryjna.Models;

namespace KlinikaWeterynaryjna.ViewModels.ItemViewModel;

// Wiersz listy wizyt: dane wizyty + dane z 4 powiązanych tabel
// (Zwierzeta, Gatunki, Wlasciciele przez zwierzę, Weterynarze) + suma z PozycjeWizyt.
public class WizytaForView
{
    public int Id { get; set; }
    public DateTime DataWizyty { get; set; }
    public string? ZwierzeImie { get; set; }
    public string? GatunekNazwa { get; set; }
    public string? WlascicielNazwa { get; set; }
    public string? WeterynarzNazwa { get; set; }
    public string? Powod { get; set; }
    public string? Rozpoznanie { get; set; }
    public StatusWizyty Status { get; set; }
    public decimal WartoscUslug { get; set; }          // suma (ilość * cena) wszystkich usług wizyty
}
