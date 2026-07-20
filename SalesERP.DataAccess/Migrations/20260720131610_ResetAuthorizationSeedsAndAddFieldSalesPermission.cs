using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ResetAuthorizationSeedsAndAddFieldSalesPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
        "DELETE FROM role_permissions;");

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
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 1,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 2,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 3,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 4,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 6,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 7,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 8,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 9,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 11,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 12,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 13,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 14,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 16,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 17,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 18,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 19,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 21,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 22,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 23,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 24,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 26,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 27,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 28,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 29,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 31,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 32,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 33,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 34,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 36,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 37,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 38,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 39,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 41,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 42,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 43,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 44,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 46,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 47,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 48,
                column: "user_id",
                value: 1);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 49,
                column: "user_id",
                value: 1);

            migrationBuilder.InsertData(
                table: "permissions",
                columns: new[] { "permission_id", "description", "display_name", "group_name", "name" },
                values: new object[,]
                {
                    { 42, null, "Sipariş Detaylarını Görüntüleme", "Sipariş Detay Yönetimi", "OrderDetail.Read" },
                    { 43, null, "Sipariş Detayı Oluşturma", "Sipariş Detay Yönetimi", "OrderDetail.Create" },
                    { 44, null, "Sipariş Detayı Güncelleme", "Sipariş Detay Yönetimi", "OrderDetail.Update" },
                    { 45, null, "Sipariş Detayı Silme", "Sipariş Detay Yönetimi", "OrderDetail.Delete" },
                    { 46, null, "Taksitleri Görüntüleme", "Finans Yönetimi", "Installment.Read" },
                    { 47, null, "Taksit Oluşturma", "Finans Yönetimi", "Installment.Create" },
                    { 48, null, "Taksit Güncelleme", "Finans Yönetimi", "Installment.Update" },
                    { 49, null, "Taksit Silme", "Finans Yönetimi", "Installment.Delete" },
                    { 50, null, "Saha Satış Ekranına Erişim", "Saha Satış Yönetimi", "FieldSales.Access" }
                });

            migrationBuilder.InsertData(
                table: "role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 1 },
                    { 4, 1 },
                    { 5, 1 },
                    { 6, 1 },
                    { 7, 1 },
                    { 8, 1 },
                    { 9, 1 },
                    { 10, 1 },
                    { 11, 1 },
                    { 12, 1 },
                    { 13, 1 },
                    { 14, 1 },
                    { 15, 1 },
                    { 16, 1 },
                    { 17, 1 },
                    { 18, 1 },
                    { 19, 1 },
                    { 20, 1 },
                    { 21, 1 },
                    { 22, 1 },
                    { 23, 1 },
                    { 24, 1 },
                    { 25, 1 },
                    { 26, 1 },
                    { 27, 1 },
                    { 28, 1 },
                    { 29, 1 },
                    { 30, 1 },
                    { 31, 1 },
                    { 32, 1 },
                    { 33, 1 },
                    { 34, 1 },
                    { 35, 1 },
                    { 36, 1 },
                    { 37, 1 },
                    { 38, 1 },
                    { 39, 1 },
                    { 40, 1 },
                    { 41, 1 },
                    { 42, 1 },
                    { 43, 1 },
                    { 44, 1 },
                    { 45, 1 },
                    { 46, 1 },
                    { 47, 1 },
                    { 48, 1 },
                    { 49, 1 },
                    { 50, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 6, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 7, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 8, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 9, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 10, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 11, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 12, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 13, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 14, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 15, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 16, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 17, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 18, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 19, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 20, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 21, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 22, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 23, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 24, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 25, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 26, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 27, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 28, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 29, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 30, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 31, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 32, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 33, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 34, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 35, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 36, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 37, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 38, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 39, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 40, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 41, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 42, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 43, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 44, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 45, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 46, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 47, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 48, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 49, 1 });

            migrationBuilder.DeleteData(
                table: "role_permissions",
                keyColumns: new[] { "permission_id", "role_id" },
                keyValues: new object[] { 50, 1 });

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "permissions",
                keyColumn: "permission_id",
                keyValue: 50);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "id", "concurrency_stamp", "description", "name", "normalized_name", "status" },
                values: new object[,]
                {
                    { 5, null, "Sistemi yönetir ve tüm verileri görür.", "Manager", "MANAGER", true },
                    { 6, null, "Müşterilerden sipariş oluşturur.", "SalesRepresentative", "SALESREPRESENTATIVE", true },
                    { 7, null, "Stok ve ürün hareketlerini yönetir.", "WarehouseOfficer", "WAREHOUSEOFFICER", true },
                    { 8, null, "Tedarikçilerden ürün alımı yapar.", "PurchasingOfficer", "PURCHASINGOFFICER", true },
                    { 9, null, "Fatura, ödeme ve kasa işlemlerini yönetir.", "AccountingOfficer", "ACCOUNTINGOFFICER", true }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "id", "access_failed_count", "concurrency_stamp", "email", "email_confirmed", "image_url", "lockout_enabled", "lockout_end", "name", "normalized_email", "normalized_user_name", "password_hash", "phone_number", "phone_number_confirmed", "security_stamp", "status", "surname", "two_factor_enabled", "user_name" },
                values: new object[,]
                {
                    { 2, 0, "427eefaa-420f-4f61-b37a-1705a4056426", "manager@saleserp.com", true, null, false, null, "Manager", "MANAGER@SALESERP.COM", "MANAGER", "AQAAAAIAAYagAAAAEFyja5xwJevBhaI1/VntbnJP3Q4XQW1bqOrndw3RJch2BaJUf4s2Aq7Azqa4GLxtFQ==", null, false, "10459c88-95c4-4990-b442-8681948a129b", true, "User", false, "manager" },
                    { 3, 0, "ab8c7da0-771b-4697-af4a-f5b8e10e03aa", "sales@saleserp.com", true, null, false, null, "Sales", "SALES@SALESERP.COM", "SALES", "AQAAAAIAAYagAAAAEDl8VYP3URG3+q7poT73G+ZPwJdAWQrMMAEBHA2ywt+uFJyIyHa7rp2PfUYKAiN1gA==", null, false, "a66da6e2-b9d5-4557-bc39-463a5b7d0da0", true, "Representative", false, "sales" },
                    { 4, 0, "46e7decb-fc3f-486d-ba52-ef64725021d5", "warehouse@saleserp.com", true, null, false, null, "Warehouse", "WAREHOUSE@SALESERP.COM", "WAREHOUSE", "AQAAAAIAAYagAAAAEIxVzSwtG+BdwZYFJi+LegRKKGX8psBOCBW/QHmpzsjOZbO6s3ZUkjStMwkGUZ3FpQ==", null, false, "b9de23cb-3138-4d4e-9c63-d582a47ff324", true, "Officer", false, "warehouse" },
                    { 5, 0, "1dfb166b-f946-4958-9312-32af915a68fa", "purchasing@saleserp.com", true, null, false, null, "Purchasing", "PURCHASING@SALESERP.COM", "PURCHASING", "AQAAAAIAAYagAAAAELn7u4ZXCG3guQRwneTLmREDI1dJNe4QmaGaxWHlfXemYPajPA4/1kmDx4V2pPWSsQ==", null, false, "17b3076b-5e5c-4611-b06d-6599ff83ba4d", true, "Officer", false, "purchasing" },
                    { 6, 0, "daa81ab7-4d13-4c0f-9a23-bc10dc3be2eb", "accounting@saleserp.com", true, null, false, null, "Accounting", "ACCOUNTING@SALESERP.COM", "ACCOUNTING", "AQAAAAIAAYagAAAAEBZTpnwuSnHn4v+s6hTiTNcreBN21L/BWMeEPkNKrhVRJRCi+lwuXzvepCdN8sUIKQ==", null, false, "94ee0855-be9b-448a-98eb-ada31ca6cb72", true, "Officer", false, "accounting" }
                });

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 1,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 2,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 3,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 4,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 6,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 7,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 8,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 9,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 11,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 12,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 13,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 14,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 16,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 17,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 18,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 19,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 21,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 22,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 23,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 24,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 26,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 27,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 28,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 29,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 31,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 32,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 33,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 34,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 36,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 37,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 38,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 39,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 41,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 42,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 43,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 44,
                column: "user_id",
                value: 5);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 46,
                column: "user_id",
                value: 2);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 47,
                column: "user_id",
                value: 3);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 48,
                column: "user_id",
                value: 4);

            migrationBuilder.UpdateData(
                table: "orders",
                keyColumn: "order_id",
                keyValue: 49,
                column: "user_id",
                value: 5);

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "role_id", "user_id" },
                values: new object[,]
                {
                    { 5, 2 },
                    { 6, 3 },
                    { 7, 4 },
                    { 8, 5 },
                    { 9, 6 }
                });
        }
    }
}
