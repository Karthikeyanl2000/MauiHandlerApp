namespace MauiHandlerApp;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnPreferencesPageClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(PreferencesPage));
	}

	private async void OnGreetingPageClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(GreetingPage));
	}

	private async void OnDateTimePageClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(DateTimePage));
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}
}
