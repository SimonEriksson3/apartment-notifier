using ApartmentNotifier.Models;
using ApartmentNotifier.Sources;

namespace ApartmentNotifier.Services
{
    public class SearchManager
    {
        private readonly List<IApartmentSource> _sources = new List<IApartmentSource>();
        private readonly List<INotificationService> _notificationServices;

        public SearchManager(IEnumerable<INotificationService> notificationService)
        {
            _notificationServices = notificationService.ToList();
        }

        public async Task RunAsync()
        {
            //Search criteria for BalderSource
            SearchCriteria balderCriteria;

            //Loading search criteria for sources
            try
            {
                balderCriteria = SearchCriteria.LoadForSource("Balder");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error loading search criteria: {e.Message}");
                return;
            }

            await using var browser = new BrowserService();
            var allApartments = new List<Apartment>();
            var notifiedApartments = await StorageService.GetNotifiedApartments();
            await browser.InitAsync();

            _sources.Add(new BalderSource(browser, balderCriteria));

            foreach (var source in _sources)
            {
                var apartments = await source.GetApartmentsAsync();
                var filteredApartments = FilterApartments(apartments, source.Criteria, notifiedApartments);
                allApartments.AddRange(filteredApartments);
            }

            foreach (var apartment in allApartments)
            {
                Console.WriteLine(apartment.ToString());
            }

            if (allApartments.Count > 0)
            {
                Console.WriteLine($"Found {allApartments.Count} new apartments matching your criteria.");
                foreach (var notificationService in _notificationServices)
                {
                    //Send notifications
                    await notificationService.SendNotificationAsync(allApartments);
                }
                await StorageService.SaveNotifiedApartments(allApartments); //Store apartments
            }
            else
            {
                Console.WriteLine("No new apartments found matching your criteria.");
            }
            //TODO: Det finns en bugg där den ibland (eller relativt ofta) missar vad som verkar vara den första apartment-objektet hos balder
        }

        public IEnumerable<Apartment> FilterApartments(IEnumerable<Apartment> apartments, SearchCriteria criteria, List<Apartment> notifiedApartments)
        {

            var notifiedIds = new HashSet<string>(notifiedApartments.Select(a => a.Id)).ToHashSet();

            var filtered = apartments.AsEnumerable();

            if (criteria.MaxRent.HasValue)
            {
                filtered = filtered.Where(a => a.Rent > 0 && a.Rent <= criteria.MaxRent.Value);
            }

            if (criteria.MinSize.HasValue)
            {
                filtered = filtered.Where(a => a.Size >= criteria.MinSize.Value);
            }

            if (criteria.MinBedrooms.HasValue)
            {
                filtered = filtered.Where(a => a.Bedrooms >= criteria.MinBedrooms.Value);
            }

            if (criteria.MaxBedrooms.HasValue)
            {
                filtered = filtered.Where(a => a.Bedrooms <= criteria.MaxBedrooms.Value);
            }

            //Exclude already notified apartments
            filtered = filtered.Where(a => !notifiedIds.Contains(a.Id));

            return filtered.ToList();
        }
    }
}
