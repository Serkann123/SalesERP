using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddRolePermissionSystemAndUpdateEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "stock_quantity",
                table: "products",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "products",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<decimal>(
                name: "price",
                table: "products",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "products",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "image_url",
                table: "products",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "products",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "customers",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "customers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "customers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "district",
                table: "customers",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "customer_type",
                table: "customers",
                type: "integer",
                nullable: false,
                defaultValue: 5,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "city",
                table: "customers",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "address",
                table: "customers",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "categories",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "categories",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "categories",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "surname",
                table: "AspNetUsers",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "AspNetUsers",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "AspNetRoles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "permissions",
                columns: table => new
                {
                    permission_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    display_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    group_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_permissions", x => x.permission_id);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                columns: table => new
                {
                    role_id = table.Column<int>(type: "integer", nullable: false),
                    permission_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "fk_role_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalTable: "permissions",
                        principalColumn: "permission_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_role_permissions_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "AspNetRoles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "53dec18e-7b95-46fc-a581-c5b3ff81b783", "AQAAAAIAAYagAAAAEHjgzLGCnExED4Jipemb6lcEBKsdWic78kp+SXKX3vpNnpecgmm2TNLdgWx/t7zvGg==", "1a7376ac-afcc-4e63-b18b-7cc133d4a785" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "b8e30a8a-451b-4559-af73-bffc61dfde1e", "AQAAAAIAAYagAAAAEMiGI1g7Odihca6Kmy5MaucPT7fPLNcgw5R9c1I84GcerKdmgRzE3L1Jb/3n9JKVgg==", "9a00e0eb-929f-437f-8e2f-adf618c7d03a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "88970500-5a15-4a66-8e0e-49599195157c", "AQAAAAIAAYagAAAAEGGPsFwy7j34UiPMVpUbYGeLJ3U/M2V8CqVVfvByKxTaCNO6trBUrjme+nNVkGOvPQ==", "c2d6da9f-25f2-45a8-9cff-c2f11eb44834" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "6238f365-30a9-4907-8075-a8b893dd8d39", "AQAAAAIAAYagAAAAEMNEZSFLZabmCOFbCWoirKX/kfPWWY6FtNfUYo5hAXNDHJObSR5C/TEKpZeqBDDnvw==", "2d6ceb82-20f6-4dc7-8d78-9a370346128d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "72fc0598-09eb-48b7-af20-c1164b3e1fd7", "AQAAAAIAAYagAAAAEPZXWtPQTl/hfPgznRhPVIEYbDd/fkGss+uW50Jn071eA+bZvfqojcZSX04sAvbYLw==", "66d66070-067d-4aa9-b18b-c3be0ee4d9fc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "1368e42a-007a-404a-987a-acc4f603f972", "AQAAAAIAAYagAAAAENc5C9EDr7sV0DDmEGt3+/mmFhu3VLLAsseu1B6R0QT2x9JlGzlgnSBCD0gNOadQdA==", "c5164ed3-7dfd-4559-b7fd-6bfa94344b99" });

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 8,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 10,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 12,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 37,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 49,
                column: "status",
                value: true);

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "permission_id", "description", "display_name", "group_name", "name" },
                values: new object[,]
                {
                    { 1, null, "Kategorileri Görüntüleme", "Kategori Yönetimi", "Category.Read" },
                    { 2, null, "Kategori Ekleme", "Kategori Yönetimi", "Category.Create" },
                    { 3, null, "Kategori Güncelleme", "Kategori Yönetimi", "Category.Update" },
                    { 4, null, "Kategori Silme", "Kategori Yönetimi", "Category.Delete" },
                    { 5, null, "Ürünleri Görüntüleme", "Ürün Yönetimi", "Product.Read" },
                    { 6, null, "Ürün Ekleme", "Ürün Yönetimi", "Product.Create" },
                    { 7, null, "Ürün Güncelleme", "Ürün Yönetimi", "Product.Update" },
                    { 8, null, "Ürün Silme", "Ürün Yönetimi", "Product.Delete" },
                    { 9, null, "Müşterileri Görüntüleme", "Müşteri Yönetimi", "Customer.Read" },
                    { 10, null, "Müşteri Ekleme", "Müşteri Yönetimi", "Customer.Create" },
                    { 11, null, "Müşteri Güncelleme", "Müşteri Yönetimi", "Customer.Update" },
                    { 12, null, "Müşteri Silme", "Müşteri Yönetimi", "Customer.Delete" },
                    { 13, null, "Siparişleri Görüntüleme", "Sipariş Yönetimi", "Order.Read" },
                    { 14, null, "Sipariş Oluşturma", "Sipariş Yönetimi", "Order.Create" },
                    { 15, null, "Sipariş Güncelleme", "Sipariş Yönetimi", "Order.Update" },
                    { 16, null, "Sipariş Silme", "Sipariş Yönetimi", "Order.Delete" },
                    { 17, null, "Faturaları Görüntüleme", "Finans Yönetimi", "Invoice.Read" },
                    { 18, null, "Fatura Oluşturma", "Finans Yönetimi", "Invoice.Create" },
                    { 19, null, "Fatura Güncelleme", "Finans Yönetimi", "Invoice.Update" },
                    { 20, null, "Fatura Silme", "Finans Yönetimi", "Invoice.Delete" },
                    { 21, null, "Ödemeleri Görüntüleme", "Finans Yönetimi", "Payment.Read" },
                    { 22, null, "Ödeme Oluşturma", "Finans Yönetimi", "Payment.Create" },
                    { 23, null, "Ödeme Güncelleme", "Finans Yönetimi", "Payment.Update" },
                    { 24, null, "Ödeme Silme", "Finans Yönetimi", "Payment.Delete" },
                    { 25, null, "Ürün Girişlerini Görüntüleme", "Stok Yönetimi", "ProductEntry.Read" },
                    { 26, null, "Ürün Girişi Oluşturma", "Stok Yönetimi", "ProductEntry.Create" },
                    { 27, null, "Ürün Girişi Güncelleme", "Stok Yönetimi", "ProductEntry.Update" },
                    { 28, null, "Ürün Girişi Silme", "Stok Yönetimi", "ProductEntry.Delete" },
                    { 29, null, "Stok Hareketlerini Görüntüleme", "Stok Yönetimi", "StockMovement.Read" },
                    { 30, null, "Stok Hareketi Oluşturma", "Stok Yönetimi", "StockMovement.Create" },
                    { 31, null, "Stok Hareketi Güncelleme", "Stok Yönetimi", "StockMovement.Update" },
                    { 32, null, "Stok Hareketi Silme", "Stok Yönetimi", "StockMovement.Delete" },
                    { 33, null, "Kullanıcıları Görüntüleme", "Sistem Yönetimi", "User.Read" },
                    { 34, null, "Kullanıcı Oluşturma", "Sistem Yönetimi", "User.Create" },
                    { 35, null, "Kullanıcı Güncelleme", "Sistem Yönetimi", "User.Update" },
                    { 36, null, "Kullanıcı Silme", "Sistem Yönetimi", "User.Delete" },
                    { 37, null, "Rolleri Görüntüleme", "Sistem Yönetimi", "Role.Read" },
                    { 38, null, "Rol Oluşturma", "Sistem Yönetimi", "Role.Create" },
                    { 39, null, "Rol Güncelleme", "Sistem Yönetimi", "Role.Update" },
                    { 40, null, "Rol Silme", "Sistem Yönetimi", "Role.Delete" },
                    { 41, null, "Rol Yetkilerini Yönetme", "Sistem Yönetimi", "Role.ManagePermissions" }
                });

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 42,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 48,
                column: "status",
                value: true);

            migrationBuilder.CreateIndex(
                name: "ix_customers_phone",
                table: "customers",
                column: "phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_categories_name",
                table: "categories",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_permissions_name",
                table: "permissions",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_role_permissions_permission_id",
                table: "role_permissions",
                column: "permission_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "role_permissions");

            migrationBuilder.DropTable(
                name: "permissions");

            migrationBuilder.DropIndex(
                name: "ix_customers_phone",
                table: "customers");

            migrationBuilder.DropIndex(
                name: "ix_categories_name",
                table: "categories");

            migrationBuilder.AlterColumn<int>(
                name: "stock_quantity",
                table: "products",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "products",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "price",
                table: "products",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "products",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "image_url",
                table: "products",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "products",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "customers",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "customers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "customers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "district",
                table: "customers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "customer_type",
                table: "customers",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "city",
                table: "customers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "address",
                table: "customers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<bool>(
                name: "status",
                table: "categories",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "categories",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "categories",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "surname",
                table: "AspNetUsers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "AspNetUsers",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "AspNetRoles",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "a323f462-66aa-4c75-bf01-e962f29fa828", "AQAAAAIAAYagAAAAEA9u7awyoMW370VUUu/LUugouhqdS4OlDTDO5PGxxpxqKUOeG/fgd88+hWMgAKYCKQ==", "8369798c-cf13-4980-a7aa-38b0e4edd888" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "2082cfde-7c2f-43b4-9242-ca29552d8408", "AQAAAAIAAYagAAAAEP/y+gDOtkrETdzVVgJMyYWTO/iBlDgIotJcq254dmQMH+Y+Im0uVvQsg9dShwM3Mg==", "1198be37-329d-4dfb-b887-3293d1da551d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "c29c23a1-849b-468e-92c7-ebc95e10e912", "AQAAAAIAAYagAAAAEHZ/h7vXg0fBbBvry7UCPjj7VBZ55ZNSrh+RMmt5YEqCEFQ0Rzn+3DNA/gbURnBQHA==", "71420353-e3af-45f9-930e-e82e007d484f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "0246ad9e-2f62-4b3a-be4f-6f440092bed6", "AQAAAAIAAYagAAAAEMt+XROdFNVnFaaGYpPWGPYf4GZdHASzr3fzc0HpT0Jv9ZAtBdJ4TDBZZ7ZRQyfUVw==", "5ff2a5fa-d0ae-4b8e-8a8c-885eb47aca28" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "cb3c6a64-b18e-46fe-84e8-1138181cf026", "AQAAAAIAAYagAAAAEHqbNfM4mUiPzn6gm5yoo4Z89R+oP3NkQvyfxaWHPU30VIE073tYsV/rvl0m1BWeQQ==", "35c48ec7-f377-427a-b4ed-36ade8d78c15" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "112ae9f4-7a1e-45ab-810e-b17afd60b625", "AQAAAAIAAYagAAAAEJw7CdMvXQik1Kn+vOB80iMK1v5OGmT2KF3Yi44MfKLP4bs3aV7L1orI+AG5QtJ2Jg==", "56ee7f32-fe20-4957-ae15-d3d29feffbf5" });

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 8,
                column: "status",
                value: false);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "category_id",
                keyValue: 10,
                column: "status",
                value: false);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 12,
                column: "status",
                value: false);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 37,
                column: "status",
                value: false);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 49,
                column: "status",
                value: false);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 42,
                column: "status",
                value: false);

            migrationBuilder.UpdateData(
                table: "products",
                keyColumn: "product_id",
                keyValue: 48,
                column: "status",
                value: false);
        }
    }
}
