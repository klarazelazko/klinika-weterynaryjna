using KlinikaWeterynaryjna.ViewModels;

namespace KlinikaWeterynaryjna.Views;

// Strona formularza. Tak jak listy: ViewModel przychodzi z DI, a BindingContext łączy go z XAML.
public partial class GatunekView : ContentPage
{
    public GatunekView(GatunekViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
