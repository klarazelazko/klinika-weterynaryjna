using System.ComponentModel.DataAnnotations;

namespace KlinikaWeterynaryjna.Models;

// Tabela Z KLUCZAMI OBCYMI: zwierzę należy do właściciela i jest danego gatunku.
public class Zwierze
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Imie { get; set; } = string.Empty;

    public DateTime? DataUrodzenia { get; set; }

    [Required, MaxLength(10)]
    public string Plec { get; set; } = string.Empty;   // "samiec" / "samica"

    public double? MasaKg { get; set; }

    [MaxLength(20)]
    public string? NumerChipa { get; set; }

    // Klucz obcy + nawigacja. EF łączy je po nazwie: WlascicielId -> Wlasciciel.
    public int WlascicielId { get; set; }
    public Wlasciciel Wlasciciel { get; set; } = null!;

    public int GatunekId { get; set; }
    public Gatunek Gatunek { get; set; } = null!;

    public ICollection<Wizyta> Wizyty { get; set; } = new List<Wizyta>();
}
