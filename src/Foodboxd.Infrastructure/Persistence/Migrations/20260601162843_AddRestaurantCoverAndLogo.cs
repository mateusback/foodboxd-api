using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foodboxd.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantCoverAndLogo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "restaurants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogoImageUrl",
                table: "restaurants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "CoverImageUrl", table: "restaurants");
            migrationBuilder.DropColumn(name: "LogoImageUrl", table: "restaurants");
        }
    }
}
