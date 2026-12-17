namespace KlinikaWeterynaryjna.ViewModels.ItemViewModel;

// Wiersz listy "Usługi wykonane na wizytach" (tabela PozycjeWizyt).
// Zamiast WizytaId i UslugaId pokazujemy datę wizyty, zwierzę i nazwę usługi.
public class PozycjaWizytyForView
{
    public int Id { get; set; }
    public int WizytaId { get; set; }
    public DateTime DataWizyty { get; set; }
    public string? ZwierzeImie { get; set; }
    public string? UslugaNazwa { get; set; }
    public int Ilosc { get; set; }
    public decimal CenaJednostkowa { get; set; }
    public decimal Wartosc { get; set; }
}
