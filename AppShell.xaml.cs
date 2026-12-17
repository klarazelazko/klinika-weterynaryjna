using KlinikaWeterynaryjna.Views;

namespace KlinikaWeterynaryjna;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Lab 3: trasy formularzy dodawania. Nie ma ich w menu (AppShell.xaml),
		// więc rejestrujemy je tutaj. Wtedy Shell.Current.GoToAsync("WlascicielView")
		// otwiera formularz "nad" listą (ze strzałką wstecz), a GoToAsync("..") wraca do listy.
		// Shell tworzy stronę przez kontener DI, więc konstruktor dostaje ViewModel automatycznie.
		Routing.RegisterRoute(nameof(WlascicielView), typeof(WlascicielView));
		Routing.RegisterRoute(nameof(GatunekView), typeof(GatunekView));
		Routing.RegisterRoute(nameof(WeterynarzView), typeof(WeterynarzView));
		Routing.RegisterRoute(nameof(LekView), typeof(LekView));
		Routing.RegisterRoute(nameof(UslugaView), typeof(UslugaView));
	}
}
