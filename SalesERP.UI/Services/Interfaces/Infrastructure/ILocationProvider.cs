
using SalesERP.UI.Dtos.FilteredDto;

namespace SalesERP.UI.Services.Interfaces.Infrastructure
{
    public interface ILocationProvider
    {
        List<CityModel> GetCities();
    }
}
