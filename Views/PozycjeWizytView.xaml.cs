using KlinikaWeterynaryjna.ViewModels;

namespace KlinikaWeterynaryjna.Views;

public partial class PozycjeWizytView : ContentPage
{
    private readonly PozycjeWizytViewModel _viewModel;

    // ViewModel przychodzi z kontenera DI (zarejestrowany w MauiProgram.cs).
    // BindingContext = viewModel łączy widok z ViewModelem: {Binding Kolekcja} czyta viewModel.Kolekcja.
    public PozycjeWizytView(PozycjeWizytViewModel viewModel)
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
