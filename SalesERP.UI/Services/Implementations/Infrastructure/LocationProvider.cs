using SalesERP.UI.Dtos.FilteredDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using System.Text.Json;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class LocationProvider : ILocationProvider
    {
        private readonly List<CityModel> _cities = new();

        public LocationProvider(IWebHostEnvironment env)
        {
            var filePath = Path.Combine(env.WebRootPath, "FieldSales", "js", "data", "il-ilce.json");

            if (File.Exists(filePath))
            {
                var jsonString = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _cities = JsonSerializer.Deserialize<List<CityModel>>(jsonString, options) ?? new List<CityModel>();
            }
        }

        public List<CityModel> GetCities()
        {
            return _cities;
        }
    }
}