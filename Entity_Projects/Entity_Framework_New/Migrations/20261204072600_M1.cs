using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity_Framework_New.Migrations;

/// <inheritdoc />
public partial class _20261204072600_M1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Isbn",
            table: "Books",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Isbn",
            table: "Books");
    }
}
