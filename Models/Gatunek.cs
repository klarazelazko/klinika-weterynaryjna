using System.ComponentModel.DataAnnotations;

namespace KlinikaWeterynaryjna.Models;

// Tabela BEZ klucza obcego: słownik gatunków (pies, kot, królik...).
public class Gatunek
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Nazwa { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Opis { get; set; }

    public ICollection<Zwierze> Zwierzeta { get; set; } = new List<Zwierze>();
}
