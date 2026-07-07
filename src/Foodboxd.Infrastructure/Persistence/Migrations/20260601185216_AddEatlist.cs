using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foodboxd.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEatlist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_user_lists_UserId",
                table: "user_lists");

            migrationBuilder.AddColumn<bool>(
                name: "IsEatlist",
                table: "user_lists",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_user_lists_UserId",
                table: "user_lists",
                column: "UserId",
                unique: true,
                filter: "\"IsEatlist\" = true");

            migrationBuilder.Sql(
                """
                INSERT INTO user_lists ("Id", "UserId", "Name", "Description", "Visibility", "IsEatlist", "CreatedAt", "UpdatedAt")
                SELECT gen_random_uuid(), p."UserId", 'Eatlist', 'Restaurantes e pratos que você quer experimentar.', 0, TRUE, NOW(), NOW()
                FROM user_profiles p
                WHERE NOT EXISTS (
                    SELECT 1 FROM user_lists l WHERE l."UserId" = p."UserId" AND l."IsEatlist" = TRUE
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_user_lists_UserId",
                table: "user_lists");

            migrationBuilder.DropColumn(
                name: "IsEatlist",
                table: "user_lists");

            migrationBuilder.CreateIndex(
                name: "IX_user_lists_UserId",
                table: "user_lists",
                column: "UserId");
        }
    }
}
