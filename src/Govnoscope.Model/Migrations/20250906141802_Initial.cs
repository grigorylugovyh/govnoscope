using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Govnoscope.Model.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    external_id = table.Column<string>(type: "text", nullable: true),
                    zodiac_sign = table.Column<string>(type: "text", nullable: true),
                    source_type = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user_predicts",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    user_id = table.Column<string>(type: "text", nullable: false),
                    created_key = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    user_predict_type = table.Column<string>(type: "text", nullable: false),
                    random_prediction = table.Column<string>(type: "text", nullable: true),
                    zodiac_sign = table.Column<string>(type: "text", nullable: true),
                    zodiac_prediction = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_predicts", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_predicts_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_user_predicts_user_id",
                table: "user_predicts",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_predicts_user_id_created_key",
                table: "user_predicts",
                columns: new[] { "user_id", "created_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_predicts_user_id_zodiac_sign_created_key",
                table: "user_predicts",
                columns: new[] { "user_id", "zodiac_sign", "created_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_external_id_source_type",
                table: "users",
                columns: new[] { "external_id", "source_type" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_predicts");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
