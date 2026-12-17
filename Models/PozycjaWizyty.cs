namespace KlinikaWeterynaryjna.Models;

// Tabela Z KLUCZAMI OBCYMI: usługa wykonana podczas wizyty (tabela łącząca Wizyta <-> Usluga).
public class PozycjaWizyty
{
    public int Id { get; set; }

    public int WizytaId { get; set; }
    public Wizyta Wizyta { get; set; } = null!;

    public int UslugaId { get; set; }
    public Usluga Usluga { get; set; } = null!;

    public int Ilosc { get; set; } = 1;

    // Cena kopiowana z cennika w chwili wizyty. Gdy cennik się zmieni,
    // stare wizyty dalej pokazują cenę, którą klient faktycznie zapłacił.
    public decimal CenaJednostkowa { get; set; }

    public decimal Wartosc => Ilosc * CenaJednostkowa;   // bez settera = EF nie zapisuje tego do bazy
}
