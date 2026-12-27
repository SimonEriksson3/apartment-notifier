
namespace ApartmentNotifier.Services
{
    public class SearchLoop
    {
        private readonly SearchManager _searchManager;
        private readonly TimeSpan _loopInterval;

        public SearchLoop(SearchManager searchManager, int intervalInSeconds)
        {
            if (intervalInSeconds <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(intervalInSeconds), "Interval must be greater than zero.");
            }

            _searchManager = searchManager;
            _loopInterval = TimeSpan.FromSeconds(intervalInSeconds);
        }

        public async Task RunAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("Starting apartment search loop..");

                try
                {
                    await _searchManager.RunAsync();
                }
                catch (Exception e)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error during search loop: {e.Message}");
                    Console.WriteLine("Apartments have not been saved as notified and will be retried during the next search.");
                    Console.ResetColor();
                }

                if (cancellationToken.IsCancellationRequested) break;

                Console.Write("Next search in ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{_loopInterval.TotalMinutes} minutes");
                Console.ResetColor();
                Console.WriteLine(".");

                try
                {
                    await Task.Delay(_loopInterval, cancellationToken);

                }
                catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
                {
                    // Task was canceled, exit the loop
                    break;
                }
                catch (TaskCanceledException)
                {
                    // Task was canceled, exit the loop
                    break;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Search loop stopped.");
            Console.ResetColor();
        }
    }
}
