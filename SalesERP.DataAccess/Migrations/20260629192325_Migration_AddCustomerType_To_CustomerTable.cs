using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Migration_AddCustomerType_To_CustomerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "customer_type",
                table: "customers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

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
                keyValue: 1,
                column: "customer_type",
                value: 1);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "customer_type",
                table: "customers");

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
        }
    }
}
