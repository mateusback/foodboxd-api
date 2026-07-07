using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foodboxd.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserFollows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "user_follows",
                columns: table => new
                {
                    FollowerId = table.Column<Guid>(type: "uuid", nullable: false),
                    FollowingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_follows", x => new { x.FollowerId, x.FollowingId });
                    table.ForeignKey(
                        name: "FK_user_follows_user_profiles_FollowerId",
                        column: x => x.FollowerId,
                        principalTable: "user_profiles",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_follows_user_profiles_FollowingId",
                        column: x => x.FollowingId,
                        principalTable: "user_profiles",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_user_follows_FollowerId",
                table: "user_follows",
                column: "FollowerId");

            migrationBuilder.CreateIndex(
                name: "IX_user_follows_FollowingId",
                table: "user_follows",
                column: "FollowingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_follows");
        }
    }
}
