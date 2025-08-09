using MauiHandlerApp.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiHandlerApp.ViewModels
{
    public class GreetingViewModel : INotifyPropertyChanged
    {
        private readonly IGreetingService _greetingService;
        private readonly IDateTimeService _dateTimeService;
        private readonly Services.PreferencesService _preferencesService;
        private string? _name = string.Empty;
        private string? _greeting = string.Empty;

        public GreetingViewModel(IGreetingService greetingService, IDateTimeService dateTimeService, Services.PreferencesService preferencesService)
        {
            _greetingService = greetingService;
            _dateTimeService = dateTimeService;
            _preferencesService = preferencesService;
            GenerateGreetingCommand = new Command(GenerateGreeting);
            LoadGreetingCommand = new Command(LoadGreeting);
        }

        public string? Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Greeting
        {
            get => _greeting;
            set
            {
                if (_greeting != value)
                {
                    _greeting = value;
                    OnPropertyChanged();
                }
            }
        }

        public Command GenerateGreetingCommand { get; }
        public Command LoadGreetingCommand { get; }

        public void GenerateGreeting()
        {
            var greetingMsg = _greetingService.GetGreeting(Name ?? "");
            var dateTimeMsg = _dateTimeService.GetCurrentDateTime();
            Greeting = $"{greetingMsg}\nCurrent DateTime: {dateTimeMsg}";
            _preferencesService.SetGreeting(greetingMsg);
            _preferencesService.SetDateTime(dateTimeMsg);
        }

        public void LoadGreeting()
        {
            var savedGreeting = _preferencesService.GetGreeting();
            var savedDateTime = _preferencesService.GetDateTime();
            Greeting = $"{savedGreeting}\nCurrent DateTime: {savedDateTime}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
