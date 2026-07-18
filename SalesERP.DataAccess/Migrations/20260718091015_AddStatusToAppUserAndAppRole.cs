using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusToAppUserAndAppRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "image_url",
                table: "AspNetUsers",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "status",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "status",
                table: "AspNetRoles",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 1,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 5,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 6,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 7,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 8,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: 9,
                column: "status",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp", "status" },
                values: new object[] { "6d369a5d-1cb6-4f31-ada8-b26156046056", "AQAAAAIAAYagAAAAEASireUzLV/qcYQV/QXYgoG0+Biy/IRJXOLN+QocpjRWnBqk1XGXQQFIVj+C6u5Ltw==", "38e7b218-7db7-4d91-bb3d-7505ab898866", true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp", "status" },
                values: new object[] { "bf71e928-b505-4817-bb7a-da9751cfa14d", "AQAAAAIAAYagAAAAEMqQtskZUzEdbay8RzPsol/LK0+XgcPIXr9xAbC+BGhk/00joiBaDJhSnJAL0vNv2Q==", "cf90cae3-4d73-42f9-a8ab-3384470e90f8", true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp", "status" },
                values: new object[] { "1782116a-aac1-40ba-aa6e-1f7bf1bd17fa", "AQAAAAIAAYagAAAAEB83Yyiov7hllVPbT7dF0Nio08e5aKvJmdQgjtxjRyq1FKhQ/fiUEjqUc6Uan3/eLQ==", "40f5bebd-2979-407d-97ca-01151bf50c8e", true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp", "status" },
                values: new object[] { "a6107386-b965-4088-9e60-dac49ac13ca6", "AQAAAAIAAYagAAAAENabrNyVcc0EtaPPuvqveuBMHLC/8aesShLaK7kFCJXFPgrf2Ye69UaMbpVz6CEZtQ==", "6c18d97d-379a-4bb5-8749-567a1f83c158", true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp", "status" },
                values: new object[] { "ce17eb2a-f28d-44f8-a5e4-c51401f3b7be", "AQAAAAIAAYagAAAAEN7ETdhu6GPFpqKIkmCYmZ6BLXGVh5pZlP2Xej+AjPpqG3Dop/HCZBwDEOTbxGzRgg==", "7620e895-b604-40c6-91ce-9eaaf69599df", true });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp", "status" },
                values: new object[] { "84b53da6-614e-4811-b9ce-66f6cf20e762", "AQAAAAIAAYagAAAAEF1lMpmWVqXbQrzQuiKgUNIjoGzLqnzfhFIHdXpIMncx9+AHZIl/4OAXc+J0PRCzzA==", "786ea891-4377-480c-81e8-9cad6cb2dc72", true });

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_users_status",
                table: "AspNetUsers",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_roles_status",
                table: "AspNetRoles",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_asp_net_users_status",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "ix_asp_net_roles_status",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "status",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "status",
                table: "AspNetRoles");

            migrationBuilder.AlterColumn<string>(
                name: "image_url",
                table: "AspNetUsers",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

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
    }
}
