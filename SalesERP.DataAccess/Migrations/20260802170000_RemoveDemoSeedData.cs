using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SalesERP.DataAccess.Concrete;

#nullable disable

namespace SalesERP.DataAccess.Migrations;

[DbContext(typeof(SalesERPContext))]
[Migration("20260802170000_RemoveDemoSeedData")]
public partial class RemoveDemoSeedData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Önceki migration'ların eklediği örnek işletme verilerini temizler.
        // Admin kullanıcı, Admin rolü, izinler ve rol-izin bağlantıları korunur.
        migrationBuilder.Sql("""
            TRUNCATE TABLE
                payments,
                installments,
                invoices,
                order_details,
                stock_movements,
                product_entries,
                orders,
                products,
                customers,
                categories
            RESTART IDENTITY CASCADE;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Örnek veriler üretim verisi olmadığı için geri yüklenmez.
    }
}
