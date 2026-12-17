using System.ComponentModel.DataAnnotations;

namespace KlinikaWeterynaryjna.Models;

// Tabela Z KLUCZAMI OBCYMI: lek przepisany podczas wizyty (tabela łącząca Wizyta <-> Lek).
public class Recepta
{
    public int Id { get; set; }

    public int WizytaId { get; set; }
    public Wizyta Wizyta { get; set; } = null!;

    public int LekId { get; set; }
    public Lek Lek { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Dawkowanie { get; set; } = string.Empty;   // np. "1 tabletka 2x dziennie przez 7 dni"

    public int IloscOpakowan { get; set; } = 1;
}
