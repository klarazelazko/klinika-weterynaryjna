using System.ComponentModel.DataAnnotations;

namespace KlinikaWeterynaryjna.Models;

// Tabela BEZ klucza obcego: cennik usług (konsultacja, szczepienie, zabieg...).
public class Usluga
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nazwa { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Opis { get; set; }

    public decimal Cena { get; set; }

    public int CzasTrwaniaMinuty { get; set; }

    public ICollection<PozycjaWizyty> PozycjeWizyt { get; set; } = new List<PozycjaWizyty>();
}
