using MauiHandlerApp.ViewModels;

namespace MauiHandlerApp;

public partial class GreetingPage : ContentPage
{
    public GreetingPage(GreetingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
