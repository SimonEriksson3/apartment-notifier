using ApartmentNotifier.Models;
using ApartmentNotifier.Services;
using ApartmentNotifier.Sources;
using Microsoft.Extensions.Configuration;

class Program
{
    static async Task Main(string[] args)
    {
        //Load application configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        int loopInterval = configuration.GetValue<int>(
            "GlobalSettings:LoopIntervalInSeconds");

        if (loopInterval <= 0)
        {
            Console.WriteLine("Invalid LoopIntervalInSeconds in appsettings.json. It must be a positive integer.");
            return;
        }

        // Load browser settings
        var browserSettings = configuration
            .GetSection("BrowserSettings")
            .Get<BrowserSettings>()
            ?? throw new Exception("BrowserSettings could not be loaded.");

        // Load storage settings
        var storageFileName = configuration
            .GetValue<string>("StorageSettings:FileName")
            ?? throw new Exception("Storage file name is missing.");

        var storageFilePath = Path.Combine(
            AppContext.BaseDirectory,
            storageFileName);

        SearchCriteria balderCriteria;

        try
        {
            balderCriteria = SearchCriteria.LoadForSource(configuration, "Balder");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading search criteria: {ex.Message}");
            return;
        }

        //Initialize notification services
        var emailSettings = EmailSettingsLoader.Load(configuration);

        var storageService = new StorageService(storageFilePath);

        //Initialize browser
        await using var browser = new BrowserService(browserSettings);
        await browser.InitAsync();

        var notificationServices = new List<INotificationService>
        {
            //Can add more notification services here in the future
            new EmailNotificationService(emailSettings)
        };

        //Initialize apartment sources
        var apartmentSources = new List<IApartmentSource>
        {
            //Can add more apartment sources here in the future
            new BalderSource(browser, balderCriteria)
        };

        //Initialize application services
        SearchManager searchManager = new(
            notificationServices,
            apartmentSources,
            storageService);

        SearchLoop searchLoop = new(searchManager, loopInterval);

        using var cts = new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        await searchLoop.RunAsync(cts.Token);
    }
}