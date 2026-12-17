using KlinikaWeterynaryjna.ViewModels;

namespace KlinikaWeterynaryjna.Views;

// Strona formularza. Tak jak listy: ViewModel przychodzi z DI, a BindingContext łączy go z XAML.
public partial class WlascicielView : ContentPage
{
    public WlascicielView(WlascicielViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
