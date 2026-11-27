using ApartmentNotifier.Models;
using System.Text;
using System.Text.Json;

namespace ApartmentNotifier.Services
{
    public class StorageService
    {

        static string fileName = "notified_apartments.json"; //Move this setting to appsettings.json later?

        public static async Task<List<Apartment>> GetNotifiedApartments()
        {
            List<Apartment> apartments = new List<Apartment>();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            if (!File.Exists(filePath))
            {
                return apartments; // Return empty list if file does not exist
            }

            string jsonText = await File.ReadAllTextAsync(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                IncludeFields = true
            };

            if (string.IsNullOrWhiteSpace(jsonText))
            {
                return apartments; // Return empty list if file is empty
            }
            
            return JsonSerializer.Deserialize<List<Apartment>>(jsonText, options) ?? new List<Apartment>();
        }

        //Saves apartments that we already sent notifications for to keep track of new ones.
        public static async Task SaveNotifiedApartments(List<Apartment> apartments)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            List<Apartment> existingApartments = await GetNotifiedApartments();

            //No duplicates.
            existingApartments = existingApartments
                .Concat(apartments)
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .ToList();

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string jsonText = JsonSerializer.Serialize(existingApartments, options);

            await File.WriteAllTextAsync(filePath, jsonText, Encoding.UTF8);
        }
    }
}
