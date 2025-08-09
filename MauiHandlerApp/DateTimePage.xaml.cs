using MauiHandlerApp.ViewModels;

namespace MauiHandlerApp;

public partial class DateTimePage : ContentPage
{
    public DateTimePage(DateTimeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
