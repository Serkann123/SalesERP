using SalesERP.UI.Dtos.UserDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<ResultUserDto>> GetAllAsync();
        Task<UpdateUserDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateUserDto createUserDto);
        Task<bool> UpdateAsync(UpdateUserDto updateUserDto);
        Task<bool> DeleteAsync(int id);
    }
}
