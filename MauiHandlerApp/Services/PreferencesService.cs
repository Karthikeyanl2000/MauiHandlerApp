using Microsoft.Maui.Storage;

namespace MauiHandlerApp.Services
{
    public class PreferencesService
    {
        private const string GreetingKey = "Greeting";
        private const string DateTimeKey = "DateTime";

        public void SetGreeting(string value)
        {
            Preferences.Set(GreetingKey, value);
        }

        public string GetGreeting()
        {
            return Preferences.Get(GreetingKey, string.Empty);
        }

        public void SetDateTime(string value)
        {
            Preferences.Set(DateTimeKey, value);
        }

        public string GetDateTime()
        {
            return Preferences.Get(DateTimeKey, string.Empty);
        }
    }
}
