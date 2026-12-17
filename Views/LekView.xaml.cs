using KlinikaWeterynaryjna.ViewModels;

namespace KlinikaWeterynaryjna.Views;

// Strona formularza. Tak jak listy: ViewModel przychodzi z DI, a BindingContext łączy go z XAML.
public partial class LekView : ContentPage
{
    public LekView(LekViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
