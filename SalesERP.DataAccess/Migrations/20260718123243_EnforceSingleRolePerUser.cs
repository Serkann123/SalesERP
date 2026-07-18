using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class EnforceSingleRolePerUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "bf81c3a9-3883-46cb-9b32-8f1224774c4f", "AQAAAAIAAYagAAAAELS6uiV+OPoPgJNQNGg1yL+bpwt21JAWwAdcrJarSEIOUFugNzWy8NI80bXZ5qdhDA==", "410585ba-efec-464c-8403-376525e97799" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "427eefaa-420f-4f61-b37a-1705a4056426", "AQAAAAIAAYagAAAAEFyja5xwJevBhaI1/VntbnJP3Q4XQW1bqOrndw3RJch2BaJUf4s2Aq7Azqa4GLxtFQ==", "10459c88-95c4-4990-b442-8681948a129b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "ab8c7da0-771b-4697-af4a-f5b8e10e03aa", "AQAAAAIAAYagAAAAEDl8VYP3URG3+q7poT73G+ZPwJdAWQrMMAEBHA2ywt+uFJyIyHa7rp2PfUYKAiN1gA==", "a66da6e2-b9d5-4557-bc39-463a5b7d0da0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "46e7decb-fc3f-486d-ba52-ef64725021d5", "AQAAAAIAAYagAAAAEIxVzSwtG+BdwZYFJi+LegRKKGX8psBOCBW/QHmpzsjOZbO6s3ZUkjStMwkGUZ3FpQ==", "b9de23cb-3138-4d4e-9c63-d582a47ff324" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "1dfb166b-f946-4958-9312-32af915a68fa", "AQAAAAIAAYagAAAAELn7u4ZXCG3guQRwneTLmREDI1dJNe4QmaGaxWHlfXemYPajPA4/1kmDx4V2pPWSsQ==", "17b3076b-5e5c-4611-b06d-6599ff83ba4d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "daa81ab7-4d13-4c0f-9a23-bc10dc3be2eb", "AQAAAAIAAYagAAAAEBZTpnwuSnHn4v+s6hTiTNcreBN21L/BWMeEPkNKrhVRJRCi+lwuXzvepCdN8sUIKQ==", "94ee0855-be9b-448a-98eb-ada31ca6cb72" });

            migrationBuilder.CreateIndex(
                name: "ix_asp_net_user_roles_user_id",
                table: "AspNetUserRoles",
                column: "user_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_asp_net_user_roles_user_id",
                table: "AspNetUserRoles");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "6d369a5d-1cb6-4f31-ada8-b26156046056", "AQAAAAIAAYagAAAAEASireUzLV/qcYQV/QXYgoG0+Biy/IRJXOLN+QocpjRWnBqk1XGXQQFIVj+C6u5Ltw==", "38e7b218-7db7-4d91-bb3d-7505ab898866" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "bf71e928-b505-4817-bb7a-da9751cfa14d", "AQAAAAIAAYagAAAAEMqQtskZUzEdbay8RzPsol/LK0+XgcPIXr9xAbC+BGhk/00joiBaDJhSnJAL0vNv2Q==", "cf90cae3-4d73-42f9-a8ab-3384470e90f8" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "1782116a-aac1-40ba-aa6e-1f7bf1bd17fa", "AQAAAAIAAYagAAAAEB83Yyiov7hllVPbT7dF0Nio08e5aKvJmdQgjtxjRyq1FKhQ/fiUEjqUc6Uan3/eLQ==", "40f5bebd-2979-407d-97ca-01151bf50c8e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "a6107386-b965-4088-9e60-dac49ac13ca6", "AQAAAAIAAYagAAAAENabrNyVcc0EtaPPuvqveuBMHLC/8aesShLaK7kFCJXFPgrf2Ye69UaMbpVz6CEZtQ==", "6c18d97d-379a-4bb5-8749-567a1f83c158" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "ce17eb2a-f28d-44f8-a5e4-c51401f3b7be", "AQAAAAIAAYagAAAAEN7ETdhu6GPFpqKIkmCYmZ6BLXGVh5pZlP2Xej+AjPpqG3Dop/HCZBwDEOTbxGzRgg==", "7620e895-b604-40c6-91ce-9eaaf69599df" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "84b53da6-614e-4811-b9ce-66f6cf20e762", "AQAAAAIAAYagAAAAEF1lMpmWVqXbQrzQuiKgUNIjoGzLqnzfhFIHdXpIMncx9+AHZIl/4OAXc+J0PRCzzA==", "786ea891-4377-480c-81e8-9cad6cb2dc72" });
        }
    }
}
