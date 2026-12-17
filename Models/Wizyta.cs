using System.ComponentModel.DataAnnotations;

namespace KlinikaWeterynaryjna.Models;

public enum StatusWizyty
{
    Zaplanowana,
    Zakonczona,
    Odwolana
}

// Tabela Z KLUCZAMI OBCYMI: wizyta konkretnego zwierzęcia u konkretnego weterynarza.
public class Wizyta
{
    public int Id { get; set; }

    public DateTime DataWizyty { get; set; }

    [Required, MaxLength(200)]
    public string Powod { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Rozpoznanie { get; set; }

    // Enum zapisywany w bazie jako tekst (konfiguracja w KlinikaDbContext).
    public StatusWizyty Status { get; set; } = StatusWizyty.Zaplanowana;

    public int ZwierzeId { get; set; }
    public Zwierze Zwierze { get; set; } = null!;

    public int WeterynarzId { get; set; }
    public Weterynarz Weterynarz { get; set; } = null!;

    // Wizyta ma wiele wykonanych usług i wiele recept.
    public ICollection<PozycjaWizyty> PozycjeWizyty { get; set; } = new List<PozycjaWizyty>();
    public ICollection<Recepta> Recepty { get; set; } = new List<Recepta>();
}
