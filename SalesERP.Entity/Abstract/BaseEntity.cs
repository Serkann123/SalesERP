
namespace SalesERP.Entity.Abstract
{
    public abstract class BaseEntity : IDeletable
    {
        public bool Status { get; set; } = true;
    }
}
