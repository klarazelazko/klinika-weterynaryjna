using KlinikaWeterynaryjna.Data;
using KlinikaWeterynaryjna.ViewModels;
using KlinikaWeterynaryjna.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KlinikaWeterynaryjna;

// MauiProgram to "punkt startowy" aplikacji: tu konfigurujemy wszystko, zanim pokaże się okno.
public static class MauiProgram
{
	// Adres serwera SQL i nazwa bazy. To JEDYNE miejsce, które trzeba zmienić na innym komputerze.
	//  - na własnym laptopie: (localdb)\MSSQLLocalDB  (LocalDB instaluje się razem z Visual Studio)
	//  - w laboratorium: nazwa serwera z SSMS, np. C007-01
	// Bazy nie trzeba tworzyć ręcznie: aplikacja utworzy ją sama przy pierwszym uruchomieniu.
	private const string ConnectionString =
		@"Server=(localdb)\MSSQLLocalDB;Database=KlinikaWeterynaryjna;Trusted_Connection=True;TrustServerCertificate=True;";

	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// --- Baza danych ---
		// Rejestrujemy DbContext w kontenerze DI (Dependency Injection).
		// Dzięki temu każdy ViewModel, który w konstruktorze ma KlinikaDbContext, dostanie go automatycznie.
		builder.Services.AddDbContext<KlinikaDbContext>(options => options.UseSqlServer(ConnectionString));

		// --- ViewModele i widoki (lab 2: tabele bez kluczy obcych) ---
		// AddTransient = przy każdym otwarciu strony powstaje nowy obiekt, więc lista zawsze ma świeże dane.
		builder.Services.AddTransient<WlascicieleViewModel>();
		builder.Services.AddTransient<WlascicieleView>();
		builder.Services.AddTransient<GatunkiViewModel>();
		builder.Services.AddTransient<GatunkiView>();
		builder.Services.AddTransient<WeterynarzeViewModel>();
		builder.Services.AddTransient<WeterynarzeView>();
		builder.Services.AddTransient<LekiViewModel>();
		builder.Services.AddTransient<LekiView>();
		builder.Services.AddTransient<UslugiViewModel>();
		builder.Services.AddTransient<UslugiView>();

		// --- Lab 3: formularze dodawania do tabel bez kluczy obcych ---
		builder.Services.AddTransient<WlascicielViewModel>();
		builder.Services.AddTransient<WlascicielView>();
		builder.Services.AddTransient<GatunekViewModel>();
		builder.Services.AddTransient<GatunekView>();
		builder.Services.AddTransient<WeterynarzViewModel>();
		builder.Services.AddTransient<WeterynarzView>();
		builder.Services.AddTransient<LekViewModel>();
		builder.Services.AddTransient<LekView>();
		builder.Services.AddTransient<UslugaViewModel>();
		builder.Services.AddTransient<UslugaView>();

		// --- Lab 3: listy tabel z kluczami obcymi ---
		builder.Services.AddTransient<ZwierzetaViewModel>();
		builder.Services.AddTransient<ZwierzetaView>();
		builder.Services.AddTransient<WizytyViewModel>();
		builder.Services.AddTransient<WizytyView>();
		builder.Services.AddTransient<PozycjeWizytViewModel>();
		builder.Services.AddTransient<PozycjeWizytView>();
		builder.Services.AddTransient<ReceptyViewModel>();
		builder.Services.AddTransient<ReceptyView>();

		var app = builder.Build();

		// --- Utworzenie bazy przy pierwszym uruchomieniu ---
		// EnsureCreated: jeśli bazy nie ma, EF tworzy ją i wszystkie tabele na podstawie klas z folderu Models.
		// DaneStartowe.Wypelnij: wpisuje przykładowe rekordy, gdy tabele są puste.
		try
		{
			using var scope = app.Services.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<KlinikaDbContext>();
			db.Database.EnsureCreated();
			DaneStartowe.Wypelnij(db);
		}
		catch (Exception ex)
		{
			// Np. serwer SQL nie działa albo zła nazwa serwera. Aplikacja i tak się uruchomi,
			// a widok listy pokaże komunikat z błędem.
			System.Diagnostics.Debug.WriteLine("Błąd tworzenia bazy: " + ex.Message);
		}

		return app;
	}
}
