
using Microsoft.EntityFrameworkCore;

namespace SalesERP.DataAccess.Seeds
{
    public interface IEntitySeed
    {
        void Seed(ModelBuilder modelBuilder);
    }
}
