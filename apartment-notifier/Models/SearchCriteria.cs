using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace ApartmentNotifier.Models
{
    public class SearchCriteria
    {
        public List<string> Locations { get; set; } = new();
        public double? MaxRent { get; set; }
        public double? MinSize { get; set; }
        public double? MinBedrooms { get; set; }
        public double? MaxBedrooms { get; set; }

        public SearchCriteria()
        {

        }

        public SearchCriteria(List<string> locations, double? maxRent = null, double? minSize = null, double? minBedrooms = null, double? maxBedrooms = null)
        {
            Locations = locations;
            MaxRent = maxRent;
            MinSize = minSize;
            MinBedrooms = minBedrooms;
            MaxBedrooms = maxBedrooms;
        }

        //Load search criteria for a specific source from appsettings.json
        public static SearchCriteria LoadForSource(string sourceName, string fileName = "appsettings.json")
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile(fileName, optional: false, reloadOnChange: true)
                .Build();

            var criteria = configuration
                .GetSection($"Sources:{sourceName}")
                .Get<SearchCriteria>();

            return criteria ?? throw new Exception($"Search criteria for source {sourceName} could not be loaded from {fileName}.");
        }
    }
}
