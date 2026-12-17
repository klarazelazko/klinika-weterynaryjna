namespace KlinikaWeterynaryjna.ViewModels.ItemViewModel;

// Wiersz listy recept. Zamiast WizytaId i LekId pokazujemy: datę wizyty, zwierzę,
// właściciela, lekarza, który wystawił receptę, i nazwę leku.
public class ReceptaForView
{
    public int Id { get; set; }
    public DateTime DataWizyty { get; set; }
    public string? ZwierzeImie { get; set; }
    public string? WlascicielNazwa { get; set; }
    public string? WeterynarzNazwa { get; set; }
    public string? LekNazwa { get; set; }
    public string? LekPostac { get; set; }
    public string? Dawkowanie { get; set; }
    public int IloscOpakowan { get; set; }
    public decimal Koszt { get; set; }                 // ilość opakowań * cena opakowania leku
}
