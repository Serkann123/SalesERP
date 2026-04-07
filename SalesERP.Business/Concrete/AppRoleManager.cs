using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class AppRoleManager : IAppRoleService
    {
        private readonly IAppRoleDal _roleDal;
        public AppRoleManager(IAppRoleDal roleDal)
        {
            _roleDal = roleDal;
        }

        public async Task TCreateAsync(AppRole entity)
        {
            await _roleDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(AppRole entity)
        {
            await _roleDal.DeleteAsync(entity);
        }

        public async Task<List<AppRole>> TGetAllAsync()
        {
            return await _roleDal.GetAllAsync();
        }

        public async Task<AppRole> TGetByIdAsync(int id)
        {
            return await _roleDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(AppRole entity)
        {
            await _roleDal.UpdateAsync(entity);
        }
    }
}
