using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SalesERP.DataAccess.Concrete;

#nullable disable

namespace SalesERP.DataAccess.Migrations;

[DbContext(typeof(SalesERPContext))]
[Migration("20260722150000_AddRestorePermission")]
public partial class AddRestorePermission : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO permissions
                (permission_id, name, display_name, group_name, description)
            VALUES
                (51, 'Restore.Manage', 'Pasif Kayıtları Yönetme', 'Sistem Yönetimi',
                 'Pasif kategori, ürün, müşteri, kullanıcı, rol ve operasyon kayıtlarını aktifleştirir.')
            ON CONFLICT (permission_id) DO UPDATE SET
                name = EXCLUDED.name,
                display_name = EXCLUDED.display_name,
                group_name = EXCLUDED.group_name,
                description = EXCLUDED.description;

            INSERT INTO role_permissions (role_id, permission_id)
            VALUES (1, 51)
            ON CONFLICT DO NOTHING;

            SELECT setval(
                pg_get_serial_sequence('permissions', 'permission_id'),
                GREATEST((SELECT MAX(permission_id) FROM permissions), 1),
                true);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DELETE FROM role_permissions WHERE permission_id = 51;
            DELETE FROM permissions WHERE permission_id = 51;
            """);
    }
}
