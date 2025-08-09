namespace MauiHandlerApp.Services
{
    public class GreetingService : IGreetingService
    {
        public string GetGreeting(string name)
        {
            return $"Hello, {name}! Welcome to .NET MAUI with DI.";
        }
    }
}
