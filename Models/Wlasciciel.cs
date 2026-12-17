using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlinikaWeterynaryjna.Models;

// Tabela BEZ klucza obcego: właściciel (klient kliniki).
public class Wlasciciel
{
    public int Id { get; set; }                       // klucz główny (EF rozpoznaje "Id" po nazwie)

    [Required, MaxLength(50)]
    public string Imie { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Nazwisko { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Telefon { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; }                // "?" = pole opcjonalne (NULL w bazie)

    [MaxLength(200)]
    public string? Adres { get; set; }

    public DateTime DataRejestracji { get; set; } = DateTime.Today;

    // Nawigacja "jeden do wielu": jeden właściciel ma wiele zwierząt.
    public ICollection<Zwierze> Zwierzeta { get; set; } = new List<Zwierze>();

    // Właściwość tylko w C#, nie ma jej w bazie. Przyda się w listach wyboru (Picker).
    [NotMapped]
    public string PelneNazwisko => $"{Imie} {Nazwisko}";
}
