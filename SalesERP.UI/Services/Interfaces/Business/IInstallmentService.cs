using SalesERP.UI.Dtos.InstallmentDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IInstallmentService : IFilteredService<ResultInstallmentDto>
    {
        Task<List<ResultInstallmentDto>> GetAllAsync();
        Task<UpdateInstallmentDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateInstallmentDto createInstallmentDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateInstallmentDto updateInstallmentDto);
        Task<bool> DeleteAsync(int id);
    }
}
