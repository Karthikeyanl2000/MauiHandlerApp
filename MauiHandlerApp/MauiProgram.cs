using Microsoft.Extensions.Logging;

namespace MauiHandlerApp;

public static class MauiProgram
{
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

	// Register services for DI
	builder.Services.AddSingleton<Services.IGreetingService, Services.GreetingService>();
	builder.Services.AddTransient<ViewModels.GreetingViewModel>();
	builder.Services.AddTransient<GreetingPage>();
	builder.Services.AddSingleton<Services.IDateTimeService, Services.DateTimeService>();
	builder.Services.AddTransient<ViewModels.DateTimeViewModel>();
	builder.Services.AddTransient<DateTimePage>();
	builder.Services.AddSingleton<Services.PreferencesService>();
	builder.Services.AddTransient<ViewModels.PreferencesViewModel>();
	builder.Services.AddTransient<PreferencesPage>();


	return builder.Build();
	}
}
