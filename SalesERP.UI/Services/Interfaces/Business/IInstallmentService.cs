using SalesERP.UI.Dtos.InstallmentDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IInstallmentService
    {
        Task<List<ResultInstallmentDto>> GetAllAsync();
        Task<UpdateInstallmentDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateInstallmentDto createInstallmentDto);
        Task<bool> UpdateAsync(UpdateInstallmentDto updateInstallmentDto);
        Task<bool> DeleteAsync(int id);
    }
}
