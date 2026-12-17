using KlinikaWeterynaryjna.ViewModels;

namespace KlinikaWeterynaryjna.Views;

public partial class WlascicieleView : ContentPage
{
    private readonly WlascicieleViewModel _viewModel;

    // ViewModel przychodzi z kontenera DI (zarejestrowany w MauiProgram.cs).
    // BindingContext = viewModel łączy widok z ViewModelem: {Binding Kolekcja} czyta viewModel.Kolekcja.
    public WlascicieleView(WlascicieleViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // OnAppearing uruchamia się ZA KAŻDYM RAZEM, gdy strona pojawia się na ekranie:
    // przy kliknięciu w menu i po powrocie z formularza "Dodaj". Dlatego lista jest zawsze aktualna.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
