using ApartmentNotifier.Services;
using Microsoft.Extensions.Configuration;
using DotNetEnv;

class Program
{
    static async Task Main(string[] args)
    {
        var emailSettings = EmailSettingsLoader.Load();

        var notificationServices = new List<INotificationService> 
        { 
            new EmailNotificationService(emailSettings) 
        };

        SearchManager searchManager = new SearchManager(notificationServices);

        await searchManager.RunAsync();

        Console.ReadKey();
    }
}