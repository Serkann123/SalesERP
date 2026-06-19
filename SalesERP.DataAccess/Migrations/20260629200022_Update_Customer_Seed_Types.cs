using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Update_Customer_Seed_Types : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 2,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 3,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 4,
                column: "customer_type",
                value: 2);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 5,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 6,
                column: "customer_type",
                value: 3);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 7,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 8,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 9,
                column: "customer_type",
                value: 2);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 10,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 11,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 12,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 13,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 14,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 15,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 16,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 17,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 18,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 19,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 20,
                column: "customer_type",
                value: 2);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 21,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 22,
                column: "customer_type",
                value: 2);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 23,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 24,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 25,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 26,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 27,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 28,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 29,
                column: "customer_type",
                value: 3);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 30,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 31,
                column: "customer_type",
                value: 2);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 32,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 33,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 34,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 35,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 36,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 37,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 38,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 39,
                column: "customer_type",
                value: 2);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 40,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 41,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 42,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 43,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 44,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 45,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 46,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 47,
                column: "customer_type",
                value: 5);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 48,
                column: "customer_type",
                value: 1);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 49,
                column: "customer_type",
                value: 4);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 50,
                column: "customer_type",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "c45fd424-0a37-448b-b4a5-11eafd69ee6e", "AQAAAAIAAYagAAAAEFoDGPOPEZG6+RkbKyiKr9Dt/0eL8rVxKEMs+0X/1Y7MMC3UEdh4VPvhNl2yq2eEeQ==", "69ce95f0-9943-43c6-8772-325cc476bdcf" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "ad323d25-f30b-4880-8461-a7770657e6eb", "AQAAAAIAAYagAAAAEN8tJOgMypXF6MHuCxYuao22baP/U4i9rW+1mvN3O7M+IrIaAojFlX7Ejhyomy8c6g==", "d8876441-bb15-44c8-a8c6-18125bda317f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "3b3627f9-18e6-4726-ab28-a0bb5f827776", "AQAAAAIAAYagAAAAEM1zSIZSTxQP69jCjS1qL6YTxeids2sTBH4bKtsPNVaVkTgk8h5+Yl9iebSnnxnn7w==", "7f3db4ba-0d11-440e-98cd-5b3914e033f1" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "f9d3b1b4-0283-45f4-ae63-ab37a5ecad2c", "AQAAAAIAAYagAAAAECWuTN3l45RbYpby7RZIUFueP/G45RfWhnY5vt+Sojrokb0N3EXvm8J+OrDyzSNQog==", "6a366091-655d-44e8-88ae-89e1e2bf6ba6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "49e62978-9298-4a01-82e5-59ede9dfaa19", "AQAAAAIAAYagAAAAEAh9zLtHQLfsbq34NpN38ghMZJzLppLNytu8wwfI99SUxiDXeaxW7LadxCEnjYSbhQ==", "920c09c9-7770-47b5-a76c-6a6567e87a50" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "concurrency_stamp", "password_hash", "security_stamp" },
                values: new object[] { "d5b9a3f2-1102-464e-8f5e-7c877ab36f01", "AQAAAAIAAYagAAAAEEABC6ABJpHmyDsoRyY78NN5bz5qiDmImjdJXqzmERfEUm3eVxgJ0BY+fzm8qDeIuA==", "7e8b1289-f778-42e8-8b87-7a5de11fb681" });

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 2,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 3,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 4,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 5,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 6,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 7,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 8,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 9,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 10,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 11,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 12,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 13,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 14,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 15,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 16,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 17,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 18,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 19,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 20,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 21,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 22,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 23,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 24,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 25,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 26,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 27,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 28,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 29,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 30,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 31,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 32,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 33,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 34,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 35,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 36,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 37,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 38,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 39,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 40,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 41,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 42,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 43,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 44,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 45,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 46,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 47,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 48,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 49,
                column: "customer_type",
                value: 0);

            migrationBuilder.UpdateData(
                table: "customers",
                keyColumn: "customer_id",
                keyValue: 50,
                column: "customer_type",
                value: 0);
        }
    }
}
