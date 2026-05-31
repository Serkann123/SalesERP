using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class CustomerService : BaseService, ICustomerService
    {
        public CustomerService(IHttpClientFactory httpClientFactory) : base(httpClientFactory)
        {
        }

        public async Task<bool> CreateAsync(CreateCustomerDto createCustomerDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Customer", createCustomerDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Customer/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultCustomerDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultCustomerDto>>("Customer")
                ?? new List<ResultCustomerDto>();
        }

        public async Task<UpdateCustomerDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateCustomerDto>($"Customer/{id}");
        }

        public async Task<IPagedList<ResultCustomerDto>> FieldSalesGetFiltered(FieldSalesCustomerFilterRequestDto req)
        {
            return await GetFieldSalesPagedListAsync<ResultCustomerDto, FieldSalesCustomerFilterRequestDto>
            (
                "Customer/FieldSalesGetFiltered", req,
                url =>
                {
                    if (!string.IsNullOrWhiteSpace(req.City))
                        url += $"&City={req.City}";

                    if (!string.IsNullOrWhiteSpace(req.District))
                        url += $"&District={req.District}";

                    return url;
                }
            );
        }
        public async Task<bool> UpdateAsync(UpdateCustomerDto updateCustomerDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Customer", updateCustomerDto);
            return response.IsSuccessStatusCode;
        }

        public async Task<IPagedList<ResultCustomerDto>> GetFilteredAsync(BaseFilterRequest req)
        {
            return await GetPagedListAsync<ResultCustomerDto>("Customer/Filter", req);
        }
    }
}
