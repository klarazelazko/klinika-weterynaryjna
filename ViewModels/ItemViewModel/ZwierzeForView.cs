namespace KlinikaWeterynaryjna.ViewModels.ItemViewModel;

// Klasa "do wyświetlania" (jak FakturaForView na wykładzie).
// Zamiast WlascicielId = 1 pokazujemy dane z tabeli powiązanej: imię, nazwisko i telefon właściciela.
// Nie jest tabelą w bazie – wypełnia ją zapytanie LINQ w ZwierzetaViewModel.
public class ZwierzeForView
{
    public int Id { get; set; }
    public string? Imie { get; set; }
    public string? GatunekNazwa { get; set; }          // z tabeli Gatunki
    public string? Plec { get; set; }
    public DateTime? DataUrodzenia { get; set; }
    public double? MasaKg { get; set; }
    public string? NumerChipa { get; set; }
    public string? WlascicielNazwa { get; set; }       // z tabeli Wlasciciele: "Anna Kowalska"
    public string? WlascicielTelefon { get; set; }     // z tabeli Wlasciciele
    public int LiczbaWizyt { get; set; }               // policzone z tabeli Wizyty
}
