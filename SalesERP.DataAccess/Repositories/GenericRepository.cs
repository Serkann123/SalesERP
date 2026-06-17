using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Abstract;
using System.Linq.Expressions;

namespace SalesERP.DataAccess.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class, IDeletable
    {
        private readonly SalesERPContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(SalesERPContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task CreateAsync(T entity)
        {
            _dbSet.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            entity.Status = false;
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            var entityType = _context.Model.FindEntityType(typeof(T));
            var primaryKey = _context.Model
            .FindEntityType(typeof(T))?.FindPrimaryKey()?.Properties.Select(x => x.Name).FirstOrDefault();

            return await _dbSet.Where(x => x.Status == true).OrderBy(e => EF.Property<object>(e, primaryKey))
           .ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public IQueryable<T> GetQueryable(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _context.Set<T>().AsQueryable();

            // Dışarıdan gönderilen ne kadar Include varsa sorguya ekliyoruz
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            // PrimaryKey bulma ve sıralama işini yapıyoruz.
            var primaryKey = _context.Model.FindEntityType(typeof(T))
                                ?.FindPrimaryKey()?.Properties.Select(x => x.Name).FirstOrDefault();

            if (primaryKey != null)
            {
                query = query.OrderBy(e => EF.Property<object>(e, primaryKey));
            }

            return query;
        }
    }
}
