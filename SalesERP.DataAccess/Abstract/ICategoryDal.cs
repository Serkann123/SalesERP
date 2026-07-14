using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface ICategoryDal : IGenericDal<Category>
    {
        // Silme işlemi yapılmadan önce, bu kategoriye ait ürünlerin
        // olup olmadığını kontrol eder.
        Task<bool> HasProductsAsync(int categoryId);

        // Kategori adının benzersiz olup olmadığını kontrol eder.
        Task<bool> ExistsByNameAsync(string name,int? excludedCategoryId = null);
    }
}
