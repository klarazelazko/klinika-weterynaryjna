using System.ComponentModel.DataAnnotations;

namespace KlinikaWeterynaryjna.Models;

// Tabela BEZ klucza obcego: leki, które weterynarz może przepisać.
public class Lek
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nazwa { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? SubstancjaCzynna { get; set; }

    [Required, MaxLength(50)]
    public string Postac { get; set; } = string.Empty;   // np. tabletki, zastrzyk, maść

    public decimal CenaOpakowania { get; set; }

    public ICollection<Recepta> Recepty { get; set; } = new List<Recepta>();
}
