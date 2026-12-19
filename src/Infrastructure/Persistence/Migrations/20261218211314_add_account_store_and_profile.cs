using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

public partial class _20261218211314_add_account_store_and_profile : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "account_store",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                version = table.Column<int>(type: "integer", nullable: false),
                ciphertext = table.Column<byte[]>(type: "bytea", nullable: false),
                updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_account_store", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "profile",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ciphertext = table.Column<byte[]>(type: "bytea", nullable: false),
                avatar = table.Column<byte[]>(type: "bytea", nullable: true),
                updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                created = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_profile", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "idx_profile_version",
            table: "profile",
            column: "version",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "account_store");

        migrationBuilder.DropTable(
            name: "profile");
    }
}
