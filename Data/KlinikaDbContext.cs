using KlinikaWeterynaryjna.Models;
using Microsoft.EntityFrameworkCore;

namespace KlinikaWeterynaryjna.Data;

// DbContext = "most" między kodem C# a bazą danych.
// Każdy DbSet to jedna tabela. Zapytania LINQ na DbSet EF tłumaczy na SQL.
public class KlinikaDbContext : DbContext
{
    public KlinikaDbContext(DbContextOptions<KlinikaDbContext> options) : base(options) { }

    // Tabele bez kluczy obcych
    public DbSet<Wlasciciel> Wlasciciele => Set<Wlasciciel>();
    public DbSet<Gatunek> Gatunki => Set<Gatunek>();
    public DbSet<Weterynarz> Weterynarze => Set<Weterynarz>();
    public DbSet<Lek> Leki => Set<Lek>();
    public DbSet<Usluga> Uslugi => Set<Usluga>();

    // Tabele z kluczami obcymi
    public DbSet<Zwierze> Zwierzeta => Set<Zwierze>();
    public DbSet<Wizyta> Wizyty => Set<Wizyta>();
    public DbSet<PozycjaWizyty> PozycjeWizyt => Set<PozycjaWizyty>();
    public DbSet<Recepta> Recepty => Set<Recepta>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Każda kwota (decimal) w bazie SQL Server będzie typu decimal(10,2):
        // 10 cyfr, w tym 2 po przecinku (np. 12345678.90). Bez tego EF wypisuje ostrzeżenie.
        configurationBuilder.Properties<decimal>().HavePrecision(10, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Nazwy tabel w bazie (domyślnie byłyby takie jak nazwy DbSet).
        modelBuilder.Entity<Wlasciciel>().ToTable("Wlasciciele");
        modelBuilder.Entity<Gatunek>().ToTable("Gatunki");
        modelBuilder.Entity<Weterynarz>().ToTable("Weterynarze");
        modelBuilder.Entity<Lek>().ToTable("Leki");
        modelBuilder.Entity<Usluga>().ToTable("Uslugi");
        modelBuilder.Entity<Zwierze>().ToTable("Zwierzeta");
        modelBuilder.Entity<Wizyta>().ToTable("Wizyty");
        modelBuilder.Entity<PozycjaWizyty>().ToTable("PozycjeWizyt");
        modelBuilder.Entity<Recepta>().ToTable("Recepty");

        // Wartości unikalne
        modelBuilder.Entity<Gatunek>().HasIndex(g => g.Nazwa).IsUnique();
        modelBuilder.Entity<Weterynarz>().HasIndex(w => w.NumerPwz).IsUnique();

        // Enum zapisany jako tekst ("Zaplanowana"), a nie liczba (0) – czytelniej w bazie.
        modelBuilder.Entity<Wizyta>().Property(w => w.Status).HasConversion<string>();

        // --- Relacje (klucze obce) ---
        // Restrict: nie da się usunąć właściciela, który ma zwierzęta.
        modelBuilder.Entity<Zwierze>()
            .HasOne(z => z.Wlasciciel)
            .WithMany(w => w.Zwierzeta)
            .HasForeignKey(z => z.WlascicielId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Zwierze>()
            .HasOne(z => z.Gatunek)
            .WithMany(g => g.Zwierzeta)
            .HasForeignKey(z => z.GatunekId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Wizyta>()
            .HasOne(w => w.Zwierze)
            .WithMany(z => z.Wizyty)
            .HasForeignKey(w => w.ZwierzeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Wizyta>()
            .HasOne(w => w.Weterynarz)
            .WithMany(v => v.Wizyty)
            .HasForeignKey(w => w.WeterynarzId)
            .OnDelete(DeleteBehavior.Restrict);

        // Cascade: usunięcie wizyty usuwa też jej pozycje i recepty (bez wizyty nie mają sensu).
        modelBuilder.Entity<PozycjaWizyty>()
            .HasOne(p => p.Wizyta)
            .WithMany(w => w.PozycjeWizyty)
            .HasForeignKey(p => p.WizytaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PozycjaWizyty>()
            .HasOne(p => p.Usluga)
            .WithMany(u => u.PozycjeWizyt)
            .HasForeignKey(p => p.UslugaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Recepta>()
            .HasOne(r => r.Wizyta)
            .WithMany(w => w.Recepty)
            .HasForeignKey(r => r.WizytaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recepta>()
            .HasOne(r => r.Lek)
            .WithMany(l => l.Recepty)
            .HasForeignKey(r => r.LekId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
