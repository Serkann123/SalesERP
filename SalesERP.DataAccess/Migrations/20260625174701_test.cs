using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_orders_app_user_user_id",
                table: "orders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "d6ce3379-e423-4fd7-a41c-0fa362646e91", "AQAAAAIAAYagAAAAEEpKvXEcckYpOiAaK/CntsjzNizGCSGGCFaAwZaDWjf34wbQbypdOgqP+tMIF+CHRA==", "f1f1bd39-58e2-47d9-90c4-abd31291399b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "6650e289-3dae-403a-9121-646830d48029", "AQAAAAIAAYagAAAAEJpW1p5/vJhOC5DvrtZ3EN8FFtNZTgfY4r2HTe1WJSHL9gddSzSYmryytr0mU9sfqQ==", "e5a96377-a734-4ca8-9dc5-b2cc759170c3" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "dbac9311-8c7b-4406-abe4-238ef1995890", "AQAAAAIAAYagAAAAEFOMTIAZg3Y81mrQvbbTlpKRxojNSwahOl4RCHjEJysItBiO8yIslzE3VBQzO+3wyw==", "d78f85d3-76de-44d1-b2fc-09290ba01450" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "b752f0a0-1bfb-4f03-9236-cd1898b880bf", "AQAAAAIAAYagAAAAEDLIvy4rAcm0wAAjp945BrVmrpDIILEiZ2d3AHD8WhX3VOrEgDm5EYiHY1jynHBNJA==", "c68a62ba-5dca-4ac9-99e6-66443d4efa6c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "abec479d-b32b-4165-81af-c7ae9c7efee8", "AQAAAAIAAYagAAAAEBEQXpNoHF9zszWSa2/jwedmo/KlADp0Bk2cuAbf91PxJ+uXeCuIlrAkQXd1AkijwQ==", "25fbfc18-5cad-4e09-a7c0-432218d86ec2" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "a0ba4c3d-2c6c-4c92-b9b2-55ec29280ef0", "AQAAAAIAAYagAAAAEKhdwySi4Ev/KdUXE95vmB644B+nB/j/BoKSk6sNX4HYgNlxrS4cdF7z/4fowxM5rg==", "6fb4c6cf-304f-48d3-8e29-46b39940ad40" });

            migrationBuilder.AddForeignKey(
                name: "fk_orders_users_user_id",
                table: "orders",
                column: "user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_orders_users_user_id",
                table: "orders");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "10adbeca-d2d4-46dc-a7e0-f89dc306c5cc", "AQAAAAIAAYagAAAAECSYklDAQotSHLAWdY9YNpES7o01qeQwJOmVfrfr2xMSWR+l8f0dfbEcyZr261TUXg==", "ca24e92c-c7d9-4e88-92cf-6cf726e89b49" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "f5b8d6a4-79c5-41fb-8a45-2a09fa8e34dd", "AQAAAAIAAYagAAAAEGfF01eA8AtlwCRD4uRWlIx7uGnQvWZqdToLNgC6E/ToCizy0YGlEgzBAB8vnRF5Fg==", "1d622d3c-27db-4292-879d-fda06afa5c5c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "f0db775c-f948-40b6-8b5a-0bf37c1db2db", "AQAAAAIAAYagAAAAEDo7Qq+9gL0ARc2PeyzZu+QxcTJaLt06e2qRd5ui+h0iMDbCcD1u2IPP7rzoR9xiTw==", "032a1dee-5707-4c6f-9889-a4576c529b0c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "cb340803-479c-49e1-80a5-26cbfdce3ca8", "AQAAAAIAAYagAAAAEELmEemGqih0oro9UrwhOOrWJDfuikYvUaD0tZNCGoYz7Pu5XJzFOd5sNsVGcJrfQA==", "5f0cadfe-cf36-4b08-b29f-37ab9bf261d6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "0c824ef9-578d-4c8c-915f-f85f09dea233", "AQAAAAIAAYagAAAAEN25iuzJpoXkN0jJZti8PMfzinQpxRID34fdGVBLUJIsyvFpvz7PmtqR/Pqt8Biy4g==", "cb4915ca-17f7-4e5f-ae7b-40042e100919" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "3fb3f4e0-9604-4843-9560-188dad52c506", "AQAAAAIAAYagAAAAEM3LqrjFzIHrUq4/LbW7riGUzJshBI0Kg6QwIesoYTeSy64lpVoPDs5maYL+XQBgKA==", "38704ff8-accf-4fdb-997c-4da9c1b8591c" });

            migrationBuilder.AddForeignKey(
                name: "fk_orders_app_user_user_id",
                table: "orders",
                column: "user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
