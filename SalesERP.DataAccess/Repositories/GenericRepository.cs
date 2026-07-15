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

        public virtual async Task<List<T>> GetAllAsync()
        {
            var primaryKey = GetPrimaryKeyName();

            IQueryable<T> query = _dbSet.Where(x => x.Status);

            if (primaryKey is not null)
            {
                query = query.OrderBy(
                    entity => EF.Property<object>(
                        entity,
                        primaryKey));
            }

            return await query.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            // Eğer gelen id ile eşleşen bir entity varsa ve Status true ise döndür,
            // aksi halde null döndür. yoksa status'ü false olan entity'yi döndürürdük ekrana.
            var entity = await _dbSet.FindAsync(id);
            return (entity != null && entity.Status) ? entity : null;

        }

        public async Task CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            entity.Status = false;
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }


        public IQueryable<T> GetQueryable(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.Where(x => x.Status);

            // Dışarıdan gönderilen ne kadar Include varsa sorguya ekliyoruz
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            var primaryKey = GetPrimaryKeyName();

            if (primaryKey != null)
            {
                query = query.OrderBy(e => EF.Property<object>(e, primaryKey));
            }

            return query;
        }

        // İlgili entity sınıfının Primary Key alan adını dinamik olarak bulur.
        private string GetPrimaryKeyName()
        {
            return _context.Model.FindEntityType(typeof(T))
                ?.FindPrimaryKey()?.Properties.Select(x => x.Name).FirstOrDefault();
        }
    }
}
