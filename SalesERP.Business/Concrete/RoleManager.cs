using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class RoleManager : IRoleService
    {
        private readonly IRoleDal _roleDal;
        public RoleManager(IRoleDal roleDal)
        {
            _roleDal = roleDal;
        }

        public async Task TCreateAsync(Role entity)
        {
            await _roleDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Role entity)
        {
            await _roleDal.DeleteAsync(entity);
        }

        public async Task<List<Role>> TGetAllAsync()
        {
            return await _roleDal.GetAllAsync();
        }

        public async Task<Role> TGetByIdAsync(int id)
        {
            return await _roleDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(Role entity)
        {
            await _roleDal.UpdateAsync(entity);
        }
    }
}
