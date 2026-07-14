using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SalesERP.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddJwtRefreshTokenInfrastructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    refresh_token_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    expires_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    replaced_by_token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.refresh_token_id);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id_expires_at_utc",
                table: "refresh_tokens",
                columns: new[] { "user_id", "expires_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "refresh_tokens");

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
        }
    }
}
