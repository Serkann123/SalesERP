using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAllSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "id", "concurrency_stamp", "description", "name", "normalized_name" },
                values: new object[,]
                {
                    { 1, null, "ERP sistemindeki tüm modüller üzerinde tam kontrol sağlar.", "Admin", "ADMIN" },
                    { 5, null, "Sistemi yönetir ve tüm verileri görür.", "Manager", "MANAGER" },
                    { 6, null, "Müşterilerden sipariş oluşturur.", "SalesRepresentative", "SALESREPRESENTATIVE" },
                    { 7, null, "Stok ve ürün hareketlerini yönetir.", "WarehouseOfficer", "WAREHOUSEOFFICER" },
                    { 8, null, "Tedarikçilerden ürün alımı yapar.", "PurchasingOfficer", "PURCHASINGOFFICER" },
                    { 9, null, "Fatura, ödeme ve kasa işlemlerini yönetir.", "AccountingOfficer", "ACCOUNTINGOFFICER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "id", "access_failed_count", "concurrency_stamp", "email", "email_confirmed", "image_url", "lockout_enabled", "lockout_end", "name", "normalized_email", "normalized_user_name", "password_hash", "phone_number", "phone_number_confirmed", "security_stamp", "surname", "two_factor_enabled", "user_name" },
                values: new object[,]
                {
                    { 1, 0, "10adbeca-d2d4-46dc-a7e0-f89dc306c5cc", "admin@saleserp.com", true, null, false, null, "System", "ADMIN@SALESERP.COM", "ADMIN", "AQAAAAIAAYagAAAAECSYklDAQotSHLAWdY9YNpES7o01qeQwJOmVfrfr2xMSWR+l8f0dfbEcyZr261TUXg==", null, false, "ca24e92c-c7d9-4e88-92cf-6cf726e89b49", "Admin", false, "admin" },
                    { 2, 0, "f5b8d6a4-79c5-41fb-8a45-2a09fa8e34dd", "manager@saleserp.com", true, null, false, null, "Manager", "MANAGER@SALESERP.COM", "MANAGER", "AQAAAAIAAYagAAAAEGfF01eA8AtlwCRD4uRWlIx7uGnQvWZqdToLNgC6E/ToCizy0YGlEgzBAB8vnRF5Fg==", null, false, "1d622d3c-27db-4292-879d-fda06afa5c5c", "User", false, "manager" },
                    { 3, 0, "f0db775c-f948-40b6-8b5a-0bf37c1db2db", "sales@saleserp.com", true, null, false, null, "Sales", "SALES@SALESERP.COM", "SALES", "AQAAAAIAAYagAAAAEDo7Qq+9gL0ARc2PeyzZu+QxcTJaLt06e2qRd5ui+h0iMDbCcD1u2IPP7rzoR9xiTw==", null, false, "032a1dee-5707-4c6f-9889-a4576c529b0c", "Representative", false, "sales" },
                    { 4, 0, "cb340803-479c-49e1-80a5-26cbfdce3ca8", "warehouse@saleserp.com", true, null, false, null, "Warehouse", "WAREHOUSE@SALESERP.COM", "WAREHOUSE", "AQAAAAIAAYagAAAAEELmEemGqih0oro9UrwhOOrWJDfuikYvUaD0tZNCGoYz7Pu5XJzFOd5sNsVGcJrfQA==", null, false, "5f0cadfe-cf36-4b08-b29f-37ab9bf261d6", "Officer", false, "warehouse" },
                    { 5, 0, "0c824ef9-578d-4c8c-915f-f85f09dea233", "purchasing@saleserp.com", true, null, false, null, "Purchasing", "PURCHASING@SALESERP.COM", "PURCHASING", "AQAAAAIAAYagAAAAEN25iuzJpoXkN0jJZti8PMfzinQpxRID34fdGVBLUJIsyvFpvz7PmtqR/Pqt8Biy4g==", null, false, "cb4915ca-17f7-4e5f-ae7b-40042e100919", "Officer", false, "purchasing" },
                    { 6, 0, "3fb3f4e0-9604-4843-9560-188dad52c506", "accounting@saleserp.com", true, null, false, null, "Accounting", "ACCOUNTING@SALESERP.COM", "ACCOUNTING", "AQAAAAIAAYagAAAAEM3LqrjFzIHrUq4/LbW7riGUzJshBI0Kg6QwIesoYTeSy64lpVoPDs5maYL+XQBgKA==", null, false, "38704ff8-accf-4fdb-997c-4da9c1b8591c", "Officer", false, "accounting" }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "category_id", "description", "name", "status" },
                values: new object[,]
                {
                    { 1, "Market, büfe ve bakkallar için hızlı tüketim gıda ürünleri", "Gıda ve Atıştırmalık", true },
                    { 2, "Soğuk dolap ve raf satışına uygun içecek ürünleri", "İçecek", true },
                    { 3, "Ev ve işyeri temizliği için deterjan, hijyen ve bakım ürünleri", "Temizlik", true },
                    { 4, "Ofis, okul ve küçük işletmeler için kırtasiye ürünleri", "Kırtasiye", true },
                    { 5, "Kozmetik ve kişisel hijyen ürünleri", "Kişisel Bakım", true },
                    { 6, "Peçete, havlu, tuvalet kağıdı ve tek kullanımlık ürünler", "Kağıt Ürünleri", true },
                    { 7, "Kafe, lokanta ve marketler için mutfak sarf malzemeleri", "Mutfak Sarf", true },
                    { 8, "Petshop ve market kanalı için evcil hayvan ürünleri", "Evcil Hayvan", false },
                    { 9, "Küçük işletmeler için pil, ampul ve temel elektrik sarf ürünleri", "Elektrik Sarf", true },
                    { 10, "Sezonluk ve kampanyalı satış destek ürünleri", "Promosyon Ürünleri", false }
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "customer_id", "address", "city", "district", "name", "phone", "status" },
                values: new object[,]
                {
                    { 1, "Kızılarık Mah. 2810 Sok. No:12", "Antalya", "Muratpaşa", "Akdeniz Mini Market", "05311000137", true },
                    { 2, "Osmanağa Mah. Söğütlüçeşme Cad. No:45", "İstanbul", "Kadıköy", "Yıldız Büfe", "05321000274", true },
                    { 3, "Birlik Mah. 450. Cad. No:18", "Ankara", "Çankaya", "Bereket Gıda Pazarı", "05331000411", true },
                    { 4, "Alsancak Mah. Kıbrıs Şehitleri Cad. No:71", "İzmir", "Konak", "Umut Kırtasiye", "05341000548", true },
                    { 5, "Görükle Mah. Atatürk Cad. No:9", "Bursa", "Nilüfer", "Kardeşler Bakkaliyesi", "05351000685", true },
                    { 6, "Vişnelik Mah. Atayurt Sok. No:6", "Eskişehir", "Odunpazarı", "Şahin Tekel Bayii", "05361000822", true },
                    { 7, "Yokuşbaşı Mah. Cevat Şakir Cad. No:33", "Muğla", "Bodrum", "Mavi Köşe Market", "05371000959", true },
                    { 8, "Bosna Hersek Mah. Mesaj Cad. No:20", "Konya", "Selçuklu", "Çınar Temizlik Ürünleri", "05381001096", true },
                    { 9, "Güzelhisar Mah. Adnan Menderes Bul. No:54", "Aydın", "Efeler", "Ege Ofis Kırtasiye", "05391001233", true },
                    { 10, "Mimar Sinan Mah. 152. Sok. No:3", "Samsun", "Atakum", "Karadeniz Gıda", "05401001370", true },
                    { 11, "Reşatbey Mah. Ordu Cad. No:16", "Adana", "Seyhan", "Dostlar Lokantası", "05411001507", true },
                    { 12, "Pozcu Mah. 1402 Sok. No:11", "Mersin", "Yenişehir", "Güneş Kuruyemiş", "05421001644", false },
                    { 13, "Alparslan Mah. Sivas Cad. No:82", "Kayseri", "Melikgazi", "Ayaz Petshop", "05431001781", true },
                    { 14, "Yenişehir Mah. Gazi Mustafa Kemal Bul. No:29", "Kocaeli", "İzmit", "Damla Su ve İçecek", "05441001918", true },
                    { 15, "İnönü Mah. Yavuz Selim Bul. No:7", "Trabzon", "Ortahisar", "Sevgi Kantin", "05451002055", true },
                    { 16, "Muhittin Mah. Omurtak Cad. No:41", "Tekirdağ", "Çorlu", "Özlem Manav", "05461002192", true },
                    { 17, "Paşaalanı Mah. Yeni İzmir Cad. No:22", "Balıkesir", "Karesi", "Huzur Cafe", "05471002329", true },
                    { 18, "Peyas Mah. Diclekent Bul. No:35", "Diyarbakır", "Kayapınar", "Baran Market", "05481002466", true },
                    { 19, "Binevler Mah. Üniversite Bul. No:14", "Gaziantep", "Şahinbey", "Saray Pastanesi", "05491002603", true },
                    { 20, "Bahçelievler Mah. Atatürk Bul. No:63", "Şanlıurfa", "Haliliye", "Kilim Ofis Malzemeleri", "05501002740", true },
                    { 21, "Laleli Mah. Mehmet Akif Ersoy Cad. No:27", "Manisa", "Yunusemre", "Doğa Temizlik Market", "05511002877", true },
                    { 22, "Kınıklı Mah. Çamlık Cad. No:10", "Denizli", "Pamukkale", "Papatya Kırtasiye", "05521003014", true },
                    { 23, "Zuhuratbaba Mah. İncirli Cad. No:91", "İstanbul", "Bakırköy", "Kumsal Büfe", "05531003151", true },
                    { 24, "Etlik Mah. Ayvalı Cad. No:48", "Ankara", "Keçiören", "Anadolu Toptan", "05541003288", true },
                    { 25, "Semerciler Mah. Çark Cad. No:19", "Sakarya", "Adapazarı", "Erenler Gıda", "05551003425", true },
                    { 26, "Bostanlı Mah. Cemal Gürsel Cad. No:126", "İzmir", "Karşıyaka", "Yeni Mahalle Market", "05561003562", true },
                    { 27, "Altıparmak Mah. Stadyum Cad. No:34", "Bursa", "Osmangazi", "İpek Lokantası", "05571003699", true },
                    { 28, "Varsak Karşıyaka Mah. Süleyman Demirel Bul. No:58", "Antalya", "Kepez", "Şifa Eczane Sarf", "05581003836", true },
                    { 29, "Mimar Sinan Mah. Hakimiyeti Milliye Cad. No:8", "İstanbul", "Üsküdar", "Kral Tekel", "05591003973", true },
                    { 30, "Hoşnudiye Mah. İsmet İnönü Cad. No:37", "Eskişehir", "Tepebaşı", "Nehir Cafe Market", "05601004110", true },
                    { 31, "Demetevler Mah. 358. Cad. No:5", "Ankara", "Yenimahalle", "Kanyon Kırtasiye", "05611004247", true },
                    { 32, "Kazımdirik Mah. 173. Sok. No:44", "İzmir", "Bornova", "Kuzey Petshop", "05621004384", true },
                    { 33, "Aziziye Mah. Mevlana Cad. No:24", "Konya", "Karatay", "Yaren Temizlik", "05631004521", true },
                    { 34, "Viranşehir Mah. Gazi Mustafa Kemal Bul. No:76", "Mersin", "Mezitli", "Sahil Mini Market", "05641004658", true },
                    { 35, "Tuzla Mah. Cahit Gündüz Cad. No:15", "Muğla", "Fethiye", "Kaptan Büfe", "05651004795", true },
                    { 36, "Sinanpaşa Mah. Barbaros Bul. No:21", "İstanbul", "Beşiktaş", "Lale Çiçek ve Hediyelik", "05661004932", true },
                    { 37, "Sahabiye Mah. Ahmet Paşa Cad. No:17", "Kayseri", "Kocasinan", "Bozkır Bakkal", "05671005069", false },
                    { 38, "Kale Mah. Kazımpaşa Cad. No:13", "Samsun", "İlkadım", "Altıneller Pastanesi", "05681005206", true },
                    { 39, "Alaçatı Mah. İnönü Cad. No:52", "İzmir", "Çeşme", "Çeşme Ofis", "05691005343", true },
                    { 40, "Kemalpaşa Mah. Çarşı Cad. No:6", "Çanakkale", "Merkez", "Kale Market", "05701005480", true },
                    { 41, "Borazanlar Mah. İzzet Baysal Cad. No:88", "Bolu", "Merkez", "Yeşil Vadi Market", "05711005617", true },
                    { 42, "Osman Yılmaz Mah. İstanbul Cad. No:31", "Kocaeli", "Gebze", "Merve Kantin", "05721005754", true },
                    { 43, "Nefsipulathane Mah. Sahil Cad. No:18", "Trabzon", "Akçaabat", "Köprübaşı Kuruyemiş", "05731005891", true },
                    { 44, "Muratpaşa Mah. Cumhuriyet Cad. No:40", "Erzurum", "Yakutiye", "Doğan Gıda", "05741006028", true },
                    { 45, "Rızaiye Mah. Gazi Cad. No:26", "Elazığ", "Merkez", "Fırat Market", "05751006165", true },
                    { 46, "Saray Mah. İnönü Cad. No:55", "Malatya", "Battalgazi", "Kardeşler Temizlik", "05761006302", true },
                    { 47, "Mahfesığmaz Mah. Turgut Özal Bul. No:64", "Adana", "Çukurova", "Vadi Petshop", "05771006439", true },
                    { 48, "Akşemsettin Mah. Fevzipaşa Cad. No:112", "İstanbul", "Fatih", "Şarküteri Lezzet", "05781006576", true },
                    { 49, "Boğaziçi Mah. Natoyolu Cad. No:72", "Ankara", "Mamak", "Rota Kafe", "05791006713", false },
                    { 50, "Menderes Mah. Koşuyolu Cad. No:9", "İzmir", "Buca", "Sedef Market", "05801006850", true }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "role_id", "user_id" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 5, 2 },
                    { 6, 3 },
                    { 7, 4 },
                    { 8, 5 },
                    { 9, 6 }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "order_id", "customer_id", "delivery_address", "description", "order_date", "order_status", "status", "total_amount", "user_id" },
                values: new object[,]
                {
                    { 1, 1, "Kızılarık Mah. 2810 Sok. No:12", "Akdeniz Mini Market için saha satış siparişi", new DateTime(2025, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 359.60m, 2 },
                    { 2, 2, "Osmanağa Mah. Söğütlüçeşme Cad. No:45", "Yıldız Büfe için saha satış siparişi", new DateTime(2025, 1, 25, 11, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1449.50m, 3 },
                    { 3, 3, "Birlik Mah. 450. Cad. No:18", "Bereket Gıda Pazarı için saha satış siparişi", new DateTime(2025, 2, 4, 12, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1499.40m, 4 },
                    { 4, 4, "Alsancak Mah. Kıbrıs Şehitleri Cad. No:71", "Umut Kırtasiye için saha satış siparişi", new DateTime(2025, 2, 14, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 959.20m, 5 },
                    { 5, 5, "Görükle Mah. Atatürk Cad. No:9", "Kardeşler Bakkaliyesi için saha satış siparişi", new DateTime(2025, 2, 19, 14, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1699.00m, 1 },
                    { 6, 6, "Vişnelik Mah. Atayurt Sok. No:6", "Şahin Tekel Bayii için saha satış siparişi", new DateTime(2025, 3, 1, 15, 0, 0, 0, DateTimeKind.Utc), "Pending", true, 2998.80m, 2 },
                    { 7, 7, "Yokuşbaşı Mah. Cevat Şakir Cad. No:33", "Mavi Köşe Market için saha satış siparişi", new DateTime(2025, 3, 11, 9, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1048.50m, 3 },
                    { 8, 8, "Bosna Hersek Mah. Mesaj Cad. No:20", "Çınar Temizlik Ürünleri için saha satış siparişi", new DateTime(2025, 3, 21, 10, 0, 0, 0, DateTimeKind.Utc), "Cancelled", true, 4498.00m, 4 },
                    { 9, 9, "Güzelhisar Mah. Adnan Menderes Bul. No:54", "Ege Ofis Kırtasiye için saha satış siparişi", new DateTime(2025, 3, 31, 11, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 389.70m, 5 },
                    { 10, 10, "Mimar Sinan Mah. 152. Sok. No:3", "Karadeniz Gıda için saha satış siparişi", new DateTime(2025, 4, 5, 12, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 879.60m, 1 },
                    { 11, 11, "Reşatbey Mah. Ordu Cad. No:16", "Dostlar Lokantası için saha satış siparişi", new DateTime(2025, 4, 15, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1249.50m, 2 },
                    { 12, 12, "Pozcu Mah. 1402 Sok. No:11", "Güneş Kuruyemiş için saha satış siparişi", new DateTime(2025, 4, 25, 14, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 449.40m, 3 },
                    { 13, 13, "Alparslan Mah. Sivas Cad. No:82", "Ayaz Petshop için saha satış siparişi", new DateTime(2025, 5, 5, 15, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1279.20m, 4 },
                    { 14, 14, "Yenişehir Mah. Gazi Mustafa Kemal Bul. No:29", "Damla Su ve İçecek için saha satış siparişi", new DateTime(2025, 5, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Pending", true, 899.00m, 5 },
                    { 15, 15, "İnönü Mah. Yavuz Selim Bul. No:7", "Sevgi Kantin için saha satış siparişi", new DateTime(2025, 5, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1678.80m, 1 },
                    { 16, 16, "Muhittin Mah. Omurtak Cad. No:41", "Özlem Manav için saha satış siparişi", new DateTime(2025, 5, 30, 11, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 5248.50m, 2 },
                    { 17, 17, "Paşaalanı Mah. Yeni İzmir Cad. No:22", "Huzur Cafe için saha satış siparişi", new DateTime(2025, 6, 9, 12, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 3398.00m, 3 },
                    { 18, 18, "Peyas Mah. Diclekent Bul. No:35", "Baran Market için saha satış siparişi", new DateTime(2025, 6, 19, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 569.70m, 4 },
                    { 19, 19, "Binevler Mah. Üniversite Bul. No:14", "Saray Pastanesi için saha satış siparişi", new DateTime(2025, 6, 29, 14, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 459.60m, 5 },
                    { 20, 20, "Bahçelievler Mah. Atatürk Bul. No:63", "Kilim Ofis Malzemeleri için saha satış siparişi", new DateTime(2025, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1449.50m, 1 },
                    { 21, 21, "Laleli Mah. Mehmet Akif Ersoy Cad. No:27", "Doğa Temizlik Market için saha satış siparişi", new DateTime(2025, 7, 14, 9, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1199.40m, 2 },
                    { 22, 22, "Kınıklı Mah. Çamlık Cad. No:10", "Papatya Kırtasiye için saha satış siparişi", new DateTime(2025, 7, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1239.20m, 3 },
                    { 23, 23, "Zuhuratbaba Mah. İncirli Cad. No:91", "Kumsal Büfe için saha satış siparişi", new DateTime(2025, 8, 3, 11, 0, 0, 0, DateTimeKind.Utc), "Cancelled", false, 1599.00m, 4 },
                    { 24, 24, "Etlik Mah. Ayvalı Cad. No:48", "Anadolu Toptan için saha satış siparişi", new DateTime(2025, 8, 13, 12, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 598.80m, 5 },
                    { 25, 25, "Semerciler Mah. Çark Cad. No:19", "Erenler Gıda için saha satış siparişi", new DateTime(2025, 8, 18, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 2248.50m, 1 },
                    { 26, 26, "Bostanlı Mah. Cemal Gürsel Cad. No:126", "Yeni Mahalle Market için saha satış siparişi", new DateTime(2025, 8, 28, 14, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 3198.00m, 2 },
                    { 27, 27, "Altıparmak Mah. Stadyum Cad. No:34", "İpek Lokantası için saha satış siparişi", new DateTime(2025, 9, 7, 15, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 569.70m, 3 },
                    { 28, 28, "Varsak Karşıyaka Mah. Süleyman Demirel Bul. No:58", "Şifa Eczane Sarf için saha satış siparişi", new DateTime(2025, 9, 17, 9, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 519.60m, 4 },
                    { 29, 29, "Mimar Sinan Mah. Hakimiyeti Milliye Cad. No:8", "Kral Tekel için saha satış siparişi", new DateTime(2025, 9, 27, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 848.75m, 5 },
                    { 30, 30, "Hoşnudiye Mah. İsmet İnönü Cad. No:37", "Nehir Cafe Market için saha satış siparişi", new DateTime(2025, 10, 2, 11, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 539.40m, 1 },
                    { 31, 31, "Demetevler Mah. 358. Cad. No:5", "Kanyon Kırtasiye için saha satış siparişi", new DateTime(2025, 10, 12, 12, 0, 0, 0, DateTimeKind.Utc), "Pending", true, 799.20m, 2 },
                    { 32, 32, "Kazımdirik Mah. 173. Sok. No:44", "Kuzey Petshop için saha satış siparişi", new DateTime(2025, 10, 22, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 7999.00m, 3 },
                    { 33, 33, "Aziziye Mah. Mevlana Cad. No:24", "Yaren Temizlik için saha satış siparişi", new DateTime(2025, 11, 1, 14, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 5398.80m, 4 },
                    { 34, 34, "Viranşehir Mah. Gazi Mustafa Kemal Bul. No:76", "Sahil Mini Market için saha satış siparişi", new DateTime(2025, 11, 11, 15, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 598.50m, 5 },
                    { 35, 35, "Tuzla Mah. Cahit Gündüz Cad. No:15", "Kaptan Büfe için saha satış siparişi", new DateTime(2025, 11, 16, 9, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 4398.00m, 1 },
                    { 36, 36, "Sinanpaşa Mah. Barbaros Bul. No:21", "Lale Çiçek ve Hediyelik için saha satış siparişi", new DateTime(2025, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 898.50m, 2 },
                    { 37, 37, "Sahabiye Mah. Ahmet Paşa Cad. No:17", "Bozkır Bakkal için saha satış siparişi", new DateTime(2025, 12, 6, 11, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1140.00m, 3 },
                    { 38, 38, "Kale Mah. Kazımpaşa Cad. No:13", "Altıneller Pastanesi için saha satış siparişi", new DateTime(2025, 12, 16, 12, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 424.50m, 4 },
                    { 39, 39, "Alaçatı Mah. İnönü Cad. No:52", "Çeşme Ofis için saha satış siparişi", new DateTime(2025, 12, 26, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1079.40m, 5 },
                    { 40, 40, "Kemalpaşa Mah. Çarşı Cad. No:6", "Kale Market için saha satış siparişi", new DateTime(2025, 12, 31, 14, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 2399.20m, 1 },
                    { 41, 41, "Borazanlar Mah. İzzet Baysal Cad. No:88", "Yeşil Vadi Market için saha satış siparişi", new DateTime(2026, 1, 10, 15, 0, 0, 0, DateTimeKind.Utc), "Cancelled", false, 1499.00m, 2 },
                    { 42, 42, "Osman Yılmaz Mah. İstanbul Cad. No:31", "Merve Kantin için saha satış siparişi", new DateTime(2026, 1, 20, 9, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 4798.80m, 3 },
                    { 43, 43, "Nefsipulathane Mah. Sahil Cad. No:18", "Köprübaşı Kuruyemiş için saha satış siparişi", new DateTime(2026, 1, 30, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 5248.50m, 4 },
                    { 44, 44, "Muratpaşa Mah. Cumhuriyet Cad. No:40", "Doğan Gıda için saha satış siparişi", new DateTime(2026, 2, 9, 11, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 4300.00m, 5 },
                    { 45, 45, "Rızaiye Mah. Gazi Cad. No:26", "Fırat Market için saha satış siparişi", new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 164.70m, 1 },
                    { 46, 46, "Saray Mah. İnönü Cad. No:55", "Kardeşler Temizlik için saha satış siparişi", new DateTime(2026, 2, 24, 13, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 799.60m, 2 },
                    { 47, 47, "Mahfesığmaz Mah. Turgut Özal Bul. No:64", "Vadi Petshop için saha satış siparişi", new DateTime(2026, 3, 6, 14, 0, 0, 0, DateTimeKind.Utc), "Pending", true, 649.50m, 3 },
                    { 48, 48, "Akşemsettin Mah. Fevzipaşa Cad. No:112", "Şarküteri Lezzet için saha satış siparişi", new DateTime(2026, 3, 16, 15, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 419.40m, 4 },
                    { 49, 49, "Boğaziçi Mah. Natoyolu Cad. No:72", "Rota Kafe için saha satış siparişi", new DateTime(2026, 3, 26, 9, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1919.20m, 5 },
                    { 50, 50, "Menderes Mah. Koşuyolu Cad. No:9", "Sedef Market için saha satış siparişi", new DateTime(2026, 3, 31, 10, 0, 0, 0, DateTimeKind.Utc), "Delivered", true, 1899.00m, 1 }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "product_id", "category_id", "description", "image_url", "name", "price", "status", "stock_quantity" },
                values: new object[,]
                {
                    { 1, 1, "Bakkal ve çay ocağı kullanımı için kristal toz şeker", "https://images.unsplash.com/photo-1581447101795-7714d896b250?w=400&h=400&fit=crop&q=80", "Toz Şeker 5 kg", 189.90m, true, 240 },
                    { 2, 1, "Market ve lokanta kanalına uygun ekonomik ayçiçek yağı", "https://images.unsplash.com/photo-1474979266404-7eaacbcd87c5?w=400&h=400&fit=crop&q=80", "Ayçiçek Yağı 5 L", 349.90m, true, 180 },
                    { 3, 1, "Pilavlık baldo pirinç, 5 kg paket", "https://images.unsplash.com/photo-1586201375761-83865001e31c?w=400&h=400&fit=crop&q=80", "Baldo Pirinç 5 kg", 299.50m, true, 150 },
                    { 4, 1, "Bakliyat reyonu için seçilmiş kuru fasulye", "https://images.unsplash.com/photo-1551462147-ff29053bfc14?w=400&h=400&fit=crop&q=80", "Kuru Fasulye 2.5 kg", 169.75m, true, 120 },
                    { 5, 1, "Lokanta ve market satışına uygun nohut", "https://images.unsplash.com/photo-1543339494-b4cd4f7ba686?w=400&h=400&fit=crop&q=80", "Nohut 2.5 kg", 154.90m, true, 130 },
                    { 6, 1, "Kırmızı mercimek, 2.5 kg ekonomik paket", "https://images.unsplash.com/photo-1515942400420-2b98fed1f515?w=400&h=400&fit=crop&q=80", "Mercimek Kırmızı 2.5 kg", 139.90m, true, 160 },
                    { 7, 1, "Dökme siyah çay, esnaf ve ofis tüketimi için", "https://images.unsplash.com/photo-1597481499750-3e6b22637e12?w=400&h=400&fit=crop&q=80", "Çay 1 kg", 224.90m, true, 210 },
                    { 8, 1, "Kahveci, büfe ve market satışı için Türk kahvesi", "https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=400&h=400&fit=crop&q=80", "Türk Kahvesi 250 g", 89.90m, true, 300 },
                    { 9, 1, "Koli içi 24 paket kakaolu bisküvi", "https://images.unsplash.com/photo-1558961363-fa8fdf82db35?w=400&h=400&fit=crop&q=80", "Bisküvi Kakaolu 24'lü", 215.00m, true, 95 },
                    { 10, 1, "Büfe ve kantinler için 36'lı gofret kolisi", "https://images.unsplash.com/photo-1548365328-8c6db3220e4c?w=400&h=400&fit=crop&q=80", "Çikolata Gofret 36'lı", 285.00m, true, 110 },
                    { 11, 2, "24'lü shrink ambalajlı pet su", "https://images.unsplash.com/photo-1608248597481-496100c80836?w=400&h=400&fit=crop&q=80", "Pet Su 0.5 L 24'lü", 89.90m, true, 500 },
                    { 12, 2, "Sade maden suyu, 24 şişe kasa", "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=400&h=400&fit=crop&q=80", "Maden Suyu 24'lü", 159.90m, true, 260 },
                    { 13, 2, "Restoran ve marketler için 12'li kola kolisi", "https://images.unsplash.com/photo-1622483767028-3f66f32aef97?w=400&h=400&fit=crop&q=80", "Kola 1 L 12'li", 349.90m, true, 140 },
                    { 14, 2, "Soğuk zincir satışına uygun 20'li ayran", "https://images.unsplash.com/photo-1528750951167-53d8a562aa11?w=400&h=400&fit=crop&q=80", "Ayran 200 ml 20'li", 129.90m, true, 180 },
                    { 15, 2, "Karışık meyve suyu kolisi", "https://images.unsplash.com/photo-1621506289937-a8e4df240d0b?w=400&h=400&fit=crop&q=80", "Meyve Suyu 1 L 12'li", 289.90m, true, 125 },
                    { 16, 3, "Elde yıkama için limon kokulu bulaşık deterjanı", "https://images.unsplash.com/photo-1607006342456-ba27aed15017?w=400&h=400&fit=crop&q=80", "Bulaşık Deterjanı 750 ml", 54.90m, true, 340 },
                    { 17, 3, "Yoğun kıvamlı çamaşır suyu, 4 litre", "https://images.unsplash.com/photo-1584622650111-993a426fbf0a?w=400&h=400&fit=crop&q=80", "Çamaşır Suyu 4 L", 84.90m, true, 290 },
                    { 18, 3, "Lavanta kokulu genel yüzey temizleyici", "https://images.unsplash.com/photo-1563453392212-326f5e854473?w=400&h=400&fit=crop&q=80", "Yüzey Temizleyici 2.5 L", 99.90m, true, 260 },
                    { 19, 3, "Sprey başlıklı cam temizleyici", "https://images.unsplash.com/photo-1581578731548-c64695cc6952?w=400&h=400&fit=crop&q=80", "Cam Temizleyici 750 ml", 49.90m, true, 220 },
                    { 20, 3, "İşyeri ve okul kullanımı için 5 litre sıvı sabun", "https://images.unsplash.com/photo-1601049541289-9b1b7bbbfe19?w=400&h=400&fit=crop&q=80", "Sıvı Sabun 5 L", 169.90m, true, 190 },
                    { 21, 6, "Endüstriyel kullanım için 12'li kağıt havlu", "https://images.unsplash.com/photo-1605257850122-1db116eb1642?w=400&h=400&fit=crop&q=80", "Kağıt Havlu 12'li", 219.90m, true, 170 },
                    { 22, 6, "Ekonomik paket 32'li tuvalet kağıdı", "https://images.unsplash.com/photo-1584556812952-905ffd0c611a?w=400&h=400&fit=crop&q=80", "Tuvalet Kağıdı 32'li", 249.90m, true, 155 },
                    { 23, 6, "Kafe ve lokantalar için 24 paket peçete", "https://images.unsplash.com/photo-1620121692029-d088224ddc74?w=400&h=400&fit=crop&q=80", "Peçete 100'lü 24 Paket", 199.90m, true, 130 },
                    { 24, 6, "Market ve bebek bakım reyonu için 12'li ıslak mendil", "https://images.unsplash.com/photo-1563453392212-326f5e854473?w=400&h=400&fit=crop&q=80", "Islak Mendil 12'li", 179.90m, true, 145 },
                    { 25, 4, "80 gr A4 fotokopi kağıdı, 5 top koli", "https://images.unsplash.com/photo-1586075010923-2dd4570fb338?w=400&h=400&fit=crop&q=80", "Fotokopi Kağıdı A4 5'li", 799.90m, true, 80 },
                    { 26, 4, "Mavi tükenmez kalem, 50'li kutu", "https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?w=400&h=400&fit=crop&q=80", "Tükenmez Kalem 50'li", 149.90m, true, 220 },
                    { 27, 4, "Okul ve kırtasiye satışı için 72'li kurşun kalem", "https://images.unsplash.com/photo-1519340241574-2cec6aef0c01?w=400&h=400&fit=crop&q=80", "Kurşun Kalem 72'li", 189.90m, true, 160 },
                    { 28, 4, "A4 kareli defter, 10'lu paket", "https://images.unsplash.com/photo-1531346878377-a5be20888e57?w=400&h=400&fit=crop&q=80", "Defter A4 Kareli 10'lu", 249.90m, true, 135 },
                    { 29, 4, "Depo ve sevkiyat için şeffaf koli bandı", "https://images.unsplash.com/photo-1603533867307-b35429c66af7?w=400&h=400&fit=crop&q=80", "Koli Bandı 6'lı", 119.90m, true, 200 },
                    { 30, 5, "Aile boy bitkisel özlü şampuan", "https://images.unsplash.com/photo-1535585209827-a15fcdbc4c2d?w=400&h=400&fit=crop&q=80", "Şampuan 600 ml", 129.90m, true, 190 },
                    { 31, 5, "12'li diş macunu stand paketi", "https://images.unsplash.com/photo-1559599141-3849c2918967?w=400&h=400&fit=crop&q=80", "Diş Macunu 100 ml 12'li", 299.90m, true, 100 },
                    { 32, 5, "Kişisel bakım reyonu için 12'li deodorant", "https://images.unsplash.com/photo-1594136976551-807bb77169bb?w=400&h=400&fit=crop&q=80", "Deodorant 150 ml 12'li", 449.90m, true, 90 },
                    { 33, 5, "Limon kolonyası, 80 derece, 1 litre", "https://images.unsplash.com/photo-1626285861696-9f0be5a49c6d?w=400&h=400&fit=crop&q=80", "Kolonya 1 L", 159.90m, true, 210 },
                    { 34, 5, "Erkek bakım reyonu için tıraş köpüğü", "https://images.unsplash.com/photo-1598136490941-30d885318abd?w=400&h=400&fit=crop&q=80", "Tıraş Köpüğü 200 ml", 114.90m, true, 125 },
                    { 35, 7, "Mutfak kullanımı için 30 metre alüminyum folyo", "https://images.unsplash.com/photo-1604754745517-57896ff6a56e?w=400&h=400&fit=crop&q=80", "Alüminyum Folyo 30 m", 74.90m, true, 260 },
                    { 36, 7, "Lokanta ve kasaplar için profesyonel streç film", "https://images.unsplash.com/photo-1589301760014-d929f3979dbc?w=400&h=400&fit=crop&q=80", "Streç Film 300 m", 169.90m, true, 140 },
                    { 37, 7, "Büyük boy dayanıklı çöp poşeti", "https://images.unsplash.com/photo-1618213837799-25d5552820d3?w=400&h=400&fit=crop&q=80", "Çöp Poşeti Büyük 10'lu", 69.90m, true, 300 },
                    { 38, 7, "Sıcak içecek servisi için karton bardak", "https://images.unsplash.com/photo-1576092768241-dec231879fc3?w=400&h=400&fit=crop&q=80", "Karton Bardak 100'lü", 149.90m, true, 175 },
                    { 39, 7, "Lokanta ve kafe kullanımı için paketli kürdan", "https://images.unsplash.com/photo-1622244244866-4be77b2184ff?w=400&h=400&fit=crop&q=80", "Kürdan 1000'li", 39.90m, true, 400 },
                    { 40, 8, "Tavuklu yetişkin kedi maması", "https://images.unsplash.com/photo-1589924691106-073469a643c5?w=400&h=400&fit=crop&q=80", "Kedi Maması 1.5 kg", 189.90m, true, 95 },
                    { 41, 8, "Yetişkin köpekler için kuru mama", "https://images.unsplash.com/photo-1583337130417-3346a1be7dee?w=400&h=400&fit=crop&q=80", "Köpek Maması 3 kg", 289.90m, true, 75 },
                    { 42, 8, "Topaklanan kedi kumu 10 litre", "https://images.unsplash.com/photo-1548767797-d8c844163c4c?w=400&h=400&fit=crop&q=80", "Kedi Kumu 10 L", 159.90m, false, 85 },
                    { 43, 9, "Uzun ömürlü alkalin AA pil, 24'lü paket", "https://images.unsplash.com/photo-1622442448472-fb3990b7692d?w=400&h=400&fit=crop&q=80", "AA Pil 24'lü", 249.90m, true, 160 },
                    { 44, 9, "Uzun ömürlü alkalin AAA pil, 24'lü paket", "https://images.unsplash.com/photo-1595079676339-1534801ad6cf?w=400&h=400&fit=crop&q=80", "AAA Pil 24'lü", 239.90m, true, 150 },
                    { 45, 9, "Beyaz ışık 9W LED ampul, 10'lu paket", "https://images.unsplash.com/photo-1565814329452-e1efa11c5b89?w=400&h=400&fit=crop&q=80", "LED Ampul 9W 10'lu", 399.90m, true, 120 },
                    { 46, 9, "Küçük işletmeler için 3'lü uzatma kablosu", "https://images.unsplash.com/photo-1558538337-a1b423de35a0?w=400&h=400&fit=crop&q=80", "Uzatma Kablosu 3'lü 2 m", 219.90m, true, 70 },
                    { 47, 10, "Mağaza ve kırtasiye için orta boy hediye poşeti", "https://images.unsplash.com/photo-1549465220-1a8b9238cd48?w=400&h=400&fit=crop&q=80", "Hediye Poşeti Orta 50'li", 129.90m, true, 90 },
                    { 48, 10, "Büfe ve kampanya satışı için 50'li çakmak", "https://images.unsplash.com/photo-1517404215738-15263e9f9178?w=400&h=400&fit=crop&q=80", "Promosyon Çakmak 50'li", 199.90m, false, 60 },
                    { 49, 7, "Gıda işletmeleri için pudrasız plastik eldiven", "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=400&h=400&fit=crop&q=80", "Plastik Eldiven 100'lü", 89.90m, true, 210 },
                    { 50, 5, "Tek kullanımlık 3 katlı maske", "https://images.unsplash.com/photo-1586942593568-29361efcd571?w=400&h=400&fit=crop&q=80", "Maske 50'li", 69.90m, true, 180 }
                });

            migrationBuilder.InsertData(
                table: "invoices",
                columns: new[] { "invoice_id", "date", "invoice_number", "invoice_status", "net_amount", "order_id", "status", "tax_amount", "total_amount" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 16, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00001", "Paid", 299.67m, 1, true, 59.93m, 359.60m },
                    { 2, new DateTime(2025, 1, 26, 11, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00002", "Paid", 1207.92m, 2, true, 241.58m, 1449.50m },
                    { 3, new DateTime(2025, 2, 5, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00003", "Paid", 1249.50m, 3, true, 249.90m, 1499.40m },
                    { 4, new DateTime(2025, 2, 15, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00004", "Paid", 799.33m, 4, true, 159.87m, 959.20m },
                    { 5, new DateTime(2025, 2, 20, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00005", "PartiallyPaid", 1415.83m, 5, true, 283.17m, 1699.00m },
                    { 6, new DateTime(2025, 3, 2, 15, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00006", "Unpaid", 2499.00m, 6, true, 499.80m, 2998.80m },
                    { 7, new DateTime(2025, 3, 12, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00007", "Paid", 873.75m, 7, true, 174.75m, 1048.50m },
                    { 8, new DateTime(2025, 4, 1, 11, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00008", "Paid", 324.75m, 9, true, 64.95m, 389.70m },
                    { 9, new DateTime(2025, 4, 6, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00009", "PartiallyPaid", 733.00m, 10, true, 146.60m, 879.60m },
                    { 10, new DateTime(2025, 4, 16, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00010", "Paid", 1041.25m, 11, true, 208.25m, 1249.50m },
                    { 11, new DateTime(2025, 4, 26, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00011", "Paid", 374.50m, 12, true, 74.90m, 449.40m },
                    { 12, new DateTime(2025, 5, 6, 15, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00012", "Paid", 1066.00m, 13, true, 213.20m, 1279.20m },
                    { 13, new DateTime(2025, 5, 16, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00013", "Unpaid", 749.17m, 14, true, 149.83m, 899.00m },
                    { 14, new DateTime(2025, 5, 21, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00014", "PartiallyPaid", 1399.00m, 15, true, 279.80m, 1678.80m },
                    { 15, new DateTime(2025, 5, 31, 11, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00015", "Paid", 4373.75m, 16, true, 874.75m, 5248.50m },
                    { 16, new DateTime(2025, 6, 10, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00016", "Paid", 2831.67m, 17, true, 566.33m, 3398.00m },
                    { 17, new DateTime(2025, 6, 20, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00017", "Paid", 474.75m, 18, true, 94.95m, 569.70m },
                    { 18, new DateTime(2025, 6, 30, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00018", "Paid", 383.00m, 19, true, 76.60m, 459.60m },
                    { 19, new DateTime(2025, 7, 5, 15, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00019", "PartiallyPaid", 1207.92m, 20, true, 241.58m, 1449.50m },
                    { 20, new DateTime(2025, 7, 15, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00020", "Paid", 999.50m, 21, true, 199.90m, 1199.40m },
                    { 21, new DateTime(2025, 7, 25, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00021", "Paid", 1032.67m, 22, true, 206.53m, 1239.20m },
                    { 22, new DateTime(2025, 8, 14, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00022", "Paid", 499.00m, 24, true, 99.80m, 598.80m },
                    { 23, new DateTime(2025, 8, 19, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00023", "PartiallyPaid", 1873.75m, 25, true, 374.75m, 2248.50m },
                    { 24, new DateTime(2025, 8, 29, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00024", "Paid", 2665.00m, 26, true, 533.00m, 3198.00m },
                    { 25, new DateTime(2025, 9, 8, 15, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00025", "Paid", 474.75m, 27, true, 94.95m, 569.70m },
                    { 26, new DateTime(2025, 9, 18, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00026", "Paid", 433.00m, 28, true, 86.60m, 519.60m },
                    { 27, new DateTime(2025, 9, 28, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00027", "Paid", 707.29m, 29, true, 141.46m, 848.75m },
                    { 28, new DateTime(2025, 10, 3, 11, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00028", "PartiallyPaid", 449.50m, 30, true, 89.90m, 539.40m },
                    { 29, new DateTime(2025, 10, 13, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00029", "Paid", 666.00m, 31, true, 133.20m, 799.20m },
                    { 30, new DateTime(2025, 10, 23, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00030", "Paid", 6665.83m, 32, true, 1333.17m, 7999.00m },
                    { 31, new DateTime(2025, 11, 2, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00031", "Paid", 4499.00m, 33, true, 899.80m, 5398.80m },
                    { 32, new DateTime(2025, 11, 12, 15, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00032", "Paid", 498.75m, 34, true, 99.75m, 598.50m },
                    { 33, new DateTime(2025, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00033", "PartiallyPaid", 3665.00m, 35, true, 733.00m, 4398.00m },
                    { 34, new DateTime(2025, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00034", "Paid", 748.75m, 36, true, 149.75m, 898.50m },
                    { 35, new DateTime(2025, 12, 7, 11, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00035", "Paid", 950.00m, 37, true, 190.00m, 1140.00m },
                    { 36, new DateTime(2025, 12, 17, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00036", "Paid", 353.75m, 38, true, 70.75m, 424.50m },
                    { 37, new DateTime(2025, 12, 27, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00037", "Paid", 899.50m, 39, true, 179.90m, 1079.40m },
                    { 38, new DateTime(2026, 1, 1, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00038", "PartiallyPaid", 1999.33m, 40, true, 399.87m, 2399.20m },
                    { 39, new DateTime(2026, 1, 21, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00039", "Paid", 3999.00m, 42, true, 799.80m, 4798.80m },
                    { 40, new DateTime(2026, 1, 31, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00040", "Paid", 4373.75m, 43, true, 874.75m, 5248.50m },
                    { 41, new DateTime(2026, 2, 10, 11, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00041", "Paid", 3583.33m, 44, true, 716.67m, 4300.00m },
                    { 42, new DateTime(2026, 2, 15, 12, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00042", "PartiallyPaid", 137.25m, 45, true, 27.45m, 164.70m },
                    { 43, new DateTime(2026, 2, 25, 13, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00043", "Paid", 666.33m, 46, true, 133.27m, 799.60m },
                    { 44, new DateTime(2026, 3, 7, 14, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00044", "Paid", 541.25m, 47, true, 108.25m, 649.50m },
                    { 45, new DateTime(2026, 3, 17, 15, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00045", "Paid", 349.50m, 48, true, 69.90m, 419.40m },
                    { 46, new DateTime(2026, 3, 27, 9, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00046", "Paid", 1599.33m, 49, true, 319.87m, 1919.20m },
                    { 47, new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), "ERP-2025-00047", "PartiallyPaid", 1582.50m, 50, true, 316.50m, 1899.00m }
                });

            migrationBuilder.InsertData(
                table: "order_details",
                columns: new[] { "order_detail_id", "order_id", "product_id", "quantity", "status", "total_price", "unit_price" },
                values: new object[,]
                {
                    { 1, 1, 8, 4, true, 359.60m, 89.90m },
                    { 2, 2, 15, 5, true, 1449.50m, 289.90m },
                    { 3, 3, 22, 6, true, 1499.40m, 249.90m },
                    { 4, 4, 29, 8, true, 959.20m, 119.90m },
                    { 5, 5, 36, 10, true, 1699.00m, 169.90m },
                    { 6, 6, 43, 12, true, 2998.80m, 249.90m },
                    { 7, 7, 50, 15, true, 1048.50m, 69.90m },
                    { 8, 8, 7, 20, true, 4498.00m, 224.90m },
                    { 9, 9, 14, 3, true, 389.70m, 129.90m },
                    { 10, 10, 21, 4, true, 879.60m, 219.90m },
                    { 11, 11, 28, 5, true, 1249.50m, 249.90m },
                    { 12, 12, 35, 6, true, 449.40m, 74.90m },
                    { 13, 13, 42, 8, true, 1279.20m, 159.90m },
                    { 14, 14, 49, 10, true, 899.00m, 89.90m },
                    { 15, 15, 6, 12, true, 1678.80m, 139.90m },
                    { 16, 16, 13, 15, true, 5248.50m, 349.90m },
                    { 17, 17, 20, 20, true, 3398.00m, 169.90m },
                    { 18, 18, 27, 3, true, 569.70m, 189.90m },
                    { 19, 19, 34, 4, true, 459.60m, 114.90m },
                    { 20, 20, 41, 5, true, 1449.50m, 289.90m },
                    { 21, 21, 48, 6, true, 1199.40m, 199.90m },
                    { 22, 22, 5, 8, true, 1239.20m, 154.90m },
                    { 23, 23, 12, 10, false, 1599.00m, 159.90m },
                    { 24, 24, 19, 12, true, 598.80m, 49.90m },
                    { 25, 25, 26, 15, true, 2248.50m, 149.90m },
                    { 26, 26, 33, 20, true, 3198.00m, 159.90m },
                    { 27, 27, 40, 3, true, 569.70m, 189.90m },
                    { 28, 28, 47, 4, true, 519.60m, 129.90m },
                    { 29, 29, 4, 5, true, 848.75m, 169.75m },
                    { 30, 30, 11, 6, true, 539.40m, 89.90m },
                    { 31, 31, 18, 8, true, 799.20m, 99.90m },
                    { 32, 32, 25, 10, true, 7999.00m, 799.90m },
                    { 33, 33, 32, 12, true, 5398.80m, 449.90m },
                    { 34, 34, 39, 15, true, 598.50m, 39.90m },
                    { 35, 35, 46, 20, true, 4398.00m, 219.90m },
                    { 36, 36, 3, 3, true, 898.50m, 299.50m },
                    { 37, 37, 10, 4, true, 1140.00m, 285.00m },
                    { 38, 38, 17, 5, true, 424.50m, 84.90m },
                    { 39, 39, 24, 6, true, 1079.40m, 179.90m },
                    { 40, 40, 31, 8, true, 2399.20m, 299.90m },
                    { 41, 41, 38, 10, false, 1499.00m, 149.90m },
                    { 42, 42, 45, 12, true, 4798.80m, 399.90m },
                    { 43, 43, 2, 15, true, 5248.50m, 349.90m },
                    { 44, 44, 9, 20, true, 4300.00m, 215.00m },
                    { 45, 45, 16, 3, true, 164.70m, 54.90m },
                    { 46, 46, 23, 4, true, 799.60m, 199.90m },
                    { 47, 47, 30, 5, true, 649.50m, 129.90m },
                    { 48, 48, 37, 6, true, 419.40m, 69.90m },
                    { 49, 49, 44, 8, true, 1919.20m, 239.90m },
                    { 50, 50, 1, 10, true, 1899.00m, 189.90m }
                });

            migrationBuilder.InsertData(
                table: "product_entries",
                columns: new[] { "product_entry_id", "entry_date", "product_id", "purchase_price", "quantity", "status", "supplier_name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 9, 9, 0, 0, 0, DateTimeKind.Utc), 1, 136.73m, 93, true, "Marmara Gross Dağıtım" },
                    { 2, new DateTime(2025, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc), 2, 251.93m, 106, true, "Ege Lojistik Gıda" },
                    { 3, new DateTime(2025, 1, 21, 11, 0, 0, 0, DateTimeKind.Utc), 3, 215.64m, 119, true, "Akdeniz Sarf Deposu" },
                    { 4, new DateTime(2025, 1, 27, 12, 0, 0, 0, DateTimeKind.Utc), 4, 122.22m, 132, true, "Karadeniz Toptan" },
                    { 5, new DateTime(2025, 2, 2, 13, 0, 0, 0, DateTimeKind.Utc), 5, 111.53m, 145, true, "Başkent Kırtasiye" },
                    { 6, new DateTime(2025, 2, 8, 8, 0, 0, 0, DateTimeKind.Utc), 6, 100.73m, 158, true, "Hijyen Plus" },
                    { 7, new DateTime(2025, 2, 14, 9, 0, 0, 0, DateTimeKind.Utc), 7, 161.93m, 171, true, "OfisNet Tedarik" },
                    { 8, new DateTime(2025, 2, 20, 10, 0, 0, 0, DateTimeKind.Utc), 8, 64.73m, 184, true, "Doğa Pet Ürünleri" },
                    { 9, new DateTime(2025, 2, 26, 11, 0, 0, 0, DateTimeKind.Utc), 9, 154.80m, 197, true, "Mega Market Dağıtım" },
                    { 10, new DateTime(2025, 3, 4, 12, 0, 0, 0, DateTimeKind.Utc), 10, 205.20m, 210, true, "Anadolu Tedarik A.Ş." },
                    { 11, new DateTime(2025, 3, 10, 13, 0, 0, 0, DateTimeKind.Utc), 11, 64.73m, 223, true, "Marmara Gross Dağıtım" },
                    { 12, new DateTime(2025, 3, 16, 8, 0, 0, 0, DateTimeKind.Utc), 12, 115.13m, 236, true, "Ege Lojistik Gıda" },
                    { 13, new DateTime(2025, 3, 22, 9, 0, 0, 0, DateTimeKind.Utc), 13, 251.93m, 249, true, "Akdeniz Sarf Deposu" },
                    { 14, new DateTime(2025, 3, 28, 10, 0, 0, 0, DateTimeKind.Utc), 14, 93.53m, 262, true, "Karadeniz Toptan" },
                    { 15, new DateTime(2025, 4, 3, 11, 0, 0, 0, DateTimeKind.Utc), 15, 208.73m, 275, true, "Başkent Kırtasiye" },
                    { 16, new DateTime(2025, 4, 9, 12, 0, 0, 0, DateTimeKind.Utc), 16, 39.53m, 288, true, "Hijyen Plus" },
                    { 17, new DateTime(2025, 4, 15, 13, 0, 0, 0, DateTimeKind.Utc), 17, 61.13m, 81, false, "OfisNet Tedarik" },
                    { 18, new DateTime(2025, 4, 21, 8, 0, 0, 0, DateTimeKind.Utc), 18, 71.93m, 94, true, "Doğa Pet Ürünleri" },
                    { 19, new DateTime(2025, 4, 27, 9, 0, 0, 0, DateTimeKind.Utc), 19, 35.93m, 107, true, "Mega Market Dağıtım" },
                    { 20, new DateTime(2025, 5, 3, 10, 0, 0, 0, DateTimeKind.Utc), 20, 122.33m, 120, true, "Anadolu Tedarik A.Ş." },
                    { 21, new DateTime(2025, 5, 9, 11, 0, 0, 0, DateTimeKind.Utc), 21, 158.33m, 133, true, "Marmara Gross Dağıtım" },
                    { 22, new DateTime(2025, 5, 15, 12, 0, 0, 0, DateTimeKind.Utc), 22, 179.93m, 146, true, "Ege Lojistik Gıda" },
                    { 23, new DateTime(2025, 5, 21, 13, 0, 0, 0, DateTimeKind.Utc), 23, 143.93m, 159, true, "Akdeniz Sarf Deposu" },
                    { 24, new DateTime(2025, 5, 27, 8, 0, 0, 0, DateTimeKind.Utc), 24, 129.53m, 172, true, "Karadeniz Toptan" },
                    { 25, new DateTime(2025, 6, 2, 9, 0, 0, 0, DateTimeKind.Utc), 25, 575.93m, 185, true, "Başkent Kırtasiye" },
                    { 26, new DateTime(2025, 6, 8, 10, 0, 0, 0, DateTimeKind.Utc), 26, 107.93m, 198, true, "Hijyen Plus" },
                    { 27, new DateTime(2025, 6, 14, 11, 0, 0, 0, DateTimeKind.Utc), 27, 136.73m, 211, true, "OfisNet Tedarik" },
                    { 28, new DateTime(2025, 6, 20, 12, 0, 0, 0, DateTimeKind.Utc), 28, 179.93m, 224, true, "Doğa Pet Ürünleri" },
                    { 29, new DateTime(2025, 6, 26, 13, 0, 0, 0, DateTimeKind.Utc), 29, 86.33m, 237, true, "Mega Market Dağıtım" },
                    { 30, new DateTime(2025, 7, 2, 8, 0, 0, 0, DateTimeKind.Utc), 30, 93.53m, 250, true, "Anadolu Tedarik A.Ş." },
                    { 31, new DateTime(2025, 7, 8, 9, 0, 0, 0, DateTimeKind.Utc), 31, 215.93m, 263, true, "Marmara Gross Dağıtım" },
                    { 32, new DateTime(2025, 7, 14, 10, 0, 0, 0, DateTimeKind.Utc), 32, 323.93m, 276, true, "Ege Lojistik Gıda" },
                    { 33, new DateTime(2025, 7, 20, 11, 0, 0, 0, DateTimeKind.Utc), 33, 115.13m, 289, true, "Akdeniz Sarf Deposu" },
                    { 34, new DateTime(2025, 7, 26, 12, 0, 0, 0, DateTimeKind.Utc), 34, 82.73m, 82, true, "Karadeniz Toptan" },
                    { 35, new DateTime(2025, 8, 1, 13, 0, 0, 0, DateTimeKind.Utc), 35, 53.93m, 95, true, "Başkent Kırtasiye" },
                    { 36, new DateTime(2025, 8, 7, 8, 0, 0, 0, DateTimeKind.Utc), 36, 122.33m, 108, true, "Hijyen Plus" },
                    { 37, new DateTime(2025, 8, 13, 9, 0, 0, 0, DateTimeKind.Utc), 37, 50.33m, 121, true, "OfisNet Tedarik" },
                    { 38, new DateTime(2025, 8, 19, 10, 0, 0, 0, DateTimeKind.Utc), 38, 107.93m, 134, true, "Doğa Pet Ürünleri" },
                    { 39, new DateTime(2025, 8, 25, 11, 0, 0, 0, DateTimeKind.Utc), 39, 28.73m, 147, false, "Mega Market Dağıtım" },
                    { 40, new DateTime(2025, 8, 31, 12, 0, 0, 0, DateTimeKind.Utc), 40, 136.73m, 160, true, "Anadolu Tedarik A.Ş." },
                    { 41, new DateTime(2025, 9, 6, 13, 0, 0, 0, DateTimeKind.Utc), 41, 208.73m, 173, true, "Marmara Gross Dağıtım" },
                    { 42, new DateTime(2025, 9, 12, 8, 0, 0, 0, DateTimeKind.Utc), 42, 115.13m, 186, true, "Ege Lojistik Gıda" },
                    { 43, new DateTime(2025, 9, 18, 9, 0, 0, 0, DateTimeKind.Utc), 43, 179.93m, 199, true, "Akdeniz Sarf Deposu" },
                    { 44, new DateTime(2025, 9, 24, 10, 0, 0, 0, DateTimeKind.Utc), 44, 172.73m, 212, true, "Karadeniz Toptan" },
                    { 45, new DateTime(2025, 9, 30, 11, 0, 0, 0, DateTimeKind.Utc), 45, 287.93m, 225, true, "Başkent Kırtasiye" },
                    { 46, new DateTime(2025, 10, 6, 12, 0, 0, 0, DateTimeKind.Utc), 46, 158.33m, 238, true, "Hijyen Plus" },
                    { 47, new DateTime(2025, 10, 12, 13, 0, 0, 0, DateTimeKind.Utc), 47, 93.53m, 251, true, "OfisNet Tedarik" },
                    { 48, new DateTime(2025, 10, 18, 8, 0, 0, 0, DateTimeKind.Utc), 48, 143.93m, 264, true, "Doğa Pet Ürünleri" },
                    { 49, new DateTime(2025, 10, 24, 9, 0, 0, 0, DateTimeKind.Utc), 49, 64.73m, 277, true, "Mega Market Dağıtım" },
                    { 50, new DateTime(2025, 10, 30, 10, 0, 0, 0, DateTimeKind.Utc), 50, 50.33m, 290, true, "Anadolu Tedarik A.Ş." }
                });

            migrationBuilder.InsertData(
                table: "stock_movements",
                columns: new[] { "stock_movement_id", "date", "description", "movement_type", "product_id", "quantity", "status" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 9, 9, 0, 0, 0, DateTimeKind.Utc), "Marmara Gross Dağıtım giriş irsaliyesi", "In", 1, 93, true },
                    { 2, new DateTime(2025, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Ege Lojistik Gıda giriş irsaliyesi", "In", 2, 106, true },
                    { 3, new DateTime(2025, 2, 25, 16, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 22, 12, true },
                    { 4, new DateTime(2025, 1, 27, 12, 0, 0, 0, DateTimeKind.Utc), "Karadeniz Toptan giriş irsaliyesi", "In", 4, 132, true },
                    { 5, new DateTime(2025, 2, 2, 13, 0, 0, 0, DateTimeKind.Utc), "Başkent Kırtasiye giriş irsaliyesi", "In", 5, 145, true },
                    { 6, new DateTime(2025, 3, 21, 14, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 43, 5, true },
                    { 7, new DateTime(2025, 2, 14, 9, 0, 0, 0, DateTimeKind.Utc), "OfisNet Tedarik giriş irsaliyesi", "In", 7, 171, true },
                    { 8, new DateTime(2025, 2, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Doğa Pet Ürünleri giriş irsaliyesi", "In", 8, 184, true },
                    { 9, new DateTime(2025, 4, 14, 17, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 14, 12, true },
                    { 10, new DateTime(2025, 3, 4, 12, 0, 0, 0, DateTimeKind.Utc), "Anadolu Tedarik A.Ş. giriş irsaliyesi", "In", 10, 210, true },
                    { 11, new DateTime(2025, 3, 10, 13, 0, 0, 0, DateTimeKind.Utc), "Marmara Gross Dağıtım giriş irsaliyesi", "In", 11, 223, true },
                    { 12, new DateTime(2025, 5, 8, 15, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 35, 5, true },
                    { 13, new DateTime(2025, 3, 22, 9, 0, 0, 0, DateTimeKind.Utc), "Akdeniz Sarf Deposu giriş irsaliyesi", "In", 13, 249, true },
                    { 14, new DateTime(2025, 3, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Karadeniz Toptan giriş irsaliyesi", "In", 14, 262, true },
                    { 15, new DateTime(2025, 6, 1, 13, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 6, 12, true },
                    { 16, new DateTime(2025, 4, 9, 12, 0, 0, 0, DateTimeKind.Utc), "Hijyen Plus giriş irsaliyesi", "In", 16, 288, true },
                    { 17, new DateTime(2025, 4, 15, 13, 0, 0, 0, DateTimeKind.Utc), "OfisNet Tedarik giriş irsaliyesi", "In", 17, 81, true },
                    { 18, new DateTime(2025, 6, 25, 16, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 27, 5, true },
                    { 19, new DateTime(2025, 4, 27, 9, 0, 0, 0, DateTimeKind.Utc), "Mega Market Dağıtım giriş irsaliyesi", "In", 19, 107, true },
                    { 20, new DateTime(2025, 5, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Anadolu Tedarik A.Ş. giriş irsaliyesi", "In", 20, 120, true },
                    { 21, new DateTime(2025, 7, 19, 14, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 48, 12, true },
                    { 22, new DateTime(2025, 5, 15, 12, 0, 0, 0, DateTimeKind.Utc), "Ege Lojistik Gıda giriş irsaliyesi", "In", 22, 146, true },
                    { 23, new DateTime(2025, 5, 21, 13, 0, 0, 0, DateTimeKind.Utc), "Akdeniz Sarf Deposu giriş irsaliyesi", "In", 23, 159, true },
                    { 24, new DateTime(2025, 8, 12, 17, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 19, 5, true },
                    { 25, new DateTime(2025, 6, 2, 9, 0, 0, 0, DateTimeKind.Utc), "Başkent Kırtasiye giriş irsaliyesi", "In", 25, 185, true },
                    { 26, new DateTime(2025, 6, 8, 10, 0, 0, 0, DateTimeKind.Utc), "Hijyen Plus giriş irsaliyesi", "In", 26, 198, true },
                    { 27, new DateTime(2025, 9, 5, 15, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 40, 12, true },
                    { 28, new DateTime(2025, 6, 20, 12, 0, 0, 0, DateTimeKind.Utc), "Doğa Pet Ürünleri giriş irsaliyesi", "In", 28, 224, true },
                    { 29, new DateTime(2025, 6, 26, 13, 0, 0, 0, DateTimeKind.Utc), "Mega Market Dağıtım giriş irsaliyesi", "In", 29, 237, true },
                    { 30, new DateTime(2025, 9, 29, 13, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 11, 5, true },
                    { 31, new DateTime(2025, 7, 8, 9, 0, 0, 0, DateTimeKind.Utc), "Marmara Gross Dağıtım giriş irsaliyesi", "In", 31, 263, true },
                    { 32, new DateTime(2025, 7, 14, 10, 0, 0, 0, DateTimeKind.Utc), "Ege Lojistik Gıda giriş irsaliyesi", "In", 32, 276, true },
                    { 33, new DateTime(2025, 10, 23, 16, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 32, 12, true },
                    { 34, new DateTime(2025, 7, 26, 12, 0, 0, 0, DateTimeKind.Utc), "Karadeniz Toptan giriş irsaliyesi", "In", 34, 82, true },
                    { 35, new DateTime(2025, 8, 1, 13, 0, 0, 0, DateTimeKind.Utc), "Başkent Kırtasiye giriş irsaliyesi", "In", 35, 95, true },
                    { 36, new DateTime(2025, 11, 16, 14, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 3, 5, true },
                    { 37, new DateTime(2025, 8, 13, 9, 0, 0, 0, DateTimeKind.Utc), "OfisNet Tedarik giriş irsaliyesi", "In", 37, 121, true },
                    { 38, new DateTime(2025, 8, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Doğa Pet Ürünleri giriş irsaliyesi", "In", 38, 134, true },
                    { 39, new DateTime(2025, 12, 10, 17, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 24, 12, true },
                    { 40, new DateTime(2025, 8, 31, 12, 0, 0, 0, DateTimeKind.Utc), "Anadolu Tedarik A.Ş. giriş irsaliyesi", "In", 40, 160, true },
                    { 41, new DateTime(2025, 9, 6, 13, 0, 0, 0, DateTimeKind.Utc), "Marmara Gross Dağıtım giriş irsaliyesi", "In", 41, 173, true },
                    { 42, new DateTime(2026, 1, 3, 15, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 45, 5, true },
                    { 43, new DateTime(2025, 9, 18, 9, 0, 0, 0, DateTimeKind.Utc), "Akdeniz Sarf Deposu giriş irsaliyesi", "In", 43, 199, true },
                    { 44, new DateTime(2025, 9, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Karadeniz Toptan giriş irsaliyesi", "In", 44, 212, true },
                    { 45, new DateTime(2026, 1, 27, 13, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 16, 12, true },
                    { 46, new DateTime(2025, 10, 6, 12, 0, 0, 0, DateTimeKind.Utc), "Hijyen Plus giriş irsaliyesi", "In", 46, 238, true },
                    { 47, new DateTime(2025, 10, 12, 13, 0, 0, 0, DateTimeKind.Utc), "OfisNet Tedarik giriş irsaliyesi", "In", 47, 251, true },
                    { 48, new DateTime(2026, 2, 20, 16, 0, 0, 0, DateTimeKind.Utc), "Sipariş sevkiyatına bağlı stok çıkışı", "Out", 37, 5, true },
                    { 49, new DateTime(2025, 10, 24, 9, 0, 0, 0, DateTimeKind.Utc), "Mega Market Dağıtım giriş irsaliyesi", "In", 49, 277, true },
                    { 50, new DateTime(2025, 10, 30, 10, 0, 0, 0, DateTimeKind.Utc), "Anadolu Tedarik A.Ş. giriş irsaliyesi", "In", 50, 290, true }
                });

            migrationBuilder.InsertData(
                table: "installments",
                columns: new[] { "installment_id", "amount", "due_date", "installment_number", "invoice_id", "is_paid", "status" },
                values: new object[,]
                {
                    { 1, 359.60m, new DateTime(2025, 2, 14, 10, 0, 0, 0, DateTimeKind.Utc), 1, 1, true, true },
                    { 2, 1449.50m, new DateTime(2025, 2, 24, 11, 0, 0, 0, DateTimeKind.Utc), 1, 2, true, true },
                    { 3, 1499.40m, new DateTime(2025, 3, 6, 12, 0, 0, 0, DateTimeKind.Utc), 1, 3, true, true },
                    { 4, 959.20m, new DateTime(2025, 3, 16, 13, 0, 0, 0, DateTimeKind.Utc), 1, 4, true, true },
                    { 5, 764.55m, new DateTime(2025, 3, 21, 14, 0, 0, 0, DateTimeKind.Utc), 1, 5, true, true },
                    { 6, 934.45m, new DateTime(2025, 4, 20, 14, 0, 0, 0, DateTimeKind.Utc), 2, 5, false, true },
                    { 7, 2998.80m, new DateTime(2025, 3, 31, 15, 0, 0, 0, DateTimeKind.Utc), 1, 6, false, true },
                    { 8, 1048.50m, new DateTime(2025, 4, 10, 9, 0, 0, 0, DateTimeKind.Utc), 1, 7, true, true },
                    { 9, 389.70m, new DateTime(2025, 4, 30, 11, 0, 0, 0, DateTimeKind.Utc), 1, 8, true, true },
                    { 10, 395.82m, new DateTime(2025, 5, 5, 12, 0, 0, 0, DateTimeKind.Utc), 1, 9, true, true },
                    { 11, 483.78m, new DateTime(2025, 6, 4, 12, 0, 0, 0, DateTimeKind.Utc), 2, 9, false, true },
                    { 12, 1249.50m, new DateTime(2025, 5, 15, 13, 0, 0, 0, DateTimeKind.Utc), 1, 10, true, true },
                    { 13, 449.40m, new DateTime(2025, 5, 25, 14, 0, 0, 0, DateTimeKind.Utc), 1, 11, true, true },
                    { 14, 1279.20m, new DateTime(2025, 6, 4, 15, 0, 0, 0, DateTimeKind.Utc), 1, 12, true, true },
                    { 15, 899.00m, new DateTime(2025, 6, 14, 9, 0, 0, 0, DateTimeKind.Utc), 1, 13, false, true },
                    { 16, 755.46m, new DateTime(2025, 6, 19, 10, 0, 0, 0, DateTimeKind.Utc), 1, 14, true, true },
                    { 17, 923.34m, new DateTime(2025, 7, 19, 10, 0, 0, 0, DateTimeKind.Utc), 2, 14, false, true },
                    { 18, 5248.50m, new DateTime(2025, 6, 29, 11, 0, 0, 0, DateTimeKind.Utc), 1, 15, true, true },
                    { 19, 3398.00m, new DateTime(2025, 7, 9, 12, 0, 0, 0, DateTimeKind.Utc), 1, 16, true, true },
                    { 20, 569.70m, new DateTime(2025, 7, 19, 13, 0, 0, 0, DateTimeKind.Utc), 1, 17, true, true },
                    { 21, 459.60m, new DateTime(2025, 7, 29, 14, 0, 0, 0, DateTimeKind.Utc), 1, 18, true, true },
                    { 22, 652.27m, new DateTime(2025, 8, 3, 15, 0, 0, 0, DateTimeKind.Utc), 1, 19, true, true },
                    { 23, 797.23m, new DateTime(2025, 9, 2, 15, 0, 0, 0, DateTimeKind.Utc), 2, 19, false, true },
                    { 24, 1199.40m, new DateTime(2025, 8, 13, 9, 0, 0, 0, DateTimeKind.Utc), 1, 20, true, true },
                    { 25, 1239.20m, new DateTime(2025, 8, 23, 10, 0, 0, 0, DateTimeKind.Utc), 1, 21, true, true },
                    { 26, 598.80m, new DateTime(2025, 9, 12, 12, 0, 0, 0, DateTimeKind.Utc), 1, 22, true, true },
                    { 27, 1011.83m, new DateTime(2025, 9, 17, 13, 0, 0, 0, DateTimeKind.Utc), 1, 23, true, true },
                    { 28, 1236.67m, new DateTime(2025, 10, 17, 13, 0, 0, 0, DateTimeKind.Utc), 2, 23, false, true },
                    { 29, 3198.00m, new DateTime(2025, 9, 27, 14, 0, 0, 0, DateTimeKind.Utc), 1, 24, true, true },
                    { 30, 569.70m, new DateTime(2025, 10, 7, 15, 0, 0, 0, DateTimeKind.Utc), 1, 25, true, true },
                    { 31, 519.60m, new DateTime(2025, 10, 17, 9, 0, 0, 0, DateTimeKind.Utc), 1, 26, true, true },
                    { 32, 848.75m, new DateTime(2025, 10, 27, 10, 0, 0, 0, DateTimeKind.Utc), 1, 27, true, true },
                    { 33, 242.73m, new DateTime(2025, 11, 1, 11, 0, 0, 0, DateTimeKind.Utc), 1, 28, true, true },
                    { 34, 296.67m, new DateTime(2025, 12, 1, 11, 0, 0, 0, DateTimeKind.Utc), 2, 28, false, true },
                    { 35, 799.20m, new DateTime(2025, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), 1, 29, true, true },
                    { 36, 7999.00m, new DateTime(2025, 11, 21, 13, 0, 0, 0, DateTimeKind.Utc), 1, 30, true, true },
                    { 37, 5398.80m, new DateTime(2025, 12, 1, 14, 0, 0, 0, DateTimeKind.Utc), 1, 31, true, true },
                    { 38, 598.50m, new DateTime(2025, 12, 11, 15, 0, 0, 0, DateTimeKind.Utc), 1, 32, true, true },
                    { 39, 1979.10m, new DateTime(2025, 12, 16, 9, 0, 0, 0, DateTimeKind.Utc), 1, 33, true, true },
                    { 40, 2418.90m, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), 2, 33, false, true },
                    { 41, 898.50m, new DateTime(2025, 12, 26, 10, 0, 0, 0, DateTimeKind.Utc), 1, 34, true, true },
                    { 42, 1140.00m, new DateTime(2026, 1, 5, 11, 0, 0, 0, DateTimeKind.Utc), 1, 35, true, true },
                    { 43, 424.50m, new DateTime(2026, 1, 15, 12, 0, 0, 0, DateTimeKind.Utc), 1, 36, true, true },
                    { 44, 1079.40m, new DateTime(2026, 1, 25, 13, 0, 0, 0, DateTimeKind.Utc), 1, 37, true, true },
                    { 45, 1079.64m, new DateTime(2026, 1, 30, 14, 0, 0, 0, DateTimeKind.Utc), 1, 38, true, true },
                    { 46, 1319.56m, new DateTime(2026, 3, 1, 14, 0, 0, 0, DateTimeKind.Utc), 2, 38, false, true },
                    { 47, 4798.80m, new DateTime(2026, 2, 19, 9, 0, 0, 0, DateTimeKind.Utc), 1, 39, true, true },
                    { 48, 5248.50m, new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1, 40, true, true },
                    { 49, 4300.00m, new DateTime(2026, 3, 11, 11, 0, 0, 0, DateTimeKind.Utc), 1, 41, true, true },
                    { 50, 74.11m, new DateTime(2026, 3, 16, 12, 0, 0, 0, DateTimeKind.Utc), 1, 42, true, true }
                });

            migrationBuilder.InsertData(
                table: "payments",
                columns: new[] { "payment_id", "amount", "description", "invoice_id", "payment_date", "payment_type", "status" },
                values: new object[,]
                {
                    { 1, 359.60m, "Fatura tutarının tamamı tahsil edildi", 1, new DateTime(2025, 1, 17, 10, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 2, 1449.50m, "Fatura tutarının tamamı tahsil edildi", 2, new DateTime(2025, 1, 27, 11, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 3, 1499.40m, "Fatura tutarının tamamı tahsil edildi", 3, new DateTime(2025, 2, 6, 12, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 4, 959.20m, "Fatura tutarının tamamı tahsil edildi", 4, new DateTime(2025, 2, 16, 13, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 5, 764.55m, "Kısmi tahsilat alındı", 5, new DateTime(2025, 2, 23, 14, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 6, 1048.50m, "Fatura tutarının tamamı tahsil edildi", 7, new DateTime(2025, 3, 13, 9, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 7, 389.70m, "Fatura tutarının tamamı tahsil edildi", 8, new DateTime(2025, 4, 2, 11, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 8, 395.82m, "Kısmi tahsilat alındı", 9, new DateTime(2025, 4, 9, 12, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 9, 1249.50m, "Fatura tutarının tamamı tahsil edildi", 10, new DateTime(2025, 4, 17, 13, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 10, 449.40m, "Fatura tutarının tamamı tahsil edildi", 11, new DateTime(2025, 4, 27, 14, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 11, 1279.20m, "Fatura tutarının tamamı tahsil edildi", 12, new DateTime(2025, 5, 7, 15, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 12, 755.46m, "Kısmi tahsilat alındı", 14, new DateTime(2025, 5, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 13, 5248.50m, "Fatura tutarının tamamı tahsil edildi", 15, new DateTime(2025, 6, 1, 11, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 14, 3398.00m, "Fatura tutarının tamamı tahsil edildi", 16, new DateTime(2025, 6, 11, 12, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 15, 569.70m, "Fatura tutarının tamamı tahsil edildi", 17, new DateTime(2025, 6, 21, 13, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 16, 459.60m, "Fatura tutarının tamamı tahsil edildi", 18, new DateTime(2025, 7, 1, 14, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 17, 652.27m, "Kısmi tahsilat alındı", 19, new DateTime(2025, 7, 8, 15, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 18, 1199.40m, "Fatura tutarının tamamı tahsil edildi", 20, new DateTime(2025, 7, 16, 9, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 19, 1239.20m, "Fatura tutarının tamamı tahsil edildi", 21, new DateTime(2025, 7, 26, 10, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 20, 598.80m, "Fatura tutarının tamamı tahsil edildi", 22, new DateTime(2025, 8, 15, 12, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 21, 1011.83m, "Kısmi tahsilat alındı", 23, new DateTime(2025, 8, 22, 13, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 22, 3198.00m, "Fatura tutarının tamamı tahsil edildi", 24, new DateTime(2025, 8, 30, 14, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 23, 569.70m, "Fatura tutarının tamamı tahsil edildi", 25, new DateTime(2025, 9, 9, 15, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 24, 519.60m, "Fatura tutarının tamamı tahsil edildi", 26, new DateTime(2025, 9, 19, 9, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 25, 848.75m, "Fatura tutarının tamamı tahsil edildi", 27, new DateTime(2025, 9, 29, 10, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 26, 242.73m, "Kısmi tahsilat alındı", 28, new DateTime(2025, 10, 6, 11, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 27, 799.20m, "Fatura tutarının tamamı tahsil edildi", 29, new DateTime(2025, 10, 14, 12, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 28, 7999.00m, "Fatura tutarının tamamı tahsil edildi", 30, new DateTime(2025, 10, 24, 13, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 29, 5398.80m, "Fatura tutarının tamamı tahsil edildi", 31, new DateTime(2025, 11, 3, 14, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 30, 598.50m, "Fatura tutarının tamamı tahsil edildi", 32, new DateTime(2025, 11, 13, 15, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 31, 1979.10m, "Kısmi tahsilat alındı", 33, new DateTime(2025, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 32, 898.50m, "Fatura tutarının tamamı tahsil edildi", 34, new DateTime(2025, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 33, 1140.00m, "Fatura tutarının tamamı tahsil edildi", 35, new DateTime(2025, 12, 8, 11, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 34, 424.50m, "Fatura tutarının tamamı tahsil edildi", 36, new DateTime(2025, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 35, 1079.40m, "Fatura tutarının tamamı tahsil edildi", 37, new DateTime(2025, 12, 28, 13, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 36, 1079.64m, "Kısmi tahsilat alındı", 38, new DateTime(2026, 1, 4, 14, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 37, 4798.80m, "Fatura tutarının tamamı tahsil edildi", 39, new DateTime(2026, 1, 22, 9, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 38, 5248.50m, "Fatura tutarının tamamı tahsil edildi", 40, new DateTime(2026, 2, 1, 10, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 39, 4300.00m, "Fatura tutarının tamamı tahsil edildi", 41, new DateTime(2026, 2, 11, 11, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 40, 74.11m, "Kısmi tahsilat alındı", 42, new DateTime(2026, 2, 18, 12, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 41, 799.60m, "Fatura tutarının tamamı tahsil edildi", 43, new DateTime(2026, 2, 26, 13, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 42, 649.50m, "Fatura tutarının tamamı tahsil edildi", 44, new DateTime(2026, 3, 8, 14, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true },
                    { 43, 419.40m, "Fatura tutarının tamamı tahsil edildi", 45, new DateTime(2026, 3, 18, 15, 0, 0, 0, DateTimeKind.Utc), "Cash", true },
                    { 44, 1919.20m, "Fatura tutarının tamamı tahsil edildi", 46, new DateTime(2026, 3, 28, 9, 0, 0, 0, DateTimeKind.Utc), "CreditCard", true },
                    { 45, 854.55m, "Kısmi tahsilat alındı", 47, new DateTime(2026, 4, 4, 10, 0, 0, 0, DateTimeKind.Utc), "BankTransfer", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 7, 4 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 8, 5 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "role_id", "user_id" },
                keyValues: new object[] { 9, 6 });

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "installments",
                keyColumn: "installment_id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "order_details",
                keyColumn: "order_detail_id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "payments",
                keyColumn: "payment_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "product_entries",
                keyColumn: "product_entry_id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "stock_movements",
                keyColumn: "stock_movement_id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "invoices",
                keyColumn: "invoice_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 50);
        }
    }
}
