using System.Collections.ObjectModel;
using System.Windows.Input;
using KlinikaWeterynaryjna.Data;

namespace KlinikaWeterynaryjna.ViewModels.Abstract;

// Wspólna klasa bazowa dla wszystkich widoków typu "lista" (tak jak na wykładzie).
// <T> to typ wiersza, np. Wlasciciel albo ZwierzeForView. Dzięki temu kod ładowania piszemy tylko raz.
public abstract class KolekcjaViewModel<T>
{
    protected readonly KlinikaDbContext _context;

    // ObservableCollection sama powiadamia widok, gdy dodamy lub usuniemy element,
    // więc CollectionView w XAML od razu pokazuje nowe wiersze.
    public ObservableCollection<T> Kolekcja { get; } = new();

    // Lab 3: przycisk "Dodaj" nad tabelą. Otwiera formularz dodawania (trasa z TrasaDodawania).
    public ICommand DodajCommand { get; }

    // Nazwa strony z formularzem dodawania, np. "WlascicielView".
    // Domyślnie null = brak formularza (tabele z kluczami obcymi dostaną go w lab 4).
    public virtual string? TrasaDodawania => null;

    protected KolekcjaViewModel(KlinikaDbContext context)
    {
        _context = context;
        DodajCommand = new Command(async () => await OtworzDodawanieAsync());
        // Danych NIE ładujemy tutaj, tylko w OnAppearing widoku (plik XxxView.xaml.cs).
        // Dzięki temu po dodaniu rekordu i powrocie do listy dane pobierają się ponownie.
    }

    // Każda klasa pochodna mówi tylko, JAKIE dane pobrać (zapytanie LINQ).
    public abstract Task<List<T>> GetItemsAsync();

    public async Task LoadAsync()
    {
        try
        {
            var lista = await GetItemsAsync();
            Kolekcja.Clear();
            foreach (var element in lista)
                Kolekcja.Add(element);
        }
        catch (Exception ex)
        {
            // Najczęstsza przyczyna: serwer SQL nie działa albo w MauiProgram jest zła nazwa serwera.
            if (Shell.Current is not null)
                await Shell.Current.DisplayAlertAsync("Błąd bazy danych", ex.Message, "OK");
        }
    }

    private async Task OtworzDodawanieAsync()
    {
        // GoToAsync("WlascicielView") (bez "//") kładzie formularz NA liście, jak okno nad oknem.
        // Na górze pojawia się strzałka "wstecz", a Zapisz/Anuluj wraca do listy przez "..".
        if (TrasaDodawania is not null)
            await Shell.Current.GoToAsync(TrasaDodawania);
    }
}
