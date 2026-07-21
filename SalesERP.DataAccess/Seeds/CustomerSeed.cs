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
                new { CustomerId = 1, Name = "Akdeniz Mini Market", Phone = "05311000137", Address = "Kızılarık Mah. 2810 Sok. No:12", City = "Antalya", District = "Muratpaşa", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 2, Name = "Yıldız Büfe", Phone = "05321000274", Address = "Osmanağa Mah. Söğütlüçeşme Cad. No:45", City = "İstanbul", District = "Kadıköy", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 3, Name = "Bereket Gıda Pazarı", Phone = "05331000411", Address = "Birlik Mah. 450. Cad. No:18", City = "Ankara", District = "Çankaya", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 4, Name = "Umut Kırtasiye", Phone = "05341000548", Address = "Alsancak Mah. Kıbrıs Şehitleri Cad. No:71", City = "İzmir", District = "Konak", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 5, Name = "Kardeşler Bakkaliyesi", Phone = "05351000685", Address = "Görükle Mah. Atatürk Cad. No:9", City = "Bursa", District = "Nilüfer", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 6, Name = "Şahin Tekel Bayii", Phone = "05361000822", Address = "Vişnelik Mah. Atayurt Sok. No:6", City = "Eskişehir", District = "Odunpazarı", Status = true, CustomerType = (CustomerTypeEnum)3 },
                new { CustomerId = 7, Name = "Mavi Köşe Market", Phone = "05371000959", Address = "Yokuşbaşı Mah. Cevat Şakir Cad. No:33", City = "Muğla", District = "Bodrum", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 8, Name = "Çınar Temizlik Ürünleri", Phone = "05381001096", Address = "Bosna Hersek Mah. Mesaj Cad. No:20", City = "Konya", District = "Selçuklu", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 9, Name = "Ege Ofis Kırtasiye", Phone = "05391001233", Address = "Güzelhisar Mah. Adnan Menderes Bul. No:54", City = "Aydın", District = "Efeler", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 10, Name = "Karadeniz Gıda", Phone = "05401001370", Address = "Mimar Sinan Mah. 152. Sok. No:3", City = "Samsun", District = "Atakum", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 11, Name = "Dostlar Lokantası", Phone = "05411001507", Address = "Reşatbey Mah. Ordu Cad. No:16", City = "Adana", District = "Seyhan", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 12, Name = "Güneş Kuruyemiş", Phone = "05421001644", Address = "Pozcu Mah. 1402 Sok. No:11", City = "Mersin", District = "Yenişehir", Status = false, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 13, Name = "Ayaz Petshop", Phone = "05431001781", Address = "Alparslan Mah. Sivas Cad. No:82", City = "Kayseri", District = "Melikgazi", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 14, Name = "Damla Su ve İçecek", Phone = "05441001918", Address = "Yenişehir Mah. Gazi Mustafa Kemal Bul. No:29", City = "Kocaeli", District = "İzmit", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 15, Name = "Sevgi Kantin", Phone = "05451002055", Address = "İnönü Mah. Yavuz Selim Bul. No:7", City = "Trabzon", District = "Ortahisar", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 16, Name = "Özlem Manav", Phone = "05461002192", Address = "Muhittin Mah. Omurtak Cad. No:41", City = "Tekirdağ", District = "Çorlu", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 17, Name = "Huzur Cafe", Phone = "05471002329", Address = "Paşaalanı Mah. Yeni İzmir Cad. No:22", City = "Balıkesir", District = "Karesi", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 18, Name = "Baran Market", Phone = "05481002466", Address = "Peyas Mah. Diclekent Bul. No:35", City = "Diyarbakır", District = "Kayapınar", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 19, Name = "Saray Pastanesi", Phone = "05491002603", Address = "Binevler Mah. Üniversite Bul. No:14", City = "Gaziantep", District = "Şahinbey", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 20, Name = "Kilim Ofis Malzemeleri", Phone = "05501002740", Address = "Bahçelievler Mah. Atatürk Bul. No:63", City = "Şanlıurfa", District = "Haliliye", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 21, Name = "Doğa Temizlik Market", Phone = "05511002877", Address = "Laleli Mah. Mehmet Akif Ersoy Cad. No:27", City = "Manisa", District = "Yunusemre", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 22, Name = "Papatya Kırtasiye", Phone = "05521003014", Address = "Kınıklı Mah. Çamlık Cad. No:10", City = "Denizli", District = "Pamukkale", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 23, Name = "Kumsal Büfe", Phone = "05531003151", Address = "Zuhuratbaba Mah. İncirli Cad. No:91", City = "İstanbul", District = "Bakırköy", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 24, Name = "Anadolu Toptan", Phone = "05541003288", Address = "Etlik Mah. Ayvalı Cad. No:48", City = "Ankara", District = "Keçiören", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 25, Name = "Erenler Gıda", Phone = "05551003425", Address = "Semerciler Mah. Çark Cad. No:19", City = "Sakarya", District = "Adapazarı", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 26, Name = "Yeni Mahalle Market", Phone = "05561003562", Address = "Bostanlı Mah. Cemal Gürsel Cad. No:126", City = "İzmir", District = "Karşıyaka", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 27, Name = "İpek Lokantası", Phone = "05571003699", Address = "Altıparmak Mah. Stadyum Cad. No:34", City = "Bursa", District = "Osmangazi", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 28, Name = "Şifa Eczane Sarf", Phone = "05581003836", Address = "Varsak Karşıyaka Mah. Süleyman Demirel Bul. No:58", City = "Antalya", District = "Kepez", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 29, Name = "Kral Tekel", Phone = "05591003973", Address = "Mimar Sinan Mah. Hakimiyeti Milliye Cad. No:8", City = "İstanbul", District = "Üsküdar", Status = true, CustomerType = (CustomerTypeEnum)3 },
                new { CustomerId = 30, Name = "Nehir Cafe Market", Phone = "05601004110", Address = "Hoşnudiye Mah. İsmet İnönü Cad. No:37", City = "Eskişehir", District = "Tepebaşı", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 31, Name = "Kanyon Kırtasiye", Phone = "05611004247", Address = "Demetevler Mah. 358. Cad. No:5", City = "Ankara", District = "Yenimahalle", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 32, Name = "Kuzey Petshop", Phone = "05621004384", Address = "Kazımdirik Mah. 173. Sok. No:44", City = "İzmir", District = "Bornova", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 33, Name = "Yaren Temizlik", Phone = "05631004521", Address = "Aziziye Mah. Mevlana Cad. No:24", City = "Konya", District = "Karatay", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 34, Name = "Sahil Mini Market", Phone = "05641004658", Address = "Viranşehir Mah. Gazi Mustafa Kemal Bul. No:76", City = "Mersin", District = "Mezitli", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 35, Name = "Kaptan Büfe", Phone = "05651004795", Address = "Tuzla Mah. Cahit Gündüz Cad. No:15", City = "Muğla", District = "Fethiye", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 36, Name = "Lale Çiçek ve Hediyelik", Phone = "05661004932", Address = "Sinanpaşa Mah. Barbaros Bul. No:21", City = "İstanbul", District = "Beşiktaş", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 37, Name = "Bozkır Bakkal", Phone = "05671005069", Address = "Sahabiye Mah. Ahmet Paşa Cad. No:17", City = "Kayseri", District = "Kocasinan", Status = false, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 38, Name = "Altıneller Pastanesi", Phone = "05681005206", Address = "Kale Mah. Kazımpaşa Cad. No:13", City = "Samsun", District = "İlkadım", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 39, Name = "Çeşme Ofis", Phone = "05691005343", Address = "Alaçatı Mah. İnönü Cad. No:52", City = "İzmir", District = "Çeşme", Status = true, CustomerType = (CustomerTypeEnum)2 },
                new { CustomerId = 40, Name = "Kale Market", Phone = "05701005480", Address = "Kemalpaşa Mah. Çarşı Cad. No:6", City = "Çanakkale", District = "Merkez", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 41, Name = "Yeşil Vadi Market", Phone = "05711005617", Address = "Borazanlar Mah. İzzet Baysal Cad. No:88", City = "Bolu", District = "Merkez", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 42, Name = "Merve Kantin", Phone = "05721005754", Address = "Osman Yılmaz Mah. İstanbul Cad. No:31", City = "Kocaeli", District = "Gebze", Status = true, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 43, Name = "Köprübaşı Kuruyemiş", Phone = "05731005891", Address = "Nefsipulathane Mah. Sahil Cad. No:18", City = "Trabzon", District = "Akçaabat", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 44, Name = "Doğan Gıda", Phone = "05741006028", Address = "Muratpaşa Mah. Cumhuriyet Cad. No:40", City = "Erzurum", District = "Yakutiye", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 45, Name = "Fırat Market", Phone = "05751006165", Address = "Rızaiye Mah. Gazi Cad. No:26", City = "Elazığ", District = "Merkez", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 46, Name = "Kardeşler Temizlik", Phone = "05761006302", Address = "Saray Mah. İnönü Cad. No:55", City = "Malatya", District = "Battalgazi", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 47, Name = "Vadi Petshop", Phone = "05771006439", Address = "Mahfesığmaz Mah. Turgut Özal Bul. No:64", City = "Adana", District = "Çukurova", Status = true, CustomerType = (CustomerTypeEnum)5 },
                new { CustomerId = 48, Name = "Şarküteri Lezzet", Phone = "05781006576", Address = "Akşemsettin Mah. Fevzipaşa Cad. No:112", City = "İstanbul", District = "Fatih", Status = true, CustomerType = (CustomerTypeEnum)1 },
                new { CustomerId = 49, Name = "Rota Kafe", Phone = "05791006713", Address = "Boğaziçi Mah. Natoyolu Cad. No:72", City = "Ankara", District = "Mamak", Status = false, CustomerType = (CustomerTypeEnum)4 },
                new { CustomerId = 50, Name = "Sedef Market", Phone = "05801006850", Address = "Menderes Mah. Koşuyolu Cad. No:9", City = "İzmir", District = "Buca", Status = true, CustomerType = (CustomerTypeEnum)1 }
            );
        }
    }
}