using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foodboxd.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddCanManageRestaurants : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "CanManageRestaurants",
            table: "user_profiles",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CanManageRestaurants",
            table: "user_profiles");
    }
}
