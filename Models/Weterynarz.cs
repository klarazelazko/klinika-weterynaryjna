using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlinikaWeterynaryjna.Models;

// Tabela BEZ klucza obcego: lekarze weterynarii pracujący w klinice.
public class Weterynarz
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Imie { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Nazwisko { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Specjalizacja { get; set; } = string.Empty;

    // Numer prawa wykonywania zawodu – unikalny (ustawione w KlinikaDbContext).
    [Required, MaxLength(20)]
    public string NumerPwz { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public bool CzyAktywny { get; set; } = true;

    public ICollection<Wizyta> Wizyty { get; set; } = new List<Wizyta>();

    [NotMapped]
    public string PelneNazwisko => $"lek. wet. {Imie} {Nazwisko}";
}
