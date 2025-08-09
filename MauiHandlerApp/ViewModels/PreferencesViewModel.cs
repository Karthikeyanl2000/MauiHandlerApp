using MauiHandlerApp.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiHandlerApp.ViewModels
{
    public class PreferencesViewModel : INotifyPropertyChanged
    {
        private readonly PreferencesService _preferencesService;
        private string? _greeting;
        private string? _dateTime;

        public PreferencesViewModel(PreferencesService preferencesService)
        {
            _preferencesService = preferencesService;
            LoadPreferencesCommand = new Command(LoadPreferences);
            LoadPreferences();
        }
    public Command LoadPreferencesCommand { get; }

        public string? Greeting
        {
            get => _greeting;
            set { _greeting = value; OnPropertyChanged(); }
        }

        public string? DateTime
        {
            get => _dateTime;
            set { _dateTime = value; OnPropertyChanged(); }
        }

        public void LoadPreferences()
        {
            Greeting = _preferencesService.GetGreeting();
            DateTime = _preferencesService.GetDateTime();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
