using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddProductStockManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "row_version",
                table: "products",
                type: "bytea",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "53241c68-fb6b-41fb-91f8-3571cb130f2b", "AQAAAAIAAYagAAAAEK8bZTLzzo0ghENWwqXuFz6DG/1sSDJzxGOhaBCiXDbQfTFgHlElU5PCCE+kA/vW3A==", "8d37bde9-2398-4193-9339-03e82c8c62b2" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "ab570af7-3a4c-4428-ac7d-ba32c651da26", "AQAAAAIAAYagAAAAECK5OH59t/KIab1jIDep0coe5M+ila85NSBPwO3ZampPlnmv51EdlibwjphX/tT8xw==", "37642c73-b420-44ef-94c6-efbaac5e2033" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "76684fc6-9b4f-4222-86e1-aec6a221b2e9", "AQAAAAIAAYagAAAAEPvPT81XULL/WGyhvA+58WuEZUN+e3I/B5yjvrkkhf+8Mk0xrum21I/SERsXmVQQYA==", "49af00d9-178e-4d5c-8062-bb304777951c" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "08973aed-4394-412d-ae67-e1cd04651b51", "AQAAAAIAAYagAAAAEIyFBkA7DEQ6S7alDNcapFQe+VFDzIbi6KyfEMsxT8Rh0TJfN9t4caHW4MmlFhI99A==", "07ad7e75-8641-406b-a2d6-b7e5c6c4a4f6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "88158ee8-0efb-4e25-89c3-f13bbeeef334", "AQAAAAIAAYagAAAAED1GbqkEe68NL3S85umva+aS0TTE2nwDxIYRT6gL7cyHFhaA/Htca1Bj/laHn87jJQ==", "99bf2f14-ca45-4323-a77a-7b5afaa38e7f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "e1a04ec9-49f9-4147-bff4-050f32c7f5d3", "AQAAAAIAAYagAAAAEJHZK1HAltd7YCIfC1Z0Xoj2Wz+y8nRy5fQBZ/Hkj35AN7teRAnqoORi5Ydi8JkHDA==", "58c6840c-3f1c-4a93-9508-afa1a9553637" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "row_version",
                table: "products");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "5cd40202-cf2b-400e-b85b-4c22a6029627", "AQAAAAIAAYagAAAAEJKdC1Rcn00oDetBcJGnt4m3ldzLD7ZbIzJeuRaI5+T7xP6tCQZYiI94DTHbVS/pOw==", "68c887db-c864-4fa5-9089-68a0757899bb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "e2024c80-bbfc-45bc-979e-28fe2d66313d", "AQAAAAIAAYagAAAAEK2gY9wM69/PMlJvwt1bik97hXO/UtTQEllP62DHHjU7x+mvdzC3avv7mA4Fio0FwQ==", "27e66f8a-bd39-402f-a85e-2e7a2a8ff418" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "b3803f25-4e25-4890-9bd2-41e5ae8ec327", "AQAAAAIAAYagAAAAEDEFSTVwdW5qRFQ1wYU4gg/+qBFcPF+FquRLbt/u3miRzGpdeV3jTvvnu9ARqYkH/w==", "18540313-a34c-4ba0-a5bf-dc848e6d93c6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "38ef3d63-ec85-4ae2-a737-71d7bf50f5d5", "AQAAAAIAAYagAAAAEFGfFWXUkuo9ws+fDpP2IOLFJQN8fhpdAZOrk1EAg437pZejvyn7Ranl8ZTIbaSSmw==", "75d1b1b7-9647-4d2f-90d0-0858097d6119" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "7fa8c38c-c241-4a31-abbe-82dd0b55865f", "AQAAAAIAAYagAAAAEBb7YhxO/mfcUTcT9aQmdSL/HcPi+Ih291kZUKtgyg8JM8z3aQCL9MJ/AfRHXp1bnA==", "4a203615-d898-488b-88ae-60c60da413d3" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "b7b140b9-df96-44db-a219-7c5d2f394d81", "AQAAAAIAAYagAAAAEFnhpACeapp3Qu/hHL4VbMKwjfOg2WVLX6D+4NdVV5quna9hoJOw6DH249NPI+LmYQ==", "8b5aa568-84b8-401b-9931-471bdb31bd5d" });
        }
    }
}
