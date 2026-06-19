using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public class CategorySeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new { CategoryId = 1, Name = "Gýda ve Atýþtýrmalýk", Description = "Market, büfe ve bakkallar için hýzlý tüketim gýda ürünleri", Status = true },
                new { CategoryId = 2, Name = "Ýçecek", Description = "Soðuk dolap ve raf satýþýna uygun içecek ürünleri", Status = true },
                new { CategoryId = 3, Name = "Temizlik", Description = "Ev ve iþyeri temizliði için deterjan, hijyen ve bakým ürünleri", Status = true },
                new { CategoryId = 4, Name = "Kýrtasiye", Description = "Ofis, okul ve küçük iþletmeler için kýrtasiye ürünleri", Status = true },
                new { CategoryId = 5, Name = "Kiþisel Bakým", Description = "Kozmetik ve kiþisel hijyen ürünleri", Status = true },
                new { CategoryId = 6, Name = "Kaðýt Ürünleri", Description = "Peçete, havlu, tuvalet kaðýdý ve tek kullanýmlýk ürünler", Status = true },
                new { CategoryId = 7, Name = "Mutfak Sarf", Description = "Kafe, lokanta ve marketler için mutfak sarf malzemeleri", Status = true },
                new { CategoryId = 8, Name = "Evcil Hayvan", Description = "Petshop ve market kanalý için evcil hayvan ürünleri", Status = false },
                new { CategoryId = 9, Name = "Elektrik Sarf", Description = "Küçük iþletmeler için pil, ampul ve temel elektrik sarf ürünleri", Status = true },
                new { CategoryId = 10, Name = "Promosyon Ürünleri", Description = "Sezonluk ve kampanyalý satýþ destek ürünleri", Status = false }
            );
        }
    }
}