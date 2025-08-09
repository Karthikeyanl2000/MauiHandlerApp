namespace MauiHandlerApp
{
	public partial class AppShell : Shell
	{
		public AppShell()
		{
			this.InitializeComponent();
			Routing.RegisterRoute(nameof(GreetingPage), typeof(GreetingPage));
			Routing.RegisterRoute(nameof(DateTimePage), typeof(DateTimePage));
			Routing.RegisterRoute(nameof(PreferencesPage), typeof(PreferencesPage));
		}
	}
}
