using MauiHandlerApp.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiHandlerApp.ViewModels
{
    public class DateTimeViewModel : INotifyPropertyChanged
    {
        private readonly IDateTimeService _dateTimeService;
        private readonly Services.PreferencesService _preferencesService;
        private string? _currentDateTime = string.Empty;

        public DateTimeViewModel(IDateTimeService dateTimeService, Services.PreferencesService preferencesService)
        {
            _dateTimeService = dateTimeService;
            _preferencesService = preferencesService;
            ShowDateTimeCommand = new Command(ShowDateTime);
            LoadDateTimeCommand = new Command(LoadDateTime);
        }

        public string? CurrentDateTime
        {
            get => _currentDateTime;
            set
            {
                if (_currentDateTime != value)
                {
                    _currentDateTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public Command ShowDateTimeCommand { get; }
        public Command LoadDateTimeCommand { get; }

        public void ShowDateTime()
        {
            CurrentDateTime = _dateTimeService.GetCurrentDateTime();
            _preferencesService.SetDateTime(CurrentDateTime);
        }

        public void LoadDateTime()
        {
            CurrentDateTime = _preferencesService.GetDateTime();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
