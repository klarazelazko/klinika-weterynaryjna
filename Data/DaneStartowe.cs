using KlinikaWeterynaryjna.Models;

namespace KlinikaWeterynaryjna.Data;

// Przykładowe dane, żeby po pierwszym uruchomieniu w aplikacji było co pokazać.
public static class DaneStartowe
{
    public static void Wypelnij(KlinikaDbContext db)
    {
        if (db.Wlasciciele.Any()) return;   // baza już ma dane – nic nie robimy

        var pies = new Gatunek { Nazwa = "Pies" };
        var kot = new Gatunek { Nazwa = "Kot" };
        var krolik = new Gatunek { Nazwa = "Królik" };
        var chomik = new Gatunek { Nazwa = "Chomik", Opis = "Gryzoń, żyje 2–3 lata" };
        var papuga = new Gatunek { Nazwa = "Papuga", Opis = "Ptak ozdobny" };
        db.Gatunki.AddRange(pies, kot, krolik, chomik, papuga);

        var anna = new Wlasciciel { Imie = "Anna", Nazwisko = "Kowalska", Telefon = "600100200", Email = "anna.k@example.com" };
        var piotr = new Wlasciciel { Imie = "Piotr", Nazwisko = "Nowak", Telefon = "600300400" };
        var ewa = new Wlasciciel { Imie = "Ewa", Nazwisko = "Wójcik", Telefon = "601222333", Email = "ewa.wojcik@example.com", Adres = "Lublin, ul. Lipowa 5" };
        var tomasz = new Wlasciciel { Imie = "Tomasz", Nazwisko = "Kamiński", Telefon = "602444555", Adres = "Lublin, ul. Narutowicza 12" };
        var zofia = new Wlasciciel { Imie = "Zofia", Nazwisko = "Lewandowska", Telefon = "603666777", Email = "zofia.l@example.com" };
        db.Wlasciciele.AddRange(anna, piotr, ewa, tomasz, zofia);

        var wetMarta = new Weterynarz { Imie = "Marta", Nazwisko = "Wiśniewska", Specjalizacja = "Choroby psów i kotów", NumerPwz = "PWZ-1001" };
        var wetJan = new Weterynarz { Imie = "Jan", Nazwisko = "Zieliński", Specjalizacja = "Chirurgia", NumerPwz = "PWZ-1002" };
        var wetKatarzyna = new Weterynarz { Imie = "Katarzyna", Nazwisko = "Dąbrowska", Specjalizacja = "Dermatologia", NumerPwz = "PWZ-1003", Telefon = "604000111" };
        var wetAdam = new Weterynarz { Imie = "Adam", Nazwisko = "Mazur", Specjalizacja = "Zwierzęta egzotyczne", NumerPwz = "PWZ-1004", CzyAktywny = false };
        db.Weterynarze.AddRange(wetMarta, wetJan, wetKatarzyna, wetAdam);

        var konsultacja = new Usluga { Nazwa = "Konsultacja", Cena = 120m, CzasTrwaniaMinuty = 20 };
        var szczepienie = new Usluga { Nazwa = "Szczepienie przeciw wściekliźnie", Cena = 90m, CzasTrwaniaMinuty = 15 };
        var kastracja = new Usluga { Nazwa = "Kastracja", Cena = 450m, CzasTrwaniaMinuty = 60 };
        var usg = new Usluga { Nazwa = "Badanie USG", Opis = "USG jamy brzusznej", Cena = 150m, CzasTrwaniaMinuty = 30 };
        var zeby = new Usluga { Nazwa = "Czyszczenie zębów", Opis = "Usunięcie kamienia nazębnego", Cena = 250m, CzasTrwaniaMinuty = 45 };
        var chip = new Usluga { Nazwa = "Czipowanie", Cena = 80m, CzasTrwaniaMinuty = 10 };
        db.Uslugi.AddRange(konsultacja, szczepienie, kastracja, usg, zeby, chip);

        var amoks = new Lek { Nazwa = "Amoksycylina 250 mg", SubstancjaCzynna = "amoksycylina", Postac = "tabletki", CenaOpakowania = 35m };
        var meloks = new Lek { Nazwa = "Meloksykam zawiesina", SubstancjaCzynna = "meloksykam", Postac = "zawiesina doustna", CenaOpakowania = 48m };
        var prazi = new Lek { Nazwa = "Prazikwantel tabletki", SubstancjaCzynna = "prazikwantel", Postac = "tabletki", CenaOpakowania = 22m };
        var masc = new Lek { Nazwa = "Maść z chlorheksydyną", SubstancjaCzynna = "chlorheksydyna", Postac = "maść", CenaOpakowania = 30m };
        var krople = new Lek { Nazwa = "Krople do uszu", SubstancjaCzynna = "gentamycyna", Postac = "krople", CenaOpakowania = 41m };
        db.Leki.AddRange(amoks, meloks, prazi, masc, krople);

        var burek = new Zwierze { Imie = "Burek", Plec = "samiec", MasaKg = 24.5, DataUrodzenia = new DateTime(2019, 5, 1), Wlasciciel = anna, Gatunek = pies };
        var mruczek = new Zwierze { Imie = "Mruczek", Plec = "samiec", MasaKg = 4.2, Wlasciciel = piotr, Gatunek = kot };
        var luna = new Zwierze { Imie = "Luna", Plec = "samica", MasaKg = 1.8, Wlasciciel = anna, Gatunek = krolik };
        db.Zwierzeta.AddRange(burek, mruczek, luna);

        var w1 = new Wizyta { DataWizyty = new DateTime(2026, 11, 3, 10, 0, 0), Powod = "Kulawizna tylnej łapy", Rozpoznanie = "Stłuczenie", Status = StatusWizyty.Zakonczona, Zwierze = burek, Weterynarz = wetMarta };
        var w2 = new Wizyta { DataWizyty = new DateTime(2026, 11, 20, 12, 30, 0), Powod = "Szczepienie", Status = StatusWizyty.Zakonczona, Zwierze = mruczek, Weterynarz = wetMarta };
        var w3 = new Wizyta { DataWizyty = new DateTime(2026, 12, 18, 9, 0, 0), Powod = "Kastracja", Status = StatusWizyty.Zaplanowana, Zwierze = mruczek, Weterynarz = wetJan };
        db.Wizyty.AddRange(w1, w2, w3);

        db.PozycjeWizyt.AddRange(
            new PozycjaWizyty { Wizyta = w1, Usluga = konsultacja, Ilosc = 1, CenaJednostkowa = konsultacja.Cena },
            new PozycjaWizyty { Wizyta = w2, Usluga = konsultacja, Ilosc = 1, CenaJednostkowa = konsultacja.Cena },
            new PozycjaWizyty { Wizyta = w2, Usluga = szczepienie, Ilosc = 1, CenaJednostkowa = szczepienie.Cena });

        db.Recepty.AddRange(
            new Recepta { Wizyta = w1, Lek = meloks, Dawkowanie = "0,5 ml raz dziennie przez 5 dni", IloscOpakowan = 1 });

        db.SaveChanges();   // dopiero tu EF wysyła INSERT-y do bazy (w jednej transakcji)
    }
}
