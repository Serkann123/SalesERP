using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SalesERP.DataAccess.Concrete;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    [DbContext(typeof(SalesERPContext))]
    [Migration("20260721190000_ImplementInventoryWorkflow")]
    public partial class ImplementInventoryWorkflow : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "products");

            migrationBuilder.AlterColumn<string>(
                name: "movement_type",
                table: "stock_movements",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "stock_movements",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "order_id",
                table: "stock_movements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "product_entry_id",
                table: "stock_movements",
                type: "integer",
                nullable: true);

            migrationBuilder.DropIndex(
                name: "ix_stock_movements_product_id",
                table: "stock_movements");

            migrationBuilder.CreateIndex(
                name: "ix_stock_movements_order_id",
                table: "stock_movements",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "ix_stock_movements_product_entry_id",
                table: "stock_movements",
                column: "product_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_stock_movements_product_id_date",
                table: "stock_movements",
                columns: new[] { "product_id", "date" });

            migrationBuilder.AddForeignKey(
                name: "fk_stock_movements_orders_order_id",
                table: "stock_movements",
                column: "order_id",
                principalTable: "orders",
                principalColumn: "order_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_stock_movements_product_entries_product_entry_id",
                table: "stock_movements",
                column: "product_entry_id",
                principalTable: "product_entries",
                principalColumn: "product_entry_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropForeignKey(
                name: "fk_stock_movements_products_product_id",
                table: "stock_movements");

            migrationBuilder.AddForeignKey(
                name: "fk_stock_movements_products_product_id",
                table: "stock_movements",
                column: "product_id",
                principalTable: "products",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(
                """
                UPDATE stock_movements AS sm
                SET product_id = seed.product_id,
                    movement_type = 'OpeningBalance',
                    quantity = seed.quantity,
                    date = TIMESTAMPTZ '2026-07-17 00:00:00+00',
                    description = 'Stok modülü geçiş açılış bakiyesi',
                    product_entry_id = NULL,
                    order_id = NULL,
                    status = TRUE
                FROM (VALUES
                    (1,1,240),(2,2,180),(3,3,150),(4,4,120),(5,5,130),
                    (6,6,160),(7,7,210),(8,8,300),(9,9,95),(10,10,110),
                    (11,11,500),(12,12,260),(13,13,140),(14,14,180),(15,15,125),
                    (16,16,340),(17,17,290),(18,18,260),(19,19,220),(20,20,190),
                    (21,21,170),(22,22,155),(23,23,130),(24,24,145),(25,25,80),
                    (26,26,220),(27,27,160),(28,28,135),(29,29,200),(30,30,190),
                    (31,31,100),(32,32,90),(33,33,210),(34,34,125),(35,35,260),
                    (36,36,140),(37,37,300),(38,38,175),(39,39,400),(40,40,95),
                    (41,41,75),(42,42,85),(43,43,160),(44,44,150),(45,45,120),
                    (46,46,70),(47,47,90),(48,48,60),(49,49,210),(50,50,180)
                ) AS seed(stock_movement_id, product_id, quantity)
                WHERE sm.stock_movement_id = seed.stock_movement_id;
                """);

            migrationBuilder.Sql(
                """
                SELECT setval(
                    pg_get_serial_sequence('stock_movements', 'stock_movement_id'),
                    GREATEST((SELECT COALESCE(MAX(stock_movement_id), 1) FROM stock_movements), 1),
                    TRUE);

                SELECT setval(
                    pg_get_serial_sequence('product_entries', 'product_entry_id'),
                    GREATEST((SELECT COALESCE(MAX(product_entry_id), 1) FROM product_entries), 1),
                    TRUE);

                SELECT setval(
                    pg_get_serial_sequence('orders', 'order_id'),
                    GREATEST((SELECT COALESCE(MAX(order_id), 1) FROM orders), 1),
                    TRUE);

                SELECT setval(
                    pg_get_serial_sequence('order_details', 'order_detail_id'),
                    GREATEST((SELECT COALESCE(MAX(order_detail_id), 1) FROM order_details), 1),
                    TRUE);
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_stock_movements_orders_order_id",
                table: "stock_movements");

            migrationBuilder.DropForeignKey(
                name: "fk_stock_movements_product_entries_product_entry_id",
                table: "stock_movements");

            migrationBuilder.DropForeignKey(
                name: "fk_stock_movements_products_product_id",
                table: "stock_movements");

            migrationBuilder.DropIndex(
                name: "ix_stock_movements_order_id",
                table: "stock_movements");

            migrationBuilder.DropIndex(
                name: "ix_stock_movements_product_entry_id",
                table: "stock_movements");

            migrationBuilder.DropIndex(
                name: "ix_stock_movements_product_id_date",
                table: "stock_movements");

            migrationBuilder.DropColumn(
                name: "order_id",
                table: "stock_movements");

            migrationBuilder.DropColumn(
                name: "product_entry_id",
                table: "stock_movements");

            migrationBuilder.AlterColumn<string>(
                name: "movement_type",
                table: "stock_movements",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "stock_movements",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.CreateIndex(
                name: "ix_stock_movements_product_id",
                table: "stock_movements",
                column: "product_id");

            migrationBuilder.AddForeignKey(
                name: "fk_stock_movements_products_product_id",
                table: "stock_movements",
                column: "product_id",
                principalTable: "products",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                table: "products",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                defaultValue: Array.Empty<byte>());
        }
    }
}
