using ApartmentNotifier.Models;
using ApartmentNotifier.Sources;

namespace ApartmentNotifier.Services
{
    public class SearchManager
    {
        private readonly IReadOnlyList<INotificationService> _notificationServices;
        private readonly IReadOnlyList<IApartmentSource> _apartmentSources;

        private readonly StorageService _storageService;

        public SearchManager(
            IEnumerable<INotificationService> notificationServices,
            IEnumerable<IApartmentSource> apartmentSources,
            StorageService storageService)
        {
            _notificationServices = notificationServices.ToList();
            _apartmentSources = apartmentSources.ToList();
            _storageService = storageService;
        }

        public async Task RunAsync()
        {
            var foundApartments = new List<Apartment>();
            var notifiedApartments = await _storageService.GetNotifiedApartments();

            foreach (var source in _apartmentSources)
            {
                var apartments = await source.GetApartmentsAsync();

                var filteredApartments = FilterApartments(
                    apartments,
                    source.Criteria,
                    notifiedApartments);

                foundApartments.AddRange(filteredApartments);
            }

            if (foundApartments.Count == 0)
            {
                Console.WriteLine("No new apartments found matching your criteria.");
                return;
            }

            Console.Write("Found ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(foundApartments.Count);
            Console.ResetColor();
            Console.WriteLine(" new apartments matching your criteria.");

            foreach (var apartment in foundApartments)
            {
                Console.WriteLine(apartment.ToString());
            }

            foreach (var notificationService in _notificationServices)
            {
                //Send notifications with each notification service
                await notificationService.SendNotificationAsync(foundApartments);
            }

            await _storageService.SaveNotifiedApartments(foundApartments); //Store apartments
        }

        public IEnumerable<Apartment> FilterApartments(
            IEnumerable<Apartment> apartments, 
            SearchCriteria criteria, 
            List<Apartment> notifiedApartments)
        {
            var notifiedIds = new HashSet<string>(
                notifiedApartments.Select(a => a.Id));

            var filtered = apartments;

            if (criteria.MaxRent.HasValue)
            {
                filtered = filtered.Where(a => 
                    a.Rent > 0 && a.Rent <= criteria.MaxRent.Value);
            }

            if (criteria.MinSize.HasValue)
            {
                filtered = filtered.Where(a => 
                    a.Size >= criteria.MinSize.Value);
            }

            if (criteria.MinBedrooms.HasValue)
            {
                filtered = filtered.Where(a => 
                    a.Bedrooms >= criteria.MinBedrooms.Value);
            }

            if (criteria.MaxBedrooms.HasValue)
            {
                filtered = filtered.Where(a => 
                    a.Bedrooms <= criteria.MaxBedrooms.Value);
            }

            //Exclude already notified apartments
            filtered = filtered.Where(a => !notifiedIds.Contains(a.Id));

            return filtered.ToList();
        }
    }
}
