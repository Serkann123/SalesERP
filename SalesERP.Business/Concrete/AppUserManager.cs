using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class AppUserManager : IAppUserService
    {
        private readonly IAppUserDal _userDal;
        public AppUserManager(IAppUserDal userDal)
        {
            _userDal = userDal;
        }

        public async Task TCreateAsync(AppUser entity)
        {
            await _userDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(AppUser entity)
        {
            await _userDal.DeleteAsync(entity);
        }

        public async Task<List<AppUser>> TGetAllAsync()
        {
            return await _userDal.GetAllAsync();
        }

        public async Task<AppUser> TGetByIdAsync(int id)
        {
            return await _userDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(AppUser entity)
        {
            await _userDal.UpdateAsync(entity);
        }
    }
}
