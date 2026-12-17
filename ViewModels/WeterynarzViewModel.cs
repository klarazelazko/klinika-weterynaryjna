using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.Models;
using KlinikaWeterynaryjna.ViewModels.Abstract;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.ViewModels;

// ViewModel formularza "Dodaj weterynarza".
public class WeterynarzViewModel : ObiektViewModel
{
    private string? _Imie;
    public string? Imie
    {
        get => _Imie;
        set
        {
            _Imie = value;
            OnPropertyChanged();
        }
    }

    private string? _Nazwisko;
    public string? Nazwisko
    {
        get => _Nazwisko;
        set
        {
            _Nazwisko = value;
            OnPropertyChanged();
        }
    }

    private string? _Specjalizacja;
    public string? Specjalizacja
    {
        get => _Specjalizacja;
        set
        {
            _Specjalizacja = value;
            OnPropertyChanged();
        }
    }

    private string? _NumerPwz;
    public string? NumerPwz
    {
        get => _NumerPwz;
        set
        {
            _NumerPwz = value;
            OnPropertyChanged();
        }
    }

    private string? _Telefon;
    public string? Telefon
    {
        get => _Telefon;
        set
        {
            _Telefon = value;
            OnPropertyChanged();
        }
    }

    // bool, bo w formularzu to CheckBox (IsChecked="{Binding CzyAktywny}"). Nowy lekarz domyślnie pracuje.
    private bool _CzyAktywny = true;
    public bool CzyAktywny
    {
        get => _CzyAktywny;
        set
        {
            _CzyAktywny = value;
            OnPropertyChanged();
        }
    }

    public WeterynarzViewModel(KlinikaDbContext context)
        : base(context)
    {
    }

    protected override async Task<string?> WalidujAsync()
    {
        if (string.IsNullOrWhiteSpace(Imie)) return "Podaj imię.";
        if (string.IsNullOrWhiteSpace(Nazwisko)) return "Podaj nazwisko.";
        if (string.IsNullOrWhiteSpace(Specjalizacja)) return "Podaj specjalizację.";
        if (string.IsNullOrWhiteSpace(NumerPwz)) return "Podaj numer prawa wykonywania zawodu (PWZ).";

        // Numer PWZ jest unikalny w bazie – sprawdzamy przed zapisem.
        var numer = NumerPwz.Trim();
        if (await _context.Weterynarze.AnyAsync(w => w.NumerPwz == numer))
            return $"Weterynarz z numerem {numer} już jest w bazie.";

        return null;
    }

    public override async Task ZapiszAsync()
    {
        var weterynarz = new Weterynarz
        {
            Imie = Imie!.Trim(),
            Nazwisko = Nazwisko!.Trim(),
            Specjalizacja = Specjalizacja!.Trim(),
            NumerPwz = NumerPwz!.Trim(),
            Telefon = Oczysc(Telefon),
            CzyAktywny = CzyAktywny
        };
        _context.Weterynarze.Add(weterynarz);
        await _context.SaveChangesAsync();
    }
}
