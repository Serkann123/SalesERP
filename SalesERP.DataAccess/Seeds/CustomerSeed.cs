using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;

namespace SalesERP.DataAccess.Seeds
{
    public class CustomerSeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasData(
                new { CustomerId = 1, Name = "Akdeniz Mini Market", Phone = "05311000137", Address = "Kýzýlarýk Mah. 2810 Sok. No:12", City = "Antalya", District = "Muratpaþa", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 2, Name = "Yýldýz Büfe", Phone = "05321000274", Address = "Osmanaða Mah. Söðütlüçeþme Cad. No:45", City = "Ýstanbul", District = "Kadýköy", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 3, Name = "Bereket Gýda Pazarý", Phone = "05331000411", Address = "Birlik Mah. 450. Cad. No:18", City = "Ankara", District = "Çankaya", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 4, Name = "Umut Kýrtasiye", Phone = "05341000548", Address = "Alsancak Mah. Kýbrýs Þehitleri Cad. No:71", City = "Ýzmir", District = "Konak", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 5, Name = "Kardeþler Bakkaliyesi", Phone = "05351000685", Address = "Görükle Mah. Atatürk Cad. No:9", City = "Bursa", District = "Nilüfer", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 6, Name = "Þahin Tekel Bayii", Phone = "05361000822", Address = "Viþnelik Mah. Atayurt Sok. No:6", City = "Eskiþehir", District = "Odunpazarý", Status = true, CustomerType = (CustomerTypeEnum)3 },
                new { CustomerId = 7, Name = "Mavi Köþe Market", Phone = "05371000959", Address = "Yokuþbaþý Mah. Cevat Þakir Cad. No:33", City = "Muðla", District = "Bodrum", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 8, Name = "Çýnar Temizlik Ürünleri", Phone = "05381001096", Address = "Bosna Hersek Mah. Mesaj Cad. No:20", City = "Konya", District = "Selçuklu", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 9, Name = "Ege Ofis Kýrtasiye", Phone = "05391001233", Address = "Güzelhisar Mah. Adnan Menderes Bul. No:54", City = "Aydýn", District = "Efeler", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 10, Name = "Karadeniz Gýda", Phone = "05401001370", Address = "Mimar Sinan Mah. 152. Sok. No:3", City = "Samsun", District = "Atakum", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 11, Name = "Dostlar Lokantasý", Phone = "05411001507", Address = "Reþatbey Mah. Ordu Cad. No:16", City = "Adana", District = "Seyhan", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 12, Name = "Güneþ Kuruyemiþ", Phone = "05421001644", Address = "Pozcu Mah. 1402 Sok. No:11", City = "Mersin", District = "Yeniþehir", Status = false, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 13, Name = "Ayaz Petshop", Phone = "05431001781", Address = "Alparslan Mah. Sivas Cad. No:82", City = "Kayseri", District = "Melikgazi", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 14, Name = "Damla Su ve Ýçecek", Phone = "05441001918", Address = "Yeniþehir Mah. Gazi Mustafa Kemal Bul. No:29", City = "Kocaeli", District = "Ýzmit", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 15, Name = "Sevgi Kantin", Phone = "05451002055", Address = "Ýnönü Mah. Yavuz Selim Bul. No:7", City = "Trabzon", District = "Ortahisar", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 16, Name = "Özlem Manav", Phone = "05461002192", Address = "Muhittin Mah. Omurtak Cad. No:41", City = "Tekirdað", District = "Çorlu", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 17, Name = "Huzur Cafe", Phone = "05471002329", Address = "Paþaalaný Mah. Yeni Ýzmir Cad. No:22", City = "Balýkesir", District = "Karesi", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 18, Name = "Baran Market", Phone = "05481002466", Address = "Peyas Mah. Diclekent Bul. No:35", City = "Diyarbakýr", District = "Kayapýnar", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 19, Name = "Saray Pastanesi", Phone = "05491002603", Address = "Binevler Mah. Üniversite Bul. No:14", City = "Gaziantep", District = "Þahinbey", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 20, Name = "Kilim Ofis Malzemeleri", Phone = "05501002740", Address = "Bahçelievler Mah. Atatürk Bul. No:63", City = "Þanlýurfa", District = "Haliliye", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 21, Name = "Doða Temizlik Market", Phone = "05511002877", Address = "Laleli Mah. Mehmet Akif Ersoy Cad. No:27", City = "Manisa", District = "Yunusemre", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 22, Name = "Papatya Kýrtasiye", Phone = "05521003014", Address = "Kýnýklý Mah. Çamlýk Cad. No:10", City = "Denizli", District = "Pamukkale", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 23, Name = "Kumsal Büfe", Phone = "05531003151", Address = "Zuhuratbaba Mah. Ýncirli Cad. No:91", City = "Ýstanbul", District = "Bakýrköy", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 24, Name = "Anadolu Toptan", Phone = "05541003288", Address = "Etlik Mah. Ayvalý Cad. No:48", City = "Ankara", District = "Keçiören", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 25, Name = "Erenler Gýda", Phone = "05551003425", Address = "Semerciler Mah. Çark Cad. No:19", City = "Sakarya", District = "Adapazarý", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 26, Name = "Yeni Mahalle Market", Phone = "05561003562", Address = "Bostanlý Mah. Cemal Gürsel Cad. No:126", City = "Ýzmir", District = "Karþýyaka", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 27, Name = "Ýpek Lokantasý", Phone = "05571003699", Address = "Altýparmak Mah. Stadyum Cad. No:34", City = "Bursa", District = "Osmangazi", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 28, Name = "Þifa Eczane Sarf", Phone = "05581003836", Address = "Varsak Karþýyaka Mah. Süleyman Demirel Bul. No:58", City = "Antalya", District = "Kepez", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 29, Name = "Kral Tekel", Phone = "05591003973", Address = "Mimar Sinan Mah. Hakimiyeti Milliye Cad. No:8", City = "Ýstanbul", District = "Üsküdar", Status = true, CustomerType = (CustomerTypeEnum)3 },
                new { CustomerId = 30, Name = "Nehir Cafe Market", Phone = "05601004110", Address = "Hoþnudiye Mah. Ýsmet Ýnönü Cad. No:37", City = "Eskiþehir", District = "Tepebaþý", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 31, Name = "Kanyon Kýrtasiye", Phone = "05611004247", Address = "Demetevler Mah. 358. Cad. No:5", City = "Ankara", District = "Yenimahalle", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 32, Name = "Kuzey Petshop", Phone = "05621004384", Address = "Kazýmdirik Mah. 173. Sok. No:44", City = "Ýzmir", District = "Bornova", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 33, Name = "Yaren Temizlik", Phone = "05631004521", Address = "Aziziye Mah. Mevlana Cad. No:24", City = "Konya", District = "Karatay", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 34, Name = "Sahil Mini Market", Phone = "05641004658", Address = "Viranþehir Mah. Gazi Mustafa Kemal Bul. No:76", City = "Mersin", District = "Mezitli", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 35, Name = "Kaptan Büfe", Phone = "05651004795", Address = "Tuzla Mah. Cahit Gündüz Cad. No:15", City = "Muðla", District = "Fethiye", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 36, Name = "Lale Çiçek ve Hediyelik", Phone = "05661004932", Address = "Sinanpaþa Mah. Barbaros Bul. No:21", City = "Ýstanbul", District = "Beþiktaþ", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 37, Name = "Bozkýr Bakkal", Phone = "05671005069", Address = "Sahabiye Mah. Ahmet Paþa Cad. No:17", City = "Kayseri", District = "Kocasinan", Status = false, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 38, Name = "Altýneller Pastanesi", Phone = "05681005206", Address = "Kale Mah. Kazýmpaþa Cad. No:13", City = "Samsun", District = "Ýlkadým", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 39, Name = "Çeþme Ofis", Phone = "05691005343", Address = "Alaçatý Mah. Ýnönü Cad. No:52", City = "Ýzmir", District = "Çeþme", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 40, Name = "Kale Market", Phone = "05701005480", Address = "Kemalpaþa Mah. Çarþý Cad. No:6", City = "Çanakkale", District = "Merkez", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 41, Name = "Yeþil Vadi Market", Phone = "05711005617", Address = "Borazanlar Mah. Ýzzet Baysal Cad. No:88", City = "Bolu", District = "Merkez", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 42, Name = "Merve Kantin", Phone = "05721005754", Address = "Osman Yýlmaz Mah. Ýstanbul Cad. No:31", City = "Kocaeli", District = "Gebze", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 43, Name = "Köprübaþý Kuruyemiþ", Phone = "05731005891", Address = "Nefsipulathane Mah. Sahil Cad. No:18", City = "Trabzon", District = "Akçaabat", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 44, Name = "Doðan Gýda", Phone = "05741006028", Address = "Muratpaþa Mah. Cumhuriyet Cad. No:40", City = "Erzurum", District = "Yakutiye", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 45, Name = "Fýrat Market", Phone = "05751006165", Address = "Rýzaiye Mah. Gazi Cad. No:26", City = "Elazýð", District = "Merkez", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 46, Name = "Kardeþler Temizlik", Phone = "05761006302", Address = "Saray Mah. Ýnönü Cad. No:55", City = "Malatya", District = "Battalgazi", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 47, Name = "Vadi Petshop", Phone = "05771006439", Address = "Mahfesýðmaz Mah. Turgut Özal Bul. No:64", City = "Adana", District = "Çukurova", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 48, Name = "Þarküteri Lezzet", Phone = "05781006576", Address = "Akþemsettin Mah. Fevzipaþa Cad. No:112", City = "Ýstanbul", District = "Fatih", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 49, Name = "Rota Kafe", Phone = "05791006713", Address = "Boðaziçi Mah. Natoyolu Cad. No:72", City = "Ankara", District = "Mamak", Status = false, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 50, Name = "Sedef Market", Phone = "05801006850", Address = "Menderes Mah. Koþuyolu Cad. No:9", City = "Ýzmir", District = "Buca", Status = true, CustomerType = (CustomerTypeEnum)1 }
            );
        }
    }
}