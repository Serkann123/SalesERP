using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public class CategorySeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new { CategoryId = 1, Name = "Gıda ve Atıştırmalık", Description = "Market, büfe ve bakkallar için hızlı tüketim gıda ürünleri", Status = true },
                new { CategoryId = 2, Name = "İçecek", Description = "Soğuk dolap ve raf satışına uygun içecek ürünleri", Status = true },
                new { CategoryId = 3, Name = "Temizlik", Description = "Ev ve işyeri temizliği için deterjan, hijyen ve bakım ürünleri", Status = true },
                new { CategoryId = 4, Name = "Kırtasiye", Description = "Ofis, okul ve küçük işletmeler için kırtasiye ürünleri", Status = true },
                new { CategoryId = 5, Name = "Kişisel Bakım", Description = "Kozmetik ve kişisel hijyen ürünleri", Status = true },
                new { CategoryId = 6, Name = "Kağıt Ürünleri", Description = "Peçete, havlu, tuvalet kağıdı ve tek kullanımlık ürünler", Status = true },
                new { CategoryId = 7, Name = "Mutfak Sarf", Description = "Kafe, lokanta ve marketler için mutfak sarf malzemeleri", Status = true },
                new { CategoryId = 8, Name = "Evcil Hayvan", Description = "Petshop ve market kanalı için evcil hayvan ürünleri", Status = false },
                new { CategoryId = 9, Name = "Elektrik Sarf", Description = "Küçük işletmeler için pil, ampul ve temel elektrik sarf ürünleri", Status = true },
                new { CategoryId = 10, Name = "Promosyon Ürünleri", Description = "Sezonluk ve kampanyalı satış destek ürünleri", Status = false }
            );
        }
    }
}