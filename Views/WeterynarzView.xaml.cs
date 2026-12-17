using KlinikaWeterynaryjna.ViewModels;

namespace KlinikaWeterynaryjna.Views;

// Strona formularza. Tak jak listy: ViewModel przychodzi z DI, a BindingContext łączy go z XAML.
public partial class WeterynarzView : ContentPage
{
    public WeterynarzView(WeterynarzViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
