using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalTask.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tiny_urls",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    short_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    original_url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    is_private = table.Column<bool>(type: "bit", nullable: false),
                    click_count = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expires_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tiny_urls", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tiny_urls_created_at",
                table: "tiny_urls",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_tiny_urls_is_private_is_active",
                table: "tiny_urls",
                columns: new[] { "is_private", "is_active" });

            migrationBuilder.CreateIndex(
                name: "IX_tiny_urls_original_url",
                table: "tiny_urls",
                column: "original_url");

            migrationBuilder.CreateIndex(
                name: "IX_tiny_urls_short_code",
                table: "tiny_urls",
                column: "short_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tiny_urls");
        }
    }
}
