using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Foodboxd.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddCoverImagePosition : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CoverImagePosition",
            table: "restaurants",
            type: "character varying(32)",
            maxLength: 32,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "CoverImagePosition", table: "restaurants");
    }
}
