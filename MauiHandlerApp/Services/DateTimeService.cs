using System;

namespace MauiHandlerApp.Services
{
    public class DateTimeService : IDateTimeService
    {
        public string GetCurrentDateTime()
        {
            return DateTime.Now.ToString("F");
        }
    }
}
